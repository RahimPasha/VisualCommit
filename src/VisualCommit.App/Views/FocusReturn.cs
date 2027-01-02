using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;

namespace VisualCommit.App.Views;

/// <summary>
/// Gives the focus back after a command whose run took it away: a dialog opened over a button that
/// the command itself disables while it runs, so that the window's own return (D104) finds the
/// opener disabled; a row the command removed while one of its buttons had the focus; or a button
/// the command hid.
/// </summary>
public static partial class FocusReturn
{
    /// <summary>
    /// When <paramref name="command"/>'s current or next run ends, once the layout has followed (at
    /// <see cref="DispatcherPriority.Loaded"/>): if the focus is lost, the element
    /// <paramref name="target"/> gives then takes it by <paramref name="method"/>, when it is shown
    /// and enabled. The focus is lost when nothing has it, the window has it, or it lies outside
    /// <paramref name="scope"/>; or, when <paramref name="stillLost"/> is given, when that says so
    /// of the focused element (null for none), the scope then being only where the window is found.
    /// A focus the user has moved meanwhile to a place that does not count as lost stays there. Call
    /// it as the run starts, or just before (a button's click, which comes before its command runs).
    /// </summary>
    public static void AfterRun(
        IAsyncRelayCommand command,
        Control scope,
        Func<InputElement?> target,
        NavigationMethod method,
        Func<IInputElement?, bool>? stillLost = null)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(target);

        // The window is taken now: the command may take the scope out of it (a panel that goes).
        var topLevel = TopLevel.GetTopLevel(scope);
        void Follow(Task run) =>
            run.ContinueWith(
                _ => Dispatcher.UIThread.Post(
                    () => WhenActive(topLevel ?? TopLevel.GetTopLevel(scope), () => Return(topLevel, scope, target, method, stillLost)),
                    DispatcherPriority.Loaded),
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);

        if (command is { IsRunning: true, ExecutionTask: { } running })
        {
            Follow(running);
            return;
        }

        // The next run: its task, which may have ended already when the command hands it over.
        var started = false;
        void OnChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IAsyncRelayCommand.ExecutionTask) && command.ExecutionTask is { } run)
            {
                started = true;
                command.PropertyChanged -= OnChanged;
                Follow(run);
            }
        }

        command.PropertyChanged += OnChanged;

        // A command that never started (it could not run) leaves nothing waiting.
        Dispatcher.UIThread.Post(
            () =>
            {
                if (!started)
                {
                    command.PropertyChanged -= OnChanged;
                }
            },
            DispatcherPriority.Loaded);
    }

    private static void Return(TopLevel? topLevel, Control scope, Func<InputElement?> target, NavigationMethod method, Func<IInputElement?, bool>? stillLost)
    {
        var window = topLevel ?? TopLevel.GetTopLevel(scope);
        var focused = window?.FocusManager?.GetFocusedElement();
        var lost = stillLost is not null
            ? stillLost(focused)
            : !(focused is Visual visual && !ReferenceEquals(visual, window) && visual.IsEffectivelyVisible
                && (ReferenceEquals(visual, scope) || scope.IsVisualAncestorOf(visual)));
        if (lost && target() is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true } element)
        {
            element.Focus(method);
        }
    }

    /// <summary>
    /// For a button whose command may ask a question first and is disabled while it runs (a
    /// discard, Stage all's question on conflict markers, Restore's after a later change): when it
    /// is pressed while it shows the keyboard's frame (Enter or Space after Tab), it gets the focus
    /// back with the frame once the run has ended, as a question cancelled leaves it (D104's
    /// return finds the button disabled). Only when the run took the focus away and the button
    /// still shows, enabled, with the data it was pressed for; a click arms nothing, so the
    /// mouse's path stays as it was. When the run leaves the button hidden, <paramref name="instead"/>,
    /// when given, takes the focus in its place, without the frame. Call once, when the view is made.
    /// </summary>
    public static void AfterKeyboardPress(Button button, Func<InputElement?>? instead = null)
    {
        ArgumentNullException.ThrowIfNull(button);
        button.Click += (_, _) =>
        {
            if (button.Command is not IAsyncRelayCommand command || !button.Classes.Contains(":focus-visible"))
            {
                return;
            }

            var armed = button.DataContext;
            var lost = LostFrom(TopLevel.GetTopLevel(button), button, static () => true);
            AfterRun(command, button, () => ReferenceEquals(button.DataContext, armed) ? button : null, NavigationMethod.Tab, lost);
            if (instead is not null)
            {
                AfterRun(
                    command,
                    button,
                    () => ReferenceEquals(button.DataContext, armed) && !button.IsEffectivelyVisible ? instead() : null,
                    NavigationMethod.Unspecified,
                    lost);
            }
        };
    }

    /// <summary>
    /// For a button whose command hides it as it runs (the choice it stands for dropped, the note it
    /// dismisses gone): when it is pressed while it shows the keyboard's frame (Enter or Space after
    /// Tab) and the press leaves it hidden with the focus lost, <paramref name="instead"/> takes the
    /// focus, with the frame, once the layout has followed, as a branch's eye that hides itself gives
    /// the focus to its row (D462): Avalonia gives the focus to nothing then. Only while the button
    /// still has the data it was pressed for and <paramref name="instead"/> shows, enabled; a click
    /// arms nothing, so the mouse's path stays as it was. Call once, when the view is made.
    /// </summary>
    public static void AfterKeyboardPressThatHides(Button button, Func<InputElement?> instead)
    {
        ArgumentNullException.ThrowIfNull(button);
        ArgumentNullException.ThrowIfNull(instead);
        button.Click += (_, _) =>
        {
            if (!button.IsFocused || !button.Classes.Contains(":focus-visible"))
            {
                return;
            }

            var armed = button.DataContext;
            var topLevel = TopLevel.GetTopLevel(button);
            var lost = LostFrom(topLevel, button, static () => false);
            Dispatcher.UIThread.Post(
                () => WhenActive(topLevel, () =>
                {
                    if (ReferenceEquals(button.DataContext, armed)
                        && !button.IsEffectivelyVisible
                        && lost(topLevel?.FocusManager?.GetFocusedElement())
                        && instead() is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true } element)
                    {
                        element.Focus(NavigationMethod.Tab);
                    }
                }),
                DispatcherPriority.Loaded);
        };
    }

    /// <summary>
    /// Runs <paramref name="look"/> now when <paramref name="topLevel"/> is active; while it is not
    /// (another program in front: Alt+Tab, a browser opened, a native dialog), once it is active again
    /// and Avalonia has given back the focus it remembered. The platform takes the focus from a window
    /// it deactivates (Avalonia's <c>TopLevel</c> sets it to nothing), which is no loss of an action's,
    /// and a focus given meanwhile would be the one the window comes back with, by Tab, a text box's
    /// text all selected (D462). Avalonia raises <c>Activated</c> before it gives the remembered focus
    /// back, hence the two rounds of the dispatcher before the look.
    /// </summary>
    internal static void WhenActive(TopLevel? topLevel, Action look)
    {
        ArgumentNullException.ThrowIfNull(look);
        if (topLevel is not WindowBase { IsActive: false } window)
        {
            look();
            return;
        }

        void OnActivated(object? sender, EventArgs e)
        {
            window.Activated -= OnActivated;
            Dispatcher.UIThread.Post(
                () => Dispatcher.UIThread.Post(() => WhenActive(window, look), DispatcherPriority.Loaded),
                DispatcherPriority.Loaded);
        }

        window.Activated += OnActivated;
    }

    /// <summary>
    /// The usual test of a focus that a run took away from <paramref name="pressed"/>: nothing has
    /// it, <paramref name="topLevel"/> (the window) has it, or the element that has it is no longer
    /// shown or enabled; or <paramref name="pressed"/> itself has it while <paramref name="stillThere"/>
    /// says it no longer stands where it was pressed. Any other focus was moved there meanwhile, by
    /// the user, and stays. The graph and its row cursors are one element here (R7,
    /// <see cref="OwnerOf(IInputElement?)"/>).
    /// </summary>
    public static Func<IInputElement?, bool> LostFrom(TopLevel? topLevel, InputElement pressed, Func<bool> stillThere)
    {
        ArgumentNullException.ThrowIfNull(pressed);
        ArgumentNullException.ThrowIfNull(stillThere);
        var owner = OwnerOf(pressed);
        return focused => focused is null
            || ReferenceEquals(focused, topLevel)
            || focused is Visual { IsEffectivelyVisible: false }
            || focused is InputElement { IsEffectivelyEnabled: false }
            || (ReferenceEquals(OwnerOf(focused), owner) && !stillThere());
    }
}
