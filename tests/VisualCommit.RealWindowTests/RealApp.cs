using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;
using VisualCommit.App.Services;
using VisualCommit.Core;
using VisualCommit.Core.Session;
using VisualCommit.Testing;

namespace VisualCommit.RealWindowTests;

/// <summary>
/// One run of the built app in a real window on the Windows desktop. It is found and inspected
/// through UI Automation, driven with the real mouse and keyboard, and captured from the screen.
/// All positions taken or returned by this class are in logical pixels of the window's client
/// area, the same units as the scripted walk-through, unless a name says "screen".
/// Every method that gives input waits afterwards until the app has handled it and painted.
/// </summary>
public sealed partial class RealApp : IDisposable
{
    private static readonly string Executable =
        typeof(RealApp).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .First(attribute => attribute.Key == "AppExecutable").Value!;

    /// <summary>
    /// The pause between two notches of <see cref="ScrollWheel"/>. A real wheel turned briskly
    /// sends a notch every few tens of milliseconds; sending them all at once would let the app
    /// fold them into one scroll and draw a single frame.
    /// </summary>
    private static readonly TimeSpan WheelNotchInterval = TimeSpan.FromMilliseconds(30);

    /// <summary>The pause between two steps of <see cref="DragWithMouse"/>, so the app sees a movement and not a jump.</summary>
    private static readonly TimeSpan DragStepInterval = TimeSpan.FromMilliseconds(20);

    /// <summary>How often <see cref="WaitFor"/> looks at its condition (<see cref="Poll"/>).</summary>
    internal static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(100);

    private readonly Process _process;
    private readonly UIA3Automation _automation;
    private readonly FlaUI.Core.Application _application;

    private RealApp(Process process, UIA3Automation automation, FlaUI.Core.Application application, Window window, string dataDirectory)
    {
        _process = process;
        _automation = automation;
        _application = application;
        Window = window;
        Handle = window.Properties.NativeWindowHandle.Value;
        DataDirectory = dataDirectory;
    }

    /// <summary>The data folder the app was started on: its settings, session and log.</summary>
    public string DataDirectory { get; }

    /// <summary>Anything that went wrong while cleaning up after a run. The pass writes these into its run notes.</summary>
    public static System.Collections.Concurrent.ConcurrentQueue<string> Problems { get; } = new();

    /// <summary>The app's main window, as UI Automation sees it.</summary>
    public Window Window { get; }

    public IntPtr Handle { get; }

    /// <summary>The display scaling of the window: 1 at 100%, 2 at 200%.</summary>
    public double Scaling => NativeMethods.GetDpiForWindow(Handle) / 96.0;

    /// <summary>The client area's size in logical pixels.</summary>
    public SizeF ClientSize
    {
        get
        {
            NativeMethods.GetClientRect(Handle, out var client);
            return new SizeF((float)(client.Width / Scaling), (float)(client.Height / Scaling));
        }
    }

    /// <summary>The size of the work area (the screen without the taskbar) of the window's monitor, in logical pixels.</summary>
    public SizeF WorkAreaSize
    {
        get
        {
            var work = WorkArea();
            return new SizeF((float)(work.Width / Scaling), (float)(work.Height / Scaling));
        }
    }

    /// <summary>
    /// The whole window with its frame, in screen pixels, as Windows reports it (GetWindowRect).
    /// On Windows 10 and 11 that includes the invisible border the window is resized by, so it
    /// is a few pixels larger than what is drawn. For a check that the window comes back where
    /// and as large as it was: compare it before closing and after starting again.
    /// </summary>
    public Rectangle ScreenBounds
    {
        get
        {
            NativeMethods.GetWindowRect(Handle, out var window);
            return new Rectangle(window.Left, window.Top, window.Width, window.Height);
        }
    }

    /// <summary>Whether the window is maximised.</summary>
    public bool IsMaximized => NativeMethods.IsZoomed(Handle);

    /// <summary>Whether the app is still running.</summary>
    public bool HasExited => _process.HasExited;

    /// <summary>
    /// Starts the built app on a data folder after writing its session file, so that the app
    /// starts with what <paramref name="session"/> holds: open tabs, recent repositories, the
    /// window's placement and the panel widths (D46). This is how a check opens repositories.
    /// <paramref name="environment"/> adds variables to the app's environment, or removes those
    /// whose value is null, after the isolation the other <c>Launch</c> applies.
    /// </summary>
    public static RealApp Launch(string dataDirectory, SessionState session, IReadOnlyDictionary<string, string?>? environment = null)
    {
        ArgumentNullException.ThrowIfNull(session);
        JsonSessionStore.Write(new AppPaths(dataDirectory).SessionFile, session);
        return Launch(dataDirectory, environment);
    }

    /// <summary>
    /// The app's log files in a data folder, oldest first: <c>logs/visualcommit-yyyyMMdd.log</c>,
    /// one per day. A run's data folder is new, so they hold that run's log and nothing older.
    /// </summary>
    public static IReadOnlyList<string> LogFiles(string dataDirectory) => AppLogFile.Files(dataDirectory);

    /// <summary>
    /// The text of the app's log in a data folder, all files in order: what a check reads to
    /// find the measurements the app logs (D50). It can be read while the app is still writing.
    /// The scripted walk-through reads the same files the same way (<see cref="AppLogFile"/>).
    /// </summary>
    public static string ReadLog(string dataDirectory) => AppLogFile.ReadText(dataDirectory);

    /// <summary>
    /// The time of the first log line in a data folder that <paramref name="line"/> matches, or null
    /// when none does: the text before the line's <c> [</c>, which the app writes as
    /// <c>yyyy-MM-dd HH:mm:ss.fff zzz</c>. The offset makes it an instant, so a check compares it with
    /// its own <see cref="DateTimeOffset.Now"/> on the same machine (the performance series' reloads).
    /// </summary>
    public static DateTimeOffset? LogTime(string dataDirectory, System.Text.RegularExpressions.Regex line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var found = AppLogFile.ReadLines(dataDirectory).FirstOrDefault(line.IsMatch);
        if (found is null)
        {
            return null;
        }

        var end = found.IndexOf(" [", StringComparison.Ordinal);
        if (end < 0 || !DateTimeOffset.TryParseExact(found[..end], "yyyy-MM-dd HH:mm:ss.fff zzz", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var time))
        {
            throw new FormatException($"The log line \"{found}\" does not start with its time.");
        }

        return time;
    }

    /// <summary>
    /// The app's memory now, in bytes, as Windows reports it after a fresh read: its working set, its
    /// private bytes and the peak of its working set so far (the performance series' M4).
    /// </summary>
    public (long WorkingSet, long Private, long PeakWorkingSet) Memory()
    {
        _process.Refresh();
        return (_process.WorkingSet64, _process.PrivateMemorySize64, _process.PeakWorkingSet64);
    }

    /// <summary>
    /// Starts the built app on a data folder and waits for its main window. The app's environment
    /// is cut off from the machine as the scripted walk-through's is; <paramref name="environment"/>
    /// then adds variables (such as <c>VISUALCOMMIT_*</c> ones a check needs), or removes those
    /// whose value is null.
    /// </summary>
    public static RealApp Launch(string dataDirectory, IReadOnlyDictionary<string, string?>? environment = null) =>
        Start(dataDirectory, environment, started: null);

    /// <summary>
    /// The body of every launch (<see cref="Launch(string, IReadOnlyDictionary{string, string?}?)"/> and
    /// <c>LaunchHeard</c>): the built app started, then <paramref name="started"/>, when given, called with its process
    /// right after <c>Process.Start</c> returns and before its output is read (the cold listener is told the app's
    /// process there); a hook that throws stops and releases the process before the exception leaves. Then the output
    /// read, the main window waited for, kept above every other window, the app idle. With <paramref name="front"/> (a start
    /// of the lead's two kinds, D487; RealApp.Front.cs): its lock right before <c>Process.Start</c>, and its steps, Win32
    /// alone, after the output's read and before anything here calls UI Automation (the UIA3Automation, FlaUI's attach and
    /// its main window); steps that throw stop and release the process before the exception leaves; and the launch's own
    /// topmost SetWindowPos then carries SWP_NOACTIVATE, so that nothing of the launch activates the window after them.
    /// </summary>
    private static RealApp Start(string dataDirectory, IReadOnlyDictionary<string, string?>? environment, Action<Process>? started, FrontStart? front = null)
    {
        if (!File.Exists(Executable))
        {
            throw new FileNotFoundException(
                "The app has not been built. Build it in the configuration the tests run in, for example: dotnet build -c Release",
                Executable);
        }

        var startInfo = StartInfoFor(dataDirectory, environment);
        front?.BeforeTheStart();
        var process = Process.Start(startInfo) ?? throw new InvalidOperationException("The app did not start.");
        front?.Started(process.Id);
        if (started is not null)
        {
            try
            {
                started(process);
            }
            catch
            {
                Stop(process);
                process.Dispose();
                throw;
            }
        }

        process.OutputDataReceived += (_, _) => { };
        process.ErrorDataReceived += (_, _) => { };
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        if (front is not null)
        {
            try
            {
                front.Run(process, dataDirectory);
            }
            catch
            {
                Stop(process);
                process.Dispose();
                throw;
            }
        }

        var automation = new UIA3Automation();
        try
        {
            // Attached by id: FlaUI then has a process object of its own. Given ours, it
            // disposes it, and this class could no longer wait for the app or stop it.
            var application = FlaUI.Core.Application.Attach(process.Id);
            var window = application.GetMainWindow(automation, TimeSpan.FromSeconds(30))
                ?? throw new TimeoutException("The app's main window did not appear within 30 seconds.");

            var app = new RealApp(process, automation, application, window, dataDirectory);

            // On top of everything else, so that the screen captures show the app and the mouse
            // reaches it, whatever other windows are open. After a start of the two kinds the window
            // is topmost already, and the call activates nothing (SWP_NOACTIVATE).
            NativeMethods.SetWindowPos(
                app.Handle, NativeMethods.HwndTopMost, 0, 0, 0, 0,
                NativeMethods.SwpNoMove | NativeMethods.SwpNoSize | NativeMethods.SwpShowWindow | (front is null ? 0u : NativeMethods.SwpNoActivate));
            WaitUntilIdle();
            return app;
        }
        catch
        {
            automation.Dispose();
            Stop(process);
            process.Dispose();
            throw;
        }
    }

    /// <summary>
    /// How <see cref="Launch(string, IReadOnlyDictionary{string, string?}?)"/> starts the built app on
    /// a data folder, and how a second start beside it is made: the executable with output pipes of
    /// its own and an environment cut off from the machine as the scripted walk-through's is, then
    /// <paramref name="environment"/>'s variables added, or removed where their value is null.
    /// </summary>
    private static ProcessStartInfo StartInfoFor(string dataDirectory, IReadOnlyDictionary<string, string?>? environment)
    {
        // The app gets output pipes of its own. If it inherited the test host's, a leftover app
        // window would keep "dotnet test" waiting for ever.
        var startInfo = new ProcessStartInfo(Executable)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.Environment[AppPaths.DataDirectoryVariable] = dataDirectory;

        // The app's git calls must not depend on this machine's git configuration, as in the
        // scripted walk-through (HeadlessTestApp.IsolateFromTheMachine). Since phase 6 each
        // launch has a global configuration and an XDG folder of its own in its data folder, as
        // a scripted session has (docs/phase-6-design.md 17.2, 8.12): what the app writes there
        // stays with that data folder, and a relaunch on it keeps it. Since phase 7a a home folder
        // of its own there too (HOME), so that git's curl never reads this machine's .netrc or
        // _netrc in the user's profile (docs/phase-7a-design.md 4.2, D340). On Windows .NET's special
        // folders, which the app's own paths come from, do not go by HOME.
        startInfo.Environment["GIT_CONFIG_NOSYSTEM"] = "1";
        foreach (var (variable, value) in GitIsolation.SessionGitEnvironment(dataDirectory))
        {
            startInfo.Environment[variable] = value;
        }

        // Nor does git search for a repository above the tests' own folder.
        startInfo.Environment[GitIsolation.CeilingVariable] = GitIsolation.CeilingDirectory;

        // Dates in UTC, as in the scripted walk-through, whatever this machine's time zone (D43).
        startInfo.Environment[DateDisplay.TimeZoneVariable] = "UTC";

        // The app's own commits get fixed dates, so that their SHAs are those of the scripted
        // walk-through (D72).
        foreach (var (variable, value) in GitIsolation.AppCommitDates)
        {
            startInfo.Environment[variable] = value;
        }

        // Nothing a surrounding process can hand git through its environment, as for the
        // scripted walk-through's app.
        foreach (var variable in GitIsolation.InheritedVariables)
        {
            startInfo.Environment.Remove(variable);
        }

        // No askpass program, ssh command, editor or proxy of this machine, and no auto-fetch, as
        // in the scripted walk-through (D112, D151).
        GitIsolation.ApplyMachineIndependence(startInfo.Environment);

        // The conflict resolver's caret does not blink, so that its pictures do not depend on the
        // moment of the capture (docs/phase-4-design.md 11.3, D151).
        startInfo.Environment["VISUALCOMMIT_CARET_BLINK"] = "0";

        // The activity log's times stand still and the backups are named by a fixed clock, as in
        // the scripted walk-through (docs/phase-5-design.md 2.3).
        startInfo.Environment[AppClocks.RecordClockVariable] = "frozen";
        startInfo.Environment[AppClocks.BackupClockVariable] = "fixed";

        // No picture shows this machine's editors, merge tools or PATHEXT: the app uses the fixed
        // catalogues, as the scripted walk-through's sessions do (docs/phase-6-design.md 12.9, 17.2).
        startInfo.Environment[ToolCatalogues.Variable] = "fixed";

        // What the check itself asks for comes last.
        foreach (var (variable, value) in environment ?? new Dictionary<string, string?>())
        {
            if (value is null)
            {
                startInfo.Environment.Remove(variable);
            }
            else
            {
                startInfo.Environment[variable] = value;
            }
        }

        return startInfo;
    }

    /// <summary>Whether a client area of this size, plus the window frame, fits the work area of the screen.</summary>
    public bool Fits(int width, int height)
    {
        var (frameWidth, frameHeight) = FrameSize();
        var work = WorkArea();
        return (width * Scaling) + frameWidth <= work.Width && (height * Scaling) + frameHeight <= work.Height;
    }

    /// <summary>Resizes the window so that its client area has this size, and moves it to the top-left of the work area.</summary>
    public void SetClientSize(int width, int height)
    {
        if (!Fits(width, height))
        {
            throw new InvalidOperationException($"A {width}x{height} window does not fit this screen at {Scaling:P0} scaling.");
        }

        var (frameWidth, frameHeight) = FrameSize();
        var work = WorkArea();
        NativeMethods.SetWindowPos(
            Handle, IntPtr.Zero, work.Left, work.Top,
            (int)Math.Round(width * Scaling) + frameWidth,
            (int)Math.Round(height * Scaling) + frameHeight,
            NativeMethods.SwpNoZOrder);
        WaitUntilIdle();

        var actual = ClientSize;
        if (Math.Abs(actual.Width - width) > 1 || Math.Abs(actual.Height - height) > 1)
        {
            throw new InvalidOperationException($"The client area is {actual.Width}x{actual.Height}, not the requested {width}x{height}.");
        }
    }

    /// <summary>
    /// Moves the window so that its top-left corner is at this screen position, keeping its
    /// size. The position is the one <see cref="ScreenBounds"/> reports.
    /// </summary>
    public void Move(int screenX, int screenY)
    {
        NativeMethods.SetWindowPos(
            Handle, IntPtr.Zero, screenX, screenY, 0, 0,
            NativeMethods.SwpNoSize | NativeMethods.SwpNoZOrder);
        WaitUntilIdle();
    }

    /// <summary>Finds an element by its automation id. Throws when it is not in the window.</summary>
    public AutomationElement Find(string automationId) =>
        Window.FindFirstDescendant(condition => condition.ByAutomationId(automationId))
        ?? throw new InvalidOperationException($"No element with the automation id '{automationId}' is in the window.");

    /// <summary>Finds every element with this automation id, in the order UI Automation lists them. Empty when there is none.</summary>
    public IReadOnlyList<AutomationElement> FindAll(string automationId) =>
        Window.FindAllDescendants(condition => condition.ByAutomationId(automationId));

    /// <summary>
    /// Waits until <paramref name="condition"/> is true, looking every 100 ms: for work that the
    /// app finishes after the input that started it, such as loading a repository. The looks
    /// follow <see cref="Poll"/>'s rule, on this app's clock, exit and a real pause.
    /// </summary>
    /// <param name="condition">What to wait for; it may ask UI Automation or read the log.</param>
    /// <param name="what">What is awaited, in words, for the message when it does not come.</param>
    /// <param name="timeout">How long to wait.</param>
    /// <exception cref="TimeoutException">The condition was still false, or its look failed in UI Automation, when the time was up.</exception>
    /// <exception cref="InvalidOperationException">The app exited while the test waited.</exception>
    public void WaitFor(Func<bool> condition, string what, TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(condition);
        ArgumentException.ThrowIfNullOrWhiteSpace(what);

        var clock = Stopwatch.StartNew();
        Poll(condition, what, timeout, () => clock.Elapsed, () => _process.HasExited ? _process.ExitCode : null, Thread.Sleep);
    }

    /// <summary>
    /// The rule of <see cref="WaitFor"/>'s looks, with the clock, the app's exit and the pause handed in, so that
    /// it is held with no window and no real waiting (<see cref="WaitForRuleTests"/>): <paramref name="condition"/>
    /// is looked at; while it is false, an app that has exited ends the wait at once, a time that is up ends it
    /// with a <see cref="TimeoutException"/>, and otherwise <paramref name="pause"/> is asked for
    /// <see cref="PollInterval"/> before the next look. A look that fails as <see cref="IsFailedLook"/> says, a read
    /// through UI Automation while the app's automation tree changes, counts as false: never as met, so that no
    /// wait ends on a look that could not see. When the time is up after such looks, the message says whether the
    /// last look failed or read false, how many of the looks failed and with what the last of them did, which is
    /// the exception's inner one; a wait in which no look failed has the message it always had. Any other
    /// exception of a look leaves at once, as before: <see cref="Find"/>'s <see cref="InvalidOperationException"/>
    /// for an element that is not in the window, an assertion, an exception of the test's own code.
    /// </summary>
    /// <param name="condition">What to wait for.</param>
    /// <param name="what">What is awaited, in words, for the messages.</param>
    /// <param name="timeout">How long to wait.</param>
    /// <param name="elapsed">The time since the wait began.</param>
    /// <param name="exitCode">The app's exit code once it has exited; null while it runs.</param>
    /// <param name="pause">The pause between two looks.</param>
    /// <exception cref="TimeoutException">The condition was still false, or its look failed, when the time was up.</exception>
    /// <exception cref="InvalidOperationException">The app exited while the test waited.</exception>
    internal static void Poll(Func<bool> condition, string what, TimeSpan timeout, Func<TimeSpan> elapsed, Func<int?> exitCode, Action<TimeSpan> pause)
    {
        ArgumentNullException.ThrowIfNull(condition);
        ArgumentException.ThrowIfNullOrWhiteSpace(what);
        ArgumentNullException.ThrowIfNull(elapsed);
        ArgumentNullException.ThrowIfNull(exitCode);
        ArgumentNullException.ThrowIfNull(pause);

        var looks = 0;
        var failedLooks = 0;
        Exception? lastFailure = null;
        var lastLookFailed = false;
        while (true)
        {
            looks++;
            bool met;
            try
            {
                met = condition();
                lastLookFailed = false;
            }
            catch (Exception ex) when (IsFailedLook(ex))
            {
                met = false;
                failedLooks++;
                lastFailure = ex;
                lastLookFailed = true;
            }

            if (met)
            {
                return;
            }

            if (exitCode() is { } code)
            {
                throw new InvalidOperationException($"The app exited with code {code} while waiting for {what}.");
            }

            if (elapsed() >= timeout)
            {
                var message = string.Create(
                    System.Globalization.CultureInfo.InvariantCulture,
                    $"Timed out after {timeout.TotalSeconds:0.###} s waiting for {what}.");
                if (lastFailure is not null && lastLookFailed)
                {
                    message = string.Create(
                        System.Globalization.CultureInfo.InvariantCulture,
                        $"{message} The last look failed in UI Automation with {FailureWords(lastFailure)}; {failedLooks} of {looks} looks failed.");
                }
                else if (lastFailure is not null)
                {
                    message = string.Create(
                        System.Globalization.CultureInfo.InvariantCulture,
                        $"{message} The last look read false; {failedLooks} of {looks} looks failed in UI Automation, the last of them with {FailureWords(lastFailure)}.");
                }

                throw new TimeoutException(message, lastFailure);
            }

            pause(PollInterval);
        }
    }

    /// <summary>
    /// Whether <paramref name="exception"/> is how one look of <see cref="Poll"/> fails while the app's automation tree
    /// changes, a look that is then taken as "not yet" and made again. Three forms, as FlaUI 5.0.0 hands a failed call
    /// into UI Automation on:
    /// <list type="bullet">
    /// <item>a <see cref="System.Runtime.InteropServices.COMException"/>, whatever its HRESULT, from every call FlaUI does
    /// not wrap (<c>FindAll</c>, <c>FindFirst</c> and every property read): the gate's <c>FindAll</c> failed so with E_FAIL
    /// (.NET 10's "Unexpected HRESULT" message), and UIA_E_ELEMENTNOTAVAILABLE and a raw call's time-out (COR_E_TIMEOUT,
    /// 0x80131505, which .NET 10 hands on as a COMException, not a <see cref="TimeoutException"/>) come so too: a wait on an
    /// app that does not answer then lasts its own time-out and at most one of UI Automation's, and fails naming it;</item>
    /// <item>FlaUI's own <see cref="FlaUI.Core.Exceptions.ElementNotAvailableException"/>, which its <c>Com.Call</c>
    /// (<c>FocusedElement</c>, <c>FromHandle</c>) makes of UIA_E_ELEMENTNOTAVAILABLE;</item>
    /// <item>FlaUI's <see cref="FlaUI.Core.Exceptions.PatternNotSupportedException"/> around a COMException: a pattern's
    /// <c>Pattern</c> wraps every failure of its read so. A pattern that the element does not give comes around FlaUI's own
    /// <see cref="InvalidOperationException"/> ("Native pattern is null") and does not count.</item>
    /// </list>
    /// Nothing else, though <see cref="IsReadFailure"/>, made for one read whose failure is noted, takes more: not an
    /// <see cref="InvalidOperationException"/>, which <see cref="Find"/> throws for an element that is not in the window,
    /// and a look that throws it must end the wait as it always did; not a <see cref="TimeoutException"/>, which
    /// <c>Com.Call</c> makes of UI Automation's time-out ("UIA Timeout": the app did not answer, its tree did not change)
    /// and a wait inside a look would throw too, which a caller that catches a wait's time-out could not tell from the
    /// wait's own; not a <see cref="System.ComponentModel.Win32Exception"/>, which <c>Com.Call</c> makes of every other
    /// HRESULT but the harness throws too when Windows does not list its windows, a failure that I1's second start must
    /// fail on and never count as a look that found no window (<c>Win32.Enumerate</c>); and no other exception of
    /// FlaUI's, though those <c>Com.Call</c> makes come around a COMException too: they say that an element is not
    /// enabled, gives no clickable point or does not support what was asked, an action's failure or a lasting state.
    /// </summary>
    internal static bool IsFailedLook(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        return exception is System.Runtime.InteropServices.COMException
            or FlaUI.Core.Exceptions.ElementNotAvailableException
            or FlaUI.Core.Exceptions.PatternNotSupportedException { InnerException: System.Runtime.InteropServices.COMException };
    }

    /// <summary>
    /// A failure in words for a message: its type, a <see cref="System.Runtime.InteropServices.COMException"/>'s HRESULT,
    /// and its message (left out when empty, as FlaUI 5.0.0's <c>Com.Call</c> leaves its own exceptions' messages); for
    /// any other exception around a COMException, as FlaUI wraps one, that COMException's words after it.
    /// </summary>
    private static string FailureWords(Exception exception)
    {
        var code = exception is System.Runtime.InteropServices.COMException com
            ? string.Create(System.Globalization.CultureInfo.InvariantCulture, $" (HRESULT 0x{com.ErrorCode:X8})")
            : string.Empty;
        var message = string.IsNullOrEmpty(exception.Message) ? string.Empty : $" \"{exception.Message}\"";
        var words = $"{exception.GetType().Name}{code}{message}";
        return exception is not System.Runtime.InteropServices.COMException
            && exception.InnerException is System.Runtime.InteropServices.COMException inner
            ? $"{words}, which wraps {FailureWords(inner)}"
            : words;
    }

    /// <summary>
    /// Waits for the platform's folder dialog the app opened with <paramref name="title"/>,
    /// writes <paramref name="folder"/> into its folder box and confirms it: what a user does in
    /// the dialog that Open and Init show (D42). Windows' folder dialog has the folder box with
    /// automation id 1152 and its confirm button with automation id 1.
    /// </summary>
    public void ChooseFolderInDialog(string title, string folder, TimeSpan timeout)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        Window? dialog = null;
        WaitFor(
            () =>
            {
                dialog = Window.ModalWindows.FirstOrDefault(window => TitleOf(window) == title)
                    ?? TopLevelElementsOf(_process.Id)
                        .Select(element => element.AsWindow())
                        .FirstOrDefault(window => TitleOf(window) == title);
                return dialog is not null;
            },
            $"the folder dialog \"{title}\"",
            timeout);

        var handle = HandleOf(dialog!);
        var box = DialogControl(dialog!, "1152", "the folder dialog's folder box", timeout).AsTextBox();
        box.Text = folder;
        DialogButton(dialog!, "the folder dialog's confirm button", timeout).Invoke();
        WaitForDialogClosed(handle, title, "the folder dialog to close", timeout);
        WaitUntilIdle();
    }

    /// <summary>
    /// A window's title, or null when it gives none: a dialog that is closing stops giving its name
    /// between the listing of the windows and the read (W1's folder dialog at phase 7a's gate).
    /// </summary>
    private static string? TitleOf(Window window)
    {
        try
        {
            return window.Properties.Name.ValueOrDefault;
        }
        catch (Exception ex) when (ex is FlaUI.Core.Exceptions.ElementNotAvailableException or System.Runtime.InteropServices.COMException)
        {
            return null;
        }
    }

    /// <summary>
    /// Waits for Windows' Open dialog the app opened with <paramref name="title"/> (S14's
    /// <c>Choose the editor's program</c>, docs/phase-6-design.md 12.10, 17.2), writes
    /// <paramref name="file"/> into its file name box and confirms it, as a user does. The dialog
    /// has the file name box with automation id 1148; Enter in it confirms.
    /// </summary>
    public void ChooseFileInDialog(string title, string file, TimeSpan timeout)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        Window? dialog = null;
        WaitFor(
            () =>
            {
                dialog = Window.ModalWindows.FirstOrDefault(window => TitleOf(window) == title)
                    ?? TopLevelElementsOf(_process.Id)
                        .Select(element => element.AsWindow())
                        .FirstOrDefault(window => TitleOf(window) == title);
                return dialog is not null;
            },
            $"the file dialog \"{title}\"",
            timeout);

        var handle = HandleOf(dialog!);

        // The box is an edit inside the file name combo box (1148), or the combo box itself.
        var name = DialogControl(dialog!, "1148", "the file dialog's file name box", timeout);
        var box = name.FindFirstDescendant(condition => condition.ByControlType(FlaUI.Core.Definitions.ControlType.Edit))?.AsTextBox()
            ?? name.AsTextBox();
        box.Text = file;

        // Enter in the box confirms the whole path, as a user does. Not the Open button: a search
        // for it walks the whole file list first, which in a big folder (the system folder, where
        // the dialog opens again after the first run chose notepad.exe there; one of its items has
        // automation id 1 as well) outlasted 30 s at the phase 6 gate's second and third passes.
        box.Focus();
        PressKey(VirtualKeyShort.RETURN);
        WaitForDialogClosed(handle, title, "the file dialog to close", timeout);
        WaitUntilIdle();
    }

    /// <summary>
    /// A platform dialog's window handle, read once when the dialog is found, for its close
    /// (<see cref="WaitForDialogClosed"/>); zero when UI Automation gives none or the read fails
    /// (<see cref="IsReadFailure"/>).
    /// </summary>
    private static IntPtr HandleOf(Window dialog) => ReadOr(() => dialog.Properties.NativeWindowHandle.ValueOrDefault, IntPtr.Zero);

    /// <summary>
    /// Waits until the platform dialog <paramref name="title"/> has closed. With its window handle, until
    /// Windows says that window is gone or hidden (<see cref="IsGoneFromDesktop"/>): the wait asks UI
    /// Automation nothing about a dialog that is going, and a dialog found only among the app's top-level
    /// windows, which <see cref="Window"/>'s modal windows did not list at the look that found it, is waited
    /// for too instead of counting as closed at the first look. With a handle of zero, until those modal
    /// windows list no window of that title, as before.
    /// </summary>
    private void WaitForDialogClosed(IntPtr handle, string title, string what, TimeSpan timeout) =>
        WaitFor(
            () => handle == IntPtr.Zero ? !Window.ModalWindows.Any(window => TitleOf(window) == title) : IsGoneFromDesktop(handle),
            what,
            timeout);

    /// <summary>
    /// The control <paramref name="automationId"/> of a platform dialog, waited for: the dialog's
    /// window shows before all its controls exist (the phase 6 gate's second real-window pass found
    /// S14's Open dialog without its Open button yet).
    /// </summary>
    private AutomationElement DialogControl(Window dialog, string automationId, string what, TimeSpan timeout)
    {
        AutomationElement? control = null;
        WaitFor(() => (control = dialog.FindFirstDescendant(condition => condition.ByAutomationId(automationId))) is not null, $"{what} (automation id {automationId})", timeout);
        return control!;
    }

    /// <summary>A platform dialog's confirm button, automation id 1, waited for as <see cref="DialogControl"/> waits.</summary>
    private Button DialogButton(Window dialog, string what, TimeSpan timeout)
    {
        Button? button = null;
        WaitFor(
            () => (button = dialog.FindFirstDescendant(condition => condition.ByAutomationId("1").And(condition.ByControlType(FlaUI.Core.Definitions.ControlType.Button)))?.AsButton()) is not null,
            $"{what} (automation id 1)",
            timeout);
        return button!;
    }

    /// <summary>The names of all text elements in the window.</summary>
    public IReadOnlyList<string> Texts() =>
        Window.FindAllDescendants(condition => condition.ByControlType(FlaUI.Core.Definitions.ControlType.Text))
            .Select(element => element.Name)
            .Where(name => !string.IsNullOrEmpty(name))
            .ToList();

    /// <summary>Where an element is in the client area.</summary>
    public RectangleF BoundsOf(AutomationElement element)
    {
        var origin = ClientOriginOnScreen();
        var bounds = element.BoundingRectangle;
        return new RectangleF(
            (float)((bounds.X - origin.X) / Scaling),
            (float)((bounds.Y - origin.Y) / Scaling),
            (float)(bounds.Width / Scaling),
            (float)(bounds.Height / Scaling));
    }

    /// <summary>Moves the real mouse to the centre of an element and clicks the left button.</summary>
    public void ClickWithMouse(AutomationElement element)
    {
        Mouse.Click(CentreOnScreen(element));
        WaitUntilIdle();
    }

    /// <summary>
    /// Puts the real pointer on the centre of an element in one jump (SetCursorPos), crossing
    /// nothing on the way: the point <see cref="ClickWithMouse"/> clicks, so that a timed
    /// <see cref="ClickWithMouse"/> that follows finds the pointer there and moves nothing.
    /// </summary>
    public void SetPointerOn(AutomationElement element)
    {
        Mouse.Position = CentreOnScreen(element);
        WaitUntilIdle();
    }

    /// <summary>Moves the real mouse to the centre of an element and clicks the right button.</summary>
    public void RightClickWithMouse(AutomationElement element)
    {
        Mouse.RightClick(CentreOnScreen(element));
        WaitUntilIdle();
    }

    /// <summary>Moves the real mouse to the centre of an element and double-clicks the left button.</summary>
    public void DoubleClickWithMouse(AutomationElement element)
    {
        Mouse.DoubleClick(CentreOnScreen(element));
        WaitUntilIdle();
    }

    /// <summary>
    /// Moves the real mouse to a point of the client area and clicks the left button: for what
    /// UI Automation cannot find on its own, such as a row of the commit graph (D49).
    /// </summary>
    public void ClickAt(float x, float y)
    {
        Mouse.Click(OnScreen(x, y));
        WaitUntilIdle();
    }

    /// <summary>Moves the real mouse to a point of the client area and double-clicks the left button.</summary>
    public void DoubleClickAt(float x, float y)
    {
        Mouse.DoubleClick(OnScreen(x, y));
        WaitUntilIdle();
    }

    /// <summary>Moves the real mouse to a point of the client area and clicks the right button.</summary>
    public void RightClickAt(float x, float y)
    {
        Mouse.RightClick(OnScreen(x, y));
        WaitUntilIdle();
    }

    /// <summary>Moves the real mouse to a point of the client area where nothing reacts to it.</summary>
    public void MoveMouseTo(float x, float y)
    {
        Mouse.MoveTo(OnScreen(x, y));
        WaitUntilIdle();
    }

    /// <summary>
    /// Presses the left button at one point of the client area, moves to another in
    /// <paramref name="steps"/> steps and releases it there: a drag, such as of a splitter.
    /// The button is released even when a move fails, so it is never left held down.
    /// </summary>
    public void DragWithMouse(float fromX, float fromY, float toX, float toY, int steps = 6)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(steps, 1);
        var from = OnScreen(fromX, fromY);
        var to = OnScreen(toX, toY);

        Mouse.MoveTo(from);
        Mouse.Down(MouseButton.Left);
        try
        {
            for (var step = 1; step <= steps; step++)
            {
                Thread.Sleep(DragStepInterval);
                Mouse.MoveTo(new Point(
                    from.X + ((to.X - from.X) * step / steps),
                    from.Y + ((to.Y - from.Y) * step / steps)));
            }
        }
        finally
        {
            Mouse.Up(MouseButton.Left);
        }

        WaitUntilIdle();
    }

    /// <summary>
    /// Moves the real mouse to a point of the client area and turns the wheel by
    /// <paramref name="notches"/>: positive scrolls up, negative down, as FlaUI's
    /// <see cref="Mouse.Scroll"/>. Each notch is its own wheel event, a moment after the last,
    /// as from a real wheel.
    /// </summary>
    public void ScrollWheel(float x, float y, int notches)
    {
        Mouse.MoveTo(OnScreen(x, y));
        var direction = Math.Sign(notches);
        for (var notch = 0; notch < Math.Abs(notches); notch++)
        {
            if (notch > 0)
            {
                Thread.Sleep(WheelNotchInterval);
            }

            Mouse.Scroll(direction);
        }

        WaitUntilIdle();
    }

    /// <summary>Types text into whatever has the keyboard focus, character by character, as the keyboard would.</summary>
    public void TypeText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        Keyboard.Type(text);
        WaitUntilIdle();
    }

    /// <summary>Presses and releases one key, such as <see cref="VirtualKeyShort.DOWN"/> or <see cref="VirtualKeyShort.RETURN"/>.</summary>
    public void PressKey(VirtualKeyShort key)
    {
        Keyboard.Type(key);
        WaitUntilIdle();
    }

    /// <summary>
    /// Presses a combination: the last key is pressed and released while the ones before it
    /// are held, for example <c>PressKeys(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_F)</c>
    /// for Ctrl+F. The held keys are released even when the press fails. A navigation key (an
    /// arrow, Home, End, Page Up or Down, Insert, Delete) goes as its extended scan code, as the
    /// keyboard's own keys do: FlaUI sends it as a virtual key without the extended flag, which
    /// Windows takes for the number pad's key, and Shift with a number-pad arrow while Num Lock is
    /// on cancels the Shift (Shift+Down moved the caret without selecting, phase 4's gate).
    /// </summary>
    public void PressKeys(params VirtualKeyShort[] keys)
    {
        ArgumentNullException.ThrowIfNull(keys);
        ArgumentOutOfRangeException.ThrowIfLessThan(keys.Length, 1);

        using (Keyboard.Pressing(keys[..^1]))
        {
            if (ExtendedScanCode(keys[^1]) is { } scanCode)
            {
                Keyboard.PressScanCode(scanCode, isExtendedKey: true);
                Keyboard.ReleaseScanCode(scanCode, isExtendedKey: true);
            }
            else
            {
                Keyboard.Type(keys[^1]);
            }
        }

        WaitUntilIdle();
    }

    /// <summary>The set-1 scan code of a key of the navigation cluster, which is an extended key; null for any other key.</summary>
    private static ushort? ExtendedScanCode(VirtualKeyShort key) => key switch
    {
        VirtualKeyShort.UP => 0x48,
        VirtualKeyShort.DOWN => 0x50,
        VirtualKeyShort.LEFT => 0x4B,
        VirtualKeyShort.RIGHT => 0x4D,
        VirtualKeyShort.HOME => 0x47,
        VirtualKeyShort.END => 0x4F,
        VirtualKeyShort.PRIOR => 0x49,
        VirtualKeyShort.NEXT => 0x51,
        VirtualKeyShort.INSERT => 0x52,
        VirtualKeyShort.DELETE => 0x53,
        _ => null,
    };

    /// <summary>Captures the client area from the screen, in real pixels.</summary>
    public Bitmap CaptureClient()
    {
        WaitUntilIdle();
        NativeMethods.GetClientRect(Handle, out var client);
        var origin = ClientOriginOnScreen();
        using var capture = Capture.Rectangle(new Rectangle(origin.X, origin.Y, client.Width, client.Height));
        return new Bitmap(capture.Bitmap);
    }

    /// <summary>Captures the whole window with its frame from the screen.</summary>
    public Bitmap CaptureWindow()
    {
        WaitUntilIdle();
        NativeMethods.GetWindowRect(Handle, out var window);
        using var capture = Capture.Rectangle(new Rectangle(window.Left, window.Top, window.Width, window.Height));
        return new Bitmap(capture.Bitmap);
    }

    /// <summary>Closes the window as its close button would and waits for the app to exit. Returns the exit code.</summary>
    public int Close()
    {
        Window.Close();
        if (!_process.WaitForExit(TimeSpan.FromSeconds(15)))
        {
            throw new TimeoutException("The app did not exit within 15 seconds of closing its window.");
        }

        return _process.ExitCode;
    }

    /// <summary>Makes sure the app is gone, however the test ended, and releases UI Automation.</summary>
    public void Dispose()
    {
        // A drag the test left in the middle must not leave the real mouse button held down.
        ReleaseHeldButton();
        Stop(_process);
        _application.Dispose();
        _automation.Dispose();
        _process.Dispose();
    }

    /// <summary>
    /// Stops the app if it is still running. A test that fails half-way must not leave a
    /// window on the user's desktop, so every failure to stop it is kept in <see cref="Problems"/>.
    /// </summary>
    private static void Stop(Process process)
    {
        try
        {
            if (process.HasExited)
            {
                return;
            }

            process.Kill();
            if (!process.WaitForExit(TimeSpan.FromSeconds(10)))
            {
                Problems.Enqueue($"The app (process {process.Id}) was still running 10 seconds after it was stopped.");
            }
        }
        catch (Exception ex)
        {
            Problems.Enqueue($"Stopping the app failed: {ex}");
        }
    }

    /// <summary>Gives the app time to handle input and paint: UI Automation's input queue, then a short pause for the frame.</summary>
    private static void WaitUntilIdle()
    {
        Wait.UntilInputIsProcessed();
        Thread.Sleep(400);
    }

    private Point ClientOriginOnScreen()
    {
        var origin = default(NativeMethods.Point);
        NativeMethods.ClientToScreen(Handle, ref origin);
        return new Point(origin.X, origin.Y);
    }

    /// <summary>The screen pixel of a client-area point given in logical pixels.</summary>
    private Point OnScreen(float x, float y)
    {
        var origin = ClientOriginOnScreen();
        return new Point(origin.X + (int)(x * Scaling), origin.Y + (int)(y * Scaling));
    }

    /// <summary>The screen pixel at the centre of an element.</summary>
    private static Point CentreOnScreen(AutomationElement element)
    {
        var bounds = element.BoundingRectangle;
        return new Point(bounds.X + (bounds.Width / 2), bounds.Y + (bounds.Height / 2));
    }

    private (int Width, int Height) FrameSize()
    {
        NativeMethods.GetWindowRect(Handle, out var window);
        NativeMethods.GetClientRect(Handle, out var client);
        return (window.Width - client.Width, window.Height - client.Height);
    }

    private NativeMethods.Rect WorkArea()
    {
        var info = new NativeMethods.MonitorInfo { Size = System.Runtime.InteropServices.Marshal.SizeOf<NativeMethods.MonitorInfo>() };
        NativeMethods.GetMonitorInfoW(NativeMethods.MonitorFromWindow(Handle, NativeMethods.MonitorDefaultToNearest), ref info);
        return info.Work;
    }
}
