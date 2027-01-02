# Phase 8a handoff — Release readiness in the app

Written at the end of phase 8a for the session that runs phase 8b. That session has not seen any of
this phase's conversation. How the app is built is in [architecture.md](../architecture.md): its
"Git's detection and the first-run screen", "The user guide and the app's links", "Start-up, memory
and reload measures", "The app's icon" and "Screen readers: the graph's row and the announcements"
sections are 8a's, and "Solution layout", "As built (after phase 8a)", "Start-up and composition",
"Git layer", "Commit graph", "Working changes and writes", "Prompts and credentials", "Dialogs",
"The command palette", "Keyboard shortcuts", "The settings screen", "Shell and views", "Theme",
"Conventions", "Tests" and "CI" are where it changed the earlier ones most. Why is in
[decisions.md](../decisions.md): D397 and D398 are the owner's answers on the licence and the About
screen (2026-11-18), D399 to D415 the owner's answers before the start (the split, 8b's first
answers, 8a's scope), D416 to D446 the design's, D447 to D452 its review's, D453 the owner's answer
on winget, D454 to D459 the build's, D460 the owner's choice of when Narrator is heard, D461 to D468
the review before the gate's and step 19's, D469 the owner's answer on the dimmed texts, D470 the
held fetch's, D471 to D473 the gate's, and D474 to D490 and D492 the fix of the screen reader's
route after the owner's first Narrator listen and the listens after it (D485 the route to the window
mended at every focus, D486 to D488 the first-run screen's start texts and the release at the front,
D489 a press whose outcome leaves the words as they were answered aloud, D490 the start focus, which
retires D486 and D488, D492, after the fourth listen, the start focus given only once its window is
in front); D491 records a font failure met once in CI. The design is
[phase-8a-design.md](../phase-8a-design.md): section 0 the scope, the naming, the packages and waves
with the lagged list, the parts, the cost in time, the earlier pictures and what it asks of the
owner; 1 the shared contracts, with 1.17's as-built notes wave by wave; 2 to 12 and 14 one brief per
work package with its "As built" notes; 13 the lead's rulings in short form (13.1), what waits on
the owner (13.3), the open points (13.4) and what the design's review changed (13.5); 15 the fix of
the screen reader's route, with its packages' "As built" notes and what the gate needs after it
(15.6), and in 15.8 to 15.10 the package `start` (the start texts, D486; the front, D487; the
delivery, D488), in 15.12 an unchanged outcome said again (D489), in 15.13 the start focus (D490)
and in 15.14 the start focus at the front (D492) ("design N.N" below). "Ruling n" is one of the
lead's 144 rulings in 13.1: 1 to 75 of 2026-11-19 (their full text in
`D:/Projects/Personal/phase8-work/design/rulings.md`, outside the repo), 76 of 2026-11-22 (D457),
and 77 to 144, written into 13.1 as they were made, to 2027-01-01 (117 to 138 on the owner's
Narrator listens and the fix, but 133, on CI's font failure, D491; 139 to 144 on the gate's last
round); the next is 145. The report, [test-reports/phase-8a.md](../test-reports/phase-8a.md), holds
the 45 checks in eight parts (L1 to L6, I1 to I3, F1 to F14, K1 to K8, B1 and B2, A1 to A6, U1 to
U3, G1 to G3) and U4, written for the fix before its code, whose method
(`Check_U4_what_takes_no_focus_is_announced`) came with the package proof, the checks by hand, "The
performance series" and the open points 1 to 113 with the lead's readings.

## Result

Everything in plan.md's phase 8a "Delivers" list was built. The report's "What proves each Delivers
item" is the longer form of this table.

| Delivered (plan.md, phase 8a) | Proven by |
|---|---|
| First-run experience (R4, D405, D423): git missing, too old or not working, each state with its own text; "Check again" without a restart; "Choose git.exe…" and the settings screen's "Git program" row; on Windows a winget install after a confirm, in a visible terminal, for a missing and a too-old git (D449, D453); the Command Line Tools or Homebrew on macOS, the distribution's package on Linux; the missing askpass helper | F1 to F13 (the real window repeats F1, F2, F4, F5, F6, F6b and F13); G2's five links; `GitSetupShellTests` and `FirstRunFocusTests` (8a's project); Git.Tests' `GitLocatorTests`, `OsReleaseTests`, `GitStandInTests`; App.Tests' `GitAccessTests`, `CheckGitAgainTests`, `GitSetupTextsTests`, `GitSetupViewModelTests`, `GitProgramViewModelTests`, `FileLauncherTests`; the screen's path drawn as one path (D472): App.Tests' `PathTextBlockTests` and `GitSetupViewModelTests`' test of the view at the screen's width, and the real-window `f5a` and `f6a` of the counted round of 2026-11-27 (rulings 115, 116) and of the gate's last round; the Narrator walk-through's steps 20 to 21a |
| From phase 6: a broken `~/.gitconfig` shows git's own line | F6 (the stand-in) and F6b (real git, in CI's floor job on 2.34.1 too), both repeated in the real window; `GitLocatorTests` |
| The git floor, 2.34.1 (D406, D420): `GitVersion.Minimum`, the "too old" texts, `requirements.md`, the README and CLAUDE.md's prerequisites; D277's branch for a git below 2.31 removed | CI's job "ubuntu 22.04 container, git 2.34 (the floor)", green first in run 44727459663 (7,989 tests; 20 failed before §3), required since `bba59c7`, green in 46007767846, the run of the counted round of 2026-11-27 (8,933 tests), and in 47778230618, the run of the Gate commit's code (9,189 tests); `GitWordsTests`, `GitVersionTests`, `BranchOperationTests`, `RepositoryOperationsBranchesTests` |
| From phase 3: OpenSSH older than 8.4 (risk 15; ruling 7 as ruling 100 amends it; D424) | No check: one Info line per session, its words per system (`AskPassBrokerHelperTests`); the guide's `troubleshooting/sign-in-and-ssh.md` |
| From phase 7a: the netrc note on git 2.34 to 2.45 (risk 35; D424) | F14; `AccountsNetrcNoteTests` |
| Keyboard-accessibility pass (R7, D411): a hunk and chosen lines from the diff, a blame run, "Cancel {title}" in the palette (D417, D452), the stage rows' buttons on keyboard focus (D425), Tab out of every read-only text view (D426), the splitters by keys (D427), Enter in a dialog's list (D454); from phase 7a the focus after "Choose" and the loading diff's late focus; from 7b's review the commit boxes while "Committing…" runs (D392) | K1 to K8 (the real window repeats K1 and K2); `KeyboardPassTests` and its partial files in 8a's project, the window's rule for a press by the keys among them (D462 (4)); `DiffTextViewTests`, `BlameViewTests`, `WorkingChangesTests`, `StatusBarTests`, `RegionKeysTests`; the inventory of main actions in the report (design 6.3.9) |
| An accessible name on every control (from phase 6, the icon buttons); the graph's row exposed to UI Automation (D49 as D435 amends it) and, since the fix, heard by its keyboard focus, the entry row while nothing is selected (D474 (1), D478 to D481), its route to the window mended at every focus (D485); what takes no focus announced on Windows 10 1709 and later by UI Automation notifications, a polite live region elsewhere (D474 (2), D475, D476, D482, D483), the first-run screen's texts held for the front and released when the window really comes to the front (D487), and its message said by the focus at a start, its first button taking the keyboard focus inside a group named by the message (D490, which on 2026-12-06 retired D486's and D488's repeats of the title and the body), on Windows only once its window is in front (D492, after the owner's fourth listen); a press whose outcome leaves the words as they were answered aloud (D489); one Narrator walk-through by hand | U1 to U3, U1 rewritten for the focus route (the real window repeats U1 and U3 in launch 13, which since the package proof hears the row by its focus events, at the resolver's close among them; D477), and U4 (`Check_U4_what_takes_no_focus_is_announced`, headless); the cold listener, `Phase8aColdListener`, eleven facts in every real-window pass since D490 (twelve before; D477, D487, D490), all eleven passed in the gate's last pass, launch 13 beside them, its first-run facts holding the start focus and, since D492, the app's front lines, with `ColdListenerRuleTests` (103 tests with no window since D492, 92 at D490); `AccessibleNameSweepTests` (14 states, 8a's project), `CommitGraphControlAutomationTests`, `GraphRowSpeechTests`, `GraphRowFocusTests`, `GraphRowFocusShellTests`, `ResolverFocusReturnTests` and `AutomationRouteTests` (D485); `SpeechSeamTests`, `RuledSpeechBackendTests`, `SpeechTurnTests`, `SpeechProviderTests`, `StatusSpeechViewModelTests`, `StatusBarSpeechTests`, `PaletteSpeechTests`, `GitSetupSpeechTests`, `GitSetupStartFocusTests` (41 tests since D492, its window behind or in front by `FakeWindowFront`) and `GitSetupControlViewTests` (D490, D492), `InstanceNoticeSpeechTests`; `StatusBarTests` (D463 (1)), `OutcomeAtFocusTests` (D463 (3)); the Narrator walk-through, by the owner (D460): steps 1 to 6 on `750eb33` on 2026-11-29, no row of the graph heard, which reopened the route; the second listen on 2026-12-06, on the Release build of `c7a4509`: 18 of the walk's 22 steps as expected, step 21 mended by D489 and step 20 by D490 (rulings 128 to 130); the third the same day, steps 20 to 21a on the build of `8a14f52`, with two probe starts (ruling 130); the fourth on the Release build of `140d794`, D490's merged code, the same day (ruling 134: steps 20, 20a and 21 as expected and 21a marked so, and step 20b's start behind another window narrated while behind, which D492 mends); the fifth on the Release build of `f8a8605`, D492's merged code, on 2026-12-30 (ruling 138: steps 20, 20b, 20c, 21a and 17 each marked as expected and the start behind mended as heard, with no start in front and no refusal at 21a in that sitting) |
| The contrast fixes in one round (D410, D418, D419): the placeholder, the dark danger colour with the dark label, the dark accent on hovered and selected rows, which covers phase 6's dark texts below 4.5:1 and its placeholder; three texts the app dims on purpose stay under 4.5:1 by the owner's answer (D469) | L1 to L6 (the real window repeats L1, L2, L4 a, L5 dark and L6 a to c); `ThemeTokensTests`, one table with no list of gaps, and `ThemeTokensTests.DimmedTexts.cs`, which pins D469's figures and guards the dimmed colour; wave 1's masked comparison with phase 7b's references and the scan's eight lists in `docs/test-reports/phase-8a-contrast/` |
| Performance pass (D436 to D438, D457) | No part (design 10.5): the report's "The performance series" (three "before" series, the bounds in `Phase8aPerformance`, four triggers fired, two rows to the Backlog and one change); ruling 76's restore order, proven by its alternated series, taken again by D461 and holding (D458, D467); `PerformanceSeriesTests`, `StartupTimelineTests`, `RestoreOrderTests`, `RepositoryFirstPageTests`, `RestoreOrderShellTests`; Q1 in phase 1's real-window pass |
| Third-party notices, complete for what the app ships and reachable from the app (R6; D431, D433, D434) | A4, A5; `ThirdPartyNoticesTests` (held to the app's `VisualCommit.deps.json`; macOS's and Linux's natives in CI's jobs); the files `THIRD-PARTY-NOTICES.md` and `notices/` |
| The About screen (R6, D398, D409): the settings screen's sixth section, the palette's "About VisualCommit…" and the macOS application menu's item | A1 to A6, G3 (the real window repeats A1 and A4); `AboutSettingsViewModelTests`, `AboutSectionTests`, `AboutEntryTests` (the macOS menu's item, headless), `LinkFocusFrameTests`, `AppVersionInfoTests`; About on a real Mac is 8b's checklist |
| Icons and branding (R5, D407, D428 to D430, D447): the masters, the tool, the `.ico`, the `.icns` and the PNG files, the window's and the executable's icon; the README's "Name" note names the icon (D412) | B1, B2 (the real window: the executable's icon, the window's two icons, the title bar dark and light, the taskbar button); `IconFilesTests` (item 8, `iconutil` both ways, in CI's macOS job), `WindowIconTests`; the owner's choice in `docs/brand/icon/round-1/` and `round-2/`; the README (the file); the look-alike comparison by eye, a check by hand |
| User guide (D408, D439 to D441, D451): Markdown pages in `docs/guide/`, a site on GitHub Pages built by `.github/workflows/guide.yml`, pictures in both themes from `tests/VisualCommit.GuideShots`, the app's links (F1, the palette's row, the first-run links, About's link) | G1 to G3; the 33 pages and `SUMMARY.md` (the files); the guide workflow's runs, 45917903593 on `53e07c4`, 45953481558 on `6035e71`, 45965143205 on `e632e72` and 53253913684 on `d89af2ee`, the Gate commit; `AppLinksTests`, `GuideShortcutsPageTests`, `GuideCatalogueTests`, `LeakGuardTests`; `scripts/check-guide-links.py` with its self-test; the site's check by hand, made in the first round on the `guide-site` artifact of 45917903593 and, after D471's fix, on 45953481558's (ruling 114), whose pictures and pages the site built from that gate's app code held unchanged (ruling 116), and the links' check on the Gate commit's site, with no finding; the live site after "Phase 8a accepted" |
| From the repo readers: one instance per data folder (D421, D422, D448, D464); the macOS data folder | I1 (real window only), I2 (and the real window), I3; `SingleInstanceGuardTests`, `InstanceNoticeViewModelTests`, `MainWindowBringForwardTests`; `AppPathsTests` in CI's macOS job; a second start behind another window, by hand |
| From D397 and the 7b handoff: `Directory.Build.props`' `Authors` and `Copyright` read "Rahim Khajei"; `VisualCommit.slnx`'s comment names the live command's three services | `e04762b` (the files) |

The plan's "Done when": a user whose git is missing, too old or broken is led to a working git by
the app's own guidance (part F, its real-window launches and G2's links); every main action is
reached by keyboard (part K and the report's inventory) and every control has an accessible name
(U2's sweep, U3); no text pair of either theme is left below 4.5:1 in `ThemeTokensTests` but D469's
three, pinned there; the About screen, the icon, the complete notices and the user guide exist; the
visual gate passed on `d89af2ee` (State of the repo).

**The screen reader's route, reopened after the gate.** On 2026-11-29 the owner made the Narrator
walk-through's steps 1 to 6 on the Release build of `750eb33` and heard no row of the graph: "No
item in view" at step 2, then nothing on Down, Home, End, PageDown and Shift+Down. The row was a
polite live region below the focused list (D435, D455), and Avalonia 12.1.3's Windows bridge passes
a peer's events on only through a node that a client has reached, which Narrator does not do below
the focused list; launch 13 had passed at the gate of 2026-11-27 because it read the row before it
listened (ruling 117). As D460 says, the route got a new decision, its fix is code, and the gate's
passes were run again. The fix is D474 to D488 (design 15), after the owner's second and third
listens D489 and D490, and after the fourth D492 (below). While the graph has a row, the keyboard
focus in the graph rests on one of two invisible row cursors (`GraphRowCursor`), whose peer is the
list item `GraphSelectedRow` with the row's words, and each move gives the focus to the other
cursor, so that every move is a focus event, which a screen reader speaks without having read below
the list; with nothing selected the focus rests on the entry row, the row the first Down selects,
not selected (D478 to D481). What never takes the focus is announced on Windows 10 1709 and later by
UI Automation notifications from a hidden child window of the app's window: the status bar's start
and result of what the user started, a selected row that moves while the focus is elsewhere, the
command palette's highlighted entry, the first-run screen's title, body and error line, and the
single-instance notice's status; without that backend (macOS, Linux, an older Windows) the status
bar's text, the first-run screen's title and error line, the notice's status and the row moved
elsewhere are polite live regions, as before (D475, D476, D482, D483). The real window found two
more faults on the fix, each mended with a decision of its own. (1) At the resolver's close the
focus came onto the row and no client heard it: Avalonia 12.1.3 leaves a peer without its parent
when its parent's children are read again while the peer's control is hidden, so the events of the
peers below a panel shown again reach no client; the app mends a control's route to the window
before each focus event (D485, ruling 122). (2) The first-run screen's title and body, raised at a
start before a client had reached the app, were lost in two of four real runs: a start text was then
raised again every 150 ms while the window was in front, until UI Automation consulted the speech
window with a delivery's calls or a contact with that window followed a partial consult, for at most
10 s in front (D486, D488; retired by D490 on 2026-12-06, below); and the texts held for the front
are released when the window really comes to the front, which a window that started behind another
and is then clicked to the front learns only from `WM_NCACTIVATE` (D487). D484's rule, nothing held
while no client listens, went with D486: `UiaClientsAreListening`, which it read, answered true with
no client at all. By 2026-12-03 these parts of the fix were merged (State of the repo), the classes
the lead ran on the merged code passed and so had the lagged list (2026-12-01); CI's run of the
route's repair was green and that of `start`'s merges, 46691169781, green in all six jobs; in the
real window launch 13 had passed alone on the route's repair, and `Cold_first_run_registering`,
`Cold_first_run_behind` and `Cold_rows` then `Cold_first_run` on `start`'s merge; and that day the
cold listener's twelve facts passed whole (12 of 12) and so did phase 8a's real-window part (13 of
13). The owner's listens, with D489, D490 and D492, came after that (below), and then the gate's
passes on the final code, which passed: the last of them, the real-window pass with the cold
listener's eleven facts and launch 13, on 2027-01-01 on `d89af2ee`, the Gate commit (State of the
repo).

**The listens after the fix, and the start focus** (2026-12-06; rulings 128 to 131). The owner's
second listen, on the Release build of `c7a4509`, answered 18 of the walk's 22 steps as expected,
and the second start, phase 6's System step and the icon's look too (ruling 128). Step 21's silence
after Enter on "Check again" is mended by D489: after a search the user started from the first-run
screen that ends on the state it began on, the title is announced again, and after every unanswered
try at the single-instance notice its status. At step 20 Narrator spoke neither start text, although
both had been delivered to a client by D488's rule (ruling 129). The third listen, the same day,
with two starts of a probe build, measured why (ruling 130): Narrator spoke no notification raised
in the first 4.3 s after the window came to the front in one start and about 5.8 s in the other,
nothing the app sees marks that moment, and at a start nothing had the keyboard focus, so that "New
tab, button" was Narrator reading the window's first element. D490 sends the screen's message by the
focus instead: at a start, in a window where nothing has had the keyboard focus, the first-run
screen's first button takes it, with no keyboard frame, so that no picture is to change; the
screen's view is a group whose automation name is its whole message, with no help text any more
(amending D450); a showing with the focus inside the screen announces nothing, and one with the
focus elsewhere announces the title and then the body, once each, held for the front; D486's and
D488's repeats and their rules of delivery are retired. It was built, reviewed and merged on
2026-12-06 (State of the repo). Narrator was first heard on it at the owner's fourth listen, that
evening (below).

**The fourth and fifth listens, and the start focus at the front** (2026-12-06, 2026-12-07 and
2026-12-30; rulings 134 to 138; D492). The owner's fourth listen, on the Release build of `140d794`
(About: 0.1.0 (140d794)), from 20:52 to about 21:10, found step 20 mended: at a start in front
Narrator said, by the focus, once, "VisualCommit, window", the group's message and "group", and
"Install with winget…, button"; steps 20a and 21 were as expected too, and 21a was marked so, though
no refusal was produced in that sitting. Step 20b was not: at a start behind another window (the
start file double-clicked, Explorer's title bar clicked at once, the app's button on the taskbar
five seconds later) Narrator read the app's window, the group's message and the first button while
Explorer's window was still in front and had the keyboard, where a key pressed on that button acts
on Explorer's window. D490's look gave the focus at once in a window that started behind another,
which Avalonia holds active (design 15.14.1). In the same sitting the probe build's variant that
looks only once the window is the foreground window (`at-front`) was heard as expected, and
`front-refocus`, which gives the focus again at the front, was not (ruling 134). D492 gives the
first-run screen's start focus only once its window is in front: on Windows the window reads whether
the root of Windows' foreground window is itself and, while it is behind, waits for its front with
no focus given and nothing said (What changed in the code). It was written before its code
(`03eebfb`: design 15.14 and the report's entry), built tests first in two packages, reviewed, and
merged on 2026-12-07 (rulings 135 and 136; State of the repo), and the lead's runs on the desktop
that night passed: the cold listener's three first-run facts with `Cold_notice_status`, `Cold_rows`
then `Cold_first_run`, and phase 8a's real-window part (ruling 137). Narrator was heard on it in the
owner's fifth listen, on 2026-12-30 on its Release build (About: 0.1.0 (f8a8605)), and the start
behind is mended as heard (ruling 138), as design 15.14.5 expects: the owner heard nothing of
VisualCommit while the window was behind another, and the window, the group's message and the first
button as it came to the front; the app's log shows the window waiting behind for 17.9 s with no
focus given. The control after it (the page's step 20c) and step 17 were as expected too, and step
21a was marked so, though Windows' Open dialog chose no program and no refusal was shown. The start
behind was the sitting's one start without git, so a start in front was not heard on D492's build:
it stands on the fourth listen and on the cold listener's starts in front, on `f8a8605` and in the
gate's last round.

Not delivered, and where each item went:

- **Phase 8b** (D399; plan.md's "Phase 8b"): the packaging, signing, updates, the beta and the
  regression against the installed build; and from 8a: the runtime's and the installers' notices
  (ruling 15); macOS 26's layered `.icon` (ruling 17), with `Info.plist`, Linux's `.desktop` file
  and hicolor tree and the installers' images (design 7.1); an updater's start-up hook before the
  single-instance guard and a second guard key by install folder (ruling 67), and D401's question
  at the first start asked only while the first-run screen is not shown (design 5.1); the install
  page's installers and its "What an uninstall leaves", and `troubleshooting/data-and-logs.md`'s
  "Reporting a problem", which waits for the channels of bug and security reports (design 11.1,
  11.3); the time before the window opens and the performance measures on the published, installed
  build, and whether a build compiled ahead of time (ReadyToRun) shortens the start (design 10.1,
  14.1); and the Mac checklist's new lines: a second start while the app runs, About in the
  application menu (`About VisualCommit`, no `About Avalonia`), F1 with Fn unless the function keys
  are standard (ruling 85), the Command Line Tools' install (`xcode-select -p`, the shim,
  `--install`) and the `/usr/bin/git` rule, the guard's socket under a real `TMPDIR` and the app
  brought forward, the Dock icon and `icon-macos.svg` on macOS 26's plate, and X11's window icon
  (design 0.5, 4.9, 5.9, 7.9 item 6, 8.9 item 2).
- **Backlog** (plan.md's rows "Left out of phase 8a by its performance pass" and "Kept as they are
  in phase 8a", and the rows the rulings name for the close): an incremental reload of the graph,
  S8's batch of Pull's settings reads and background tabs restored in summary mode (D457); a
  de-emphasis that keeps 4.5:1 (D469); "Check again" reopening the failed tabs through the restore
  order (ruling 90); the focus limits of rulings 101 to 103 and 105 and the frames' of ruling 101
  (Known issues); the overlay scroll bar over the graph's widest dates and a conflict's last line
  (S19-07, S19-10); Recent repositories opening a second tab on a worktree another tab shows
  (S19-08, D209); Open not finding a tab through a link's spelling of its folder (ruling 104); git
  found behind Git for Windows' launcher (S19-22); the row list's limits (S19-26, S19-28); the hunk
  bars' repeated names (design 13.4 item 15); an item status on the left panel's rows (ruling 36);
  keyboard selection of commits not next to each other (ruling 50); what D473 leaves in the
  real-window harness (the wait conditions that reach `Find` or a LINQ `Single`, the loops that act
  and read between their actions, the reads after a time-out in some catch blocks, FlaUI's reads on
  an element that has gone); for phase 8b, the paths D472 leaves as they are (a path inside running
  text in a plain text block, a tooltip whose text is a path alone, a UNC path written with forward
  slashes; ruling 115) and a test that holds the guide's image widths (D471, ruling 114); and, from
  the owner's answers before the start, a bundled git, a palette made for high contrast and a
  registered mark (D405, D411, D412).
- **Left recorded, by the owner**: risks 39, 40 and 43 (D413); the click that carries the focus
  frame is the owner's to look at (Waiting on the owner).

## State of the repo

Branch `phase/8a-release-readiness`, started on 2026-11-19 from `master` at `66063f3` (phase 7b
merged) and built on the Windows machine to 2026-11-27, and from 2026-11-29 the fix of the screen
reader's route (the bullets from "The fix of the screen reader's route" on). At `e4b323c`, the
commit of the first counted round, it held 576 commits on top of `66063f3`, 43 of them merges (`git
log --oneline --merges 66063f3..e4b323c`; one of them, `290ccc3`, brought the phase into
`wip/p8a-uia` before that package's merge). The last commit before that round that changes anything
but docs is `2a52897` (comments in the test support code); `53e07c4`, `5cfc58a` and `e4b323c` change
docs only. That round's inspection found one fault of the app (below). `ee3cdc4` merges its fix, and
`e632e72` (docs) records ruling 115 and D472. The counted round of 2026-11-27 ran its default run on
`0f9099a`, which changes only docs after `e632e72`, so its code is `ee3cdc4`'s, and its real-window
pass on `750eb33`, which merges the harness's fix (D473) and changes nothing but
`tests/VisualCommit.RealWindowTests` and docs after `0f9099a`, as D246 allows (ruling 116). It
passed on `750eb33`, its Gate commit. The fix of the screen reader's route then changed the app, so
the gate's passes ran again on the final code (D460). **The Gate commit is `d89af2ee`**
(2027-01-01): the last round's real-window pass and live command ran on it, and its default run on
`68e13d1a`; only docs changed between the two, as D246 allows, and the code of both is that of
`3d318ee`, D492's last merge ("The gate's last round" and the bullets after it). At `750eb33` the
branch held 591 commits on `66063f3`, 45 of them merges. After it only docs changed until the fix's
first merge, `e4cfdfa`: `d6dbe33` (status.md), `ca0460c` (ruling 116 and D473), `6120f86` (the
inspection's outcome in ruling 116 and status.md, and the list of pictures committed), the close's
commits of docs, and the records of the owner's first listen and of D474. At `99a6eb3` (2026-12-01),
after `start`'s merges, it held 777 commits on `66063f3`, 55 of them merges; at `3d318ee`
(2026-12-07), after D492's, 833, 60 of them merges; at the Gate commit it holds 848, 62 of them
merges. After the Gate commit only docs changed: `40c4c52c`, the round's list of pictures, and the
close's commits. The phase is "Awaiting acceptance" in `docs/status.md`: not accepted, and not
merged into `master` ("Phase 8a accepted" adds the merge commit here).

Before the merges, in the main checkout: `e04762b`, the phase's first code commit (CI's floor job,
D397's `Authors` and `Copyright`, the `.slnx` comment), and WP0 `fc8a063`. The merges: wave 1
`3b9d159` (contrast), `a63390c` (floor), `b70abdb` (one instance); wave 2 `6fe69bd` (icon),
`e463392` (keyboard), `53fc353` (first run), with the lead's commits at the merge (`578d07c`,
`25dd5c8`, `24b9d16`, `9b63f26`, `fc123ec`); wave 3 `86ecb3a` (performance), `f014b2b` (About and
the notices), `769f459` (screen readers), `eba3717` (the fetch hold's script), `85e2884` (About's
fixes), and at its close `fcf8c1e` (the link frame), `70a8fc0` and `809b77f` (CI's two fixes) and
`bad98b1` (the row list); wave 4 `aedb12f` (the restore order; its bounds `23bea54`) and `57ad86e`
(the guide); step 19 the review's fixes `c0bedc6`, `a60056e`, `67ff55d`, `9e225d1`, `ce144f4` and
`876c197`, its second round `950ca7d`, `39c632f` and `db7fbce`, its third `c9c3279`, its fourth
`161a801`, the real-window part `b24b44a` with the harness's look by handle `14789f7` and its
hardening `640f728`, the temp cleaner's `c1bfaf7` and `67e1842` (D468), the dimmed texts' `fab4073`
and `15beabd` (D469), and the held fetch's `4370039` and `72993a7` (D470), with `2a52897`; at the
gate the first-run path's fix `ee3cdc4` (D472) and the real-window wait's `750eb33` (D473). The
merges of the fix of the screen reader's route are in its bullets below. The docs' merges are
`b593097`, `c914fb7`, `05e3b3e`, `ba4570e`, `25dd908` and `2b2247c`. The Progress checklist and
Notes of status.md on the phase's branch give the rest (`git show
origin/phase/8a-release-readiness:docs/status.md`, the merge's second parent once 8a is merged; the
acceptance resets `master`'s).

- **D246's two runs** of `Phase8aRealWindowPass` (13 launches, design 12), on `e4b323c`,
  2026-11-26, the owner told in the chat before each: 13 of 13 at 18:17 in 5 min 41 s and 13 of 13
  at 18:31 in 5 min 5 s (396 and 314 s with the lock). Made once; they stand for the gate. Whether
  the owner was at the machine, as D246's "told and present" asks, is not on record (the report's
  "Run"); the owner's answer is written there and here.
- **The live command before the pictures** (D335; status step 20): 2026-11-26, 11:00 to 11:04, on
  `fab4073`, the owner told: the offline classes 582 of 582 (1 min 36 s), then the whole project 596
  of 596 in 3 min 31 s (218 s with the lock). The three `run.txt` hold no token, organization or
  namespace, and their differences from the fakes are those phase 7b accepted, so nothing was
  corrected (ruling 112). Copies in `D:/Projects/Personal/phase8-work/gate/live-before/`. Made once;
  it stands for the last round too, since no fake has changed after it.
  `tests/VisualCommit.LiveHostingTests` has no commit in phase 8a.
- **The first counted round**, on `e4b323c`, 2026-11-26. The whole default run's first attempt
  (18:36 to 20:29) failed with no failed assertion: the hang watchdog stopped phase 3's walk-through
  in `Phase3ChecksD.Check_19_push_rejected` and `VisualCommit.App.Tests` in
  `RepositoryOperationsProtectTests.Merge_pick_and_revert_refused_for_a_changed_file_count_it_and_for_a_staged_one_say_so`
  (7,254 tests ran, 7,250 passed, 4 skipped), while other work of the lead's ran beside it (Things
  that cost time). Its second attempt (20:32 to 22:22), with nothing else running: 8,927 tests,
  8,920 passed, 7 skipped, none failed, in 1 h 48 min 52 s (6,569 s with the lock), no watchdog
  stop; each project took of its own: `VisualCommit.App.Tests` 53 min 2 s, `VisualCommit.Git.Tests`
  46 min 46 s, phase 3's walk-through 43 min 52 s, phase 5's undo walk-through 43 min 36 s, phase
  8a's 37 min 6 s, `VisualCommit.Hosting.Tests` 34 min 33 s, phase 6's 23 min 39 s, phase 4's 22 min
  20 s, phase 5's 16 min 25 s, phase 7b's 13 min 27 s, phase 7a's 9 min 56 s, phases 0 to 2's 9 min
  1 s and part L's 8 min 40 s. The real-window pass after a rest of 14 minutes (22:36 to 23:17): 124
  tests, 119 passed and the 5 facts of the opt-in performance series skipped, in 41 min 34 s (2,504
  s with its build and the lock); display scaling 200 %, work area 1500×952; Q1 1,912 ms (the limit
  2,000), 459 frames with a 95th percentile of 1 ms and the longest 13.4 ms; the 220 captures
  compared with their scripted twins within 2.36 % of their pixels (4.08 % compared in place only),
  phase 8a's 22 within 0.14 to 1.76 % (0.55 to 3.66 %). The list of pictures, written at once: 1,696
  files, 1,239 scripted (phases 0 to 8a: 14, 43, 66, 265, 122, 264, 198, 85, 93 and 89) and 457
  real-window ones (8, 30, 26, 90, 56, 96, 51, 18, 26 and 56). The live command (23:18 to 23:23):
  582 of 582, then 596 of 596 in 3 min (192 s with the lock); the three `run.txt` hold no token,
  organization or namespace and differ from the run before the pictures only in what changes from
  run to run. The round's copy, logs, batches and verdicts are in
  `D:/Projects/Personal/phase8-work/gate/round-e4b323c/`.
- **The first round's inspection** (D247): 28 Opus inspectors in three groups read the 1,696
  pictures and 45 of CI's; 1,694 passed. The other two are one finding, which five of six second
  looks judged a fault of the app: in the real-window captures `f5a-too-old` and `f6a-config-fault`
  the first-run screen's path (`GitSetupPath`, a `PathTextBlock` whose text is a path alone) breaks
  at the space of `Visual Git` and after the hyphen of `net10.0-windows`, because the control ends a
  path at white space, D227's rule for a path inside running text, and the stand-in's path in the
  main checkout holds a space (`…\Visual Git\…`). The fix, `PathTextBlock.IsOnePath` set on
  `GitSetupPath` (D472, ruling 115), was built on `wip/p8a-path-wrap` (`fe3f35d`, `f337fbf`,
  `6fa567f`) in `D:/Projects/Personal/phase8-work/gate/fix/p8a-path-wrap` and merged at `ee3cdc4`;
  on the merged tree `PathTextBlockTests`, `GitSetupViewModelTests` and
  `AddRepositoriesDialogViewModelTests` pass, 64 of 64. So the round on `e4b323c` does not stand as
  the gate's.
- **The counted round of 2026-11-27** (ruling 116), its two passes on two commits, as D246 and
  plan.md's Visual test gate, step 6, allow. The default run on `0f9099a` (02:36 to 04:33), with
  nothing else running on the laptop (the closing docs' drafts set aside outside the repo, so that
  the tree was the commit; two leftover `git fsmonitor--daemon` processes stopped): 8,936 tests,
  8,929 passed, 7 skipped (the three real keychains' tests, `WindowsCredentialStoreTests`'
  off-Windows test, `IconFilesTests`' `iconutil` fact and `SingleInstanceGuardTests`' two of Unix
  file modes), none failed, in 1 h 53 min 8 s (7,004 s with the build and the lock), no watchdog
  stop; each project's own time, from its start to its end with the others beside it:
  `VisualCommit.App.Tests` 1 h 35 min 25 s, `VisualCommit.Git.Tests` 1 h 10 min 35 s,
  `VisualCommit.Hosting.Tests` 1 h 9 min 54 s, phase 5's undo walk-through 52 min 29 s, phase 8a's
  33 min 53 s, phase 3's 24 min 1 s, phase 5's 20 min 45 s, phase 7b's 16 min 24 s, phase 7a's 16
  min 23 s, phase 6's 16 min 17 s, phase 4's 13 min 9 s, phases 0 to 2's 7 min 3 s and part L's 4
  min 59 s.
- **The pass that failed in the harness**, on `0f9099a`, after a rest of nine minutes (04:42 to
  05:25): 124 tests, 118 passed, 5 skipped, 1 failed, with no fault of the app; Q1 1,938 ms. Phase
  3's `Check_22_remotes_dialog` ended on a `COMException` ("Unexpected HRESULT has been returned
  from a call to a COM component", .NET 10's words for E_FAIL) from UI Automation's `FindAll`, in
  the poll that waits for the Remotes dialog's rows after the remote's URL was changed: one look
  walked the app's automation tree while the dialog built its rows again, and `RealApp.WaitFor` let
  a failed look end the check. The fix, D473, test code in `tests/VisualCommit.RealWindowTests`
  alone, was built on `wip/p8a-uia-poll` (`664a973`, `7e6d851`, `14592aa`, `c8d6aa1`, `df263aa`) in
  `D:/Projects/Personal/phase8-work/gate/fix/p8a-uia-poll` and merged at `750eb33`; the lead ran
  `WaitForRuleTests`, 21 tests with no window, there: 21 of 21 at `df263aa`, 6 failing at `c8d6aa1`
  and at `664a973`, before their fixes. The failed pass's log is `real-window.log` in the round's
  folder (below), its pictures that folder's `visual-failed-pass/`.
- **That round's pass**, run again alone, on `750eb33` (06:31 to 07:12, the owner told in the chat),
  with D246's two conditions checked first: the `git diff --stat 0f9099a 750eb33` that leaves out
  `tests/VisualCommit.RealWindowTests` and the docs prints nothing, and the 1,239 scripted pictures
  were still the files listed after the failed pass. 145 tests, the 124 of before and
  `WaitForRuleTests`' 21, 140 passed, the 5 facts of the opt-in performance series skipped, none
  failed, in 40 min 56 s (2,484 s with the lock and the build); display scaling 200 %, work area
  1500×952; Q1 1,626 ms of 2,000, 468 frames with a 95th percentile of 0.9 ms and the longest 4.8
  ms; the 220 captures compared with their scripted twins within 2.36 % of their pixels (4.09 %
  compared in place only), phase 8a's 22 within 0.14 to 1.76 % (0.55 to 3.66 %). In `f5a-too-old`
  and `f6a-config-fault` the path draws as `D:\Projects\Personal\Visual Git\tests\`,
  `VisualCommit.RealWindowTests\bin\Release\net10.0-windows\` and `visualcommit-git-stand-in.exe`:
  D472's fix in the real window. The list of pictures, written right after the pass: 1,696 files,
  1,239 scripted and 457 real-window ones, in the same counts per phase as the first round's
  (`docs/test-reports/phase-8a-pictures.sha256`). The live command on `750eb33` (07:13 to 07:18):
  582 of 582 in 1 min 12 s, then 596 of 596 in 3 min 4 s (195 s with the lock); the three `run.txt`
  hold no token, organization or namespace and differ from the two runs before only in what changes
  from run to run. The round's copy, logs, batches and verdicts are in
  `D:/Projects/Personal/phase8-work/gate/round-0f9099a/`.
- **CI**: the run of the Gate commit's code is
  [47778230618](https://github.com/RahimPasha/VisualCommit/actions/runs/47778230618), on `f8a8605`,
  from which `d89af2ee` differs in docs alone (a push that changes only docs starts no run): green
  in all six jobs at the first attempt, 2026-12-07 (status.md's CI section has each job's counts and
  times). Its pictures had expired after 14 days, so the lead started the run again on 2027-01-01
  for macOS's and Linux's: [LEAD: CI attempt 2 and its pictures]. The run of the counted round of
  2026-11-27 is [46007767846](https://github.com/RahimPasha/VisualCommit/actions/runs/46007767846),
  on `750eb33`: all six jobs green at the first attempt: `windows-latest` (git 2.56.1.windows.1)
  8,936 tests, 8,929 passed, 7 skipped, Test step 45 min 28 s of 70, job 48 min 53 s; `macos-latest`
  8,933 tests, 8,930 passed, 3 skipped, 26 min 53 s, job 28 min 7 s; `ubuntu-latest` 8,933 tests,
  8,929 passed, 4 skipped, 6 min 47 s, job 8 min 47 s; the floor's job (git 2.34.1) 8,933 with 7
  skipped, 7 min 14 s of 25, job 9 min 44 s; the two containers 8,933 with 7 skipped each, 7 min 3 s
  (Microsoft's installer, job 9 min 49 s) and 7 min 45 s (Ubuntu's packages, job 14 min 18 s) of 14;
  every keychain step passed, and every job's `git-url-user.txt` reads Kept. Its push changed
  nothing the guide's workflow watches, so it started none. Before it:
  [45965143178](https://github.com/RahimPasha/VisualCommit/actions/runs/45965143178) on `e632e72`,
  the app's fix, and
  [45917903492](https://github.com/RahimPasha/VisualCommit/actions/runs/45917903492) on `53e07c4`,
  the first round's code, each green in all six jobs at the first attempt (Windows' Test step 40 min
  34 s and 34 min 2 s, macOS' 44 min 0 s and 34 min 28 s). The guide's workflow: 45917903593 on
  `53e07c4`, 45953481558 on `6035e71` and, on the fix's push, 45965143205 on `e632e72`, all three
  green (status.md's CI section). The phase's 30 runs to that day, and those since, each failure
  with its fix, are in the CI section of status.md on the phase's branch; the 30 runs' Test steps
  reached 45 min 28 s on Windows (46007767846) and 47 min 44 s on macOS (45528731262), 8 min 51 s in
  a container and 8 min 27 s in the floor's job, each under four fifths of its limit, and so were
  the Test steps since (Known issues, "The run time"), so no limit changed in 8a (D377). The Windows
  Test step read 34 min 2 s, 40 min 34 s and 45 min 28 s in the three runs of 2026-11-26 and 27, on
  the same tests but nine: the runners' spread.
- **The guide's site and what the gate cannot show here**: the site was checked by hand in the first
  round, on the `guide-site` artifact of run 45917903593, built from `53e07c4`'s code (ruling 114:
  two faults of the pages, corrected in docs at `6035e71`, D471, whose run 45953481558's site the
  lead checked after them). The app's fix changes `src/`, which `guide.yml`'s `paths` name, so its
  push started the guide's workflow again (45965143205 on `e632e72`, that gate's app code), and the
  guide's first-run shots draw `GitSetupPath`. That run's site holds the same 84 picture files as
  45953481558's and the same pages. The push of `750eb33`, a change to the real-window project
  alone, started no guide run, so the lead started one by hand, as D451 says (`gh workflow run
  guide.yml --ref phase/8a-release-readiness`: 46024262689 on `6120f86`, docs alone after
  `750eb33`): its site holds the same 84 pictures and the same 35 HTML files again (the guide's 33
  pages with mdBook's `404.html` and `toc.html`), each picture tag with its width, and the links'
  check has no finding on it, so the lead's reading was the check of the guide's site for the round
  of 2026-11-27 (ruling 116); the last round's is below. The 1920×1080 real window does not fit this
  screen, so the real window's checks at that size, screenshot D of phase 0's check 8 and A1's
  second capture among them, are proven scripted only in every round, as the plan allows. No pass
  touches a real keychain (CI's steps do), and no real window of 8a opens a browser (D444).
- **The inspection of the round of 2026-11-27** (D247; 07:20 to 07:46; ruling 116): Opus inspectors
  in 28 batches, CI's one of them, judged every picture again against the first round's copy, all of
  which had been read: 1,257 of the 1,696 are the same files, 353 real-window files differ only in
  the window's two bottom corners, where the desktop's wallpaper shows through and had changed in
  the night, and 86 differ elsewhere, each with a sheet of the capture, the reference and the
  changed pixels. **All 1,696 passed, and the 45 of CI's from run 46007767846**; none was in doubt,
  so no second look was called. `f5a-too-old` and `f6a-config-fault` passed with their three lines
  read character by character. The verdicts are in
  `D:/Projects/Personal/phase8-work/gate/round-0f9099a/inspect/verdicts/`. So the automated gate of
  that round passed whole, but for what this screen cannot show (the bullet above); the checks by
  hand with the owner were still open, and the first of them reopened the gate (Result).
- **Checks by hand**: with the owner, from the lead's start files in
  `D:/Projects/Personal/phase8-work/gate/hand/` (outside the repo), the Narrator walk-through of 21
  steps and step 21a (D411, D450), phase 6's System step (D224) and a second start while another
  window is in front (design 4.6); by the lead, the icon beside its look-alikes (design 13.4 item
  11), made on 2026-11-27 from memory of the other marks, with no picture of them at hand: no
  look-alike found (the report's row, with its limit). On 2026-11-29 the owner made the Narrator
  walk-through's steps 1 to 6 on the Release build of `750eb33` and heard no row of the graph
  (Result); the owner stopped there, and the walk-through, the second start and phase 6's System
  step were left for the fix's build. On 2026-12-06 the owner made all three on the Release build of
  `c7a4509` (ruling 128), and steps 20 to 21a again on that of `8a14f52` (ruling 130); the fourth
  listen was made on D490's build of `140d794` the same day (ruling 134), and the fifth on D492's
  build of `f8a8605`, whose code is the Gate commit's, on 2026-12-30 (ruling 138): the start behind
  mended as heard and each step taken marked as expected, so nothing more is asked of the
  walk-through, and its row in the report stands as passed on the fix (ruling 142). The second
  start, phase 6's System step and the owner's own look at the icon were as expected on 2026-12-06
  (the report's "Checks by hand").
- **The cold-read check** (CLAUDE.md's closing step 5), made on 2026-11-27 on the docs as committed
  at `de48c81`: three fresh Opus readers with the repository alone, a session on the Windows machine
  told "Start phase 8b", a cloud session told the same, and a session told "Phase 8a accepted". They
  hit 63 gaps (`D:/Projects/Personal/phase8-work/gate/cold-read-result.json`, outside the repo).
  Fixed in the docs: status.md's "Next step", which had grown into the phase's chronicle, names one
  next thing again, and the chronicle is the first of its Notes; a start file's path under "Waiting
  on the owner" that had lost two characters, and stale decision numbers there; the icon's
  look-alike check, which the docs gave to the owner in one place and to the lead in another, and
  which the lead then made; CLAUDE.md's row for "Phase N accepted", which now puts GitHub Pages'
  source before the push, and its Commands' note on Git Bash; this handoff's order of "Do first",
  its way to tell a changed machine, its isolated start of the app, the leftovers, the acceptance
  bullet and the open questions for 8b's design; plan.md's risks 34 and 41 and the Backlog's rows
  for 8b; the two templates ("Checks by hand", CI's six jobs, "Naming"); architecture.md's packaging
  line, which read as decided; and the research's recommendations for 8b's questions, which lay
  outside the repository alone, are now `docs/phase-8b-questions.md`. Left, each for its reason:
  CLAUDE.md's step 4 names two files that no session reads whole any more, a rule and the owner's to
  change (status.md's "Waiting on the owner"); what a cloud session does of a phase like 8b, the
  regression's shape and the beta's commit are 8b's questions ("Open questions" below); risk 43's
  macOS case stays the owner's (D413); the `gh api` call that sets Pages' source is untried and gets
  its Commands row when it first works; `scripts/setup-linux.sh`'s stale header is code and goes
  with 8b's first code commit. It is to be made again on the docs after the gate's last round
  (ruling 144).
- **The fix of the screen reader's route** (D474 to D488; design 15; rulings 117 to 126), after the
  owner's first listen (Result). The cold listener (`Phase8aColdListener`), test code alone in
  `tests/VisualCommit.RealWindowTests` (with `ColdHearing.cs`, `ColdListenerRuleTests.cs` and
  `RealApp.ColdListener.cs`), listens as a client that never reads below what it is handed; in its
  first form its facts skipped unless `VISUALCOMMIT_COLD_LISTENER=1`. The lead ran it on
  2026-11-29, the owner told before each run, on `750eb33`'s code, where it reproduced the owner's
  silence, and on two throwaway prototypes, one of each mechanism (`wip/p8a-spike-focus`,
  `wip/p8a-spike-announce`; Known issues); the run on `750eb33`'s code is kept outside the repo at
  `D:/Projects/Personal/phase8-work/gate/narrator/runs/base-run.txt`, the prototypes' runs beside it
  (ruling 117). `e4cfdfa` merged the listener and design 15, and the fix's code came in three
  merges, each `--no-ff`: `7db9a00`, the announcement seam and the tests' helpers, which change no
  behaviour (design 15.1.9's "As built"; ruling 119), whose push's CI run, 46419800504, passed in
  all six jobs; `36af018`, the notifications (design 15.5.4's "As built"); and `bcea692`, the row's
  keyboard focus (design 15.5.3's "As built"). On the merged code the lead ran the classes of the
  row's focus and of the notifications, 21 classes and 404 tests, each class alone: one fact failed
  at the seam between the two and was rewritten through the tests' helper for the focus in the
  graph, nothing loosened, at `22fd23d` (ruling 120), which also brought the guide's page on screen
  readers to the route. At `39dd36a` the branch held 652 commits on `66063f3`, 50 of them merges.
  The lagged list ran once for both merges on `39dd36a` (2026-11-30): 1,165 tests, none failed. CI's
  run of that push, 46487247403, failed in four jobs on one fact of the notifications' that asserted
  a thread-pool task to run on another thread than its own, the test's fault; rewritten, its push's
  run, 46496206533, is green in all six jobs.
- **The package proof** (design 15.4, 15.5.5; D477; ruling 121), merged as `9d469b0` on 2026-11-30,
  21 files, all under `tests/`: the cold listener in every real-window pass, its opt-in removed, as
  a class of its own in its own order (`Phase8aColdOrder`), writing
  `artifacts/visual/phase-8a-cold/real-window/run.txt` and no picture; launch 13 rewritten to hear
  the row by its focus events; the real window's "the focus is in the graph"
  (`RealApp.GraphFocus.cs`), through which phase 5's and 6's ten graph-focus waits go, its rule held
  with no window by `GraphFocusShapeTests` (35 cases); and part U's method 4 (U4). The lead's first
  real runs on it (2026-11-30, the owner told before each): `Check_F10_search_with_real_typing`
  passed; `Phase8aColdListener` whole held 8 of its nine facts then (6 min 10 s, 380 s with the
  lock), and `Cold_first_run` failed at its start: the first-run screen's title and body were raised
  before the listener's client had reached the app, as the spike then showed, and were not heard
  (the fault D486 mends); `Phase5RealWindowPass` 16 of 16; `Phase6RealWindowPass` 8 of 8;
  `Phase8aRealWindowPass` 12 of 13, launch 13 failing at the resolver's close (the fault D485
  mends). The lagged list at proof's merge: 1,171 tests, all passed. CI's run of its push,
  46553082461, failed at its first attempt in the floor's job on phase 7b's
  `Check_A14_each_switch_saved_alone`, which waited for the accounts' file alone before it read the
  session's account, which the session sets after the file: the check's fault, mended at `cd6d96a`
  with nothing under `src/`, whose run, 46563744808, is green in all six jobs.
- **The route's repair** (D485; ruling 122), merged as `594956e` on 2026-12-01 after three rounds on
  `wip/p8a-resolver-focus`: `AutomationRoute` (`src/VisualCommit.App/Accessibility/`), called by a
  class handler of `GotFocus` for every control, registered once in `App`'s static constructor, and
  by the graph's peer in `GetParentCore`; the handler's mend is guarded, so that a peer that throws
  is logged (Warning once in a process, Debug after it) and the focus change goes on. On the merged
  code the lead ran 26 class filters of `VisualCommit.App.Tests`, 472 tests, all passed (9 min 51
  s), and launch 13 alone in the real window (00:33, the owner told; 1 min 8 s): at the resolver's
  close by a real click exactly one focus event came onto `GraphSelectedRow`, "Working changes, 1
  conflict", 582 ms after the click (the record outside the repo,
  `D:/Projects/Personal/phase8-work/gate/narrator/route-merge/launch13.run.txt`). CI's run of its
  push, 46599052016 on `9fc87b5`, is green in all six jobs, `ResolverFocusReturnTests`' 14 and
  `AutomationRouteTests`' 5 among its tests; the guide's workflow on it, 46599052137, is green.
- **The package `start`** (D486 to D488; design 15.8 to 15.10; rulings 123 to 126). A spike in the
  real window came first (`wip/p8a-spike-start`, never merged: nineteen launches on 2026-11-30, and
  on 2026-12-01 two runs of six for the front, the first void), then two builds side by side, tests
  first, each read by fresh readers, fixed and checked over several rounds, and tried together on
  scratch merges (`wip/p8a-start-try`, never to be merged): the last scratch merge's nine
  real-window runs of the first-run facts all passed, and in every run with a listener each start
  text was heard exactly once (ruling 126). Merged on 2026-12-01: the product
  (`wip/p8a-start-texts`, 40 commits) as `47a9ed6`, the proof (`wip/p8a-start-proof`, 25 commits)
  as `933d800`. The product: a start text said again until UI Automation consults its sender with a
  delivery's calls or a contact follows a partial consult, with a bound of twenty undelivered looks;
  the release at the front on `WM_NCACTIVATE`; the speech window made with the raiser;
  `UiaClientsAreListening` no longer called. The proof: `ColdHearing` reads the new speech lines,
  the first-run facts decide who has the front at a start (`RealApp.Front.cs`), and three new facts,
  `Cold_first_run_unconsulted`, `Cold_first_run_behind` and `Cold_first_run_registering`, make
  twelve. On the merged code: 15 class filters of `VisualCommit.App.Tests`, 261 of 261 (3 min 26
  s); six of `VisualCommit.VisualTests.Phase8a`, 50 of 50, part U's six pictures the gate's files;
  the real-window project's classes with no window, 162 of 162 (`ColdListenerRuleTests` 96); and in
  the real window, the owner told: `Cold_first_run_registering` (four undelivered looks, delivered
  at try 5 after 693 ms, each text heard once), `Cold_first_run_behind`, and `Cold_rows` then
  `Cold_first_run` in one test process, all passed (the records outside the repo,
  `D:/Projects/Personal/phase8-work/gate/narrator/start/merge/`). CI's run of `99a6eb3`,
  46691169781, is green in all six jobs, and the guide workflow's, 46691169416, too.
- **Run on the merged code since** (2026-12-01 and 2026-12-03): the lagged list once for the
  route's merge and `start`'s together (2026-12-01, 09:28 to 10:24, seven commands one at a time
  under the lock, 1,190 tests, none failed; the logs in
  `D:/Projects/Personal/phase8-work/gate/narrator/lagged-start/`);
  `Phase8aColdListener` whole, 12 of 12 in 6 min 33 s (448 s with the lock and the build), and phase
  8a's real-window part whole, 13 of 13 in 6 min 30 s (398 s with the lock), launch 13 among them:
  together D477's first run of the listener and launch 13 on their own (design 15.5.5; the records
  in `start/merge/`, `cold-whole-01` and `phase8a-part-01`). The listener's second run on its own
  and the gate's passes were made on the final code, in the last round (below).
- **The listens after the fix, D489 and D490** (2026-12-06; design 15.12 and 15.13; rulings 128 to
  131; Result). D489 was written before its code (`a6a5a38`) and built by the lead in one commit,
  `d7b7c0c`, whose CI run, 47648569079, is green in all six jobs; the third listen was made on the
  Release build of `8a14f52`, D489's code with its docs. D490 was written before its code
  (`f5603c8`: design 15.13 and the report's entry), built from that commit in two worktrees on C:,
  tests first, by three Opus builders (the packages `focus`, `retire` and `cold`, design 15.13.7),
  read by three Opus reviewers, its confirmed findings fixed with a test each (ruling 131), and
  merged on 2026-12-06, each `--no-ff`: `wip/p8a-focus`, the packages `focus` and `retire`, as
  `bcc4a40`, and `wip/p8a-cold`, the package `cold`, as `1e13baf`; then the lead's fix for ruling
  131's one look in a window, `140d794`, at which the branch holds 808 commits on `66063f3`, 57 of
  them merges. On the merged code with the fix (the lead, 2026-12-06): the solution and the
  real-window project (Release) build with no warning; `GitSetupStartFocusTests`,
  `GitSetupSpeechTests`, `GitSetupControlViewTests` and `GitSetupShellTests` 56 of 56; the app's
  speech classes with the screen's view model's (App.Tests) 197 of 197; the real-window project's
  four classes with no window 158 of 158 (`ColdListenerRuleTests` 92 where it had 96); and on the
  desktop at 16:04, the owner told, `Cold_first_run`, `Cold_first_run_behind`,
  `Cold_first_run_registering` and `Cold_notice_status` in one command, 4 of 4 in 1 min 54 s (158 s
  with the lock and the build): at each of the three starts one focus event of the app's onto
  `GitSetupWingetButton` (at the start kept behind, while it was behind), UI Automation's focused
  element that button, its context `GitSetup`, a Group named by the screen's message with no help
  text, and the log's `Start focus: GitSetupWingetButton.`; `Cold_first_run` reached "Check again"
  in three Tabs, and at its Enter the title's notification came 7 ms after the focus event (its
  `run.txt` in the main checkout's `artifacts/visual/phase-8a-cold/real-window/`, which the class's
  next run empties, and kept in `D:/Projects/Personal/phase8-work/gate/narrator/runs/d490/` with the
  other records of D490's runs). On the same code, 2026-12-06 (design 13.1's ruling 132): the
  walk-through's project whole, 394 of 394 in 17 min 57 s (1,135 s with the lock), of its 89
  scripted pictures 84 the gate's files, part F's 19 and part G's 4 among them, and five of part K's
  not (`k3a-palette-cancel`, `k5a-chosen`, `k6a-summary-kept`, `k7a-committing`, `k7b-committed`),
  which differ from the gate's round by a caret, the fake's port or, in `k3a`, the palette's caret,
  two edge pixels of its card and the bar's segment, each a kind that varies from run to run, none
  from D490; phase 8a's part of the real-window pass on the desktop, the owner told, 13 of 13 in 6
  min 30 s (411 s with the lock), its launch 7 finding the app's window the foreground window with
  no click and UI Automation's focused element `GitSetupWingetButton`, "Install with winget…", the
  screen's first button, before `f1a`, which differs from its scripted twin in 0.00 % of its pixels
  (that run was made at display scaling 100 % on another display, a work area of 1920×1032; ruling
  137); `140d794` pushed at 16:46 local time, and the guide workflow's run of it, 47718248388,
  success in 2 min 33 s. Not run on D490's code, because the desktop then went to the owner for the
  fourth listen, and left to the gate's last round, on D492's code (below): the cold listener whole
  with its eleven facts, the real-window pass whole and the default run whole. CI's run of the push,
  47718248371: success in all six jobs at its second attempt; at the first, `macos-latest` failed
  one test of 9,175 on a font failure that is not D490's (D491; status.md's CI section).
- **D492, the start focus at the front** (2026-12-06 and 2026-12-07; design 15.14; rulings 134 to
  137; Result). D492 was written before its code (`03eebfb`: design 15.14 and the report's entry),
  then built from a contract commit (`3ab5a2c`: `IWindowFront`, `StartFrontWait`'s lines and
  schedule, `MainWindow`'s three seam members as a stub, `FakeWindowFront`) in two packages, tests
  first on both sides, each by an Opus builder, reviewer and fixer, the fixer showing each finding
  before mending it: `atfront` (`wip/p8a-atfront`, the product and its headless facts: `4b80de2` the
  facts, failing on the stub, `303ae57` the code, `e6514ba` and `e82ab64` the review's fixes),
  merged as `109ce4c`, and `atfront-proof` (`wip/p8a-atfront-proof`, the cold listener's rules and
  facts and launch 7's note: `fa08580` the rule tests, failing on stubs, `3f70fc6`, `d4d015f` and
  `9b7e588` the rules, the start kept behind's wait and the facts, `9ff717b`, `2a54107`, `3e11cee`,
  `91888c1` and `6635d84` the review's fixes), merged as `3d318ee`, each `--no-ff`, on 2026-12-07;
  `f8a8605` records ruling 136 (docs). No agent ran the real-window project or started the app: the
  proof's builder and fixer ran the rule tests in a scratch harness outside the repo (Known issues).
  The lead ran the real-window project's four classes with no window on each of the proof's commits:
  `fa08580` 168 tests, 12 failed (the changed, the replaced and the ten new facts), `9b7e588` 168 of
  168, `9ff717b` and `3e11cee` 169 with the review's new or changed fact failing, `2a54107`,
  `91888c1` and `6635d84` 169 of 169. On the merged code: `dotnet build` at the root with no
  warning; the six first-run classes of phase 8a's walk-through project 92 of 92 in 1 min 14 s
  (`GitSetupStartFocusTests` 41); App.Tests' three speech classes 69 of 69 in 6 s; the four classes
  with no window 169 of 169 in 2.3 s once built (`ColdListenerRuleTests` 103). On `f8a8605`, whose
  code is the merges', on 2026-12-07: the walk-through's project whole (01:11 to 01:27), 408 of 408
  in 15 min 44 s (952 s with the lock; 394 on `140d794`, and the 14 new cases), 86 of its 89
  scripted pictures the gate's files, every picture of parts F, G and U among them, and three of
  part K not, each compared pixel by pixel with the gate's round and each of a kind that varies from
  run to run (`k7a-committing` by a caret, `k5a-chosen` by the fake's port, `k3a-palette-cancel` by
  the palette's caret and four edge pixels by one level of one channel). On the desktop, the owner
  told in the chat before each, at display scaling 200 % with a work area of 1500×952: at 01:28
  `Cold_first_run`, `Cold_first_run_behind`, `Cold_first_run_registering` and `Cold_notice_status`
  in one command, 4 of 4 in 2 min 14 s (276 s with the lock and the build). `Cold_first_run_behind`
  was kept behind at every read of the foreground (0 of 5); the app's wait's line came 554 ms after
  the window's first sight; before the click nothing of the app's, no focus event, no notification
  and no live region's event; the click's down about 3.0 s after the wait's line; the front line,
  `Start focus front: the window is in front after 3084 ms.`, 72 ms after the down; and exactly one
  focus event of the app's, onto `GitSetupWingetButton`, 134 ms after the down on the listener's
  clock. `Cold_first_run`, brought in front by the start's click on its title bar, and
  `Cold_first_run_registering`, in front by itself, each met the first form, the Debug in-front line
  before the look's line, with one focus event. At 01:32 `Cold_rows` then `Cold_first_run` in one
  command, 2 of 2 in 1 min 58 s (134 s with the lock), the window in front by itself, the first
  form. At 01:35 phase 8a's real-window part, 13 of 13 in 6 min 24 s (393 s with the lock), launch 7
  finding the window in front with no click and the focused element `GitSetupWingetButton`, and
  noting the app's in-front line. No start in front met the second form, a wait before the front, in
  these runs. The run files are kept outside the repo in
  `D:/Projects/Personal/phase8-work/gate/narrator/runs/d492/`. The Release build these runs made
  from `f8a8605` (About: 0.1.0 (f8a8605)) is the one the owner's start files started for the fifth
  listen (2026-12-30; ruling 138). CI's run of the merges' push, 47778230618 on `f8a8605`: success
  in all six jobs at its first attempt (`docs/status.md`'s CI section has each job's counts and
  times); the guide workflow's, 47778230657, green (its build 2 min 30 s; no deploy off `master`).
  Left to the gate's last round, which made them all (the next bullets): the cold listener whole
  with its eleven facts, the real-window pass whole and the default run whole.
- **The gate's last round: the default run** (D460; design 15.6; rulings 138 to 144). The round,
  which the report calls the second counted round, ran on D492's merged code: `3d318ee`, `f8a8605`,
  `68e13d1a` and `d89af2ee` differ in docs alone. Its default run was taken three times, with
  nothing of the lead's beside it (rulings 139 to 141). On `958cd174`, four projects at once
  (2026-12-30, 16:35 to 19:09), the hang watchdog stopped `VisualCommit.Git.Tests` in
  `MergeToolHelpTests.The_live_run_lists_the_tools_this_git_knows_and_keeps_them`; on `aaad7411`,
  two at once (20:06 to 22:44), it stopped `VisualCommit.App.Tests` in
  `UndoStepTests.A_stash_is_popped_back_by_undo_and_made_again_by_redo_with_its_message_and_a_pop_is_stored_back`.
  No assertion failed in either, the other twelve projects passed in each, and neither is part of
  the gate. **The third stands**, on `68e13d1a`, one project at a time (`bash scripts/heavy-run.sh
  --max-parallel-test-modules 1`), 2026-12-30 22:50:55 to 2026-12-31 02:39:49: 9,192 tests, 9,185
  passed, 7 skipped, none failed, in 3 h 45 min 1 s (13,733 s with the lock), no watchdog stop. Each
  project alone: `VisualCommit.App.Tests` 1 h 2 min 3 s, `VisualCommit.Git.Tests` 43 min 59 s,
  `VisualCommit.Hosting.Tests` 22 min 50 s, phase 8a's walk-through 17 min 46 s, phase 5's undo
  walk-through 15 min 56 s, phase 3's 14 min 12 s, phase 6's 13 min 39 s, phase 5's 7 min 52 s,
  phase 4's 6 min 33 s, phase 7b's 6 min 27 s, phase 7a's 5 min 26 s, phases 0 to 2's 4 min 15 s and
  part L's 3 min 51 s.
- **The last round: the runs before the pass** (D477; rulings 127 and 141), on `68e13d1a`,
  2026-12-31, 02:41 to 02:59, the owner told before each: `Phase8aColdListener` whole, 11 of 11 in 6
  min 55 s (571 s with the lock and the build), and `Cold_rows` then `Cold_first_run` in one command
  three times, 2 of 2 each (2 min 4 s, 2 min 11 s and 2 min 8 s). Launch 13 was not run on its own
  again on that commit: it passed in phase 8a's part whole on `f8a8605` (2026-12-07) and in both
  passes of this round.
- **The last round: the pass that does not stand, and the laptop's dock** (rulings 141, 143 and
  144). On `68e13d1a`, 2026-12-31, 04:06 to 05:10, 288 of 289 passed, and Q1 alone failed: the first
  rows of the 100,000-commit repository after 3,023 ms, where the check allows 2,000. The laptop was
  on its dock, with two external monitors at 100 % and its own screen off. Q1's check alone, by
  turns, then read 3,319 and 3,809 ms in the build of `750eb33`, which had read 1,626 ms on
  2026-11-27, and 2,817 and 3,055 ms in the round's: the laptop, not the code. The owner's restart
  of 2027-01-01 did not help, still on the dock: 3,138 and 2,542 ms, and with one busy thread the
  fastest core at 91 to 108 % of its nominal speed. That evening the owner took the laptop off the
  dock, on its own charger alone, its own screen on and the lid open: the fastest core at 185 to 197
  %, a process started in 32 to 35 ms (56 to 61 before), and Q1 alone 1,400 ms in `750eb33`'s build
  and 1,098 ms in the round's. So the dock was the cause: on it this laptop's processor does not go
  above its base speed. That the two watchdog stops of the default run came from it too is likely
  and not tested.
- **The last round: the pass that stands**, on `d89af2ee`, the Gate commit, 2027-01-01, 21:35:50 to
  22:20:22, off the dock, the owner told and the scheduler read before, with D246's two conditions
  met: the `git diff --stat 68e13d1a d89af2ee` that leaves out the docs prints nothing, and the
  scripted pictures were still the files of the list written after the default run. 294 tests, 289
  passed, the 5 facts of the opt-in performance series skipped, none failed, in 44 min 26 s (2,671 s
  with the lock, the build made beforehand); the 294 are the 145 of 2026-11-27, the cold listener's
  11 facts, `ColdListenerRuleTests`' 103 and `GraphFocusShapeTests`' 35. Display scaling 200 %, work
  area 1500×952; Q1 1,862 ms of 2,000, about 26 minutes into the pass, 468 frames with a 95th
  percentile of 0.9 ms and the longest 8.4 ms; the 220 captures compared with their scripted twins
  within 2.36 % of their pixels (4.09 % compared in place only), phase 8a's 22 within 0.14 to 1.76 %
  (0.55 to 3.66 %), and the notice's three, masked, at most 3.18 %, where 5 % is allowed (D459). The
  cold listener's eleven facts passed (22:09 to 22:14): each of its two first-run starts in front
  met the first form, the window in front at the look, and at the start kept behind no focus event
  of the app's came before the click and exactly one after it, 85 ms after the click's down. Launch
  13 passed: the click and three moves gave four focus events onto `GraphSelectedRow`, one per step
  with the expected words, and the resolver's close one, "Working changes, 1 conflict", with no live
  region's event and no notification. The list of pictures, written right after the pass: 1,696
  files, 1,239 scripted and 457 real-window ones, in the same counts per phase as before
  (`docs/test-reports/phase-8a-pictures.sha256`, committed as `40c4c52c`).
- **The last round: the live command**, on `d89af2ee`, after the pass and the list, the owner told:
  the offline classes alone 582 of 582 in 54.5 s (22:20:46 to 22:22), then the whole project 596 of
  596 in 2 min 30 s (157 s with the lock; 22:22:03 to 22:24:41), with the three tokens the owner had
  made again that evening. It ran once in this round, D335's run before the pictures being that of
  2026-11-26. The three `run.txt` and the two logs hold no token, organization or namespace
  (searched raw and decoded). Against the run of 2026-11-27 they differ, beyond what changes from
  run to run, in one thing: GitLab's merge request now has a member `lock_version`, in the answers
  to the read of a created merge request and to a create, which GitLab's fake does not send. The app
  ignores members it does not know, and every test passed; the fake is code, so phase 8b brings the
  member into it (For the next phase).
- **The last round: the inspection** (D247; rulings 142 and 144). Of the 1,239 scripted pictures
  1,180 are the files inspected on 2026-11-27, and the 59 others passed with two readers each
  (2026-12-31). Of the 457 real-window ones 65 are the files of 2026-11-27, 345 differ from them
  only in the window's two rounded bottom corners, at most 14 pixels from the corner, where the
  desktop behind shows through, and 47 elsewhere: each of these read whole by two readers, the
  second told to refute, all passed, none in doubt (2027-01-01). Their kinds are in Known issues,
  "Pictures that vary by nature". **So all 1,696 pictures of the round are inspected and passed.**
  One thing the report describes was not in this round's captures with the window's frame: the pale
  strip at the top centre of the screen, which was the desktop's and not the app's.
- **The last round: the guide's site**: the workflow started by hand on `d89af2ee` (D451), run
  53253913684, its build green in 2 min and its deploy skipped, since the branch is not `master`; on
  its `guide-site` the links' check has no finding (its self-test 245 of 245). CI's run is the CI
  bullet's.
- **The whole gate passed**, on `d89af2ee`: the default run (on `68e13d1a`, by D246), the
  real-window pass, the live command, the inspection of every picture, the guide's site, CI's six
  jobs on the same code, and the checks by hand, whose Narrator walk-through stands as passed on the
  fix. What did not run is what the plan allows: phase 0's check D and A1's second capture in the
  real window at 1920×1080, since that window does not fit this screen's work area.

## Environment

| | |
|---|---|
| Machine | Windows 11 Pro 10.0.26300 on an Intel Core i7-8650U laptop; screen 3000×2000 at 200 % scaling (1500×952 logical work area). The whole phase was built on this machine, the lead on Fable 5.2 (CLAUDE.md's Models rule), and on Opus 5.6 on 2027-01-01, as its commits' trailers say, with Opus sub-agents in worktrees under `D:/Projects/Personal/vc-wt/p8a-<key>` (the gate's two fixes under `D:/Projects/Personal/phase8-work/gate/fix/`, and the fix of the screen reader's route under `C:/vc-wt/`, since D: had under 4 GB free on 2026-11-29); no cloud session worked on it. The machine changed before the phase: Windows updates KB5132061 and KB5132688 and a boot on 2026-11-11; and during it: the .NET SDK (below) and Windows' updates KB5135565, KB5143579 and KB5137299 of 2026-12-14, build 26300.10251 at the gate's last round |
| Machine's state | Adobe's Desktop Service used a full processor core without pause from 2026-11-11 until 2026-11-24 (D467); Snagit's editor used one for about nine minutes on 2026-11-24 and for about 23 hours until about 22:30 on 2026-11-26, minutes before the first round's pass; the round of 2026-11-27 ran without it. On 2026-11-30 a file search left by one of the lead's agents (`find / -maxdepth 6`) held a core from 19:34:13 until the lead stopped it at 21:43, so the real-window runs of that evening after 19:34 were made under it (ruling 123). On 2026-12-31 and until the evening of 2027-01-01 the laptop was on its dock, with two external monitors and its own screen off, and its processor did not go above its base speed; the gate's real-window pass that stands was made off the dock (rulings 141, 143 and 144; Known issues). C: had 4.7 GB free of 350 GB on 2026-11-24, when Storage Sense cleaned `%TEMP%` under the tests (D468), and 58.5 GB from 2026-11-26, freed by the owner; Storage Sense is still on. D: had 19.5 GB free on 2026-11-18, 5.8 GB on 2026-11-26 and 3.3 GB on 2026-11-27 after the counted round |
| .NET SDK | 10.0.405 on the laptop (runtime 10.0.16) since 2026-12-12, with which the gate's last round was built and run; 10.0.303 at the gate of 2026-11-27, and 10.0.400 from 2026-12-03, installed at about 03:24, until 10.0.405 took its place (`global.json` unchanged: 10.0.100 with `latestFeature`; on 2026-12-03 the working tree's copy had been changed to ask for 10.0.400, not by the lead, and the owner chose to restore it): the whole real-window runs of 2026-12-03 were built with 10.0.400, and no whole default run was made on it; in CI's runs 45917903492 and 46007767846 the containers 10.0.404 (Microsoft's installer, the floor's job too) and 10.0.115 (Ubuntu's packages) |
| Git | The laptop 2.56.0.windows.4, first on `PATH` (D248), with `core.fsmonitor=true` in the owner's global configuration and `credential.helper=manager` in the install's system configuration (Waiting on the owner). In CI's runs 45917903492 and 46007767846, those of the two rounds of November: `windows-latest` 2.56.1.windows.1 (runner image 20261116.315.1), `macos-latest` Homebrew's 2.56.1, whose `git-url-user.txt` reads Kept, `ubuntu-latest` 2.56.1, the two containers 2.43.0, the floor's job 2.34.1 on Ubuntu 22.04. The gits kept for runs with another git first on `PATH` are the 7b handoff's Environment's |
| Packages | The app's unchanged from 7b: Avalonia 12.1.3, Avalonia.AvaloniaEdit 12.0.0, TextMateSharp and TextMateSharp.Grammars 2.0.4, CommunityToolkit.Mvvm 8.4.2, Tmds.DBus.Protocol 0.94.1, xunit.v3 3.2.2 (pinned, D24), FlaUI.UIA3 5.0.0. The icon's tool alone references Svg.Skia 4.9.1, SkiaSharp 3.119.4, SkiaSharp.NativeAssets.Linux 3.119.4 and HarfBuzzSharp.NativeAssets.Linux 8.3.1.3 (D428; Svg.Skia stays on 4.x because 5.x needs SkiaSharp 4.x, which Avalonia 12.1.3 does not take) |
| New projects | `tests/VisualCommit.VisualTests.Phase8a` (thirteen test processes in the default run); `tests/VisualCommit.GitStandIn`, the program `visualcommit-git-stand-in`, in the solution; `tests/VisualCommit.GuideShots`, outside the solution, built by CI's Windows job with the opt-in projects; `tools/VisualCommit.IconBuilder`, in the solution's `/tools/` folder, never shipped and run by no test |
| Ports | None new (ruling 20): 47391 to 47395 and 47397 to 47399 pinned in `AuthRemoteServerTests`, 47396 reserved |
| Outside the repo | mdBook 0.5.4 for Windows at `D:/Projects/Personal/phase8-work/tools/mdbook-0.5.4/mdbook.exe` (design 13.4 item 20 has the hashes; `guide.yml` downloads the Linux archive and checks its SHA-256); the guide's demo root `C:\demo`; winget v1.29.380, an app execution alias at `%LOCALAPPDATA%\Microsoft\WindowsApps\winget.exe`, on the `PATH` (8a's real-window launches 7 and 8 fail without it, D449) |
| Sandboxes | As in 7b. The tokens made during phase 7 expired, GitHub's on 2026-11-29, Azure DevOps' and GitLab's on 2026-12-04; the owner made all three again on 2027-01-01, for 30 days (GitHub's answer says 2027-01-31) |
| Screenshots | Scripted: scaling 1. Real window: 200 % and a work area of 1500×952, as `run.txt` records them, but for the desktop runs of 2026-12-06 on `140d794` and the probe build, made at 100 % on another display with a work area of 1920×1032 (ruling 137), and for the runs of 2026-12-31 on `68e13d1a`, made on the dock's monitors at 100 % with the same work area (ruling 141). The guide's 84 pictures (42 shots in both themes): scale 2 from demo data, made on every build of the guide and never committed (D439, D440) |

Whether the machine changed since the gate, which decides whether a session's start runs the whole
default run (CLAUDE.md's "Start of every session", step 6): compare `git --version` (in Git Bash)
and `dotnet --version` (at the repo root) with the Git and .NET SDK rows above, 2.56.0.windows.4 and
10.0.405, and list the Windows updates installed since the gate in PowerShell with `Get-HotFix |
Where-Object InstalledOn -ge (Get-Date '2027-01-01')` (read only), or read Settings, Windows Update,
Update history. `InstalledOn` holds the date alone, at 00:00, so `-ge` keeps the day of the gate's
pass, which `-gt` would leave out. Run at 22:43 on 2027-01-01, after the pass, the command listed
none, the newest updates being the three of 2026-12-14 (the Machine row); so an update dated
2027-01-01 that it lists later came after the gate.

The clock times in phase 8a's docs are the laptop's local time, UTC-07:00 throughout the phase. The
allowance's weekly reset (D241; plan.md's Workflow), Thursdays at 2:00, is in the owner's local
time too.

## Build, run and test

The table with notes is the Commands section of [CLAUDE.md](../../CLAUDE.md#commands). New in this
phase:

```
dotnet test --project tests/VisualCommit.VisualTests.Phase8a
dotnet test --project tests/VisualCommit.VisualTests.Phase8a --filter-class "*Phase8aChecksL"
bash scripts/time-scripted-check.sh "<method filter>"
bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aRealWindowPass"
bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aColdListener"
VISUALCOMMIT_PERF_RUNS=5 bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aPerformance"
VISUALCOMMIT_PERF_RUNS=1 bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-method "*Phase8aPerformance.M2_*" --filter-method "*Phase8aPerformance.M3_*"
dotnet run --project tools/VisualCommit.IconBuilder
VISUALCOMMIT_GUIDE_ROOT='C:\demo' bash scripts/heavy-run.sh --project tests/VisualCommit.GuideShots -c Release
"D:/Projects/Personal/phase8-work/tools/mdbook-0.5.4/mdbook.exe" build docs/guide
python -I scripts/check-guide-links.py --self-test
python -I scripts/check-guide-links.py docs/guide/book
gh run list --workflow guide.yml --branch <branch> --limit 3
python scripts/compare-pictures.py <reference folder> artifacts/visual <output folder> --expected <file>
python -I scripts/scan-contrast.py <pictures folder> <output folder> --jobs 4
```

- `bash scripts/heavy-run.sh` with no arguments is the whole default run, at most four of its
  thirteen projects at once (D343); the gate's last round took it one project at a time, with `bash
  scripts/heavy-run.sh --max-parallel-test-modules 1` (Running the visual gate).
  `scripts/time-scripted-check.sh` runs phase 8a's project when the phase is left out; it knows 0 to
  6, 7a, 7b and 8a, and exits 2 for any other phase.
- The lagged list (D262) is design 0.4's seven commands, with `RestoreOrderShellTests` added to its
  App.Tests command since the restore order's merge (design 14.10) and design 15.6's four classes
  (`GraphRowFocusShellTests`, `GraphAreaHooksTests`, `DialogHostTests`, `StatusBarSpeechTests`)
  since the fix's merges, one at a time through `scripts/heavy-run.sh` with
  `VISUALCOMMIT_WATCHER_LAG_MS=1500` and no agent at work. At step 19 (2026-11-24, on `640f728`'s
  code) it ran 1,114 tests in 46 minutes, none failed; at rows' and speech's merges 1,165 and at
  proof's 1,171, none failed (2026-11-30). At proof's merge the lead's script for it, outside the
  repo, still lacked 15.6's four classes on its App.Tests line, so they ran lagged as a command of
  their own. Neither the route's repair nor `start` changes anything a watcher's delay can reach,
  so the list runs once for both merges (ruling 123). A failure under the lag gets a fix, never a
  looser test.
- New variables (design 1.14): `VISUALCOMMIT_GIT_STAND_IN` (a full path, or `none` for no git) with
  `VISUALCOMMIT_GIT_STAND_IN_VERSION` and `VISUALCOMMIT_GIT_STAND_IN_FAILURE`, which the harness
  removes from every test process; `VISUALCOMMIT_PERF_RUNS` (1 to 20 runs per measure; unset, the
  series' facts skip); `VISUALCOMMIT_GUIDE_ROOT` and `VISUALCOMMIT_GUIDE_PICTURES` (GuideShots);
  since the fix, `VISUALCOMMIT_SPEECH` (`off` turns the notifications off, and the polite live
  regions speak, design 15.1.7; the harness removes it from every test process).
  `VISUALCOMMIT_COLD_LISTENER`, the cold listener's first opt-in, is gone since the package proof
  (D477): the class runs whenever the real-window project runs whole. The data folder gains
  `instance.lock`, `instance.json` and, only when set, `settings.json`'s `gitExecutable`.
- The cold listener (`Phase8aColdListener`, eleven facts since D490, twelve before; the command
  above, Windows only) starts the app eleven times and takes the keyboard and the mouse, so the
  owner is told first; one fact alone with `--filter-method "*Phase8aColdListener.Cold_rows"`. It
  writes `artifacts/visual/phase-8a-cold/real-window/run.txt`, a folder only it empties, and no
  picture, and it refuses to run beside a screen reader or an inspector (the process names of
  `ColdHearing.WarmClientNames`, `Narrator`, `nvda`, `jfw`, `inspect` and `AccessibilityInsights`
  among them). Its nine facts of 2026-11-30 took 6 min 10 s whole (380 s with the lock); its twelve
  took 6 min 33 s on 2026-12-03 (448 s with the lock and the build); its eleven took 6 min 55 s on
  `68e13d1a` on 2026-12-31 (571 s with the lock and the build), with the laptop on its dock, and
  about 5 min 20 s within the gate's pass of 2027-01-01, off it; its three first-run facts and
  `Cold_notice_status` took 1 min 54 s in one command on `140d794` (158 s with the lock and the
  build) and 2 min 14 s on `f8a8605`, D492's merged code (276 s with the lock and the build). The
  first-run facts start the app in one of two kinds, decided with Win32 alone (`RealApp.Front.cs`,
  D487): in front as soon as the window exists (`Cold_first_run`, `Cold_first_run_registering`), or
  kept behind (`Cold_first_run_behind`) and clicked to the front once the app's log has held its
  wait's line (`Start focus front: the window is not in front; …`, D492) for a second, and not
  before the read 3 s after the window's first sight; it waits at most 15 s for that line, then
  clicks all the same, and stops waiting at once when a look finds in the log a look's line or
  another front line while the window is behind. Since D490 all three hold the start focus (design
  15.13.4), and since D492 the app's front lines too (`ColdHearing.StartFrontProblems`; Running the
  visual gate): the screen's first button focused, its context the group `GitSetup` named by the
  screen's message, and nothing announced; at a start in front at most one focus event of the app's
  onto the button (one more after a click that had to bring the window back), and at the start kept
  behind none of the app's before the click and exactly one onto the button after it.
  `Cold_first_run` alone is clicked to the front at the window's first sight; when `Cold_rows` runs
  before it in the same test process the app takes the front by itself, as at a user's start;
  `Cold_first_run_registering`'s listener registers at the window's first sight, so that the focus
  is given while a client registers (Known issues).
- A hand run: CLAUDE.md's isolating variables as before. Their working form is the one the checks
  by hand's start files use (`D:/Projects/Personal/phase8-work/gate/hand/`, outside the repo), a
  Windows `.cmd` file; here `<folder>` is a folder of your own that holds an empty folder `data`, an
  empty file `gitconfig-empty` and an empty folder `xdg`, made first, and `<repo>` the repo root:

  ```
  setlocal
  set "W=<folder>"
  set "VISUALCOMMIT_DATA_DIR=%W%\data"
  set "GIT_CONFIG_NOSYSTEM=1"
  set "GIT_CONFIG_GLOBAL=%W%\gitconfig-empty"
  set "XDG_CONFIG_HOME=%W%\xdg"
  set "VISUALCOMMIT_KEYCHAIN=memory"
  set "VISUALCOMMIT_GITHUB_URL=none"
  set "VISUALCOMMIT_AZURE_DEVOPS_URL=none"
  set "VISUALCOMMIT_GITLAB_URL=none"
  rem The machine's own git: no stand-in, whatever this console inherited.
  set "VISUALCOMMIT_GIT_STAND_IN="
  rem The live command's six variables do not reach the app or its git.
  set "VISUALCOMMIT_LIVE_GITHUB_TOKEN="
  set "VISUALCOMMIT_LIVE_GITHUB_REPO="
  set "VISUALCOMMIT_LIVE_AZURE_DEVOPS_TOKEN="
  set "VISUALCOMMIT_LIVE_AZURE_DEVOPS_REPO="
  set "VISUALCOMMIT_LIVE_GITLAB_TOKEN="
  set "VISUALCOMMIT_LIVE_GITLAB_REPO="
  start "" "<repo>\src\VisualCommit.App\bin\Release\net10.0\VisualCommit.exe"
  endlocal
  ```

  The `start` line runs the Release build that the real-window pass's command last made (its
  project references the app's project). `dotnet run --project src/VisualCommit.App` in place of
  the `start` line, before `endlocal`, with the file run from the repo root, starts a Debug build
  instead; after `endlocal` the console no longer isolates the app.
  `VISUALCOMMIT_GIT_STAND_IN=none` in place of the empty one shows the first-run screen without
  touching the machine's git. Starting the app opens a window on the owner's desktop, so the owner
  is told first, as for any takeover of the desktop (an agent's start by mistake is under Things
  that cost time). Since D421 a second start on the same data folder, `dotnet run` among them,
  hands over to the running app and exits 0, so a hand run with a `VISUALCOMMIT_DATA_DIR` of its own
  never meets the owner's app. Since D475 a hand run on Windows 10 1709 and later announces what
  takes no focus through UI Automation notifications unless `VISUALCOMMIT_SPEECH` is `off`:
  `set "VISUALCOMMIT_SPEECH="` before the `start` line keeps the console's value out, and
  `set "VISUALCOMMIT_SPEECH=off"` gives the polite live regions instead.
- A run of `guide.yml` started by hand (`workflow_dispatch`, D451) is made for a gate commit whose
  push starts no guide run, as one that changes only the real-window project does: at 8a's gate it
  was `gh workflow run guide.yml --ref phase/8a-release-readiness` (46024262689 on `6120f86`, and
  53253913684 on `d89af2ee`, whose push changed only docs), which has its row in CLAUDE.md's
  Commands. One command has not run yet: setting GitHub Pages' source through `gh api` at "Phase 8a
  accepted" (ruling 64). It gets its row the first time it works.
- The live command, as the 7b handoff says: tell the owner first, run its offline classes alone on
  the same commit first (582 tests, 54.5 s at the gate's last round; the whole project's 596 then
  took 2 min 30 s), never print the whole environment and tell every agent so, and check each
  `run.txt`, fully decoded, for the tokens, the organization's name, the namespace and any address
  before anything from it enters the repo (D372, D384).

## Running the visual gate

8a's gate ran in this order (State of the repo gives the figures): the live command before the
pictures, on `fab4073` (2026-11-26, 11:00); D246's two runs, on `e4b323c` (18:17 and 18:31); the
first round, on `e4b323c`: a default run stopped by the hang watchdog while other work ran beside
it, the guide site's check among it (ruling 114), a second one alone that passed, the pass, the list
and the live command, then D471's correction of the guide's pages with the site read again (ruling
114) and the inspection, which found the first-run path's fault (ruling 115); its fix, D472, merged
at `ee3cdc4`; the counted round (ruling 116), on 2026-11-27: the default run on `0f9099a`, a pass
that failed in the harness, its fix, D473, merged at `750eb33`, the pass again alone on `750eb33`,
the list, the live command and the inspection; then the checks by hand and the close. The first
listen reopened the route, and after its fix the gate ran a last round, on the final code
(2026-12-30 to 2027-01-01; "The last round" below the steps). The steps, as in phase 7b's handoff,
with 8a's numbers and what this gate taught:

1. **Stop what is left and look at the machine**, before each heavy run of the gate: the laptop off
   its dock, with the one-thread reading below; no worktree but the main checkout (`git worktree
   list`); the `git fsmonitor--daemon` processes stopped, which the owner's `core.fsmonitor=true`
   leaves behind (phase 6's handoff gives the PowerShell:
   `Get-CimInstance Win32_Process -Filter "Name='git.exe'" | Where-Object { $_.CommandLine -match 'fsmonitor--daemon run' }`
   lists them, `| ForEach-Object { Stop-Process -Id $_.ProcessId -Force }` stops them; five were
   left before the first round's second default run, two before that of 2026-11-27); C: and D:
   (`Get-PSDrive C,D`: Storage Sense cleans `%TEMP%` while C: is low, D468); Windows' Task Scheduler
   for what is due, and a process that holds a processor core (two readings of `Get-Process`' `CPU`
   a few seconds apart; CLAUDE.md's "What to know" has both). Nothing runs beside a counted run
   (ruling 115): no agent, not even a read-only one, no browser, no download.

   **The laptop runs off its dock** for a default run that counts, a real-window pass and a
   performance series: on its own charger alone, its own screen on, the lid open (ruling 144). On
   the dock its processor does not go above its base speed, and nothing in Windows says so plainly:
   the counter `% Performance Limit` reads 89 in both states, and the system log's event 37
   ("limited by system firmware") has come every day since 2026-11-11. The one-thread reading tells
   them apart in about 15 seconds and takes no desktop: the fastest core about 190 % of its nominal
   speed off the dock, about 100 % on it. It has to read well above 100 % before the run starts
   (PowerShell, read only):
   ```
   $job = Start-Job { $sw = [Diagnostics.Stopwatch]::StartNew(); while ($sw.Elapsed.TotalSeconds -lt 12) {} }
   Start-Sleep 3
   Get-Counter '\Processor Information(*)\% Processor Performance' -SampleInterval 1 -MaxSamples 6 |
     ForEach-Object { ($_.CounterSamples | Where-Object InstanceName -notlike '*_total' | Measure-Object CookedValue -Maximum).Maximum }
   Remove-Job $job -Force
   ```
2. **References** (design 0.7): the scripted pictures against
   `D:/Projects/Personal/phase8-work/references/step19/` (1,239 pictures, its list
   `references/step19-pictures.sha256`), step 19's second whole run, read without fault (ruling
   109); the real-window files of phases 0 to 7b against phase 7b's counted round,
   `D:/Projects/Personal/phase7b-work/gate/round-3dc0887/visual/`, with the scan's `expected.json`
   (`scripts/scan-contrast.py` writes it) and the lead's
   `D:/Projects/Personal/phase8-work/gate/expected-captures.json` for the regions 0.7 names; 8a's
   own real-window files against their scripted twins. That was the first round's; the pictures of
   the round of 2026-11-27 were compared with the first round's copy, `gate/round-e4b323c/visual/`,
   with the lead's `gate/expected-round2.json` for the path in `f5a` and `f6a`, and the last round's
   with the copy of the round of 2026-11-27, `gate/round-0f9099a/visual/`.
3. **The live command before the pictures** (D335), the owner told, its offline classes first on the
   same commit (1 min 36 s), then the whole project (3 min 31 s); its corrections to the fakes
   merged before any picture (8a had none, ruling 112). Made once, so the last round ran the live
   command only after its pass.
4. **D246's two runs**, the owner present, the desktop unlocked, Windows' high contrast off, winget
   on the `PATH` (D449), 8a's scripted pictures on the machine as twins:
   `bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aRealWindowPass"`
   (5 min 5 s to 5 min 41 s each). The part starts a second process of the app, minimises the window
   and brings it back, and its F4 confirms Windows' Open dialog on git's program, which leaves an
   entry in the user's lists of recent files; it finds every window by its handle (ruling 105) and
   sends a key only while the app's window is in front (design 12.10). Made once.
5. **The counted round**, each takeover of the desktop announced in the chat just before it starts:
   `bash scripts/heavy-run.sh`, alone on the laptop (1 h 53 min 8 s for 8,936 tests at the round of
   2026-11-27, 7,004 s with the build and the lock; 1 h 48 min 52 s for 8,927 at the first; 3 h 45
   min 1 s for 9,192 at the last, one project at a time on a laptop at about half its speed); a
   rest, the longer the better (below); the Task Scheduler and a busy process read again;
   `bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release` (never
   `--no-build`; 40 min 56 s for 145 tests on 2026-11-27, 2,484 s with its build and the lock; 44
   min 26 s for 294 at the last round, 2,671 s with the lock, its build up to date); at once
   `find artifacts/visual -name '*.png' | sort | xargs sha256sum > docs/test-reports/phase-8a-pictures.sha256`,
   after a pass that failed too, since a pass run again alone is checked against that list (D246);
   then the live command again, its offline classes first (582 in 1 min 12 s, then 596 in 3 min 4 s,
   195 s with the lock, on 2026-11-27; 54.5 s and 2 min 30 s at the last round), while the three
   tokens still serve.
6. **Comparison and inspection** (D247), with the lead's tools, which are outside the repository and
   no part of it, in `D:/Projects/Personal/phase8-work/gate/`: `inspect_prep_8a.py` (its docstring
   gives the call, run with `python -I`) compares every picture of the round's copy with its
   reference, the expected boxes in `compare-pictures.py --expected`'s form, and writes the batches
   of at most about 150 (`<round>/inspect/batch-<id>.json`) and, for each picture changed beyond the
   window's two bottom corners, a sheet of the capture, the reference and the changed pixels (yellow
   inside an expected box, red outside); `inspect-gate-8a.workflow.js` gives each batch to one Opus
   inspector and each picture not passed to three Opus skeptics; the batches of 2026-11-27 came from
   `inspect_prep_8a_r2.py`, which takes the same arguments, and the last round's scripted ones from
   `inspect_prep_r68.py`. That round read again only what was not byte for byte the file inspected
   on 2026-11-27: 59 scripted pictures and 47 real-window ones, each whole and by two readers, and
   on sheets the 345 real-window ones that differ in the window's bottom corners alone (its lists,
   sheets and verdicts in `gate/round-68e13d1/inspect/`; rulings 142 and 144). CI's pictures come
   from `gh run download <run id> -D <folder>` (those of the run of 2026-11-27 in
   `gate/ci-46007767846/`, its jobs' logs in `gate/ci-46007767846-logs/`), within 14 days of the
   run: after that they have expired and the run has to be started again (State of the repo, CI). At
   8a's first round 28 inspectors read the 1,696 pictures and 45 of CI's (ruling 115); those of
   2026-11-27 were read again in 28 batches, CI's one of them, in 26 minutes (ruling 116).
7. **The guide's site** (D451; ruling 114): from the `guide-site` artifact of `guide.yml`'s run on
   the gate's code (`gh run download <id> -n guide-site`, served by `python -m http.server`): every
   picture in both themes, search, no request to another host, every `SUMMARY.md` link and the five
   anchors the first-run links open. 8a's check, in its first round (on 45917903593), measured the
   pictures in headless Edge on throwaway profiles and had two inspectors read the 42 shots against
   their pages; it stood for the round of 2026-11-27, whose app code built a site with the same
   pictures and pages as the one the lead checked after D471 (ruling 116). At the last round
   `scripts/check-guide-links.py` alone was run on the Gate commit's site (53253913684), with no
   finding.
8. **The checks by hand**, with the owner, from start files that set CLAUDE.md's isolating variables
   (8a's are in `D:/Projects/Personal/phase8-work/gate/hand/`, with a `README.txt`).
9. **After a fix**: one that changes only `tests/VisualCommit.RealWindowTests` re-runs only the pass
   (D246); one that changes only `tests/VisualCommit.LiveHostingTests` only the live command (D335);
   any other starts a new counted round. 8a's first inspection found a fault of the app, so its
   fix's merge got a new counted round (the default run, the pass, the list, the live command and
   the inspection), while D246's two runs and the live command's run before the pictures stood. In
   that round the pass failed in the harness, and its fix changed only the real-window project, so
   only the pass ran again, on `750eb33`, and the default run on `0f9099a` stood (ruling 116). In
   the last round the pass failed on Q1 alone for the laptop's sake: the check alone, by turns in
   the build of the last gate and in the round's, told the laptop from the code (plan.md's risk 10),
   and once the laptop was off its dock the pass ran again alone, docs alone having changed (rulings
   141 and 144). Copy a round's `artifacts/visual/` and its list out of the repo before anything
   runs again.

What this gate taught:

- **Nothing beside a counted run.** The first attempt of the first round's default run lost two
  projects to the hang watchdog with no assertion failed while the lead ran eight read-only agents,
  two picture inspectors, a download of CI's pictures and, from about 19:16, a headless browser;
  both hangs began within a minute of a browser's start, and the cause is not established. Beside
  that load most projects took far longer (`VisualCommit.Git.Tests` 1 h 8 min 30 s of its own
  against 46 min 46 s in the second attempt, phase 8a's walk-through 59 min 30 s against 37 min 6 s,
  `VisualCommit.Hosting.Tests` 57 min 36 s against 34 min 33 s), though phase 6's and phase 5's undo
  walk-throughs took less (15 min 53 s and 26 min 20 s against 23 min 39 s and 43 min 36 s). The
  rule since ruling 115: nothing runs beside a counted run on the laptop. Both default runs made so
  in November, the first round's second and that of 2026-11-27, passed with no watchdog stop; the
  last round's first two attempts were made so too and were stopped all the same, on a slow laptop
  (below).
- **Look for a busy process.** Before the real-window pass and before a performance series, read the
  Task Scheduler and look for a process that holds a core (D467): Adobe's Desktop Service did so for
  thirteen days unseen, and on 2026-11-26 Snagit's editor held one for about 23 hours until minutes
  before the pass, so every run of that day before about 22:30 ran under it, the first round's
  default run and D246's two runs among them. Look before the default run too.
- **Rest the laptop before the pass**: Q1 measured 1,912 ms of 2,000 after a rest of 14 minutes and
  1,938 ms after one of nine, each straight after a default run, and 1,626 ms in the pass that
  stood, which began when Windows had counted 65 minutes since the last input, on code that is the
  same for Q1 (risk 10). In the last round's pass it measured 1,862 ms about 26 minutes into the
  pass (about 5 minutes into that of 2026-11-27, since the order of the classes differs from run to
  run), where the same build alone had read 1,098 ms half an hour before; the cause was not looked
  for.
- **The laptop's dock halves it** (rulings 139 to 141, 143 and 144). The last round lost two default
  runs to the watchdog (that the dock was behind them is likely and not tested) and a pass to Q1, on
  a laptop that had read 1,626 ms five weeks before. Memory, heat and a restart were looked at
  first. What told the laptop from the code was the old build read by turns with the new one
  (plan.md's risk 10), and what found the cause was to take away the one known difference, the dock.
  Take step 1's reading before a heavy run, not after a failure.
- **A commit that changes only the real-window project re-runs only the pass** (D246): when the pass
  of 2026-11-27 failed in the harness, its fix (D473) changed nothing else, so the default run on
  `0f9099a` stood and the pass ran again alone on `750eb33`, once `git diff --stat` without the
  project and the docs printed nothing and the scripted pictures were still the files of the list
  written after the failed pass. The default run's two hours were not spent again.
- **A wait in the real window looks again after a failed look** (D473): UI Automation can fail a
  look while the app rebuilds what it reads, and before D473 `RealApp.WaitFor` let that end the
  check. Its looks now go through `RealApp.Poll`, and a look that fails as `RealApp.IsFailedLook`
  says counts as "not yet"; a time-out after such looks says how many failed and with what, which
  tells a changing tree from an app that stopped answering. A new wait goes through `WaitFor`; a
  condition that reaches `Find` or a LINQ `Single` still ends a wait at once when an element is
  briefly missing or listed twice (D473 leaves those, the Backlog).
- **The live command runs twice and the tokens expire**: GitHub's did on 2026-11-29, Azure DevOps'
  and GitLab's on 2026-12-04, and the owner made all three again on 2027-01-01, for 30 days; a round
  after that needs them made again first (Risks to watch).
- **The pass's share proves nothing about a wrap**: in §12's first runs, made in a worktree whose
  path held no space, the stand-in's path wrapped at its separators. In step 19's run of the part
  (2026-11-24) and in D246's two runs, made in the main checkout, whose path holds a space, it broke
  at that space and after the hyphen of `net10.0-windows`. `f5a` and `f6a` differed from their twins
  by 1.39 and 1.71 % in both cases, under the 3 %, and only the gate's inspectors called the break a
  fault (D472). Read the captures, not the shares; and a run in a worktree whose path holds no space
  does not show such a break.

- **Who has the front decides what a real-window start meets** (rulings 124 and 125; D487). A
  program may take the foreground when the process that started it has the right to it. On
  2026-11-30 the owner's editor was in front and the test's processes descend from it, so the app
  came to the front by itself; on 2026-12-01 another program's maximised window was in front, and
  the app, started by a test process without the right, opened behind it: four runs of the
  first-run facts failed for that reason alone, and one run of the front's measurement measured
  nothing, the other window lying over every click. The first-run facts now decide the front at
  the start with Win32 alone (`RealApp.Front.cs`), and `RealApp.Start` puts every launch's window
  above the others without activation. No agent uses a browser tool while real-window runs are
  made.
- **No agent searches a whole disk** (ruling 123): a leftover `find / -maxdepth 6` of one of the
  lead's agents held a processor core from 19:34 to 21:43 on 2026-11-30, under every real-window
  run of that evening after 19:34.
- **A comparison of real-window pictures names a run on the same display** (ruling 137). Design
  15.14.7 asked that `f1a`, `f5a` and `f6a` differ from their scripted twins no more than on
  `140d794`, which had read 0.00 %, 1.41 % and 1.71 %; the run on `f8a8605` read 0.78 %, 1.38 % and
  1.71 %. The run on `140d794` (2026-12-06) had been made at display scaling 100 % on a work area of
  1920×1032, another display that day, and the one on `f8a8605` on the laptop's own screen at 200 %,
  as the gate's rounds were; against the run of 2026-11-30 on `bab03e2`, at 200 %, each of the
  part's 25 compared pictures differs from its twin by the same share to within 0.03 points. So
  nothing of the pictures had changed. Each `run.txt` gives its display scaling and its work area at
  its head: read both before comparing shares.

**The last round** (D460; design 15.6; rulings 138 to 144; the report's second counted round; its
figures are in State of the repo). It came after the owner's listens and the code their findings
changed (the fourth, on D490's build, led to D492; the fifth, on D492's build, on 2026-12-30, found
nothing that changes the code, ruling 138), in the order above, each takeover of the desktop
announced to the owner first: the default run, which passed at its third attempt, one project at a
time, on `68e13d1a`; on the same commit the cold listener whole and `Cold_rows` then
`Cold_first_run` three times; a pass that failed on Q1 alone, on the dock; the inspection of the
scripted pictures; the owner's restart; the laptop off its dock, the one-thread reading and Q1 alone
in both builds; the pass on `d89af2ee`, the list of pictures, the live command, the inspection of
the real-window pictures, the guide's site and CI's run. The live command needed the three tokens
made again by the owner, all three having expired by 2026-12-04.

**Before a counted round since the fix** (D477; design 13.1's ruling 127, as D490 and D492 leave
it), on the commit the round runs on, the owner told: `Phase8aColdListener` whole, whose second run
is the pass's own, and `Cold_rows` then `Cold_first_run` in one test process three times, the start
as a user's own, in place of the series that design 15.8.6 and 15.10.6 list. They pass when every
verdict is PASS. What else ruling 127 asked, every start text heard exactly once in every run and
one run at least of the registering fact that exercises D488's amendment, fell with the start texts'
rules (D490): no start text is raised at a start, and the first-run facts hold the start focus
instead (`ColdHearing.StartFocusProblems`) and, since D492, the app's front lines
(`ColdHearing.StartFrontProblems`, below). At the last round they ran on `68e13d1a` and passed, the
first whole run of the eleven facts, and no run was taken again. Launch 13, which D477 also names,
had run within phase 8a's real-window part, on `99a6eb3`'s code (2026-12-03) and on `f8a8605`
(2026-12-07).

Launch 7 of phase 8a's part waits, once its window is in front, until UI Automation's focused
element is the screen's first button, the start focus, before its first picture, which shows no
keyboard frame (`Phase8aRealWindowPass.F.cs`), and since D492 it notes the app's front lines after
that read, not judged; a start behind gets that focus after launch 7's click on the title bar,
within the same wait. On D490's code, on `140d794` (2026-12-06), on D492's, on `f8a8605`
(2026-12-07), and in the last round's pass it found the app's window the foreground window with no
click and the focused element `GitSetupWingetButton`, the last two with `Start focus front: the
window is in front.` at DBG. `f1a`, `f5a` and `f6a` differed from their scripted twins by 0.78 %,
1.38 % and 1.71 % of their pixels on `f8a8605` and again in the last round's pass, as on `bab03e2`
at 200 % (above).

The pass holds, since proof's merge, the cold listener and its rule tests with no window (103 since
D492, 92 at D490, 96 before) and `GraphFocusShapeTests`' 35 cases. Of its pictures none is to change
beyond ruling 116's kinds (phase 4's `b6a-commit-menu.png` has two states of that kind, ruling 122),
and in the last round none did (rulings 142 and 144). Nothing runs beside the cold listener or the
pass: no screen reader or inspector (the class refuses to start beside one), no agent, no browser
(ruling 115).

**The first-run facts since D492** (design 15.14.4 as ruling 136 amends it). Each judges the app's
front lines over its whole log with `ColdHearing.StartFrontProblems`, beside `StartFocusProblems`,
and its notes in `run.txt` give the front lines in words with their times. `Cold_first_run` and
`Cold_first_run_registering` take the rule `InFront`: one Debug in-front line before the look's line
(the window in front at the look), or the wait's line and then the in-front-after line (the look
came before the window was in front, before the start's own click or before a window that came in
front by itself), noted which; the second form may repeat, the wait again at an activation with the
window behind again, its count noted and the clicks' order not judged (ruling 135 (1)); with one
pair, when a click of the start's own came after the wait's line, the front line is stamped at or
after that click. Their `clicksAt` holds the start's own clicks alone, each made right after a read
that found the window behind; the check's click before the first key (`EnsureForeground`'s
`ClickWall`) is noted against the wait's line and the front line, never judged, since the check
clicks only when it finds the window behind just before the first key, which can be after the window
came in front, its wait ended and it left the front again (ruling 136 (1)). `Cold_first_run_behind`
takes `KeptBehind` and makes no check's click (`StartFrontProblems` throws an `ArgumentException`
when given one, or other than one click): `FrontStart.KeepBehind` waits for the app's wait's line
and a second past its stamp (`BehindPastTheWaitLineMs`, 1,000 ms; at most `BehindLineWithinMs`, 15
s, for the line) before the one click; before the click (`BeforeTheClickProblems`) nothing of the
app's, no focus event, notification or live region's event, and none whose sender's process could
not be read that carries one of the screen's main buttons' ids, the screen's or the speech window's
id or the screen's activity (ruling 136 (2)), no look's line and exactly one wait's line; after it
exactly one focus event of the app's onto the first button (`ColdStartSeen.FocusEventRequired`), the
front line at or after the click's down and the look's line after the front line. Launch 7 notes the
app's front lines after its read of the focus, not judged. The rule tests: `ColdListenerRuleTests`
103 facts (92 at D490), the real-window project's four classes with no window 169
(`ColdListenerRuleTests` 103, `Phase8aOrderTests` 10, `WaitForRuleTests` 21, `GraphFocusShapeTests`
35); headless, `GitSetupStartFocusTests` 41 (27 at D490). The lead's runs on D492's merged code, on
`f8a8605` on 2026-12-07, are in State of the repo: the three first-run facts with
`Cold_notice_status`, 4 of 4, `Cold_rows` then `Cold_first_run`, 2 of 2, and phase 8a's real-window
part, 13 of 13; no start in front met the second form there, nor in any run of the gate's last
round, so it is held by the rule tests alone.

For phase 8b's gate the references are the pictures of 8a's last round, as the Gate commit's code
drew them on this machine, every one of phases 0 to 8a, in
`D:/Projects/Personal/phase8-work/gate/round-68e13d1/`: the 1,239 scripted ones in
`visual/phase-<N>/scripted/`, and the 457 real-window ones of the pass that stands in
`real-window-attempt-2/phase-<N>/`, drawn at 200 % on the laptop's own screen. Their list is
`pictures-after-real-window-2.sha256` there, the same as
`docs/test-reports/phase-8a-pictures.sha256`, which names them by their places under
`artifacts/visual/`. Of the pass that does not stand only the `run.txt` files and the pictures'
hashes are kept (`real-window-attempt-1/`), and they are no reference; neither is the round of
2026-11-27 any more, whose copy stays in `gate/round-0f9099a/visual/`.

## What changed in the code

architecture.md describes each part; this table says where to start. Unless a project is named, a
path is in `src/VisualCommit.App/`. Core, Git and Testing are `src/VisualCommit.Core/`,
`src/VisualCommit.Git/` and `tests/VisualCommit.Testing/`, as in the earlier handoffs.

| To do this | Start here |
|---|---|
| Git's detection, the first-run screen, the Git program setting | Core `Git/GitSetup.cs`, `ProgramSearch.cs`; Git `GitLocator.cs`, `GitSetupProbe.cs`, `OsRelease.cs`; `Services/GitAccess.cs`, `ViewModels/GitSetup/GitSetupViewModel.cs` and `GitSetupTexts.cs`, `Views/Shell/GitSetupView.axaml`, `ViewModels/MainWindowViewModel.Git.cs`, `ViewModels/Settings/GitProgramViewModel.cs`, `Services/FileLauncher.cs` (winget's start, D449), `Controls/PathTextBlock.cs` (`IsOnePath`, set on `GitSetupPath`; D472); the stand-in `tests/VisualCommit.GitStandIn` (D423, D449, D453) |
| The first-run screen's start focus (D490, D492) | `Views/MainWindow.Keys.cs` (`OfferStartFocus` and its look, `GiveStartFocus`; the window's flags `_hadFocus` and `_startLooked`, one look in a window's life by ruling 131), `Views/Shell/GitSetupView.axaml.cs` (`AskShowingWhenShown` offers the start focus at Loaded with `StartTarget`, the graph area's focus target inside the view, then posts `DecideShowing` at Background through `FocusReturn.WhenActive`), `Views/Shell/GitSetupView.axaml` (the view a Group by `AutomationProperties.ControlTypeOverride`, its name bound to `ScreenName`, no help text), `ViewModels/GitSetup/GitSetupViewModel.cs` (`ScreenName`) and `GitSetupTexts.cs` (`ScreenNameBodyJoiner`, `ScreenNamePathJoiner`); 8a's project's `GitSetupStartFocusTests` and `GitSetupControlViewTests`; the cold listener's `ColdHearing.StartFocusProblems`. Since D492 the look waits for the window's front: `Views/WindowFront.cs` (`IWindowFront`; `WindowFront.Of`, on Windows for a window whose platform handle is not zero and is described as `HWND`, a reader whose `IsInFront` is `UiaInterop.IsForegroundRoot`, else null), `Accessibility/Win32/UiaInterop.cs` (`IsForegroundRoot`: the root of Windows' foreground window is the window, the one test of in front, which `UiaSpeechRaiser.IsInFront` calls too), `Views/StartFrontWait.cs` (the wait: a `DispatcherTimer` at Background that reads the front every 25 ms until the wait is two minutes old and every 100 ms after, until a read finds the window in front, a read throws or the window closes, and then tells its owner once; the front's lines as constants), and in `Views/MainWindow.Keys.cs` `LookWhenInFront` (inside `FocusReturn.WhenActive`'s callback the window reads its front: in front, a Debug line and the look at once; behind, no focus given, no decision posted, nothing said, an Info line and a wait, which every later offer joins), `OnFrontWaitEnded` (at the window's close its Debug line and no look; else its line and, the window active, the one look over every offer that joined, then each offer's continuation in order, `Look`; Avalonia holding it inactive, the offers kept in `_lookOffers` for the look at the activation, `LookAfterTheWait`, which reads the front once more and waits again, its line again, when the window is behind), `LatestTarget` (the latest offer's target that is shown and enabled) and the seam `StartFront`, `StartFrontClock` and `StartFrontPeriod`. Its lines, each beginning `Start focus front: `: `the window is in front.` (Debug), `the window is not in front; the start focus waits for its front.` (Info), `the window is in front after {n} ms.` (Info), `the window closed before it came to the front.` (Debug) and `the foreground could not be read ({type}); the start focus looks as if the window were in front.` (Warning, and the look runs); D490's `Start focus: {AutomationId}.` (Info) and `Start focus: none ({reason}).` (Debug) unchanged. A window with no Win32 handle (the headless platform, macOS, Linux) reads no front and keeps D490's rule; a test sets Testing's `Headless/FakeWindowFront.cs` as `MainWindow.StartFront` (behind at first, `InFront`, `Failure`, `Reads`), and `GitSetupStartFocusTests` (41) holds the wait. The real window: `ColdHearing`'s `StartFrontProblems` and `BeforeTheClickProblems`, `RealApp.Front.cs`' `KeepBehind`, and launch 7's note in `Phase8aRealWindowPass.F.cs` (Running the visual gate) |
| The git floor | Core `Git/GitVersion.cs` (`Minimum` 2.34.1), `Git/IGitRepository.cs` (`BranchCheckedOutElsewhereException`), Git `GitRepository.Branches.cs` (the fast-forward's worktree read); Testing `GitWords.cs`, `TempRepo.StashAsync`; `.github/workflows/ci.yml`'s floor job (D420) |
| One instance per data folder | `Program.cs` (the guard before Avalonia starts, the exit codes), `Services/SingleInstanceGuard.cs` (`ResolveHeld`, D464), `Services/AppLaunch.cs`, `Views/InstanceNoticeWindow.axaml`, `ViewModels/InstanceNoticeViewModel.cs` and `InstanceNoticeTexts.cs`, Core `AppPaths.cs` (D421, D422, D448) |
| The keyboard's focus | `Views/FocusReturn.cs` and `FocusReturn.Presses.cs` (`FollowKeyboardPresses`, the window's rule, D462 (4)), `Views/MainWindow.Keys.cs` (`FocusAfterSwitch`, D462 (1); `OfferStartFocus`, the first-run screen's start focus, D490, D492), `Views/RowOrderStackPanel.cs` (D466), `ViewModels/Panels/RowCollection.cs`, `Views/Dialogs/DialogView.cs` (D454) |
| Screen readers: the graph's row (D474 (1), D478 to D481) | `Controls/GraphRowCursor.cs` (the two invisible row cursors and `GraphRowCursorAutomationPeer`, the list item `GraphSelectedRow`), `Controls/CommitGraphControl.RowFocus.cs` (the redirect of a focus given to the graph, the row update, the tab stops, a selected row announced when it moves with the focus elsewhere), `Controls/CommitGraphControl.Automation.cs` (the graph's peer, whose one child is the active cursor's peer, and which mends its own route in `GetParentCore`, D485), `Controls/CommitGraphControl.cs` (the cursors made and arranged; a press that selects before it focuses), `Views/KeyRegions.cs` (`KeyRegionNavigator.FocusMovedInto`), `Views/FocusReturn.cs` and `FocusReturn.Presses.cs` (the graph and its cursors one owner, `FocusReturn.OwnerOf`); the row's words in `Controls/GraphRowSpeech.cs` |
| Screen readers: the route to the window (D485) | `Accessibility/AutomationRoute.cs` (`Mend`, and `MendAtEveryFocus`, a class handler of `GotFocus` for every control, guarded), registered once in `App.axaml.cs`'s static constructor, its log configured in `AppSession.cs` (`AutomationRoute.Configure`); the graph's peer's `GetParentCore` in `Controls/CommitGraphControl.Automation.cs`; App.Tests' `ResolverFocusReturnTests` (14) and `AutomationRouteTests` (5), with a model of a client and of the bridge's walk in `ClientModel.cs` |
| Screen readers: what takes no focus (D474 (2), D475, D476, D482, D483, D487, D489, D490) | `Accessibility/Speech.cs` (the seam: one backend per window, `Speech.LiveText`, `Speech.Configure`; `Withdraw`; the front's job posted for `Activated` and for the backend's `FrontGained`), `ISpeechBackend.cs`, `SpeechRequest.cs` (`SpeechActivities`, `SpeechProcessing`, `WaitsForFront`), `SpeechTurn.cs`, `ISpeechRaiser.cs` and `RuledSpeechBackend.cs` (the rules: the hold for the front, `HeldLimit` 8, each text raised once with its line and the calls' letters, the latch); `Accessibility/Win32/` (`WindowsSpeech.TryMake`, `UiaSpeechRaiser` with its hook of the window's procedure for `WM_NCACTIVATE`, `SpeechWindow`, made with the raiser and logging its first eight answers, `SpeechProvider` with its counting of UI Automation's calls during a raise, `UiaInterop`, whose `IsForegroundRoot` the start focus's reader of the front calls too, D492); `VisualCommit.App.csproj` (`AllowUnsafeBlocks`); `AppSession.cs` and `App.axaml.cs` (`Speech.Configure`); what announces: `Controls/StatusText.cs`, `ViewModels/Operations/IStatusBarOperation.cs` and `OperationStatusViewModel.cs` (`AnnouncementRequested`, `UntoldNews`, `MarkTold`), `ViewModels/Workspaces/DashboardBulkViewModel.cs`, `Views/Shell/StatusBarView.axaml`, `Views/Commands/CommandPaletteView.axaml.cs`, `Views/Shell/GitSetupView.axaml` and `.axaml.cs` (a showing's decision at Background once the window is active: nothing with the keyboard focus inside the screen, else its title and then its body, held for the front; G2 to G4; its two activities withdrawn when it hides), `Views/InstanceNoticeWindow.axaml` and `.axaml.cs`. D490 removed D486's and D488's rules on 2026-12-06: `SaidUntilConsulted`, the tries every 150 ms (`RetryPeriod`), the waits and the delivery's looks (`ClientWaitLimit`, `DeliveryWait`, `UndeliveredConsultLimit`, the guard), `ISpeechBackend.IsWaitingForClient` and `TryAgain`, and `ISpeechRaiser.SenderContacts` |
| Screen readers: names and the sweep | `ViewModels/Commands/AutomationNames.cs`; `IStatusBarOperation.SpokenText` (D463); Testing `Headless/AutomationSweep.cs` (D435, D456) |
| Screen readers in the tests | Testing `Headless/ShellDriver.Phase8a.RowFocus.cs` (`GraphFocusNow`, `GraphHoldsFocus`, `WaitForGraphFocusAsync`, `DescribeGraphFocus`, `RecordFocusEvents`, `RecordSpeech`), `Headless/ShellDriver.Phase8a.Speech.cs` (`WaitForSpeechAsync`), `Headless/FocusEventRecorder.cs`, `Headless/RecordingSpeech.cs`, `GitIsolation.cs` (`VISUALCOMMIT_SPEECH` removed); App.Tests' `AvaloniaPinTests`; the cold listener in `tests/VisualCommit.RealWindowTests`, in every real-window pass since the package proof (D477): `Phase8aColdListener.cs` (eleven facts since D490, ordered by `Phase8aColdOrder`), `ColdHearing.cs` (the one-channel rules, the start focus's rule `StartFocusProblems`, `BeforeTheClickProblems` for the start kept behind (since D490; since D492 it requires no focus event, notification or live region's event of the app's and no look's line before the click, and exactly one wait's line), since D492 the front lines' rule `StartFrontProblems`, and the reading of the app's speech and front lines), `ColdListenerRuleTests.cs` (103 tests with no window since D492), `RealApp.ColdListener.cs` (the listener, registered before the start or, for `Cold_first_run_registering`, at the window's first sight) and `RealApp.Front.cs` (the two kinds of start, D487; since D492 the start kept behind waits for the app's wait's line and a second past it before its click); the real window's "the focus is in the graph" in `RealApp.GraphFocus.cs`, its rule held by `GraphFocusShapeTests` (35 cases, no window); launch 13 in `Phase8aRealWindowPass.U.cs` (`Check_U_graph_row_and_names`); launch 7's read of the start focus and its note of the app's front lines in `Phase8aRealWindowPass.F.cs` |
| Contrast | `Theme/Tokens.axaml`; App.Tests' `ThemeTokensTests` and `ThemeTokensTests.DimmedTexts.cs` (D418, D469); `scripts/scan-contrast.py`, `scripts/compare-pictures.py --expected` (D419) |
| About and the notices | `ViewModels/Settings/AboutSettingsViewModel.cs`, `ViewModels/Operations/OperationTexts.About.cs`, `Services/EmbeddedTexts.cs`, `Services/AppIdentity.cs`, `Services/AppLinks.cs`, `Controls/DocumentTextView.cs`, `Views/Dialogs/TextDocumentDialogView.axaml`, `VcLinkButton` in `Theme/Controls.axaml`; `THIRD-PARTY-NOTICES.md`, `notices/` and `LICENSE`, embedded by the App's csproj (D431 to D434) |
| The icon | `assets/brand/` (the three masters and `generated/`), `tools/VisualCommit.IconBuilder`, `Assets/Icon/` (the `.ico` as `ApplicationIcon`, the two PNGs), `Services/AppIcon.cs` (D428 to D430, D447) |
| The performance pass and the restore order | `Services/StartupTimeline.cs`, `ViewModels/RepositoryViewModel.cs`'s log lines and `FirstPage`, `ViewModels/RestoreOrder.cs` (`TabServices.RestoreClock`; D457, D458); RealWindowTests `Phase8aPerformance.cs`, `PerformanceSeries.cs` |
| The guide | `docs/guide/` (`book.toml`, `guide.css`, `src/`), `.github/workflows/guide.yml`, `scripts/check-guide-links.py`, `tests/VisualCommit.GuideShots`; the app's links in `Services/AppLinks.cs` (`GuideBase`, `GuidePage`); F1 in `ViewModels/Commands/AppShortcuts.cs` (D408, D417, D439 to D441, D451) |
| 8a's real window | `tests/VisualCommit.RealWindowTests/Phase8aRealWindowPass.cs` with `.AB`, `.F`, `.I`, `.K`, `.L` and `.U.cs`, `RealApp.Phase8a.cs` (`TopLevelElementsOf`, the keys' guard; D442 to D446, D459; rulings 105, 106); the rules it holds with no window, `Phase8aOrderTests` in `Phase8aRealWindowPass.cs` |
| The real-window harness's waits | `tests/VisualCommit.RealWindowTests/RealApp.cs` (`WaitFor`, `Poll`, `IsFailedLook`), `RealApp.Phase3.cs` (`WaitForMenu`, `SettlingRectangle`), `RealApp.Phase4.Checks.cs` (`StateForMessage`), `RealApp.Phase7a.cs` (`WithoutToken`); `WaitForRuleTests.cs`, 21 tests with no window (D473, ruling 116) |
| The test support | Testing `TempRepo.cs` and `LargeHistory.cs` (D468), `AuthRemoteServer.cs` (the holds and their description, D470), `FetchHold.cs`, `Headless/FakeGitSetupProbe.cs`, `Headless/HeldGitRunner.cs`, `IconFile.cs`, `LinkFrame.cs`, `Headless/ShellDriver.Phase8a.*.cs`; 8a's project's `ClientWalk.cs` |

The hosting code was left alone (ruling 2): `src/VisualCommit.Hosting` has no change in 8a, and
`VisualCommit.Hosting.Tests` one line of `HeldRulesTab.cs`. Phase 8b's work lies mostly where 8a
left room: `Program.cs`'s comment for an updater's hook before the guard, the askpass helper's place
(`src/VisualCommit.Git/Prompts/AskPassLocator.cs`; risk 14), the build's trim
(`Directory.Build.targets`, D239), macOS's token store
(`src/VisualCommit.Hosting/Tokens/MacKeychainStore.cs`; risk 34) and the real-window harness's app
path (the `AppExecutable` metadata in
`tests/VisualCommit.RealWindowTests/VisualCommit.RealWindowTests.csproj`, read by `RealApp`).

## Patterns to follow

Phase 7b's patterns still hold (its handoff's table), and those of the phases before. Phase 8a adds:

| For | Example |
|---|---|
| A first-run state in a test | `tests/VisualCommit.VisualTests.Phase8a/GitSetupShellTests.cs`: `StartEmptyAsync(data, gitProbe: probe, askPassHelper: helper)` with a `FakeGitSetupProbe` (Testing `Headless/FakeGitSetupProbe.cs`), then `WaitForGitSetupAsync` (`Headless/ShellDriver.Phase8a.FirstRun.cs`); the machine's git is never removed or faked; a real window or a hand run points the app at `tests/VisualCommit.GitStandIn` through `VISUALCOMMIT_GIT_STAND_IN` (design 1.14). A new test that starts the app through `ShellDriver` goes into the phase's walk-through project, unless it extends an App.Tests class (D416) |
| A test whose git words differ by version | `tests/VisualCommit.Testing/GitWords.cs` (`StashBranch`, `StashText`, `TrackingSetUp`, `HasZdiff3`, `FetchGuardsEveryWorktree`): the git under test's words in one place, never a literal; the scenarios' stashes rebuilt below 2.36 by `TempRepo.StashAsync`; CI's floor job is the run on 2.34.1 (D420) |
| A control whose own press hides, removes or disables it | `src/VisualCommit.App/Views/FocusReturn.Presses.cs` (`FocusReturn.FollowKeyboardPresses`, registered once in `MainWindow`): a press by the keys is followed to its run's end, and a focus left on nothing goes to the control, to the target its view names (`FocusReturn.Instead`), to the item now at its place, to its dialog's or region's target, or to the graph area's, with the frame if the control had it; a view's own return acts first. Hold it with a fact that presses the control by the keys (`KeyboardPassTests.AfterPress*.cs`; D462 (4), ruling 103) |
| A list of rows | `src/VisualCommit.App/ViewModels/Panels/RowCollection.cs`: a list of one row height calls `ReplaceAll(rows, showSame)`, a list of mixed heights `ReplaceAll(rows, showSame, sameItem)`; a row's `ShowsSameAs` compares everything its actions use; a row that implements `IUpdatableRow` raises a change for every bound property, and its `CanUpdateTo` says yes only when all that `UpdateTo` does not copy is the same. A list whose rows hold Tab stops takes `RowOrderStackPanel` as its items panel (D466). A walk-through that hides or solos a branch waits for `WaitForGraphReloadAsync` (design 1.17) |
| A link | `VcLinkButton` (`src/VisualCommit.App/Theme/Controls.axaml`): its frame lies 4 px outside the link on every side, takes no pointer and shows only under `:focus-visible`; `LinkFrame` (Testing) and App.Tests' `LinkFocusFrameTests` read it at the scalings 1 to 2 (ruling 101) |
| A path on screen | `src/VisualCommit.App/Controls/PathTextBlock.cs`: a text that is a path alone sets `IsOnePath`, so that it breaks only after `\` or `/`, also where the path holds a space or a hyphen; a path inside running text keeps the default mode, D227's rule, which ends a path at white space (D472). App.Tests' `PathTextBlockTests` holds both modes |
| A control a screen reader meets | An automation name without the key's text (`ViewModels/Commands/AutomationNames.cs` for shared ones), or `AccessibleNameSweepTests` fails (D435, D456); a new `IStatusBarOperation` gives its `SpokenText`, the start and the result, not the progress (D463 (1)), and raises `AnnouncementRequested` for what is news, as `OperationStatusViewModel` does (D476, D483); a button that gets the focus back after an outcome is described by it through `AutomationProperties.HelpText` (D463 (3)) |
| A control whose text changes without taking the focus | `src/VisualCommit.App/Views/InstanceNoticeWindow.axaml` and `.axaml.cs` (`InstanceNoticeStatus`): the element sets `acc:Speech.LiveText="True"`, which keeps its live setting Off where its window announces and Polite elsewhere, and the view asks a `SpeechTurn` of its own for each new text, a `SpeechRequest` with an activity of its own (a constant in `SpeechActivities`) and a processing (`MostRecent` where a newer text takes the place of one not yet said, `All` where each must be said; `Accessibility/SpeechRequest.cs`), or calls `Speech.Announce` once. Never a bare `AutomationProperties.LiveSetting="Polite"`: on Windows a reader hears it only once it has reached the element (ruling 117), and beside a notification it says the text twice (D475). No announced word goes to the log. A fact holds it through `RecordingSpeech` (`ShellDriver.RecordSpeech`, `WaitForSpeechAsync`), as `StatusBarSpeechTests` and `PaletteSpeechTests` do (D474 (2), D476) |
| A list a screen reader must follow | `src/VisualCommit.App/Controls/GraphRowCursor.cs` and `CommitGraphControl.RowFocus.cs`: the keyboard focus goes onto the item, as a list box moves it from item to item (the graph's two invisible cursors make each move a focus event onto another element), never into a live region below a focused container, which on Windows a reader hears only once it has reached it and Narrator does not reach by itself (D474 (1), ruling 117). A focus given by code may be redirected, as the graph hands its focus to its row's cursor, and `Focus()` then answers false: test where the focus now is, as `KeyRegionNavigator.FocusMovedInto` does, not the answer |
| A test of "the focus is in the graph" | `tests/VisualCommit.Testing/Headless/ShellDriver.Phase8a.RowFocus.cs`: `GraphHoldsFocus()`, `GraphFocusNow()` (`Row` while a row is exposed, `Graph` only while the graph has no row), `WaitForGraphFocusAsync` and, without a driver, `ShellDriver.GraphFocusOf(graph)`; a failure names the focus by `DescribeGraphFocus`. Never `IsFocused` of the graph, which is false while a row cursor has the focus; a move is counted as one focus event by `RecordFocusEvents()` (`FocusEventRecorder`), not as a name change (D474 (1); design 15.1.6) |
| A panel that hides and shows again | Nothing to add for the focus: `AutomationRoute.MendAtEveryFocus` (`src/VisualCommit.App/Accessibility/AutomationRoute.cs`) mends every focused control's route to the window before a client is told of the focus. A peer whose events a client must get when it reads it with no change of the focus mends its own route in `GetParentCore`, as the graph's peer does (`Controls/CommitGraphControl.Automation.cs`). Hold it headless with a model of the client and of the bridge's walk (`ClientModel.cs`, `ResolverFocusReturnTests`, `AutomationRouteTests`), the panel shown a second time among the facts, written first (D485) |
| A message a user must hear at a start, with no act of theirs before it | The keyboard focus, not a notification: at a start the first-run screen's first button takes the focus, with no frame (`MainWindow.OfferStartFocus`, `src/VisualCommit.App/Views/MainWindow.Keys.cs`), and the screen's view is a group (`AutomationProperties.ControlTypeOverride="Group"`) whose automation name is the message (`GitSetupViewModel.ScreenName`; `Views/Shell/GitSetupView.axaml`), the context a reader gives with the focus, as Narrator gave a container's name in the third listen (D490; design 15.13.1). Since D492 that focus is given only once the window is in front (on Windows the root of Windows' foreground window is the window, `UiaInterop.IsForegroundRoot` through `WindowFront.Of`), and while it is behind the look waits (`StartFrontWait`) with nothing said: Narrator speaks a focus event raised in a window behind another program's, while the keyboard is in that program (the fourth listen, design 13.1's ruling 134). Narrator spoke no notification raised in a window's first seconds in front (4.3 s and about 5.8 s in the probe starts), and nothing the app sees tells when it begins to (design 13.1's ruling 130), so such a message never goes by a notification alone, nor by a text said again until a client consults it, which D486 built and D490 retired. Hold it headless by the focused element and its context in the control view (`GitSetupStartFocusTests`, its window behind or in front by `FakeWindowFront` as `MainWindow.StartFront`, and `GitSetupControlViewTests`) and in the real window by the cold listener's `ColdHearing.StartFocusProblems` and `StartFrontProblems` |
| A real-window start whose front matters | `tests/VisualCommit.RealWindowTests/RealApp.Front.cs`: a start in front as soon as the window exists, or kept behind, decided with Win32 alone before any UI Automation call of the test's, with each step noted on the clock of the app's log (D487); a start kept behind clicks only once the app's log has held its wait's line for a second (`FrontStart.KeepBehind`, `BehindPastTheWaitLineMs`), and a look's line or another front line seen while it is behind ends the waiting at once, so that a product that looks behind fails the fact (D492) |
| A text colour | `tests/VisualCommit.App.Tests/ThemeTokensTests.cs`: one table of the backgrounds each text lies on, 4.5:1 in both themes, no list of gaps (D418); D469's three dimmed looks are the only exceptions, pinned in `ThemeTokensTests.DimmedTexts.cs`, whose guard fails on a use of the disabled text colour, the dimming classes or the search's dimming that its table `DimmedTextUses` does not list |
| A package added or moved | `THIRD-PARTY-NOTICES.md` with its component, packages, files and licence, held to the app's `VisualCommit.deps.json` by `ThirdPartyNoticesTests`; a vendor's file under `notices/` byte for byte (`notices/** -text`) (D431, D433) |
| A master of the icon | `dotnet run --project tools/VisualCommit.IconBuilder`, then commit what it writes; `IconFilesTests` fails on a master without its files (D428, D430) |
| The app's words, keys or behaviour | The guide's page changes with them; only the pages and anchors the app links to and the shortcuts page's tables are held by tests (`AppLinksTests`, `GuideShortcutsPageTests`; rulings 94, 95); a picture added to a page needs its two images' `width` by hand (D471) |
| A real-window launch | `tests/VisualCommit.RealWindowTests/Phase8aRealWindowPass.I.cs`: a window found by its handle (`RealApp.TopLevelElementsOf`, from `EnumWindows`), never by a search of the desktop's children through UI Automation (ruling 105); every key through `Keys`, `KeysOn` or `TypeKeys`, only while the app's window is the foreground window (design 12.10); nothing that leaves the app pressed (D444); a failed read throws or is noted, never reads as "no window" (ruling 106) |
| A wait in the real window | `RealApp.WaitFor` (`tests/VisualCommit.RealWindowTests/RealApp.cs`), or a wait built on it: its looks go through `RealApp.Poll`, where a look that fails in UI Automation (`IsFailedLook`: a `COMException` of any HRESULT, FlaUI's `ElementNotAvailableException`, its `PatternNotSupportedException` around a `COMException`) counts as "not yet" and any other exception leaves at once; a read of the window for a time-out's message goes through `StateForMessage`, which cannot replace the time-out. `WaitForRuleTests` holds the rule with no window and touches nothing of the desktop: it runs in the whole pass and alone with `--filter-class "*WaitForRuleTests"` (D473) |
| A repository that outlives a test process, and a held fetch | `tests/VisualCommit.Testing/LargeHistory.cs` and `TempRepo.cs`: a shared copy is proven through git before use and made again when damaged, and a kept template's folders are recorded and given to every copy (D468). A held fetch: `ShellDriver.WaitForHeldFetchAsync` before the wait for the percentage, whose timeout's message carries the server's description (D470) |

Rules worth keeping:

- **A user-facing text is checked whole**: §11's reviewers sampled the guide's pages and found nine
  false statements; a pass over all 1,157 statements found 73 (ruling 94).
- **A test that can fail only off Windows has its first run in CI**: reasoning from a platform's
  documents was wrong twice (the folder modes, D464 (4); macOS's `/var`, ruling 104).
- **Measure a list change in the real app, scrolled**, before merging it (the row list, design
  1.17).
- **Run the walk-through checks a fix touches, and the lagged list at each merge** (D262), as in 7b.
- **A check of what a screen reader hears listens cold**, as a client that never reads below what it
  is handed: launch 13 read the row before it listened and passed the gate on a route Narrator did
  not speak (Things that cost time; D474).
- **A rule about what a client does is held against the real window before it is built on**: the
  lead's ruling that any consulted raise ends a start text (design 15.8.10's 10.2) was shown wrong
  by the first real start that met the race, whose raises were consulted with four calls and never
  heard (ruling 125, D488).
- **A message that must be heard at a start goes by the focus** (D490; rulings 129 and 130): after
  D488 the cold listener heard each start text exactly once in every run with a listener (ruling
  126), and at the second listen both were delivered to a client, yet Narrator, which spoke no
  notification raised in a window's first seconds in front (4.3 s and about 5.8 s in the probe
  starts), spoke neither. A client's hearing is not a reader's speech; the owner's listen is the
  proof.
- **A focus that makes a reader speak is given only while its window is in front** (D492; rulings
  134 and 135): on Windows, while the root of Windows' foreground window is the window. Narrator
  spoke the first-run screen's start focus, given in a window that started behind another, while
  Explorer's window was in front and had the keyboard; what takes no focus had waited for the front
  since D474 (2) and D487, and the start focus was the one exception. A listen takes both starts, in
  front and behind.

## Deviations from the plan

| What | Decision |
|---|---|
| Phase 8 split into 8a and 8b, the phases' names and branches the lead's (amends D241); 8b's first answers: GitHub Releases with the owner's approval of each release, the update check asked at the first start, Windows' beta unsigned with its route chosen before the first stable release, macOS signed and notarised | D399 to D403 |
| The README's note; no git bundled and a first-run screen; the floor 2.34 (amends D2); the icon drafted by the lead and chosen by the owner; the guide on GitHub Pages; About as a settings section, a palette command and the macOS menu's item; the three contrast fixes in one round (amends D198); names, the graph's row and one Narrator walk-through, no high-contrast palette; the name's search and the README's "Name" note | D404 to D412 |
| Risks 39, 40 and 43 left recorded; phase 6's design 17.5 closed; 8a's start through the weekly reset | D413 to D415 |
| The design 305 KB drafted, 356 KB after its review, 774,830 bytes at `750eb33` with its as-built notes and 115 rulings (`git show 750eb33:docs/phase-8a-design.md \| wc -c`), 783,175 bytes with 116 rulings at the close of November (the same command on `de48c81`), and 1,773,450 bytes at the Gate commit, `d89af2ee`, with section 15 and 143 rulings, against D243's 150 to 200 KB (§5's brief over D242's 25 KB). 8b's design takes 8a's as the model for its structure, not for its size ("Do first", step 6) | D242, D243 |
| The design's mechanisms: tests that start the app in 8a's project; the palette's three commands and F1 (amends D192, D199, D213); the tokens (amends D198); the scan and the masked comparison; the floor's code (amends D2, D406's "2.34"); the guard; the first run's setting and lookup; no ssh probe and the netrc note; the stage rows' buttons on focus; Tab out of read-only views; splitters by keys; the icon's masters, tool and checks; About, the notices, the text dialog and the notices as build inputs; American spelling in the notices and the guide; the graph as a List with one spoken row (amends D49); the measures and the series; mdBook and GuideShots; the real window's launches, masked notice and never-pressed list | D416 to D446 |
| The review's: the tool writes the `.icns` (amends D429); the notice's folder line and the guard's server for the user alone (amends D443); winget by its full path, no third-party package source (amends D423); the row proven by `LiveRegionChanged` (amends D445); the guide workflow's "App's links" and the hand check's artifact; "Cancel {title}" only while its operation runs (amends D417) | D447 to D452 |
| winget for a missing and a too-old git, not one that does not work (the owner; amends D405, D423 and ruling 44); the owner's mark chosen before §7 was built, so the placeholder D428 named was never written | D453; design 7.8 |
| Enter in a dialog's list confirms (amends design 6.3.9); the spike's verdict, the public route with the risk recorded; the sweep's rules (amends design 9.3.8 and ruling 34 for one control); the notice's real-window comparison at 5 % (amends D448 and, for the notice alone, D33's 3 %); the Narrator listen at the gate (the owner; amends D455) | D454 to D456, D459, D460 |
| The performance pass's bounds and four fired triggers: the reload and Pull's reads to the Backlog, and a change the plan did not list, the restore order (ruling 76), with a design section of its own (section 14), proven and merged; its proof taken again (D461) and holding (D467) | D457, D458, D461, D467 |
| The review before the gate: the keyboard focus kept or given back by one rule for each way it was lost, and the window's rule for every press by the keys; what a screen reader is told of an operation and an outcome (refines D435); the guard after the review (amends D421, D443, D448); Pull's boolean reads by the value in effect and the top commit of a scrolled graph kept across a reload; Tab through a list's rows in their order | D462 to D466 |
| The tests made independent of a cleaner of the temp folder | D468 |
| Three texts the app dims on purpose kept under 4.5:1 as recorded exceptions (the owner; amends D418; plan.md's "Done when" names them) | D469 |
| A hold at 0 of the tests' server ends with the packet that completes the first whole progress line with a percentage, and its waits say what the server did (takes back ruling 109 for the held fetch) | D470 |
| Each image of a guide picture carries `width`, half its pixel width (amends D440) | D471 |
| A `PathTextBlock` whose text is a path alone marks all of it as one path (`IsOnePath`), and the first-run screen's path sets it; found by the gate's inspection; the default mode unchanged (extends D227) | D472 |
| The gate ran two rounds in November and a last one on the fix's code: the first, on `e4b323c`, does not stand, since its inspection found the fault D472 fixes (ruling 115); that of 2026-11-27 passed, its default run on `0f9099a` and its real-window pass on `750eb33`, then the Gate commit, as D246 allows (ruling 116), and the first listen reopened it; the last passed, its default run on `68e13d1a`, at its third attempt and with one project at a time, and its real-window pass on `d89af2ee`, the Gate commit, by D246 again | D246, D343, D460; rulings 115, 116, 139 to 144 |
| A wait of the real-window harness takes a look that fails in UI Automation as "not yet"; found when the first pass of the round of 2026-11-27 failed in phase 3's check 22 with no fault of the app; test code in `tests/VisualCommit.RealWindowTests` alone | D473 |
| The screen reader's route after the owner's first Narrator listen, which heard no row: the graph's row takes the keyboard focus through two invisible row cursors, the entry row while nothing is selected, and what takes no focus is announced by UI Automation notifications on Windows 10 1709 and later (replaces the live region of D435, D445, D450 and D455 as the route, changes ruling 35, adds to D463); the announcements' backend and its rules; what is announced, with its activity and processing; the cold listener in every real-window pass (D477; built with the package proof, `9d469b0`); the row's update and a switch of tabs; a click from outside; the row moved with the focus elsewhere; the palette's opening, "No matches" and a disabled entry's reason; the announced wait closed; nothing held while no client listens (D484, rewritten by D486) | D474 to D484; rulings 117 to 121 |
| After the fix's first real runs: a control's route to the window mended before each focus event, for an Avalonia 12.1.3 defect launch 13 met at the resolver's close (adds to D474 (1)); the first-run screen's title and body said again every 150 ms until UI Automation consults the sender, and no rule reading whether a client listens (rewrites D484, amends D475 to D477); the release of held texts also at the window's `WM_NCACTIVATE` (mends D475's release); a start text ended by a consult with a delivery's calls, or by a contact after a partial consult, with a bound of twenty looks (amends D486); the cold listener's three new first-run facts | D485 to D488; rulings 122 to 126 |
| After the owner's second listen: a press whose outcome leaves the words as they were is answered aloud, the first-run screen's title after a search the user started from it that ends on the state it began on, and the notice's status after every unanswered try (changes D476's rule where the window announces) | D489; ruling 128 |
| After the owner's third listen and the probe starts: at a start the first-run screen's first button takes the keyboard focus, the screen a group named by its message with no help text (amends D450), a showing told by one channel (amends D474 (2) and D476), the rules that said a start text again retired (D486, D488), the cold listener's eleven facts, three of them on the start focus (amends D477); one look for the start focus in a window's life | D490; rulings 130, 131 |
| After the owner's fourth listen: the first-run screen's start focus given only once its window is in front, read by the window itself on a timer, with no focus given and nothing said while it waits (amends D490 (1) and D477's start kept behind) | D492; rulings 134 to 136 |

## Known issues

| Issue | How much it matters | Where |
|---|---|---|
| The screen reader's route (D474 to D490) was unheard until the owner's second listen on 2026-12-06 (18 of the walk's 22 steps as expected, ruling 128), the third the same day (ruling 130), the fourth that evening (ruling 134) and the fifth on 2026-12-30 (ruling 138); before them five things were open: a position on a row ("1 of 1", or none: Avalonia 12.1.3's Windows bridge forwards no PositionInSet or SizeOfSet), a row said twice as the focus enters the list, whether Narrator speaks a notification from the hidden, disabled sender of no size, a notification's order against Narrator's focus speech, and Narrator's word for the entry row, which is not selected. The listens settled one of the five: Narrator speaks a notification from that sender once the window has been in front for some seconds (ruling 129); the answers "as expected" single out nothing of the other four (plan risk 53), and the fifth listen took none of the graph's steps. The cold listener, in every real-window pass since the package proof, shows that the events arrive at a client that reads nothing below what it is handed, not what a reader says with them; it is the only test that reaches `WindowsSpeech.TryMake` and the notifications' delivery (no default test makes a window); its twelve facts passed whole on the merged code on 2026-12-03, and its eleven (since D490) on the Gate commit's code on 2026-12-31 and in the gate's pass of 2027-01-01 | The route's proof is made: the cold listener whole, the gate's passes, and the owner's five listens, the app's speech lines read after each (D460; design 15.6, 15.13.5); what stays open is what the listens did not single out; a sender Narrator does not speak from has three fallbacks, tried in order (design 15.3.8) | plan risk 53; design 15.6, 15.3.8; rulings 117 to 138, 141 and 144 |
| The route to the window (D485): the repair mends a control's route at each focus change and the graph's at a client's read of the row. Events that are no focus events (property, structure and live-region changes) and hit tests from peers below a panel shown again (the graph area's panels; the stage and details panels while the resolver spans their column) stay lost until a focus enters it or a client reads its parent's children again; the repair does not make that worse. The defect is Avalonia 12.1.3's (`ControlAutomationPeer` drops a hidden peer's parent and looks for it only once); that UI Automation delivers no event for a provider whose fragment root is missing is inferred, and the second showings and the stage panel are held headless alone. In a process that shows only the single-instance notice a failure of the repair is caught and logged nowhere | Low: the row and what takes no focus travel by focus events and by the speech window's own provider. What would show more: a reader that hears no change under such a panel before a focus enters it. At an Avalonia upgrade the handler and the graph's mend are turned off and `ResolverFocusReturnTests`' G1 and H and `AutomationRouteTests`' R1 run, to see whether the defect remains (with the repair they pass either way); reporting it to Avalonia is the owner's | `Accessibility/AutomationRoute.cs`; D485; design 13.1, ruling 122; plan risks 22 and 53 |
| The start focus (D490): (1) the owner's fourth listen (ruling 134) settled design 15.13.6's first four unknowns for a start in front, none of its (a) to (d) happening: Narrator gives the focused button with its group, takes the app's focus event when it comes after its own first look, says the name of about 170 characters whole and says "group"; it answered the fifth too, Narrator speaking a focus event raised while the window is behind, which D492 mends (the next row); of the sixth, Narrator+0 on "Check again" was not written down then, and the second and third listens' "No advanced information available" stands; NVDA's part rests on its code and JAWS's on nothing; (2) the message is said again whenever the focus comes into the screen from outside (after F6, after Windows' Open dialog, on a return from another window); (3) a key pressed in the instant the screen shows acts on the first button (the look runs at Loaded, before pending input): winget asks first, macOS confirms the Command Line Tools' install itself and Choose opens a file dialog, while Download opens a page and, in the helper-missing state, Check again starts a search at once; and since D492, at a start behind, a key pressed at the front before the wait's next read (within 25 ms, or 100 ms once the wait is two minutes old), or before the look at the window's activation, acts first: Tab or F6 moves the focus, the look gives none, and the showing is announced (design 15.14.2); (4) in a window too low for the screen the focus scrolls its button into view; (5) D487's release has no fact in the real window any more, only its headless facts; (6) every other start still begins with the focus on nothing (For the next phase); (7) in the helper-missing state the first button is "Check again", whose description is the title, so a reader that speaks descriptions says the title after the message; (8) the name's change reaches VoiceOver and Orca too, unheard there; and two of the look's reasons, "the focus is on an element" and "a dialog is open", have no fact, since no path reaches them with the flag unset (ruling 131). The start texts' own limits went with their code on 2026-12-06 (design 15.8.8, 15.9.5, 15.10.7), but two stay: a raise followed by a hold of the UI thread longer than the client's time-out (2 s by default) is lost, now for every text, since none is raised again (in the records 4 of about 2,430 raises with a delivery's calls, each just before a stall of the UI thread of 2.5 or 3 s; design 15.10); and D487's release at the front was measured for a click on the title bar alone (Alt+Tab, a click on the taskbar's button and a window that comes to the front because the one before it closed are expected to send the same message, not measured; design 15.9.5) | (1) Settled for a start in front by the fourth listen; the start behind it heard is D492's (the next row), and the probe build `wip/p8a-spike-start-focus` has done its work and is not used again (ruling 134; the leftovers below); (2) to (8) accepted by the design (15.13.8's limits) | `Views/MainWindow.Keys.cs`, `Views/Shell/GitSetupView.axaml.cs`; design 15.13.6, 15.13.8; rulings 130, 131, 134 |
| The start focus at the front (D492; design 15.14.8's limits): (1) what Narrator says at a start behind with the product was unheard until the owner's fifth listen, on 2026-12-30 (ruling 138), which heard it as design 15.14.5 expects: nothing of VisualCommit while the window waited behind another, 17.9 s by the app's log, and the window, the group's message and the first button as it came to the front; a start in front was not heard on this build, the sitting's one start without git having come up behind, and stands on the fourth listen and on the cold listener's starts in front, on `f8a8605` and in the gate's last round; (2) the look after a wait runs in the timer's tick at Background, after a reader's calls at the default priority, where a start in front looks at Loaded (probe B had the same order and was heard as expected); (3) at a start behind a key pressed at the front before the wait's next read acts first (the row above); (4) a front shorter than one period is not seen: nothing is said behind, and the look waits for the next front; (5) after two minutes behind the look comes up to about 109 ms after the front, unheard; (6) the wait wakes the UI thread every 25 ms, then every 100 ms, for as long as the window stays behind, its cost not measured; (7) a click on one of the screen's buttons while the window is behind brings it to the front and focuses the button before the next read, so the look gives none and the click's focus tells the showing, unless the button's action has already moved the focus out of the screen when the showing's decision runs (winget's confirmation, Choose's dialog), when the title and the body are announced, held for the front; (8) with `VISUALCOMMIT_SPEECH=off` and before Windows 10 1709 the wait is the same, unheard; (9) on macOS and Linux no front is read and D490's rule holds, and whether a window that opens behind another is left inactive there is not known; (10) NVDA and JAWS are unheard; (11) the single-instance notice's focus, the same kind of finding outside D492, is For the next phase. As built (ruling 136): `LatestTarget` guards a case the app does not reach within one window, whose screen view is made once, and no headless fact holds it; and no start in front met the second form, a wait ended before the look, in the lead's real runs of 2026-12-07 or in the gate's last round, so that form is held by the rule tests alone (rulings 137 and 141) | (1) Settled by the fifth listen for a start behind, and the lead does not ask again for a start in front; at any later listen the app's log says whether each start waited and how long, and a look's line before the front line at a start behind is a fault of the product, whatever was heard (design 15.14.5); where a limit is heard wrong, the next step is the speech layer's `FrontGained` handed to the wait as a sign (design 15.14.6 (2), (3) and (8)); (2) to (10) accepted by the design and ruling 135 | `Views/MainWindow.Keys.cs`, `Views/StartFrontWait.cs`, `Views/WindowFront.cs`; design 15.14.6, 15.14.8; rulings 134 to 138 |
| A font failure met once in CI (D491; design 13.1's ruling 133; plan.md's risk 54): on 2026-12-06 the run of `140d794` failed `macos-latest` on one blame-view test of 9,175, "Could not create glyphTypeface. Font family: $Default", and passed when the job was run again. Read in source: every headless fact builds a font manager, which takes the default family's name from SkiaSharp 3.119.4, and that read can return a name decoded from freed memory (mended in SkiaSharp 4.x alone). Not established for that run: nothing logged the name. | In CI: any job can fail one test so, rarely; run the job again and record both attempts. In the app: the same read is made once per start, so a user can meet it, very rarely, until a restart. No code changed in 8a | D491; `HeadlessTestApp.cs`, `Program.cs` (`WithInterFont` only); For the next phase |
| The proof's first-run facts depend on who has the front at a start: a test process without the right to the foreground starts the app behind whatever is in front. `Cold_first_run` alone has its window clicked to the front at its first sight; after `Cold_rows` in the same test process the app takes the front by itself, as at a user's start; `Cold_first_run_registering`'s listener registers from the window's first sight, so that the start focus is given while a client registers (since D490; until then those starts met the start texts' race with a client). A start clicked to the front during its first seconds is no longer a user's own start; the owner's own start from a console in front is the unassisted case | A run of the first-run facts while another program's window keeps the front is read against that first. Until D490 a registering run that met no race was taken again (design 13.1's ruling 127); since D490 the fact notes when its registration ran against the start focus line and passes either way, so no run is taken again for it, and none was at the gate's last round: in its pass the focus was given while the registration ran, and the fact heard no focus event, as its rule allows, and read the button as UI Automation's focused element | `RealApp.Front.cs`; design 15.9.4, 15.9.5, 15.13.4; rulings 124 to 127, 131 and 141 |
| macOS and Linux get the focus route, the same code, and keep the polite live regions for what takes no focus; neither was heard with a screen reader (D411). Orca's attach: with only the active cursor listed under the graph, Avalonia's AT-SPI bridge may hold the newly focused cursor's node unattached at its focus event (read, not run). The row update's priority (`Default`, D478) is unproven under key repeat there. Without the backend the first-run screen's error line and the notice's status show with their text in one step, so their live setting is most likely never heard, and the buttons that get the focus back are described by the outcome (D463 (3)) | Unknown until heard there; accepted as limits (design 15.0; 15.7.2, items 2 and 25) | plan risk 53 |
| Limits the lead accepted on the route, each with what would reopen it in plan risk 53: palette entries with equal labels sound alike; without the backend a second unanswered try at the single-instance notice, and a search that ends on the state the first-run screen showed, say nothing by themselves (with it both are announced since D489, after the owner's second listen); a row changed while a dialog over the graph has the focus is announced and spoken again at the return; with nothing selected the menu key on the entry row opens the empty graph area's menu, not the row's; a disabled palette entry without a reason is announced by its label and key alone; a multi-selection whose focus commit is not in the loaded rows counts as none selected while pages load; touch and pen focus the row at the release, and no fact stages them; a click whose selection hides the right panel that holds the focus gives an event on no element before the row's; a tab whose history arrives after a switch to it, its selection restored and the focus outside the graph, would have its row announced as rows after none; an announced wait behind auto-fetch stays unclosed for a stage-panel operation that ends before the window has processed auto-fetch's end, that ssh's notice covers from start to end, or that is cancelled while it waits | Low each; accepted by rulings 118 and 120 and D483 | plan risk 53; design 15.7.2, items 7, 15, 20, 33 and 36 to 38; rulings 118, 120 |
| Three texts the app dims on purpose read under 4.5:1 (D469): a hidden or left-out branch's name, a dropped rebase row, a row a search dims; a selected dimmed row and its labels read lower than the figures the owner was shown (down to 1.26:1 in dark and 1.18:1 in light, a branch label on its lane's colour) | Accepted by the owner, pinned and guarded; a de-emphasis that keeps 4.5:1 is plan.md's Backlog; a word of the owner on the labels drops their own fact | `ThemeTokensTests.DimmedTexts.cs`; D469 |
| What the dimmed texts' guard and render do not see: a colour computed at run time, a class name built at run time, a mark in the graph's column; the C# rule for a disabled state asks only that `IsEnabled` is named; a class that a string names after a `'"'` on the same line, and CSS channels written as percentages or with a decimal point, are named as unseen in their summaries; two message lines of 179 and 188 characters and three `…` in two summaries; a problem the guard did not expect shows only its first 50 characters in xUnit's output | Low; accepted by rulings 112 and 113 | the same file |
| The held fetch (D470): that a progress line cut between two packets is what failed twice in CI's Windows job is likely and not shown (the runner's git 2.56.1 was not measured); ruling 113's nine limits, among them a failed write of a held response's headers that leaves its hold taken until a release or the server's disposal, no committed test of the states only a race reaches, and the real-window pass's two waits for a held fetch (`Phase3RealWindowPass.D.cs`), which get the new rule but neither wait for the hold first nor add the server's description | Low; another failure of this kind in CI or at a gate reopens it: read its message first, which says whether the hold began, what went before it and the last whole line git could show | `tests/VisualCommit.Testing/AuthRemoteServer.cs`; ruling 113; plan risk 51 |
| A cleaner of the temp folder (D468): Storage Sense, still on, removes empty folders under `%TEMP%` when C: is low. Not helped: a test in flight at a strike, and a template or the shared bare copy stripped after its record or proof (the proof runs once per process, so a `Check_14` can fail after a `Check_13` passed in it); the sixteen templates `VisualCommit.Git.Tests` keeps by helpers of its own; a delete of a damaged shared copy that fails midway; the copies that stay strict (`Scenarios.AuthRemoteAsync`'s among them). The tolerant copy leaves out, without a word, what a folder refused for another reason holds, and the Windows fact must be its folder's only holder | Low while C: has room; accepted by D468 (4) and rulings 108 and 110. A run that fails in many set-ups at one moment is read against the disk first (`Get-PSDrive C`), and run again | `TempRepo.cs`, `LargeHistory.cs`, `TempFolderCleanerTests`; CLAUDE.md's "What to know"; plan risk 48 |
| The keyboard focus: while a press's own run disables its control (Fetch all and Pull all, the toolbar's Fetch and Pull on a dashboard, the rebase's Start, the resolver's Merge tool, Undo and Redo) the focus is on nothing until the run ends; only the clone form's view names a target for that time; a loss with no press before it (an operation's end hiding the status bar's Cancel, a bulk run's end hiding Cancel all, a refresh replacing focused pull request rows) and a command run from a palette opened over an unframed focus are not followed; after a search that finds git, the graph area's target, and after a Choose that passes, Check again, get the focus without the frame; a failed start of the Command Line Tools shows in the error line, a polite live region on macOS, and is most likely spoken nowhere while its button keeps the focus (a failed start of winget is announced on Windows 10 1709 and later, D476); `GitSetupView.GiveFocusBack`'s latent case | Low; accepted with Backlog rows by rulings 101 to 103 and 105 | `Views/FocusReturn.Presses.cs`; design 13.1 |
| A click on a button that still shows the keyboard's frame counts as a press by the keys (ruling 102), so after a click on the banner's framed Continue a mouse user sees the focus frame round the commit list until the focus moves (phase 4's `c10l-merged`, `c11g-second-stop` and `c11j-rebased`) | Accepted by ruling 107 as the rule's outcome; for the owner, who may want a click never to carry the frame, a change to ruling 102 | ruling 107 |
| Focus frames: at a scaling of 1 Dark's frame lies under two faint pixels of the Theme note's ink, and at other scalings Dark's and System's touch the note or keep one row from it; GitLab's legacy token link's frame touches the token link's descenders at 150 %; a radio button's frame is cut by the scroller when Tab brings it to a scrolled section's edge (6 px at the minimum window in the repository scope with "Other" shown) | Low; each fix moves other parts of earlier pictures; accepted with Backlog rows by ruling 101 | `Theme/Controls.axaml`, the settings screen, 7b's GitLab dialog |
| The row list: a row that keeps its key but cannot change itself is replaced, so as the top row in view it leaves a scrolled list short or sends it to its top, and a press on it loses its click; a row left in place between the first and the last row that shows something new stays in Avalonia's estimate, so deep in a long list the offset can end further off than before 8a. Older than the phase: Avalonia's estimate after a change above the view (a branch created above the rows in view draws them 22 px lower with new controls); a solo's cost with thousands of branches, unmeasured | Low; Backlog rows (S19-26, S19-28; ruling 100) | `ViewModels/Panels/RowCollection.cs` and its comment; design 1.17 |
| The restore order: "Check again" reopens the tabs whose restore failed all at once (ruling 90); while tabs wait (5 s at most, then a free slot) a dialog does not name the repository and a dashboard's Add open tabs leaves them out (S19-03, S19-04); a share that does not answer holds a slot for minutes; macOS and Linux measured nowhere | Low; ruling 90's Backlog row; ruling 99 accepted the waits as bounded | `ViewModels/RestoreOrder.cs`; design 14.9 |
| The floor on git 2.34: the fast-forward's worktree read does not see a branch being rebased or bisected in another worktree, nor a checkout between the read and the fetch (2.35 and later refuse both; nothing is lost); a mirror refspec can move a branch checked out in another worktree; a worktree path that holds an empty line loses its branch line | Low; accepted (ruling 75) | design 3.9; plan risk 49 |
| One instance per data folder: a first instance hung before its window keeps answering "starting"; a second start waits up to 30 s unseen while the first closes; a data folder on a network share depends on the mount's locks; a new holder that keeps the lock while its endpoint refuses holds a waiting start until the closing wait ends | Low; accepted (design 13.4 item 5; ruling 100) | `Services/SingleInstanceGuard.cs`; design 4.9; plan risk 50 |
| The netrc note reads git's home only: curl's `NETRC`, or Windows without `HOME`, escapes it (the guide says so) | Low | design 5.9 |
| What D472 left to D227's rule: a path inside running text in a plain text block (the first-run screen's body, guidance, git's words and command; the settings row's status), a tooltip whose text is a path alone (what `TrimmedTextBlock` shows when it cuts its text), and a UNC path written with forward slashes, which the default mode lets break between its two leading slashes. No scripted picture shows the fix, since the walk-through's paths are short: the real-window `f5a` and `f6a` of the round of 2026-11-27 are where it was first seen (ruling 115's limit 3), and the last round's show the same, the path in three lines that break after `tests\` and after `net10.0-windows\` (ruling 116) | Low; none seen wrong in a gate picture; accepted by D472 and ruling 115, in plan.md's Backlog for phase 8b | `Controls/PathTextBlock.cs`; D472, ruling 115 |
| What D473 left in the real-window harness: about 70 of the pass's 335 wait conditions reach `Find` or a LINQ `Single` and still end a wait at once when an element is briefly missing or listed twice; loops that act and read between their actions (`RealApp.Phase7b`'s `ScrollAccountsTo` and `ScrollAccountsToEnd` among them); reads after a time-out in some catch blocks, which can still replace the time-out with the read's exception; FlaUI's `CheckBox.IsChecked` and `TextBox.Text` on an element that has gone. D473's rule covers a `COMException` and FlaUI's two forms of it, not every way a changing tree can end a wait | Low; a check can still fail in the harness while the app rebuilds what it reads, as phase 3's check 22 did; a time-out now names a failed look. Accepted by D473 and ruling 116, for plan.md's Backlog | `tests/VisualCommit.RealWindowTests/RealApp.cs`; D473, ruling 116 |
| Gathered at wave 2: a search for git that throws shows "the path below" with no path under it; `FakeGitAnswer.RealAt` reports a made-up path while the search behind it logs the machine's git; on macOS a chosen `/usr/bin/git` while the Command Line Tools are missing shows Missing without "Use the Git on the PATH", and the row's note may then say that VisualCommit looks for Git again when you save although nothing is pending (no test reaches it); `FetchHold`'s script holds no fetch from a remote whose path git hands it with backslashes; a theme switch or a large diff's late colouring while a hunk bar's button has the frame moves the focus to the diff's text; the icon's tool has no automated test and deletes every file it does not write in its two output folders | Low | the Notes of status.md on the phase's branch, "Wave 2 is built and merged" |
| Kept as they are, rows for plan.md's Backlog: the graph's widest dates and a conflict's last line under the overlay scroll bar (S19-07, S19-10); Recent repositories opens a second tab on a worktree another tab shows (S19-08, D209); Open does not find a tab through a link's spelling of its folder (macOS's `/var`, ruling 104); the hunk bars' repeated "Stage hunk" and "Discard hunk" names (13.4 item 15); an item status on the left panel's rows (ruling 36); keyboard selection of commits not next to each other (ruling 50) | Low | rulings 99 and 104; design 0.1, 13.4 |
| Unexplained, each seen once in 8a: `PaletteGrowthTests` failed for the first time on Windows (ratio 8.1 against 6.3, run 44479788558; plan risk 46); `PaletteEntriesTests`' dashboard wait timed out on macOS (run 44851353430; since step 19 the wait no longer hangs on a line a pass rightly does not write); the hang watchdog stopped `UndoRecordingTests.A_hard_reset_is_undone_with_its_files_and_index_from_the_snapshot_and_redone_with_a_new_one` at 181 s in a whole run of 2026-11-22 that counted for nothing (S19-32: four projects at once stays); the two watchdog stops of the first round's first default run, with other work beside it (ruling 115; Things that cost time); and those of the last round's first two attempts, with nothing beside them, likely the dock's, which is not tested (the row on the dock) | A CI run or a whole run can fail on one alone | plan risk 46; status.md's Notes, "Timeouts of older tests" |
| `scripts/setup-linux.sh`'s header still says that CI runs the script in a bare ubuntu:24.04 container and sets `SETUP_LINUX_SDK_SOURCE` in one of its two container jobs; since `e04762b` it also runs in the floor's Ubuntu 22.04 container, which sets it too, so two of three container jobs do. The script is code, so its comment was left past the Gate commit | Low: a comment | For 8b's first code commit ("Do first") |
| Unverified: `ci.yml`'s `paths` order rule until a push changes only the notices (design 8.9 item 6); that no other component hides in a vendor's notices file, as Wuffs and SPIRV-Cross did (8.9 item 4); that `Process.StartTime` reads on macOS and Linux (10.9); in CI's macOS pictures phase 5's `a2d-show-reads` holds one `git status` more than the laptop's, not looked into | Low | design 8.9, 10.9; the report's "Other platforms" |
| No test holds the guide's image widths: a picture added to a page needs its two widths by hand; Firefox and Safari were not measured | Low; a picture a browser shows at another size than the app's reopens it (ruling 114); the test is plan.md's Backlog for 8b | D471; CLAUDE.md's note on the guide |
| Pictures that vary by nature, besides 7b's kinds (a caret's blink, a temporary folder's random name, a fake's fallback port, a progress bar, edge pixels): the held fetch's percentage and bar in phase 3's `17b`, `17d`, `18b`, `31a` and `31b` and their real-window twins (N is not fixed; ruling 113); phase 3's `18b` lane edge in three forms; phase 2's `17c-restored`, which flips between two files; phase 0's `06c-restarted-first-frame` by its first-frame race; part F's real-window captures with the stand-in's path (ruling 47); About's version line, which names the build's commit, and its difference picture; the real window's two rounded bottom corners, where the desktop shows through, and in the captures with the window's frame the tint of the title bar and the taskbar button over another wallpaper; phase 4's `b6a` and phase 3's `01a`, whose menu's shadow differs by one level (rulings 122, 142 and 144) | Ordinary: an inspection expects them | rulings 107, 109, 111, 113, 142 and 144; the report's "Run" |
| The run time: the default run 3 h 45 min 1 s for 9,192 tests at the gate's last round, one project at a time on a laptop at about half its speed (1 h 53 min 8 s for 8,936 on 2026-11-27, four at once; 1 h 48 min 52 s for 8,927 at the first round; 1 h 31 min 48 s for 7,892 at 7b's gate), so what the 9,192 take off the dock with four at once is not known; `VisualCommit.App.Tests` the longest project, 1 h 2 min 3 s alone, 1 h 35 min 25 s beside the others on 2026-11-27; the real-window pass 44 min 26 s for 294 tests, 149 more than the 145 of 2026-11-27 (40 min 56 s), of which the cold listener's 11 facts start the app and took about 5 min 20 s (41 min 34 s for 124 at the first round; 33 min 35 s for 77 at 7b's); CI's Test steps during the phase up to 45 min 28 s on Windows (46007767846) and 47 min 44 s on macOS until the gate, and since the fix up to 46 min 31 s on Windows (46553082461) and 51 min 5 s on macOS (46599052016, an hour when GitHub's note said macOS runners were short), against the 56 at which D377 raises the limit; the Windows step read 34 min 2 s, 40 min 34 s and 45 min 28 s in the three runs of 2026-11-26 and 27, on the same tests but nine | Every full run, the gate and CI | plan risks 8, 12, 18; D343, D377 |
| Q1 1,862 ms of 2,000 in the pass that stands, about 26 minutes into it, and 1,098 ms in the same build alone half an hour before, the cause not looked for; 3,023 ms in the pass that failed, on the dock (the next row); 1,626 ms on 2026-11-27, after about an hour without input, and 1,912 ms and 1,938 ms in that month's two passes that did not count, after rests of 14 and 9 minutes straight after a default run (1,827 ms at 7b's gate, 1,400 ms at 7a's); the pass starts the app from Git Bash, whose `PATH` finds `ucrt64\bin\git.exe`, where a user's desktop finds `cmd\git.exe`, Git for Windows' launcher, which costs a process more per git call (S19-22 kept the test host's `PATH` in 8a) | A hot or busy laptop fails a gate by itself | plan risk 10 |
| On its dock, with two external monitors and its own screen off, the laptop's processor does not go above its base speed: with one busy thread the fastest core at 91 to 108 % of its nominal speed, against 185 to 197 % off the dock on its own charger, and Q1 alone at 2,542 to 4,781 ms against 1,098 and 1,400 ms. A restart did not change it; why the dock does it is not known. Windows' counter `% Performance Limit` (89 in both states) and event 37 of its system log (every day since 2026-11-11) do not tell the two apart. That the two watchdog stops of the last round's default run came from it is likely and not tested | A gate on the dock fails by itself. A gate's passes, the real-window pass and the performance series run off the dock, after the one-thread reading (Running the visual gate, step 1) | rulings 139 to 141, 143 and 144; plan risk 10 |
| GitLab's fake lacks a member that GitLab's answers now have: `lock_version`, in a created merge request's read and in the answer to a create (the live command of 2027-01-01) | Low: the app ignores members it does not know, and every live test passed; the fake is code, so it was left past the Gate commit | For the next phase, "Reuse"; ruling 144 |
| Leftovers at the close (2027-01-01): 59 local branches by `git branch --list 'wip/*' 'backup/*'`, never pushed, and no worktree but the main checkout once the lead has removed `C:/vc-wt/p8a-docs`, where this round's docs were written on `wip/p8a-docs-gate2`. Nine are merged nowhere: six of 8a's prototypes, probe builds and scratch merges, `wip/p8a-spike-focus`, `wip/p8a-spike-announce`, `wip/p8a-spike-start`, `wip/p8a-start-try`, `wip/p8a-spike-listen` and `wip/p8a-spike-start-focus`, and three older ones, `wip/p7b-palette-growth` and the two `backup/*`; each is described below. On 2027-01-01 the lead removed the worktrees `C:/vc-wt/p8a-cold`, `p8a-focus`, `p8a-spike-listen`, `p8a-spike-start`, `p8a-start-try` and `p8a-q1-base` (`750eb33`'s build for Q1's takes, ruling 141), each clean and its fsmonitor daemon stopped through git first, and the proof builders' scratch harness `C:/vc-wt/scratch/atfront-proof`, whose source and outputs are kept in `D:/Projects/Personal/phase8-work/gate/atfront-proof/`. How the branches came, by date, each worktree named here gone since. On 2026-11-27: 42 local `wip/p8a-*` branches, each merged into the phase's branch, never pushed: `about` `120df7e`, `after-browse` `e2aa0e9`, `after-frames` `e742475`, `after-hide` `8af7590`, `after-order` `1382040`, `after-speech` `7010e55`, `ci-sweep05` `996b9fc`, `ci-underline` `8f50a34`, `close-docs` `13d36a6`, `colours` `a1a4064`, `copy-walk` `4fe7bd3`, `dimmed` `315b902`, `docs` `5c7e215`, `docs-34` `affbd6f`, `docs-56` `47fd7ed`, `docs-after` `519fb10`, `docs-fixes` `bc14009`, `fetch-hold` `e305acc`, `firstrun` `1daecda`, `fix-firstrun` `a733f68`, `fix-focus` `947f24a`, `fix-git` `23dd655`, `fix-harness` `8be5582`, `fix-instance` `8f793ce`, `fix-speech` `83e36f6`, `floor` `3e6f89e`, `guide` `bc24568`, `hold` `f019688`, `hold-notes` `fdf7414`, `icon` `a8f1dfb`, `keyboard` `87adae7`, `linkframe` `5177cec`, `path-wrap` `6fa567f` (the gate's fix of the app, merged at `ee3cdc4`), `perf` `62e031c`, `realwindow` `902288e`, `restore` `aa83146`, `rows-scroll` `a9a7847`, `rw-handles` `418ab68`, `single` `894829a`, `temp-cleaner` `d576558`, `uia` `eab8dc6`, `uia-poll` `df263aa` (the gate's fix of the harness, merged at `750eb33`); the gate's two fixes' worktrees, `D:/Projects/Personal/phase8-work/gate/fix/p8a-path-wrap` and `p8a-uia-poll`, were removed by the lead on 2026-11-27, and their branches `wip/p8a-path-wrap` and `wip/p8a-uia-poll` stay, merged (D396): that day `git worktree list` showed the main checkout alone, and `git branch --list 'wip/*' 'backup/*'` 45 branches, the 42 `wip/p8a-*` ones and the three below; and, unmerged, `wip/p7b-palette-growth` at `c90b862` (7b's refuted fix, plan risk 46), `backup/phase-before-split` at `d3a5780` and `backup/p7b-accounts-before-split` at `bf6383c` (WP-A's commits from before the token-shaped literals were split, never to be pushed). `D:/Projects/Personal/vc-wt/` was empty. Since the fix (2026-11-29 to 2026-12-01), four local branches, never merged and never pushed, stay, since records the decisions cite were made on them (D396): the two throwaway prototypes of D474's mechanisms, `wip/p8a-spike-focus` at `255a9d5` (the row's focus) and `wip/p8a-spike-announce` at `2f819f9` (the notifications), on which the cold listener's runs that D474 and design 15 cite were made, their worktrees removed; `wip/p8a-spike-start` at `59b4640`, the instrumented build of the cold start's spike and of the front's measurement (behind `VISUALCOMMIT_SPEECH_SPIKE`; design 15.8.1 and 15.9.1, D486 and D487), in the worktree `C:/vc-wt/p8a-spike-start`; and `wip/p8a-start-try` at `a1007d6`, the lead's scratch merge of `start`'s two builds for their real runs before the merge (rulings 124 to 126), in `C:/vc-wt/p8a-start-try`. The fix's package branches (`wip/p8a-narrator`, `wip/p8a-contract`, `wip/p8a-rows`, `wip/p8a-speech`, `wip/p8a-proof`, `wip/p8a-resolver-focus`, `wip/p8a-start-texts`, `wip/p8a-start-proof`), each merged, are no longer among the local branches. As read on 2026-12-01 at `99a6eb3`: `git branch --list 'wip/*' 'backup/*'` showed 49 branches (the 42 merged `wip/p8a-*` ones above, the fix's four and the three unmerged older ones), and `git worktree list` the main checkout and the two worktrees on C:. The listener's run on `750eb33`'s code is kept outside the repo at `D:/Projects/Personal/phase8-work/gate/narrator/runs/base-run.txt`, and the fix's records beside it in `D:/Projects/Personal/phase8-work/gate/narrator/`. Since then, on 2026-12-06 (read at `140d794`): `wip/p8a-spike-listen` at `68ad3ca`, ruling 129's probe build of numbered notifications (behind `VISUALCOMMIT_SPIKE_PROBES`), never merged, in `C:/vc-wt/p8a-spike-listen`; D490's package branches `wip/p8a-focus` at `27c4d3e` (the packages `focus` and `retire`, merged at `bcc4a40`) and `wip/p8a-cold` at `7b35a00` (merged at `1e13baf`), the latter in its worktree `C:/vc-wt/p8a-cold`; `wip/p8a-spike-start-focus` at `ce7f144`, the probe build of design 15.13.6, made from `140d794` (`7607ee5` with three variants, `VISUALCOMMIT_SPIKE_START=front-event`, `at-front` or `late:<ms>`; then `ce7f144`, which adds a fourth, `front-refocus`, and writes the probe's lines under `speech: spike start: `, so that the cold listener copies them), never to be merged, checked out in `C:/vc-wt/p8a-focus`, the worktree D490's package `focus` was built in; and `wip/p8a-docs-d490`, D490's docs, in `C:/vc-wt/p8a-docs`, merged as `d1e31c0` on 2026-12-06. Then `git branch --list 'wip/*' 'backup/*'` showed 54 branches (the 49 of 2026-12-01 and those five), and `git worktree list` the main checkout and six worktrees on C: (`p8a-cold`, `p8a-docs`, `p8a-focus`, `p8a-spike-listen`, `p8a-spike-start` and `p8a-start-try`). Since then, on 2026-12-07 (read at `e6b3ed0`): D492's package branches `wip/p8a-atfront` at `e82ab64` (the product, merged at `109ce4c`), checked out in `C:/vc-wt/p8a-cold`, where D490's `wip/p8a-cold` had been (that branch stays, merged, with no worktree), and `wip/p8a-atfront-proof` at `6635d84` (the proof, merged at `3d318ee`), built in `C:/vc-wt/p8a-docs`, which then held `wip/p8a-docs-d492`, D492's docs; `wip/p8a-docs-d490` stays, merged at `d1e31c0`, with no worktree; `wip/p8a-spike-start-focus` stayed in `C:/vc-wt/p8a-focus`, never merged, and its start files (`narrator-start-probe-a.cmd`, `narrator-start-probe-b.cmd` and `narrator-start-probe-c.cmd` in `D:/Projects/Personal/phase8-work/gate/hand/narrator/`) are not used any more (ruling 134); and, outside any repository, the proof builders' scratch harness `C:/vc-wt/scratch/atfront-proof/`, a project that compiles copies of `ColdHearing.cs` and `ColdListenerRuleTests.cs` (its `refresh.sh` copies them again from `C:/vc-wt/p8a-docs`), made because no agent runs the real-window project (ruling 136). Then `git branch --list 'wip/*' 'backup/*'` showed 57 branches (the 54 of 2026-12-06, `wip/p8a-atfront`, `wip/p8a-atfront-proof` and `wip/p8a-docs-d492`), and `git worktree list` the main checkout and six worktrees on C: (`p8a-cold` on `wip/p8a-atfront`, `p8a-docs` on `wip/p8a-docs-d492`, `p8a-focus`, `p8a-spike-listen`, `p8a-spike-start` and `p8a-start-try`). Since then the docs of the fifth listen, `wip/p8a-docs-listen5` at `232de76`, merged at `e98cd9f` (58 branches), and `wip/p8a-docs-gate2`, this round's docs (59). | Clutter; CLAUDE.md's step 1 leaves every `wip/` and `backup/` branch out (D396), and whether they go is the owner's | For the next phase, "Do first" |
| Working folders outside the repo. Needed later: `D:/Projects/Personal/phase8-work/research/` (plan.md's "Phase 8b" cites its briefs), `tools/mdbook-0.5.4/` (CLAUDE.md's row for a local build of the guide), `wave4/restore/series2/run_series2.sh` (CLAUDE.md's row for the alternated series; it expects its two builds' worktrees at `D:/Projects/Personal/vc-wt/p8a-restore-base` and `p8a-restore`, which are removed, so make them again or change its `BASE` and `FIX`) and `gate/` (8a's gate; `gate/round-68e13d1/` holds the references of 8b's gate, and `gate/set-live-tokens.ps1` is the owner's script for the three live tokens). History once 8a is accepted: the waves' folders, `wp0/`, `ci/`, `icon/` (the drafts; the owner's choice is kept in `docs/brand/icon/`), `references/`, `baseline/`, `design/` and `research2/`, and `D:/Projects/Personal/phase7b-work/` (about 6 GB) and `phase7a-work/` (1.2 GB). But `phase7b-work/`'s `research/scratch-g3-git/` and `verify/git243/` hold the gits kept for runs with another git first on `PATH` (Environment, the 7b handoff's): they are needed while such a run may come, or are moved first | Disk: D: had 3.3 GB free on 2026-11-27 after the counted round; what goes is the owner's word | Waiting on the owner |
| Phase 7b's known issues still stand, but for the `.slnx` comment (fixed in `e04762b`) and phase 2's commit boxes (K7, D392); a netrc entry still answers a bound call first on git 2.34 to 2.45, and the Accounts section now says so (F14); risks 39, 40 and 43 the owner left recorded (D413). Risk 43's macOS case: CI's macOS git is Homebrew's 2.56.1, whose `git-url-user.txt` reads Kept in runs 45917903492, 45965143178 and 46007767846; risk 43's last column names a 2.56.1 in Homebrew as what retires that case, and the risk stays as the owner left it (D413) | As there | [phase 7b's handoff](phase-7b.md) |

## Things that cost time

- **A route proven by a harness that read the tree before it listened** (D460, D474; rulings 117 to
  120). Launch 13 and part U's scripted checks read the graph's row before they listened for its
  event, so the live region that D435 and D455 chose passed the gate of 2026-11-27; but Avalonia's
  Windows bridge passes a peer's events on only through a node a client has reached, Narrator does
  not reach the row below the focused list, and the owner's first listen, after the gate, heard no
  row. The doubt had been named before the build (design 9.9 item 1) and left to that listen (D460).
  It cost a new decision, design 15 and the fix's code, four more listens of the owner's and the
  gate's passes again, the last of them on 2027-01-01. The lesson: a check of what a screen reader
  hears listens as a client that never reads below what it is handed, as the cold listener does, and
  runs before the gate.
- **The route at the resolver's close** (D485; ruling 122). The first real run of phase 8a's part
  after proof's merge failed launch 13 at the resolver's close: the focus was right, and its event
  reached no client, by a defect of Avalonia's older than the rows. A first repair in the graph's
  peer alone passed its facts, and a fresh review found that it dropped the hidden siblings' links
  in turn, so that a resolver opened a second time would have been the silent one; the repair was
  made general in a second round and its handler guarded in a third, before the merge.
- **The start texts** (D486 to D488; rulings 123 to 126). `Cold_first_run` lost the first-run
  screen's title and body in two of its four runs on the fix. A spike of nineteen launches, three
  readers and a skeptic, then a design attacked by a skeptic and a reviewer, and two builds over
  several rounds, came first. The first real runs of the two builds together then found that D475's
  release at the front had never worked for a window started behind another, since every earlier
  start of the fact had come to the front by itself (D487); and the next found the lead's own ruling
  on design 15.8.10's 10.2 wrong in the first start that met the race (D488). Each was measured,
  designed, built tests first, reviewed and run in the real window again, on 2026-11-30 and
  2026-12-01. On 2026-12-06 the owner's second and third listens showed what none of it could:
  Narrator spoke neither start text at a start, though a client had taken both, and it speaks no
  notification in a window's first seconds in front; D490 retired the start texts' rules for the
  focus the same day (rulings 129 to 131). That evening the fourth listen heard the start focus
  narrated behind another window, which took D492's design, two packages with their reviews and the
  lead's runs through the night (rulings 134 to 137).
- **The gate's two rounds of November** (rulings 115 and 116): three default runs and three
  real-window passes, about 7 h 45 min of the laptop in runs, for the one of each that stands. The
  first round's first default run lost two projects to the hang watchdog with no assertion failed,
  while other work of the lead's ran beside it (Running the visual gate), and was run again alone:
  almost four hours for one counted run. Ruling 23 kept agents that run a process away from a heavy
  run; read-only agents, inspectors, a download and a browser ran beside it. Since ruling 115
  nothing runs beside a counted run: no agent, not even a read-only one, no browser, no download.
  The round it began then fell to the app's fault in the first-run path (D472), so the default run
  and the pass were run again; and the first pass of 2026-11-27 failed in the harness, on one look
  of UI Automation that met the Remotes dialog while it built its rows again, in a check that had
  passed in every pass before (D473). Its fix took a package of a builder, two readers and a fixer,
  and the lead's three runs of `WaitForRuleTests`, before the pass ran again.
- **The laptop on its dock** (rulings 139 to 144). The gate's last round took from 2026-12-30 to
  2027-01-01: two default runs of more than two and a half hours each stopped by the hang watchdog
  with no assertion failed, a third of 3 h 45 min, and a real-window pass of over an hour that
  failed on Q1 alone. The lead measured heat, memory, the commit limit and the counters, and asked
  for a restart, before the dock was taken away as the one known difference from 2026-11-27. Two
  readings misled: `% Performance Limit` and event 37, which say the same off the dock. The
  one-thread reading (Running the visual gate, step 1) says it in 15 seconds: take it first.
- **The held fetch that showed no percentage** (D470; rulings 109 and 113). CI's Windows job failed
  twice on it (run 45586070342 in `RemoteOperationTests`, run 45871534398 in phase 3's check 17; 2
  of the 29 Windows jobs counted on 2026-11-26, both on runner image 20261116.315.1 with git
  2.56.1.windows.1) and the laptop once (wave 2's lagged run), each passing when run again. Ruling
  109 first left it for the Backlog; the second failure brought two packages before the gate
  (`4370039`, `72993a7`) and a commit of comments (`2a52897`). The probe found that Git for Windows
  2.56 writes a progress line of odd length in two writes, its last byte apart (600 of 600 runs),
  and that once in 510 fetches the server's hold ended between them. The lead's first guesses, git
  writing character by character and a busier machine failing more often, were refuted or not borne
  out. A wait now says whether the hold began and what the server sent: read that first.
- **Measures taken under a busy processor** (D461, D467). Adobe's Desktop Service used a full core
  from 2026-11-11 and was found only on 2026-11-24, so every measure of the phase before that day
  (the three "before" series of 2026-11-22, the first alternated series, Q1 in the real-window runs)
  was taken under it; the restore order's proof was taken again on a quieter laptop, and the two
  series' times are not to be compared. The "before" series also met a Release build within two
  minutes (the build is stamped with the commit, so a commit after a build makes the command build
  again) and an idle-triggered task (D457 (1)); four of the first alternated series' nine pairs met
  tasks the scheduler had not shown as due. Look for a busy process, and read the scheduler before
  and after every measured run.
- **The temp folder's cleaner** (D468; rulings 107 to 111). With C: at 1.3 % free, Storage Sense
  removed empty folders under `%TEMP%` three times in about eighteen hours (2026-11-24 15:05,
  2026-11-25 03:21:43 and 09:31:22), and a git folder whose refs are all packed is then no
  repository. It failed phase 1's checks 13 and 14 in step 19's first whole run and three of 7b's
  checks in its second; two packages and a third whole run followed, and the owner freed C:. A probe
  of the lead's logged the strikes
  (`D:/Projects/Personal/phase8-work/wave4/temp-cleaner-probe.log`). Look at the disks before a
  heavy run.
- **A search of the desktop through UI Automation** (rulings 105 and 106). After §12's merge launch
  6 failed in about two runs of five, on the package's own commit too: a search of the desktop's
  children by process id asks every program on the desktop, and a slow one held it for up to 18.9 s.
  The lead's first two readings were wrong; a trace and the two commits compared found it. The
  harness finds every window by its handle since `14789f7`. The session's permissions refused
  `dotnet tool install dotnet-stack`, and nothing was done around the refusal.
- **The row list** (design 1.17). A first fix of a click CI's Windows job lost (`48f403c`, merged at
  `809b77f`) told the view only of the rows that show something new, and Avalonia's virtualizing
  panel takes a replace of the top row in view as a slot of no height, so scrolled lists ended short
  or jumped to their top. A review and five rounds reached the rule that stands (`bad98b1`); with
  its pictures and the checks of its docs it cost about 7.9M tokens.
- **CI found what the laptop did not** (the CI section of status.md on the phase's branch): Ctrl+C
  is not the copy key on macOS (run 44969394972); a pixel rule of the underline that was wrong on
  macOS, and a click the app lost on Windows (45019059991); .NET gives the mode asked for to the
  last folder alone, which the guard's test had read otherwise, in the five jobs off Windows at its
  first run anywhere (45421164866, D464 (4)); macOS reaches the temporary folder through `/var` for
  `/private/var` (45515065583, ruling 104); a race of the fetch hold's script in a container
  (44969394972, `eba3717`). Ubuntu's slow package servers once cancelled both containers at their 25
  minutes and made the floor's set-up take 19 min 3 s (44479788558): such jobs are run again (ruling
  74).
- **Agents beside a heavy run**: the baseline of 2026-11-18 ran beside up to 13 Opus agents that
  only read files and the web; the hang watchdog stopped `VisualCommit.App.Tests` 2,478 s in, and
  the project passed alone (33 min 35 s).
- **A window behind the test host**: Windows keeps a process the test host starts behind the
  foreground window, so in §12's runs the app's window was not in front when a launch began, at
  launches 3 and 6 in the first runs and at launch 3 and the notice's launches in the second; one
  click on its title bar brought it forward each time (status.md's Notes on §12's first and second
  runs; the report's real-window texts).
- **Two faults of the lead's own agents at the gate** (ruling 115, told to the owner). The builder
  of the session for the checks by hand started the app on the owner's desktop by mistake
  (2026-11-27, 00:06:49, two windows on throwaway data folders for about 35 s): its dry run of the
  start files was to cut the start line with `sed`, but the pattern ended in a carriage return,
  which Git Bash's `sed` had already taken away. It closed both windows and removed what they wrote.
  The fix's two readers ran their experiments in one worktree at the same time, so that one found
  the other's unfinished probe. A reader that changes files to prove a test gets a worktree of its
  own, or the readers run one after the other.
- **The cost in tokens** (the records' figures): the two workflows before the questions about 4.4M;
  the design's research 2.96M; the design, its review and its fixes 13.8M; WP0 and wave 1 about
  14.6M; wave 2 about 17.6M and 1.69M for its new pictures; wave 3 with its close about 27.3M, where
  15 to 18M were expected, because its close found three faults and each was fixed and checked
  independently; wave 4 35.5M before the review's fix run, and the fix run with step 19's runs after
  it at least 30M more by the figures recorded (several record none). One night's workflows took
  about eleven hours of the clock for an hour or two of work, the agents standing still, by the look
  of it on the plan's usage limit.

## For the next phase

Reuse:

- **What the release ships**:
  - `visualcommit-askpass` is the prompt and credential helper of all three providers (risk 14):
    `AskPassLocator` looks for it next to `VisualCommit.Git`'s assembly, or in the app's base folder
    when the assembly has no location (single-file). No code under `src/` sets `DOTNET_ROOT`, so in
    a self-contained package the framework-dependent helper does not start on a machine without .NET
    10 (plan.md's phase 8b item). Since 8a a missing helper is a first-run state (F11), "Part of
    VisualCommit is missing".
  - The build's trim (`Directory.Build.targets`, D239): on Windows a build without a
    `RuntimeIdentifier` keeps only the machine's platform's native libraries, so a portable
    `dotnet publish` (no `-r`) needs `-p:VisualCommitAllRuntimes=true`, or it carries win-x64's
    alone; a `dotnet publish -r <rid>` loses only the native `.pdb` files, which
    `-p:VisualCommitNativeSymbols=true` copies again.
  - The icon (D428 to D430, D447): the masters `assets/brand/icon.svg`, `icon-small.svg` and
    `icon-macos.svg`; `tools/VisualCommit.IconBuilder` writes the `.ico` (the App's
    `ApplicationIcon`, `src/VisualCommit.App/Assets/Icon/VisualCommit.ico`) and the app's two PNGs,
    Linux's eight PNGs of 16 to 512 (`assets/brand/generated/png/`, with `icon.svg` as the scalable
    icon), the `.iconset`, `assets/brand/generated/VisualCommit.icns` for the macOS bundle, and
    `manifest.json`. It runs by hand when a master changes; `IconFilesTests` checks formats, sizes
    and the masters' hashes, never pixels (D430).
  - The notices (R6; D431, D433): `THIRD-PARTY-NOTICES.md` and the four vendor files in `notices/`
    cover what the build output ships; the .NET runtime's notices and the installers' are 8b's
    (ruling 15): a self-contained package ships the runtime, which no test reads yet. The app embeds
    `LICENSE`, the notices file and `notices/`, so they are code in CLAUDE.md's acceptance diff and
    start CI runs (`ci.yml`'s `paths`, D433).
  - The version: `Directory.Build.props`' `Version` is 0.1.0, and the build stamps the commit into
    `ProductVersion` (`0.1.0+<commit>`), which About shows as `0.1.0 (<short commit>)` (ruling 59);
    the version scheme from a tag is one of 8b's questions.
  - One instance per data folder (D421, D464): `Program.Main` takes `instance.lock` before Avalonia
    starts; an updater's start-up hook goes before the guard (the comment at `Program.cs` line 15);
    a second key by install folder and the macOS limits are 8b's (ruling 67). The data folder holds
    `instance.lock`, `instance.json` and, when set, `settings.json`'s `gitExecutable`, for 8b's
    question of what an uninstall removes.
  - Git (D405, D406, D420): no git is bundled; the minimum is 2.34.1, tested by CI's floor job, and
    is looked at again in May 2027, when Ubuntu 22.04's standard support ends. A missing or too-old
    git gets the first-run screen: winget on Windows where it exists, started by its full path
    (D449, D453), the Command Line Tools on macOS, run on no Mac yet, the distribution's package on
    Linux.
  - The guide (D408, D439, D451): its site deploys to GitHub Pages from `master` alone once Pages'
    source is set (ruling 64); until the first deploy the app's links to
    `https://rahimpasha.github.io/VisualCommit/` answer "not found" (design 11.9). `install.md` says
    the installers come with the public beta and that the app is built from source until then; 8b
    rewrites it and its "What an uninstall leaves" with its packages, and `AppLinksTests` holds the
    pages and anchors the app links to. After a gate commit `docs/guide/**` stays docs, checked by
    the guide's workflow, which the lead reads and records beside CI's (D451).
  - The screen reader's route (D474, D475, D485, D487, D489, D490, D492): on Windows 10 1709 and
    later the app announces what takes no focus by UI Automation notifications from a sender of its
    own, a hidden, disabled child window of the class `VisualCommitSpeech`, one for each of the
    app's windows (a popup's root gets none), made with the raiser when the window's backend is
    made, raising only while the window is in front, and destroyed with its backend or its parent
    (`src/VisualCommit.App/Accessibility/Win32/`); the raiser also hooks the window's procedure for
    `WM_NCACTIVATE` (D487), and every text is raised once: at a start the first-run screen's first
    button takes the keyboard focus, on Windows only once its window is in front (D492: the root of
    Windows' foreground window is the window, by `UiaInterop.IsForegroundRoot`, the raiser's own
    test of the front), and the screen's message is the name of its group, so nothing of it is
    announced (D490, which retired D486's and D488's repeats on 2026-12-06). It is source-generated
    COM and `LibraryImport`, so a published or signed build keeps `AllowUnsafeBlocks` in the app's
    project and adds no `DisableRuntimeMarshalling`; 8a has no IL trimming or native compilation,
    and whether the generated COM survives them is untried (design 15.3.5).
    `VISUALCOMMIT_SPEECH=off` turns the notifications off, and the polite live regions speak as on
    macOS and Linux; the test harness removes the variable. The route rests on Avalonia 12.1.3's
    code: `AvaloniaPinTests` fails on every CI job when Avalonia moves, and its message lists what
    to read again at the new tag (plan.md's risks 9, 22 and 53). The app also mends Avalonia's
    broken routes at every focus (`AutomationRoute`, D485): at an upgrade, turn its handler and the
    graph peer's mend off and run `ResolverFocusReturnTests`' G1 and H and `AutomationRouteTests`'
    R1, to see whether the defect remains; with the repair they pass either way.
  - The cold listener (`Phase8aColdListener`, D477) runs in every real-window pass, so every later
    pass runs its eleven facts too (twelve until D490); it writes to
    `artifacts/visual/phase-8a-cold/real-window/`, and its first-run facts decide who has the front
    at their start (`RealApp.Front.cs`), hold the start focus (D490) and judge the app's front lines
    (D492).
- **The performance series** (`Phase8aPerformance`, opt-in through `VISUALCOMMIT_PERF_RUNS`; D436,
  D457, D458): each counted run is held to M2 9,500 ms, M3 8,900 ms, M4 370 MB after the load and
  440 MB at the peak, M5 4,600 ms, M6 8,800 ms and M7 630 ms. Take a series as CLAUDE.md's row says
  (the Release build on the very commit at least ten minutes before, nothing committed between, the
  scheduler read before and after, no process holding a core, no agent at work), with the laptop off
  its dock and the one-thread reading taken first (Running the visual gate, step 1; 8a's series were
  taken before that rule); its numbers are the laptop's of that hour (D467). 8a measured the
  JIT-compiled Release build: what a start costs in a build compiled ahead of time (ReadyToRun) is a
  point for 8b's published build.
- **GitLab's fake and `lock_version`**: since the live command of 2027-01-01 GitLab's answers to the
  read of a created merge request and to a create have a member `lock_version` that GitLab's fake
  does not send (ruling 144). It was left past 8a's Gate commit because the fake is code. 8b brings
  it into the fake with its first run of the live command, the one before its gate's pictures
  (D335), or earlier if 8b touches the fake.
- **The regression against the installed build** (plan.md's phase 8b): the real-window harness
  starts the app that its csproj's `AppExecutable` names,
  `$(RepoRoot)src\VisualCommit.App\bin\$(Configuration)\net10.0\VisualCommit.exe`, fixed at build
  time, so a pass against the installed app needs that path, or a second one beside it. The pass
  starts the app from Git Bash, whose `PATH` finds git itself, not the launcher a user's desktop
  finds (S19-22, risk 10).
- **The checks by hand**: plan.md's phase 8b items from phases 3, 6, 7a and 7b (risk 41), 8a's lines
  for the Mac checklist (Result, "Not delivered"), and the macOS checklists of the phase 0 to 7b
  reports, 78 steps.
- **A first focus for every start** (design 15.13.8, limit 6): every start but the first-run
  screen's, a repository's and the welcome page's among them, still begins with the keyboard focus
  on nothing, so a reader reads the window's first element and the keyboard needs F6 to reach a
  region. D490 gave a first focus to the first-run screen alone; one for every start, given as the
  first-run screen's is since D492 only once its window is in front, would change step 1 of the
  Narrator walk-through, U4 and the cold listener's facts with git, and is noted for phase 8b.
- **The single-instance notice's focus behind another window** (design 15.14.8's limit 11; 13.1's
  ruling 135 (5)): the notice (D448) gives "Try again" the focus as it opens
  (`InstanceNoticeWindow`'s `Opened`, at Loaded), whether or not its window is in front: the same
  kind of finding as the fourth listen's start behind, outside D492, which mended the first-run
  screen alone. The notice is a window its user has just started and is in front in the ordinary
  case, so 8a leaves it as it is; it is recorded for phase 8b's start.
- **The default font family's name** (D491; risk 54): SkiaSharp 3.119.4 can hand Avalonia a wrong
  default family name, once in millions of reads, and a font manager that holds one throws at the
  first text in the default family; CI met it once on macOS (the run of `140d794`), and the app
  reads the name once per start. Settle it with 8b's dependency questions: Avalonia 12.2 with
  SkiaSharp 4.x (the icon tool's Svg.Skia moves with it), or a builder step shared by `Program.cs`
  and `HeadlessTestApp` that passes a checked name as `FontManagerOptions.DefaultFamilyName`. Until
  then a job that fails so is run again and both attempts are recorded; a second failure brings the
  builder step forward.
- **Naming**, as 8a's design 0.3 named 8a's: `8b` in the docs (`docs/phase-8b-design.md`,
  `docs/test-reports/phase-8b.md`, `docs/test-reports/phase-8b-pictures.sha256`,
  `docs/handoffs/phase-8b.md`) and the folders
  (`artifacts/visual/phase-8b/{scripted,real-window,timings}`); if the phase adds a walk-through,
  the project and namespace `tests/VisualCommit.VisualTests.Phase8b`, the classes `Phase8bChecks`
  and `Phase8bChecks<Part>`, `Phase8bExpectations.Phase = "8b"` (a `string`), an `8b)` case before
  `8a)` in `scripts/time-scripted-check.sh` with its default moved to `8b` in the commit that
  creates the project; in the real window `Phase8bRealWindowPass.cs` with `.<Part>.cs`,
  `RealApp.Phase8b.cs` and the csproj link
  `..\VisualCommit.VisualTests.Phase8b*\Phase8bExpectations*.cs` as
  `Phase8b\%(Filename)%(Extension)`; parts avoid C, O, Q, R and T (D230); branches `wip/p8b-<key>`
  from `phase/8b-packaging-beta`, worktrees `D:/Projects/Personal/vc-wt/p8b-<key>` on the Windows
  machine (where a cloud session puts its worktrees is for 8b's design to name). Ports 47391 to
  47399 are taken or reserved, and 8a added none: a new one takes 47400 or later, pinned in
  `AuthRemoteServerTests`, by a decision that amends D97 as D265 and D363 did. 8a's cold listener
  writes to a folder of its own, `artifacts/visual/phase-8a-cold/real-window/`
  (`Phase8aColdRun.Folder`), which only it empties, so that its run empties none of the phase's
  other folders.
- **The lagged list** (D262): 8b's design names its own, from 8a's (design 0.4's seven commands with
  `RestoreOrderShellTests` and design 15.6's `GraphRowFocusShellTests`, `GraphAreaHooksTests`,
  `DialogHostTests` and `StatusBarSpeechTests` in the App.Tests command; the fix's later packages,
  the route's repair and `start`, change nothing a watcher's delay can reach, ruling 123) and the
  classes 8b adds that start the app with real git.

Do first, on "Start phase 8b", in this order (CLAUDE.md's "Start of every session" and "start a
phase"; plan.md's Workflow):

1. The start-of-session steps. CLAUDE.md's step 4 names `architecture.md` and `decisions.md` whole
   (about 1.1 MB and 0.54 MB at 8a's close; 828 and 353 KB at 7b's merge; whether to read them by an
   index is the owner's, Waiting on the owner). What 8b needs of them: in `architecture.md`
   "Design", "Solution layout", "As built", "Start-up and composition", "Prompts and credentials",
   "Tokens and the keychains", "Settings, session, log and data folder", "Tests", "CI", "Package
   versions" and what it says of 8a's single-instance guard, icon, notices, guide and the screen
   readers' Windows sender; in `decisions.md` D82, D239, D255, D399 to D403, D405, D406, D420, D421,
   D428 to D433, D439, D451, D464, D474, D475 and D485 to D492, and any other by its number where a
   section cites it. Then plan.md's phase 8b and its risks 1, 6, 14, 34 and 41, with 8, 10, 12, 18,
   26, 27, 42, 46 and 48 to 53; the Known issues above and 7b's; CI's run on `master` after the
   merge. On the Windows machine push in the form CLAUDE.md's Commands give until the owner settles
   Git Credential Manager.
2. The week's share (D241): ask the owner how much of the plan's weekly allowance is left, before
   anything of the phase starts. The phase, and each of its stages after (the design, a part's
   checks, a wave of packages, the review, the gate), starts only when the share left covers it,
   and the Progress checklist records each answer.
3. The branch and the checklist, as CLAUDE.md's "start a phase", steps 1 to 3, say: 8a merged into
   `master`; `git switch -c phase/8b-packaging-beta --no-track origin/master`; `docs/status.md` set
   to "In progress" with its Progress checklist; commit and push (`git push -u origin
   phase/8b-packaging-beta`, on the Windows machine in the form of CLAUDE.md's Commands row "Push on
   the Windows machine"), so that a machine lost later loses nothing.
4. The questions to the owner, before the design (D243 asks the owner's rulings before drafting):
   plan.md's "Phase 8b" questions, each with the research's recommendation. Each question's
   recommendation and its source are in `docs/phase-8b-questions.md`, so that a session without the
   owner's disk has them. The files it cites are 13 of the 17 in
   `D:/Projects/Personal/phase8-work/research/`, outside the repository: `web-installers.md`,
   `web-macos.md`, `web-channels.md`, `web-winsign.md`, `web-git.md`, `repo-ship.md`,
   `repo-gate.md`, `repo-owed.md`, `repo-about.md` and `repo-critic.md`, and three skeptics' files,
   `web-verify-installers-channels.md`, `web-verify-winsign-macos.md` and `web-verify-git-brand.md`,
   whose corrections win over the briefs. With the questions comes the Windows route, a month before
   the first stable release if it is to be Azure Artifact Signing (D402). Each answer is recorded as
   a decision, from D493 on, the next free number at 8a's close (2027-01-01; the next ruling of 8a's
   design would be 145), on the phase's branch, and carried into plan.md. Before 8b's gate the three
   live tokens are made again (Risks to watch).
5. The leftovers in Known issues, on the Windows machine: `git worktree list` (the main checkout
   alone at 8a's close: the lead removed the last six of 8a's worktrees on 2027-01-01, and the docs'
   one, `C:/vc-wt/p8a-docs`, goes at the close; if it still shows, its branch `wip/p8a-docs-gate2`
   is merged and it can go); the merged `wip/p8a-*` branches, the fix's six unmerged ones
   (`wip/p8a-spike-focus`, `wip/p8a-spike-announce`, `wip/p8a-spike-start`, `wip/p8a-start-try`,
   `wip/p8a-spike-listen`, `wip/p8a-spike-start-focus`), `wip/p7b-palette-growth` and the two
   `backup/*` branches stay local or go, never pushed (D396); fsmonitor daemons; room on C: and D:.
   A baseline whole run only as D245 allows. In 8b's first code commit, `scripts/setup-linux.sh`'s
   header (Known issues), which is code and so was left past 8a's Gate commit.
6. The design: 8a's is the model for its structure, not for its size (section 0 with the naming in
   0.3, the lagged list in 0.4, the cost in 0.6 and the earlier pictures in 0.7; section 1's
   contracts; a brief per package). D243 asks about 150 to 200 KB for the design, its decisions in
   `decisions.md` alone, and D242 a brief of at most about 25 KB per package; 8a's was 305 KB as
   drafted, 356 KB after its review and 1,773,450 bytes at the Gate commit, with the fix's section
   15 and the rulings (Deviations from the plan). Estimate what the phase adds to the default run (1
   h 53 min 8 s for 8,936 tests on 2026-11-27, four projects at once; 9,192 tests at 8a's last
   round, in 3 h 45 min 1 s one at a time on the dock-slowed laptop) and to the real-window pass (44
   min 26 s for 294 tests), and how the regression against the installed build runs beside them,
   before writing the checks.

Open questions that 8b's design settles with the owner. The cold-read check of 2026-11-27 found no
answer to them in plan.md, and none is answered here:

- **What the regression against the installed build runs.** plan.md's phase 8b visual check is
  "every check from phases 0–8a re-run against the installed build". The scripted walk-through runs
  the app inside the test process, in Avalonia's headless mode, and only the real-window pass starts
  a built app: `RealApp` (`tests/VisualCommit.RealWindowTests/RealApp.cs`) starts the file that its
  csproj's `AppExecutable` metadata names, fixed at build time (Reuse, above). What that check runs
  on each platform, and what stands for it where no real-window pass runs (macOS, Linux), is open;
  plan.md's question on "the shape of the regression against the installed build" is where it is
  asked.
- **How the beta release is published before the acceptance.** "The beta release" is one of 8b's
  Delivers items, which CLAUDE.md's Rules ask to be proven by a test or a check like any other,
  while phase work reaches `master` only at the acceptance and every release waits for the owner's
  approval in GitHub (D400). From which commit, branch and tag the beta is built and published, and
  what of "receive an update" is proven before the merge, is open; plan.md asks "from which commit a
  public beta is built".
- **What a Linux cloud session can build and prove in 8b.** CLAUDE.md's "Sessions away from the
  Windows machine" was written for a phase whose Windows-only parts are the real-window pass and
  the live command. 8b's Delivers reach further: packages built and signed, macOS's notarised on
  GitHub's macOS runners with the owner's certificate (D403), a release that waits for the owner
  (D400), install, first run and update on Windows, the macOS checklist on a Mac and Linux by hand.
  Which of them a cloud session can build and prove, and what its "Blocked" hand-over then lists for
  the Windows session, a Mac and the owner, is open; so is what such a session compares its
  pictures with, since 8a's references are on the laptop's disk, drawn on Windows (Running the
  visual gate).

Risks to watch:

- The run time (risks 8, 12, 18): the default run grew from 1 h 31 min 48 s for 7,892 tests at 7b's
  gate to 1 h 53 min 8 s for 8,936 on 2026-11-27, and holds 9,192 since the fix (3 h 45 min 1 s at
  the last round, one project at a time on a slow laptop, so not to be compared); CI's macOS Test
  step reached 47 min 44 s and the Windows one 45 min 28 s until the gate, and 51 min 5 s and 46 min
  31 s on the fix's code (46599052016 and 46553082461), against the 56 at which D377 raises a limit
  (only at a merge before the counted round), and the Windows step spread from 34 min 2 s to 45 min
  28 s over three runs of nearly the same tests. The real-window pass gained the cold listener with
  the fix; its eleven facts took about 5 min 20 s within the pass of 2027-01-01, which took 44 min
  26 s for 294 tests (Build, run and test).
- Q1 (risk 10): 1,862 ms of 2,000 in the pass that stands, 138 ms under the limit, and 1,626 ms on
  2026-11-27; on the dock it fails (3,023 ms). Take the laptop off its dock and read one busy
  thread's speed (Running the visual gate, step 1), rest the laptop, read the scheduler and look for
  a busy process before the pass, and note what another program keeps in front, which decides how a
  real-window start meets the app (rulings 124 and 125).
- Disk (risk 27): D: had 3.3 GB free on 2026-11-27 after the counted round, and Storage Sense cleans
  `%TEMP%` while C: is low (D468).
- The real-window harness (D473): a wait condition that reaches `Find` or a LINQ `Single` still
  ends a check when the app rebuilds what it reads (Known issues).
- The palette flake (risk 46), which failed once on Windows in 8a; the held fetch (D470), whose
  messages now say whether the hold began.
- Risk 44, GitLab's rate limit against restored tabs, was left alone in 8a (ruling 2); the restore
  order opens the restored tabs at most four at once after the active one, not measured against the
  limit.
- Git's versions (risk 26): CI's Windows, macOS and `ubuntu-latest` jobs run 2.56.1, the containers
  2.43.0 and the floor's job 2.34.1; each job's `git-url-user.txt` says which kind of git it ran
  (risk 43).
- The screen reader's route (risk 53): Narrator first heard it in the owner's second listen, on
  2026-12-06; the third the same day led to D490's start focus, and the fourth, that evening, heard
  it as expected at a start in front and narrated behind another window at a start behind, which led
  to D492's start focus at the front; the fifth, on 2026-12-30 (ruling 138), heard the start behind
  as expected, nothing of VisualCommit while its window was behind and the screen's words as it came
  to the front; Known issues names what was open before the listens, the route's repair (D485), the
  start focus's limits (D490, D492) and the limits accepted, and plan.md's risk 53 what would reopen
  each. The fifth listen leaves a start in front unheard on D492's build, which the lead accepts and
  does not ask again (it stands on the fourth listen, on D490's build, and on the cold listener's
  starts in front, on `f8a8605` and in the gate's last round), and what Narrator+0 says on a button
  after a refusal without an answer, a question that is dropped, since nothing rests on it.
- The live tokens (risk 42): the owner made all three again on 2027-01-01, for 30 days (GitHub's
  answer says 2027-01-31). A gate runs the live command twice (D335), so 8b's gate, if it comes
  after that, needs all three made again first. 7a's design 14.6 and 7b's design 15.8 say what to
  choose at each service (GitHub's a fine-grained token for the private sandbox alone; Azure DevOps'
  for D352's organization alone; GitLab's a fine-grained one for the account's own projects). The
  owner runs the lead's script for them, `set-live-tokens.ps1` in
  `D:/Projects/Personal/phase8-work/gate/`, outside the repository (ruling 143): it opens each
  service's page, reads each token from the clipboard, checks its form, reads the sandbox repository
  once with it and saves it as the Windows user variable, printing no part of it. Without the script
  the owner enters each as a Windows user variable in Windows' Environment Variables dialog, never
  typed in a shell. A session whose VS Code started before that does not have them: restart VS Code,
  or give them to the command's own process as CLAUDE.md's "What to know" says. The lead checks the
  six variables only as 15.8 and CLAUDE.md say, printing no token.

## Waiting on the owner

- **Acceptance of phase 8a.** The whole gate passed on `d89af2ee`, the Gate commit, on 2027-01-01
  (State of the repo), after the owner's five listens (below). Not given yet: the phase's state is
  in `docs/status.md` on the phase's branch, and "Phase 8a accepted" adds the acceptance's date and
  the merge commit here. Of that file's "Waiting on the owner", the gate has closed what it asked of
  the owner for itself: its checks by hand, the takeovers of the desktop told first, the laptop off
  its dock and the three live tokens. Still waiting after the acceptance: GitHub Pages (below) until
  the guide's first deploy is read and the environment's branch rule settled, the live tokens for
  8b's gate, the lead's rulings and the decisions made without the owner to look over, how default
  runs are made and the two defects to report upstream (below), the questions for phase 8b, the
  click that carries the frame (ruling 107) and the machine's Storage Sense and working folders
  (below), beside the older items under "Still open from earlier" below.
- **The fifth Narrator listen**: answered on 2026-12-30, and nothing more is asked of the
  walk-through (D460, D492; design 15.14.5; rulings 137 and 138). The second listen, on the Release
  build of `c7a4509`, and the third, steps 20 to 21a on the build of `8a14f52` with two starts of a
  probe build, were made on 2026-12-06 (Result; rulings 128 to 130), and the fourth, on the Release
  build of `140d794`, that evening: steps 20, 20a and 21 as expected and 21a marked so, and step
  20b's start behind another window narrated while behind, which D492 mends (Result; ruling 134).
  The fifth was on the Release build of D492's merged code, `f8a8605`, which About shows as "0.1.0
  (f8a8605)", started by the owner's two start files (`narrator-walk-no-git.cmd` and
  `narrator-walk.cmd` in `D:/Projects/Personal/phase8-work/gate/hand/narrator/`, outside the repo);
  no Release build was made again before the listen, so that the page's build is the one heard. The
  owner's page (version `1796633029-b248`) asked, in about ten minutes: step 20, a start in front;
  step 20b, a start behind Explorer's window (the start file double-clicked, Explorer's title bar
  clicked at once, five seconds, then the app's button on the taskbar), nothing of VisualCommit
  expected while behind, and after the taskbar's button, by the focus, once, "VisualCommit, window",
  the group's message and "group", and "Install with winget…, button"; step 20c, new, Shift+Tab and
  then Tab after 20b, the group's message before the button; step 21a, two Tabs to "Choose
  git.exe…", Enter, `C:\Windows\System32\whoami.exe` chosen in the Open dialog, the refusal, then
  Narrator+0 written down; step 17 taken again whole (Settings, down to About, Enter, Narrator+W,
  Esc); and an optional speech recap. The owner took it from 16:13 local time and marked steps 20,
  20b, 20c, 21a and 17 each as expected, with no recap. The lead read the app's log of the sitting
  beside it. It holds one start without git, whose window opened 28.4 s after its process began and
  came up behind another: `Start focus front: the window is not in front; the start focus waits for
  its front.`, then `Start focus front: the window is in front after 17898 ms.`, then, 148 ms later,
  `Start focus: GitSetupWingetButton.`, with no other front line and no speech line of the screen.
  So the start behind is mended as heard. A start in front was not heard on this build; it stands on
  the fourth listen and on the cold listener's starts in front, on `f8a8605` and in the gate's last
  round, and the lead does not ask again, though the owner can take it at any time, one start with
  nothing touched. No program was chosen at step 21a, so no refusal was on the screen and Narrator+0
  after one has no answer; asked at three listens, the question is dropped, since nothing rests on
  it (the buttons keep their descriptions whatever the answer, D463 (3)). Step 17, taken on the
  sitting's second start, with git, closes the second listen's DIFFERENT, which was never described.
  The probe build `wip/p8a-spike-start-focus` and its three start files are not used again (ruling
  134). Whether a listen includes NVDA as well as Narrator, each started before the app (design
  15.8.10's 10.9), has no answer on record. Asked on 2026-11-29 and again on 2026-11-30 and not
  answered: whether the lead may run Narrator on the laptop before the owner listens; without it the
  owner's listens were the first hearing.
- **GitHub Pages** (D408, D451; ruling 64): at "Phase 8a accepted", before `master` is pushed, its
  source is set to "GitHub Actions", by the owner or by the lead through `gh api` at the owner's
  word. After the push the guide's run on `master` is read, and run again by `workflow_dispatch` if
  it ran before the setting; then `https://rahimpasha.github.io/VisualCommit/` is checked, and the
  `github-pages` environment's branch rule read: if it admits more than `master`, the owner's leave
  is asked to set it. That run is the first run ever of the workflow's Pages steps, which no run on
  a branch takes: `actions/upload-pages-artifact@v5` (the build job's step "Upload the site for
  GitHub Pages") and the deploy job's `actions/configure-pages@v6` and `actions/deploy-pages@v5`
  (its step "Deploy"). If it fails to deploy, the merge is already on `master` and the app's links
  to the guide answer "not found" until a deploy (design 11.9); the fix is a change to `guide.yml`
  committed on `master` outside a phase, at the owner's word, as CLAUDE.md's Rules say of a change
  to the project's tooling, and its runs are read and recorded in `docs/status.md` like any other.
  The docs-only commit that records `master`'s CI run (CLAUDE.md's "Phase N accepted") records the
  guide's run beside it, and also sets the report's "After the merge" row under "Checks by hand",
  this bullet, the Result table's "the live site after "Phase 8a accepted"", Reuse's line on the
  guide's links above, and plan.md's lines on GitHub Pages (phase 8a's Outcome, "Left to the
  owner").
- **The live tokens**: made again by the owner on 2027-01-01, for 30 days, with the lead's script
  (Risks to watch); nothing more is asked for 8a. Before 8b's gate the owner makes all three again,
  with an expiry that covers it.
- **How default runs are made** (ruling 140): on the slow laptop of 2026-12-30 the hang watchdog
  stopped a project with four projects at once and again with two, the second time in one of the
  long undo chains of `UndoStepTests` (the 7a handoff's Known issue), and the lead asked the owner
  to choose between a restarted laptop, fewer projects at once as the script's default and a limit
  of their own for the long chains. The dock being the likely cause, the lead now recommends nothing
  but the dock's rule (Running the visual gate, step 1), the script's four at once (D343) and every
  limit staying as they are; the choice is the owner's.
- **Two defects to report upstream**, if the owner wishes, since a report goes out under the owner's
  account: Avalonia's (12.1.3 drops a hidden peer's parent and looks for it only once, D485) and
  SkiaSharp's (3.119.4 can return a default family name read from freed memory, mended in 4.x alone,
  D491).
- **A click that carries the frame** (ruling 107): after a click on the banner's framed Continue a
  mouse user sees the focus frame round the commit list until the focus moves. Should a click never
  carry the frame along, which changes ruling 102?
- **The dimmed texts**: answered on 2026-11-26, "Keep, as exceptions" (D469). For the owner to know:
  the question showed a dimmed row at rest; a selected dimmed row reads lower, and so do the row's
  labels, whose fill fades with their text (a branch's name on its lane's colour 1.26 to 1.51:1 in
  dark, 1.18 to 1.32:1 in light). The lead took both as part of the look kept; the labels' pins
  stand in a fact of their own, dropped at the owner's word.
- **Decisions made during 8a without the owner**, which the owner may overturn: the lead's 144
  rulings (design 13.1), above all those a decision amends, and, the newest, 128 to 144 with D489 to
  D492; the design's D416 to D446 and its review's D447 to D452; D454 to D459, D461 to D468, D470 to
  D473 and D474 to D492, among them D459 (the notice's comparison at 5 %, amending D33 for it), D461
  and D467 (the restore order's proof taken again), D462 to D466 (the review before the gate), D472
  (the gate's fix of the app, extending D227), D473 (the gate's fix of the real-window harness's
  wait), D474 (the screen reader's route after the owner's first listen, which replaces the live
  region of D435, D445, D450 and D455 as the route and changes ruling 35), D485 (the route to the
  window mended at every focus), D486 to D488 (the first-run screen's start texts said again until
  they reach a client, which rewrites D484, and the release at the front; D486 and D488 retired by
  D490), D489 (an outcome that leaves the words as they were said again, after the owner's second
  listen), D490 (at a start the first-run screen's first button takes the focus and the screen is a
  group named by its message, amending D450, D474 (2), D476 and D477; the route is the lead's by
  D435 and D460, ruling 130), D491 (a font failure met once in CI, recorded and watched, no code
  changed for it in 8a) and D492 (the first-run screen's start focus given only once its window is
  in front, after the owner's fourth listen, amending D490 (1) and D477's start kept behind; rulings
  134 and 135). The owner's own in 8a are D397 to D415 (D399's names and branches the lead's), D453,
  D460 and D469. The owner may also overrule D457's two Backlog rows (the reload after a commit or a
  fetch; Pull's settings reads, which a rested median of about 600 ms, or the owner, reopens).
- **For phase 8b, before its design** (plan.md's "Phase 8b", each with the research's
  recommendation): the installers per platform; the macOS token store (risk 34); the platforms,
  architectures and oldest systems; the version scheme; what proves "receive an update" and when the
  beta becomes 1.0; from which commit a public beta is built; the shape of the regression against
  the installed build; whether the opt-in install checks may install a test-labelled package in the
  owner's own Windows profile; what an uninstall removes; the channels for bug and security reports;
  and when a Mac is at hand for the macOS checklists. With them the Windows route, a month before
  the first stable release if it is to be Azure Artifact Signing, and the publisher name it shows
  (D402). Each question's recommendation is in `docs/phase-8b-questions.md` ("Do first", step 4).
  Before the release workflow's first run the owner's accounts are needed too: the Developer ID
  certificate and the notarisation's credentials as the repository's secrets, and the protected
  environment that waits for the owner's approval (D400, D403); their form is 8b's design's, and the
  secrets and the environment are GitHub settings, which the owner makes or allows (CLAUDE.md's
  Rules).
- **The machine**: on its dock the laptop's processor does not go above its base speed (Known
  issues), so before the passes of 8b's gate or a performance series the lead asks the owner to take
  it off the dock, on its own charger and screen (ruling 144). Storage Sense is still on; with C:
  out of its low state it has no cause to run (ruling 111), and switching its temporary-file
  cleaning off is the owner's (the lead changes no Windows setting). D: had 3.3 GB free on
  2026-11-27 after the counted round; which working folders outside the repo go is the owner's word
  (Known issues).
- **Answered during 8a**: the C: drive, "I'll free space" (2026-11-26); the week's share, "all of
  wave 3 now" (2026-11-21) and "All of wave 4 now" (2026-11-23; D241); the icon, Lens with round 2's
  masters and the outlined eye at the small sizes, blue `#4C5BE0` (2026-11-20; D407, D447); the
  look-alike check by eye, with no image search (2026-11-20); winget for a missing and a too-old git
  (D453); the Narrator listen at the gate (D460); the dimmed texts (D469).
- **Still open from earlier** (status.md's "Waiting on the owner" gives each): the review before
  phase 7's questions 1, 10 and 12 and its unnamed proposals; D240's connectors switch; Git
  Credential Manager's sign-in since git 2.56; the start reading by index (the review's P6); CI's
  duration when the project is over (D134); the macOS checklists of phases 0 to 7b, by hand on a
  Mac; the decisions of the earlier phases made without the owner; whether `wip/p7b-palette-growth`,
  the two `backup/*` branches and the working folders of accepted phases go; a look by hand at the
  trademark registers, domains and stores for the name, if wanted, which D412's search could not
  see.
