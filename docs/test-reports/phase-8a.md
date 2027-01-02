# Phase 8a visual test report — Release readiness in the app

The Check, Steps and Expected columns are written before the UI they test is built: since D244
each part's checks are written and committed just before its work package is built. The result
columns are filled in when the gate runs.

Phase 8a's checks come in eight parts (`docs/phase-8a-design.md` 0.3, 0.5): **L** the contrast round
(§2), **I** one instance per data folder (§4), **F** first run (§5), **K** keyboard (§6), **B** the icon
(§7), **A** About and the notices (§8), **U** screen readers (§9) and **G** the guide's links (§11). This
first version holds parts L and I, written on 2026-11-20 while WP0 was being built and before wave 1's
§2 and §4 started, from the design's sections 0, 1 (1.5, 1.11, 1.14, 1.15), 2, 4 and 12 (12.2, 12.3,
12.5), decisions D410, D418, D419, D421, D422, D442, D443 and D448, rulings 24 to 31 and 63, phase 6's
part L (its report and `Phase6Checks.L*.cs`) for how a colour is asserted, and the views, tokens and
scenarios as they are on `bea1bfb`. No UI of either part existed: every colour is 1.5's or a token's
that the round keeps, every text of the notice is 4.3.4's and every log line 4.3.5's; the texts the
checks only pass through (a placeholder, a dialog's title, a menu item) are today's, quoted under each
part's "Texts". "What the checks share" holds what every part relies on, then each part's conventions,
methods, steps and texts; "Checks" is the table of L1 to L6 and I1 to I3 (design 2.5's and 4.6's lists,
in their order), then of each later part's checks; "Checks by hand" lists what a person does at the gate;
"Changes to expected results" says what each part
changes on purpose; "Open points" first says what the lead settled on 2026-11-20, where the design
disagreed with itself, then lists where the design is silent or leaves a value to its builder, with the
reading this report takes, then the same for each later part. The review's findings were applied on
2026-11-20, after the lead's rulings of that day.

Parts F (14 checks), K (8) and B (2) were added on 2026-11-20, just before wave 2 builds §5, §6 and §7
(design 0.4), each written, reviewed and corrected on its own: F from the design's sections 0, 1 (1.2,
1.3, 1.4, 1.10, 1.14, 1.15, 1.17), 5, 12 (12.3.4 launches 7 to 10) and 13 (rulings 4 to 9 and 40 to 48;
13.4 items 6, 7 and 22) and decisions D405, D423, D424, D449 and D453; K from sections 0, 1 (1.2, 1.8,
1.15, 1.17), 6 and 12 (12.3.4 launches 11 and 12), decisions D417, D425, D426, D427 and D452 and the
research's `keyboard.md`; F and K from the code as it stands on `85c76c6` for the texts the checks only
pass through; B from sections 0, 1 (1.5, 1.6, 1.15, 1.17), 2.3, 7, 8.5, 12 (12.3.4 launch 3) and 13
(13.3; 13.4 items 10 and 11), decisions D407, D428, D429, D430 and D447, round 2's masters, README and
`small-zoom.png` (`docs/brand/icon/round-2/`) and phase 7b's three framed captures. Their open points
are numbered on from part I's: F 7 to 29, K 30 to 43, B 44 to 55.

Parts A (6 checks) and U (3) were added on 2026-11-21, just before wave 3 builds §8 and §9 (design
0.4), each written, reviewed and corrected on its own, then settled by the lead's rulings of that day:
A from the design's sections 0 (0.1, 0.3, 0.5, 0.7), 1 (1.6, 1.7, 1.8, 1.10, 1.13, 1.15, 1.17), 8, 12
(12.2, 12.3.1 to 12.3.5, 12.5, 12.9) and 13 (rulings 3, 14, 15, 54 to 59; 13.4 item 12) and decisions
D398, D409, D417 and D431 to D434, with the code as it stands on `eb16fb1` for the texts and places
the checks only pass through, its steps filling part B's launch 3 (A1 and A4); U from sections 1
(1.12, 1.15, 1.17), 9, 12 (12.3.4 launch 13, 12.5, 12.9) and 13 (13.3; 13.4 items 13 to 16), decisions
D49, D411, D435, D445 and D450, with the code as it stands on `d2318ba` for the texts the checks only
pass through. Their open points are numbered on from part B's: A 56 to 74, U 75 to 92.

Part G (3 checks), the last, was added on 2026-11-23, just before wave 4 builds §11 (design 0.4),
written, reviewed and corrected on its own, then settled by the lead's rulings 77 to 85 of that day:
from the design's sections 0 (0.1, 0.3, 0.5, 0.7), 1 (1.2, 1.3, 1.7, 1.8, 1.10, 1.13, 1.15, 1.17), 5.3,
8.3.1, 8.3.5, 9.3.8, 11 and 13 (rulings 18, 54 and 60 to 64; 13.2; 13.4 items 19 to 21), decisions D408,
D417, D434, D439 to D441, D451 and D452, and D280 for the counts of git calls beside a live watcher,
with the code as it stands on `810913e` for the texts, ids and routes the checks only pass through. Its
open points are numbered on from the report's last, 98: G 99 to 113.

The gate ran on the Windows machine on 2026-11-26 and 2026-11-27, and again from 2026-12-30 to
2027-01-01, in three rounds, whose names are in "Run". The first counted round, on `e4b323c`, does
not stand. The counted round of 2026-11-27, its default run on `0f9099a` and its real-window pass on
`750eb33`, passed and stood until the checks by hand changed the code. Three of those waited for the
owner ("Checks by hand"): the second start and phase 6's System step passed on 2026-12-06, and the
first of them made, the Narrator walk-through on 2026-11-29, failed; its fix changed the app (D474
to D488), the owner's second and third listens, on 2026-12-06, changed it again (D489, D490), and
the fourth, that evening, asked for one change more (the first-run screen's start focus waits for
the front: design 13.1's ruling 134). That change, D492, was built and merged on 2026-12-07
(`109ce4c`, `3d318ee`), and in the owner's fifth listen, on its Release build on 2026-12-30, the
start behind another window was heard mended and every step taken was marked as expected (design
13.1's ruling 138), so nothing more is asked of the walk-through. The gate then ran again on that
code: the last round, its default run on `68e13d1a` and its real-window pass on `d89af2ee`, **the
Gate commit**, passed and stands as the gate ("Run"). The result columns are that round's.

## Run

Filled in when the gate runs, for each of its two passes: date, app commit, the machine (its
operating system and version), the display scaling of the real-window pass, the screenshot folders,
and how many pictures were inspected. The gate's two passes are run on one commit by a session on
the Windows machine, except that a commit changing only `tests/VisualCommit.RealWindowTests` re-runs
only the real-window pass, and the default run of the last commit it ran on stands for its own
(D246; `docs/plan.md`'s Visual test gate, step 6). Each round lists the commit of each pass. The two
runs of the new phase's real-window checks on their own before the first counted round are listed
too, marked "before the gate". Since phase 7a so are the live command's two runs at the gate, each
with its commit (D335); "Live command" gives what they found.

If a cloud session ran the scripted pass earlier, its run is listed here too, marked "cloud session,
before the gate", and its results stand in the Scripted column until the Windows session replaces
them with its own. It does not count as the gate's scripted pass.

The gate took three rounds, and the last one stands. Their names, here and in the other docs:
- **the first counted round**, on `e4b323c`, 2026-11-26, does not stand: its inspection found a
  fault of the app, whose fix changed code (D472; design 13.1, ruling 115);
- **the counted round of 2026-11-27**, its default run on `0f9099a`, whose code is that fix's merge,
  and its real-window pass on `750eb33`, which adds the real-window harness's own fix alone (D473),
  passed (ruling 116) and stood until the owner's first Narrator listen, whose fix changed the app;
- **the last round**, its default run on `68e13d1a`, 2026-12-30 and 2026-12-31, its real-window pass
  and its live command on `d89af2ee`, **the Gate commit**, 2027-01-01, which differs from `68e13d1a`
  in docs alone (D246), **stands as the gate**: the result columns of "Checks" are this round's.

**Before the gate** (2026-11-26, the Windows machine, Windows 11 Pro 10.0.26300; display scaling
200 %, the work area 1500×952 logical pixels; local times, -07:00):

- The live command's run before the gate's pictures (D335), on `fab4073`, 11:00 to 11:04, the owner
  told in the chat: its offline classes alone first, 582 of 582, then the whole project, 596 of 596
  in 3 min 31 s (218 s with the lock). It showed no difference from the fakes beyond those phase 7b
  accepted, so nothing was corrected (ruling 112; "Live command"). Copies:
  `D:/Projects/Personal/phase8-work/gate/live-before/`.
- The scripted references: the second whole default run of step 19 (2026-11-25), 1,239 pictures in
  `D:/Projects/Personal/phase8-work/references/step19/` ("Step 19's two whole runs", above).
- D246's two runs of phase 8a's real-window checks on their own (`--filter-class
  "*Phase8aRealWindowPass"`), on `e4b323c`, the owner told in the chat before each (the owner's
  standing answer: start each when ready, announced); whether the owner was at the machine, as
  D246's "told and present" asks, is not on record:
  - 18:17 to 18:24: 13 of 13 passed in 5 min 41 s (396 s with the lock and the build);
  - 18:31 to 18:36: 13 of 13 passed in 5 min 5 s (314 s).

  In both runs alike the 22 captures compared differ from their scripted twins in 0.14 % to 1.76 %
  of their pixels (0.55 % to 3.66 % compared in place only), and the notice's three, its folder line
  masked, in 2.90 % to 3.18 % (at most 5 %, D459). During the first, Windows ran Zoom's updater,
  OneDrive's reporting task and Adobe's `AdobeGCInvoker` (ruling 115). The two runs are made once
  and stand for the gate (D246). Copies: `D:/Projects/Personal/phase8-work/gate/d246/`.

**The first counted round, on `e4b323c`** (2026-11-26, the same machine; it does not stand, ruling
115):

- The default run, first attempt: `bash scripts/heavy-run.sh`, 18:36 to 20:29. It did not pass,
  though no assertion failed: the hang watchdog (its limit 180 s) stopped two projects. Phase 3's
  walk-through had had no test event for 181 s, in `Phase3ChecksD.Check_19_push_rejected` (about
  19:18 to 19:21); `VisualCommit.App.Tests` had had an event 14 s before, but
  `RepositoryOperationsProtectTests.Merge_pick_and_revert_refused_for_a_changed_file_count_it_and_for_a_staged_one_say_so`
  had run 181 s of its own counted time (about 19:26 to 19:29). 7,254 tests ran: 7,250 passed, 4
  were skipped, none failed. Beside the run the lead had started eight read-only agents, two
  inspectors of the guide's pictures, a download of CI's pictures and, from about 19:16, a headless
  browser with a process poll every second. The cause is not established. The lead's rule from it:
  nothing runs beside a counted run on the laptop.
- The second attempt, alone, 20:32 to 22:22: 8,927 tests, 8,920 passed, 7 skipped, none failed, in
  1 h 48 min 52 s (6,569 s with the build and the lock), no watchdog stop.
- The laptop before the pass: Snagit Editor, the owner's program, had held one processor core for
  about 23 hours and stopped by itself between 22:23 and 22:35; every run of 2026-11-26 before then
  ran beside it.
- The real-window pass: `bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c
  Release`, 22:36 to 23:17, after a rest of 14 minutes, the owner told in the chat: 124 tests, 119
  passed, the 5 facts of the opt-in performance series skipped (D457), in 41 min 34 s (2,504 s). Q1:
  the 100k-commit repository's first rows after 1,912 ms (at most 2,000), its 459 frames at a 95th
  percentile of 1 ms and the longest 13.4 ms. The 220 captures compared differ from their twins in
  at most 2.36 % of their pixels (4.08 % compared in place only).
- The list of pictures, written right after the pass: 1,696 pictures, 1,239 scripted and 457
  real-window files. Then the live command: its offline classes 582 of 582, the whole project 596 of
  596 in 3 min 0 s (192 s with the lock).
- The inspection (D247): 28 Opus inspectors in three groups, one for each batch. Phase 8a's 89
  scripted pictures in four batches by part, against this report; its 56 real-window files in two,
  with their scripted twins; 45 of CI's pictures in one; phases 0 to 7b's 1,150 scripted pictures in
  ten, against step 19's references; their 401 real-window files in eleven, against phase 7b's gate
  with the regions phase 8a changed on purpose. 1,694 of the 1,696 passed, and CI's 45. The two in
  doubt, the real-window `f5a-too-old` and `f6a-config-fault`, went to three second looks each, with
  their own lenses (the pixels, the expected result, the cause): five of the six judged a fault of
  the app, the sixth that no expected result covers how the path wraps.
- The finding: on the first-run screen the stand-in's path (`GitSetupPath`, a `PathTextBlock`),
  which holds a space, was drawn as `D:\Projects\Personal\Visual`,
  `Git\tests\VisualCommit.RealWindowTests\bin\Release\net10.0-` and
  `windows\visualcommit-git-stand-in.exe`: broken at the space and inside the folder name
  `net10.0-windows`. The fix (D472) is merged at `ee3cdc4` ("Found by the gate"). Parts F and G of
  the walk-through, run in the fix's worktree, wrote 23 pictures that are the same files as the
  round's.
- Copies: `D:/Projects/Personal/phase8-work/gate/round-e4b323c/` (the logs, the pictures, the list,
  the live run's files, the inspection's batches, sheets and verdicts).

**The counted round of 2026-11-27** (the same machine; ruling 116). Both passes ran on one code but
for the real-window project, as D246 allows: the default run on `0f9099a`, whose code is the merge
`ee3cdc4`'s (the commits after it change docs alone), and the real-window pass on `750eb33`.

- The default run: `bash scripts/heavy-run.sh` on `0f9099a`, 02:36 to 04:33, with nothing else
  running on the laptop (the closing docs' workflow had ended and its drafts were set aside, so that
  the tree was the commit; the idle build servers were shut down and two leftover `git
  fsmonitor--daemon` processes stopped), at most four projects at once (D343): 8,936 tests, 8,929
  passed, 7 skipped, none failed, in 1 h 53 min 8 s (7,004 s with the build and the lock), no
  watchdog stop. The 7 skipped: the three real keychains' tests (D270),
  `WindowsCredentialStoreTests`' off-Windows test, `IconFilesTests`' `iconutil` fact (D447) and
  `SingleInstanceGuardTests`' two of Unix file modes. Each project's time from its start to its end,
  with up to three others beside it: `VisualCommit.App.Tests` 1 h 35 min 25 s,
  `VisualCommit.Git.Tests` 1 h 10 min 35 s, `VisualCommit.Hosting.Tests` 1 h 9 min 54 s, phase 5's
  undo walk-through 52 min 29 s, phase 8a's walk-through 33 min 53 s, phase 3's 24 min 1 s, phase
  5's 20 min 45 s, phase 7b's 16 min 24 s, phase 7a's 16 min 23 s, phase 6's 16 min 17 s, phase 4's
  13 min 9 s, phases 0 to 2's 7 min 3 s and part L's 4 min 59 s. Log:
  `…/gate/round-0f9099a/default-run.log`.
- The real-window pass on `0f9099a`, 04:42 to 05:25, after a rest of nine minutes, the owner told in
  the chat: it failed in one check, with no fault of the app. 124 tests, 118 passed, 5 skipped, 1
  failed, in 41 min 42 s (2,561 s). Phase 3's `Check_22_remotes_dialog` ended on a `COMException`,
  "Unexpected HRESULT has been returned from a call to a COM component" (.NET 10's words for
  E_FAIL), from UI Automation's `FindAll` in `WaitForRemoteRows`, step 3's wait after the remote's
  URL was changed (`Phase3RealWindowPass.D.cs:283`): one look walked the app's automation tree while
  the dialog built its rows again, and `RealApp.WaitFor` let a failed look end the check. Q1:
  1,938 ms; 459 frames, the 95th percentile 0.8 ms, the longest 15.7 ms. Its 1,690 pictures lack
  check 22's last three captures and their difference pictures. Log
  `…/round-0f9099a/real-window.log`; pictures `…/visual-failed-pass/`; their list
  `…/pictures-after-failed-pass.sha256`.
- The harness's fix (D473): a real-window wait takes a look that fails in UI Automation as "not yet"
  (`RealApp.Poll`, `RealApp.IsFailedLook`). Five commits, `664a973`, `7e6d851`, `14592aa`, `c8d6aa1`
  and `df263aa`, test code in `tests/VisualCommit.RealWindowTests` alone, merged at `750eb33`.
  `WaitForRuleTests` holds the rule in 21 tests with no window; the lead ran them: 21 of 21 at
  `df263aa`, and 6 failing at each of `c8d6aa1` and `664a973`, the commits that hold tests before
  their fix.
- The real-window pass on `750eb33`, alone (D246; plan.md's Visual test gate, step 6), 06:31 to
  07:12, the owner told in the chat: 145 tests (the 124 of before and `WaitForRuleTests`' 21), 140
  passed, the 5 of the performance series skipped, none failed, in 40 min 56 s (2,484 s with the
  lock and the build). Its log counts one changed path in the tree at its start, where the default
  run's and the failed pass's count none: the failed pass's list of pictures,
  `docs/test-reports/phase-8a-pictures.sha256`, then untracked, the one path the lead's `git status
  --porcelain` listed after the merge of `750eb33` and before the pass (the list is first committed
  at `6120f86`). No pass builds it. D246's three conditions held: `git diff --stat 0f9099a 750eb33
  -- . ':(exclude)tests/VisualCommit.RealWindowTests' ':(exclude)docs' ':(exclude)*.md'` prints
  nothing; `git diff --stat 0f9099a 750eb33 -- LICENSE THIRD-PARTY-NOTICES.md notices` prints
  nothing too (D433; ruling 116 names the other two as checked before the pass, and this one was run
  for this report); and the 1,239 scripted pictures were the files of the list written after the
  failed pass, before this pass and after it. Display scaling 200 %, the work area 1500×952 logical
  pixels, so phase 0's 1920×1080 window (its check D) and A1's capture at 1920×1080 were not run, as
  the plan allows. Q1: the first rows after 1,626 ms (at most 2,000), its 468 frames at a 95th
  percentile of 0.9 ms and the longest 4.8 ms. The 220 captures compared with their scripted twins
  differ in at most 2.36 % of their pixels (4.09 % compared in place only, phase 5's
  `a2f-log-closed-page-kept`); by phase: 0, 3 captures, 0.30 %; 1, 14, 0.22 % to 1.52 %; 2, 13, 0.14
  % to 0.58 %; 3, 45, 0.08 % to 1.04 %; 4, 28, 0.17 % to 0.96 %; 5, 48, 0.31 % to 2.36 %; 6, 25,
  0.14 % to 0.91 %; 7a, 9, 0.17 % to 1.15 %; 7b, 13, 0.32 % to 0.86 %; 8a, 22, 0.14 % to 1.76 %
  (0.55 % to 3.66 % in place; `f5a-too-old` 1.38 %, `f6a-config-fault` 1.71 %), and the notice's
  three, masked, 2.90 % to 3.19 %. In `f5a-too-old` and `f6a-config-fault` the stand-in's path reads
  `D:\Projects\Personal\Visual Git\tests\`,
  `VisualCommit.RealWindowTests\bin\Release\net10.0-windows\` and `visualcommit-git-stand-in.exe`:
  D472's fix as the real window shows it. Log `…/round-0f9099a/real-window-2.log`; each phase's
  run.txt in `…/round-0f9099a/visual/phase-<N>/real-window/`.
- The list of pictures, written right after the pass: 1,696 pictures, 1,239 scripted and 457
  real-window files (`phase-8a-pictures.sha256`, committed at `6120f86` once the inspection had
  passed).
- The live command, after the list, on `750eb33`, the owner told: its offline classes alone, 07:13
  to 07:15, 582 of 582; then the whole project, 07:15 to 07:18, 596 of 596 in 3 min 4 s (195 s with
  the lock) ("Live command").
- The comparison with the first counted round's pictures (the lead's script
  `D:/Projects/Personal/phase8-work/gate/inspect_prep_8a_r2.py`): of the 1,239 scripted pictures
  1,196 are the same files and 43 changed; of the 457 real-window files 61 are the same files, 353
  changed only in the window's two bottom corners, where the desktop's wallpaper, changed between
  the rounds, shows through the rounded corners, and 43 changed elsewhere. For each of the 86
  pictures changed beyond the corners a sheet shows the capture, the reference and the changed
  pixels.
- The inspection (D247), 07:20 to 07:46: 28 Opus inspectors, one for each batch, 27 in three groups
  and one for CI's pictures. Each batch gave one verdict for each of its pictures, judged against
  the first counted round's pictures, all of which had been read:
  - phase 8a's 89 scripted pictures in four batches by part (L 31; F 19; K, I and B 20; A, U and G
    19), against this report: 89 pass. 88 are that round's files; `k5a-chosen` differs in the fake's
    port alone;
  - phase 8a's 56 real-window files in two batches (30 and 26), with their scripted twins and the
    first counted round's: 56 pass. In `f5a-too-old` and `f6a-config-fault` the inspector read the
    path's three lines character by character, and outside the path's block both captures are pixel
    for pixel that round's. The other changes: About's version line (the build's commit), the
    notice's temporary folder's name, and the title bar's tint, the window's border and the taskbar
    button's ground over the new wallpaper;
  - phases 0 to 7b's 1,150 scripted pictures in ten batches: 1,150 pass. 1,108 are the first counted
    round's files and 42 changed, each by what differs from run to run: temporary folders' names,
    carets, a fake's port (phase 7a's `b06a`), the indeterminate progress bar's segment, a held
    fetch's percentage (phase 3's `17d` 20 %, `18b` 50 %, `31a` and `31b` 60 %) and a few
    anti-aliasing pixels;
  - their 401 real-window files in eleven batches: 401 pass. Beyond the corners: carets, temporary
    folders' names (phase 1's `11a`, phase 6's `w1e-scan-checklist` and its difference picture),
    the progress bar's segment, the title bar's tint in the three captures with the window's frame
    (phase 0's `A` and `B`, phase 6's `s15`), and two difference pictures of phase 3 (`31a`, `31b`)
    whose scripted twin read 60 % where the first counted round's read 80 %;
  - 45 of CI's pictures from run 46007767846, each beside its Windows twin: 45 pass ("Other
    platforms").

  **All 1,696 passed, and CI's 45**; none was in doubt, so no second look was called. The
  inspectors' notes hold no finding. Three of them concern earlier reports: phase 4's `c10l-merged`,
  `c11g-second-stop` and `c11j-rebased` show the focus frame around the graph (D462 (4), ruling
  107); phase 5's `p24b` command line reads `git switch --no-guess --no-overwrite-ignore other`
  where phase 5's report still says `git switch --no-guess other` (D193); phase 5's report still
  names the danger colour `#E5606B`, which phase 8a's contrast round changed to `#EA7D86` (D418).
- Copies: `D:/Projects/Personal/phase8-work/gate/round-0f9099a/` (the logs, `visual/` with each
  phase's run.txt, `visual-failed-pass/`, the two lists, `live/`, and `inspect/` with the batches,
  sheets and verdicts), `…/gate/round-e4b323c/`, `…/gate/d246/`, `…/gate/live-before/`, and CI's
  pictures and logs in `…/gate/ci-46007767846/` and `…/gate/ci-46007767846-logs/`.

**After the counted round of 2026-11-27** (2026-11-29 to 2026-12-30). The owner's first Narrator
listen, on the Release build of `750eb33`, heard no row of the graph ("Checks by hand"), and the fix
changed the app: the narrator package (D474 to D484; rows merged at `bcea692`, speech at `36af018`,
proof at `9d469b0`), the repair of a focus event's route to the window (D485, `594956e`) and the
start texts' package (D486 to D488; its product merged at `47a9ed6`, its proof at `933d800`). So
that round stands for `750eb33` alone. On 2026-12-06 the owner's second and third listens changed
the app again: an Enter on "Check again" and every unanswered try at the notice are answered aloud
(D489, `d7b7c0c`), and the first-run screen's first button takes the focus at a start, the screen a
group named by its message, D486's and D488's rules retired (D490; `focus` and `retire` merged at
`bcc4a40`, `cold` at `1e13baf`, the lead's fix of ruling 131 at `140d794`). The owner's fourth
listen, that evening, heard step 20 mended and found a start behind another window narrated while
behind (design 13.1's ruling 134); its mend changed the code once more (D492, merged at `109ce4c`
and `3d318ee` on 2026-12-07), was heard in the owner's fifth listen, on its Release build, on
2026-12-30 (ruling 138), and is the last change of the code: the gate ran again on it, in the last
round, below. What the lead ran on the merged code before each listen, and what had not run then, is
under part U's "The real window (part U)".

**The last round** (2026-12-30 to 2027-01-01, the same machine, now with the .NET SDK 10.0.405, its
runtime 10.0.16, Windows build 26300.10251 and git 2.56.0.windows.4; local times, -07:00; design
13.1's rulings 139 to 144). **It stands as the gate.** Its code is `3d318ee`'s, D492's merges; every
commit after that one changes docs alone. The default run ran on `68e13d1a` and the real-window pass
on `d89af2ee`, as D246 allows: `git diff --stat 68e13d1a d89af2ee -- . ':(exclude)docs'
':(exclude)*.md'` prints nothing, nor does it for `LICENSE`, `THIRD-PARTY-NOTICES.md`, `notices/`
and `docs/guide/`, and the scripted pictures were still the files of the list written after the
default run.

- The default run, first attempt: `bash scripts/heavy-run.sh`, at most four projects at once (D343),
  on `958cd174`, 2026-12-30, 16:35 to 19:09, with nothing of the lead's beside it. It does not
  stand, though no assertion failed: the hang watchdog stopped `VisualCommit.Git.Tests` 1,334 s into
  its run, in `MergeToolHelpTests.The_live_run_lists_the_tools_this_git_knows_and_keeps_them`, whose
  `git mergetool --tool-help` had run for 601 s against its own limit of ten minutes. The other
  twelve projects passed, 6,552 tests, 6,545 passed, 7 skipped, none failed, in 2 h 33 min 32 s
  (9,250 s with the lock), at 1.1 to 3 times their times of 2026-11-27. What the lead measured after
  it says that the laptop was slow, not the code (ruling 139). Log:
  `…/gate/round-958cd17/default-run.log`.
- The second attempt, at most two projects at once (`--max-parallel-test-modules 2`), on `aaad7411`,
  the same evening, 20:06 to 22:44. It does not stand either: the watchdog stopped
  `VisualCommit.App.Tests` 2,618 s into its run, in
  `UndoStepTests.A_stash_is_popped_back_by_undo_and_made_again_by_redo_with_its_message_and_a_pop_is_stored_back`,
  which had run 181 s counted, a long chain of undo steps that moved and did not hang (101 of its
  git calls had ended); again no assertion failed. The other twelve projects passed, 7,475 tests,
  7,470 passed, 5 skipped, none failed, in 2 h 33 min 3 s (9,464 s with the lock). The stopped test
  alone, at 22:47, passed in 40.6 s (ruling 140). Log: `…/gate/round-aaad741/default-run.log`.
- **The default run that stands**, the third attempt: one project at a time (`bash
  scripts/heavy-run.sh --max-parallel-test-modules 1`), on `68e13d1a`, alone on the laptop, from
  22:50:55 on 2026-12-30 to 02:39:49 on 2026-12-31: 9,192 tests, 9,185 passed, 7 skipped, none
  failed, in 3 h 45 min 1 s (13,733 s with the lock), no watchdog stop (ruling 141). The 7 skipped
  are the seven of 2026-11-27. Each project's time, with no other beside it:
  `VisualCommit.App.Tests` 1 h 2 min 3 s, `VisualCommit.Git.Tests` 43 min 59 s,
  `VisualCommit.Hosting.Tests` 22 min 50 s, phase 8a's walk-through 17 min 46 s, phase 5's undo
  walk-through 15 min 56 s, phase 3's 14 min 12 s, phase 6's 13 min 39 s, phase 5's 7 min 52 s,
  phase 4's 6 min 33 s, phase 7b's 6 min 27 s, phase 7a's 5 min 26 s, phases 0 to 2's 4 min 15 s and
  part L's 3 min 51 s. The list of its 1,239 scripted pictures was written right after it
  (`…/gate/round-68e13d1/pictures-after-default-run.sha256`). Log:
  `…/gate/round-68e13d1/default-run.log`.
- The cold listener before the pass (D477), on `68e13d1a`, 2026-12-31, 02:41 to 02:59, the owner
  told in the chat before each run: `Phase8aColdListener` whole, 11 of 11 in 6 min 55 s (571 s with
  the lock and the Release build), then `Cold_rows` and `Cold_first_run` in one command three times,
  2 of 2 each (2 min 4 s, 2 min 11 s and 2 min 8 s) ("The real window (part U)"). Launch 13, which
  D477 also named, was not run on its own in this round, nor is it since D493; it had passed on this
  code in phase 8a's part on `f8a8605` on 2026-12-07, and it passed in both of the round's
  real-window passes.
- The real-window pass, first attempt, on `68e13d1a`, 2026-12-31, 04:06 to 05:10, after a rest from
  02:59, the owner told in the chat. It does not stand: of its 294 tests 288 passed, the 5 of the
  performance series were skipped and one failed, phase 1's
  `Checks_8_and_9_the_100k_commit_repo_and_Q1`, the first rows of the 100,000-commit repository
  after 3,023 ms where the check allows 2,000, its frames within their bounds; 1 h 3 min 22 s (3,821
  s with the lock). The laptop stood on its dock, with two external monitors of 1920×1080 at 100 %
  and its own screen off. Q1's check alone, three minutes after the pass, read 4,781 ms, and then,
  by turns in the build of `750eb33`, whose pass had read 1,626 ms on 2026-11-27, and in the
  round's, 3,319 ms (`750eb33`), 2,817 and 3,055 ms (the round's) and 3,809 ms (`750eb33`): the
  laptop had slowed Q1, not the code (ruling 141). The pass's pictures are no part of the gate. Log
  `…/gate/round-68e13d1/real-window.log`; its run.txt files in
  `…/gate/round-68e13d1/real-window-attempt-1/`.
- The laptop (rulings 143 and 144). Restarted by the owner on 2027-01-01 at 17:49 and still on its
  dock, it read Q1 alone at 3,138 ms in `750eb33`'s build and 2,542 ms in the round's, and with one
  busy thread its fastest core stood at 91 to 108 % of its nominal speed. Taken off the dock by the
  owner, on its own charger alone and its own screen, the lid open, it showed 185 to 197 % with one
  busy thread at 21:27, a process started in 32 to 35 ms where it had taken 56 to 61, and Q1 alone
  read 1,400 ms in `750eb33`'s build and 1,098 ms in the round's (21:30 to 21:32). So the dock was
  the cause: on it this laptop's processor does not go above its base speed. That the two watchdog
  stops came from it too is likely and not tested. The rule from it (D493): a gate's default run,
  its real-window pass and the performance series run with the laptop off its dock, on its own
  charger, and before them comes the reading of Windows' counter `% Processor Performance` with one
  busy thread, which has to go well above 100 %.
- **The real-window pass that stands**: `bash scripts/heavy-run.sh --project
  tests/VisualCommit.RealWindowTests -c Release` on `d89af2ee`, 2027-01-01, 21:35:50 to 22:20:22,
  off the dock, the owner told, the desktop untouched, Windows' Task Scheduler read before it and
  the Release build made beforehand: 294 tests, 289 passed, the 5 of the performance series skipped,
  none failed, in 44 min 26 s (2,671 s with the lock). The 294 are the 145 of 2026-11-27, the cold
  listener's 11 facts, `ColdListenerRuleTests`' 103 and `GraphFocusShapeTests`' 35. Display scaling
  200 %, the work area 1500×952 logical pixels, so phase 0's 1920×1080 window (its check D) and A1's
  capture at 1920×1080 were not run, as the plan allows. Q1: the first rows after 1,862 ms (at most
  2,000), its 468 frames at a 95th percentile of 0.9 ms (at most 8) and the longest 8.4 ms (at most
  33). It was measured about 26 minutes into the pass, where the pass of 2026-11-27 measured its
  1,626 ms about 5 minutes in, and it is slower than either take alone off the dock; the cause was
  not looked for. The 220 captures compared with their scripted twins differ in at most 2.36 % of
  their pixels (4.09 % compared in place only, phase 5's `a2f-log-closed-page-kept`); by phase: 0, 3
  captures, 0.30 %; 1, 14, 0.22 % to 1.52 %; 2, 13, 0.14 % to 0.58 %; 3, 45, 0.08 % to 1.04 %; 4,
  28, 0.17 % to 0.96 %; 5, 48, 0.31 % to 2.36 %; 6, 25, 0.14 % to 0.91 %; 7a, 9, 0.17 % to 1.15 %;
  7b, 13, 0.32 % to 0.86 %; 8a, 22, 0.14 % to 1.76 % (0.55 % to 3.66 % in place; `f5a-too-old` 1.38
  %, `f6a-config-fault` 1.71 %), and the notice's three, masked, 2.90 % to 3.18 %. The cold
  listener's eleven facts passed, and phase 8a's 13 launches, launch 13 among them ("The real window
  (part U)"). Log `…/gate/round-68e13d1/real-window-2.log`; each phase's run.txt and captures in
  `…/gate/round-68e13d1/real-window-attempt-2/phase-<N>/`, the cold listener's run.txt in
  `phase-8a-cold/` there.
- The list of pictures, written right after the pass: 1,696 pictures, 1,239 scripted and 457
  real-window files, the names of the list of 2026-11-27 (`phase-8a-pictures.sha256`, committed at
  `40c4c52c` once the inspection had passed).
- The live command, after the list, on `d89af2ee`, the owner told: its offline classes alone, 22:20
  to 22:22, 582 of 582; then the whole project, 22:22 to 22:24, 596 of 596 in 2 min 30 s (157 s with
  the lock) ("Live command"). It ran once in this round: D335's run before the pictures had been
  made on 2026-11-26, and no fake has changed since.
- The inspection (D247), against the pictures of 2026-11-27, all of them inspected then:
  - the 1,239 scripted pictures of the default run, on 2026-12-31 (run `wf_e999d4f9-c9c`, seven Opus
    agents; ruling 142): 1,180 are byte for byte the files of 2026-11-27 and 59 differ. The 59 went
    to three inspectors, and a second reader of each batch read every capture and its reference
    whole and was told to refute: 59 pass with both, none in doubt. Each differs by what differs
    from run to run: 16 by a temporary folder's name, 17 by a caret, 14 by a few anti-aliasing
    pixels, 8 by the progress bar's segment or a held percentage, 3 by a fake's port, and phase 0's
    `06c-restarted-first-frame` by its status bar, "Git 2.56.0" where the reference reads "Looking
    for Git...", since check 6 takes the first frame before the app is ready and its notes record
    both forms. Four of the 59 are phase 8a's: `k3a-palette-cancel`, `k6a-summary-kept` and
    `k7b-committed` by a caret, `k5a-chosen` by the fake's port. A reader of the set found the two
    lists' names the same, and between the two rounds no change of the code that a picture should
    show and no expected result changed in what a picture must show, so none of the 1,180 was judged
    again;
  - the 457 real-window files of the pass that stands, on 2027-01-01 (run `wf_90b7394c-3c7`, eight
    Opus agents): 65 are the files of 2026-11-27; 345 changed only in the window's two rounded
    bottom corners, at most 14 pixels from the corner, where the desktop behind shows through; 47
    changed elsewhere. The 47 went to three inspectors (17, 19 and 11) and a second reader of each
    batch, told to refute, each picture read whole: 47 pass with both, none in doubt. They differ by
    carets; by temporary folders' names (phase 1's `11a`, phase 6's `w1e-scan-checklist` and its
    difference picture, the notice's three); by the progress bar's segment, and in phase 3's `17b`
    difference picture by the scripted twin's held percentage, 60 % where it was 80 %; by the commit
    menu's shadow, one level of 255 (phase 3's `01a`), and a corner or one-level pixel in two
    difference pictures; by About's version line, the build's commit (`a1a-about-dark` and its
    difference picture); and, in the captures with the window's frame, the title bar icon's and the
    taskbar button's, by the tint over another wallpaper. A reader of the set confirmed the names,
    the hashes, the list and the three counts with a script of its own and looked at the corners of
    all 345; a reader of the reports found no failure in any run.txt and nothing missing that the
    pass of 2026-11-27 had run.

  **All 1,696 pictures of the round are inspected and passed.** CI's pictures of this round, macOS's
  and `ubuntu-latest`'s, passed too ("Other platforms").
- Copies: `D:/Projects/Personal/phase8-work/gate/round-68e13d1/` (the logs, `visual/` with the
  default run's pictures, the cold listener's `cold-whole/` and `cold-pair-1/` to `cold-pair-3/`,
  `real-window-attempt-1/`, `real-window-attempt-2/`, Q1's takes in `q1-ab/`, `q1-after-restart/`
  and `q1-off-dock/`, the two lists, `live/`, and `inspect/` with the batches, sheets and verdicts),
  and the two attempts' logs in `…/gate/round-958cd17/` and `…/gate/round-aaad741/`.

## Live command

The opt-in command against the real services (`tests/VisualCommit.LiveHostingTests`; D250, D335; for
Azure DevOps Services and gitlab.com since phase 7b, D346, D352, D364), with the owner's tokens for
their sandboxes, the owner told before each run. Each run with the tokens follows a run of the
offline classes alone (`--filter-class "*LiveSafetyTests" --filter-class "*LiveScreenTests"`) on the
same commit, which is named too. Filled in per provider from its `run.txt`
(`artifacts/live/github/`, `artifacts/live/azure-devops/`, `artifacts/live/gitlab/`) for each run:
the date and time, the commit, the outcome, what it made in the sandbox and removed again, its
findings about the service's answers with what each changed in that provider's fake, and the search
of run.txt for the tokens. Phase 8a ran it four times, all at the gate: before the gate's pictures,
then once on each of the three rounds (D335); each run was the whole project, the three providers'
14 live tests with the 582 offline ones. The next run overwrites run.txt, so each run's copy is kept
outside the repository and named here. Nothing of a run's files is written here: no token, address,
request id, id, host name, the Azure DevOps organization's name or GitLab's namespace or user name,
and no branch's time stamp (D346, D352, D372, D384).

The four runs (the Windows machine, local times, -07:00), each after its offline classes on the
same commit, 582 of 582:

- **Before the gate's pictures**: 2026-11-26, 11:00 to 11:04, on `fab4073`, the owner told in the
  chat: 596 of 596 in 3 min 31 s (218 s with the lock). Copies:
  `D:/Projects/Personal/phase8-work/gate/live-before/`.
- **The first counted round's**: 2026-11-26, 23:18 to 23:23, on `e4b323c`, after that round's
  real-window pass and list of pictures: 596 of 596 in 3 min 0 s (192 s with the lock). Copies:
  `D:/Projects/Personal/phase8-work/gate/round-e4b323c/live/`.
- **That of the counted round of 2026-11-27**: 07:13 to 07:18, on `750eb33`, after the real-window
  pass and the list of pictures, the owner told in the chat: 596 of 596 in 3 min 4 s (195 s with the
  lock). Copies: `D:/Projects/Personal/phase8-work/gate/round-0f9099a/live/`.
- **The last round's**: 2027-01-01, 22:20 to 22:24, on `d89af2ee`, the Gate commit, after the
  real-window pass that stands and the list of pictures, the owner told: 596 of 596 in 2 min 30 s
  (157 s with the lock), the offline classes before it in 54.5 s. The owner had made the three
  tokens again that evening, for 30 days, with the lead's script (`…/gate/set-live-tokens.ps1`,
  outside the repository). Copies: `D:/Projects/Personal/phase8-work/gate/round-68e13d1/live/`.

Each provider's tests did the same things in the four runs. What differs is what changes from run to
run (times, ids, the numbers of the pull and merge requests made, the rate-limit counts, the made-up
organization's name), one answer of GitLab's in the first counted round's run ("The search of
run.txt, and the fakes") and, in the last round's, a new member of GitLab's merge requests
("GitLab").

### GitHub (`artifacts/live/github/run.txt`)

GitHub's 3 passed in each run. `Check_1`: the sandbox private, the token fine-grained and allowed to
push, no leftovers of a stopped run; of the probes' 10 answers beside the fake, 9 matched and 1 was
not tried (the commits of an empty repository: the sandbox has a commit). `Check_2`: the sign-in,
the browser's 12 rows, the clone (4.2 s, 2.5 s, 2.4 s and 2.2 s in the four runs), no open pull
request, one author's avatar, a draft pull request created through the app from a branch under
`visualcommit-live/`, read back, its duplicate refused with 422 "A pull request already exists",
then closed and its branch deleted; the app's 9 requests to the API with the token and 1 to the
avatars without, none refused. `Check_3`: the provider's A1 asking for an unsupported version got
`ApiVersion`, its A6 lookups 404 then 200, one address linked. Nothing new for the fake. Run.txt has
47 lines in each run. GitHub's token of the first three runs expired on 2026-11-29 (status.md's step
20), after them; the fourth run's expires on 2027-01-31, by the header of GitHub's answers.

### Azure DevOps (`artifacts/live/azure-devops/run.txt`)

Azure DevOps' 6 passed in each run. `Check_1` found no leftovers. `Check_1b_probes` ran its 17
reads, D374's made-up organization among them. `Check_2` signed in, cloned (3.5 s, 3.8 s, 3.7 s and
2.3 s) and created a draft through the app (201) from a branch under `visualcommit-live/`.
`Check_2b_probes` read it back, saw its merge ref come and, after the abandon, go, made the
duplicate (409), missing-branch (400) and empty-title (400) probes and a create with nothing ahead
(201) from a second branch made at `main`'s tip, then abandoned both pull requests and deleted both
branches. `Check_3` signed in through the dialog, cloned (3.8 s, 2.6 s, 2.9 s and 2.0 s), created a
draft through the form ("Created draft pull request !n"), read it back, abandoned it and deleted its
branch. `Check_4` cloned through the organization's host (4.4 s, 3.2 s, 3.5 s and 3.6 s) with no
credentials dialog. None of the app's or the test's requests was refused. Of the probes' 24 answers
beside the fake, 20 matched; the 4 that differed are the `info/refs` answers to made-up values (401
with challenges where the fake answers 404), which phase 7b's design 16.1 As built keeps. Nothing
new for the fake. Run.txt has 650 lines in each run; it names Azure DevOps' sign-in realm in its
challenges, as at phase 7b, which stays out of the repository.

### GitLab (`artifacts/live/gitlab/run.txt`)

GitLab's 5 passed in each run, with no stall. `Check_1` found no leftovers. `Check_1b_probes` made
its 6 requests. `Check_2` signed in, listed 5 rows, cloned through the app's helper with no dialog
(3.9 s, 3.5 s, 2.9 s and 2.0 s), pushed two branches under `visualcommit-live/` and created a draft
merge request through the app (201). `Check_2b_probes` read it back (a draft, its title starting
`Draft:`, its head the pushed commit), made the duplicate (409), missing-branch (400) and
nothing-ahead (201) probes, then closed and deleted both merge requests and both branches. `Check_3`
signed in through "Add GitLab account", listed the sandbox (Private) among 5 rows, cloned (3.0 s,
3.1 s, 2.9 s and 1.9 s), showed "No open merge requests", pushed, showed the title `Draft: …` with
Draft ticked, created a draft through the form ("Created draft merge request !n"), read it back,
then closed and deleted it and its branch. None of the app's or the test's requests was refused. Of
the probes' 10 answers beside the fake, 9 matched in the first three runs; the duplicate's 409
differed only in the number it names (the sandbox's counter against the fake's `!1`), as at phase
7b's gate. Run.txt has 68 lines in each run.

In the fourth run two more of the ten differed, both by one member: GitLab's answers to the read of
a created merge request and to a create with nothing ahead now hold `lock_version`, which they did
not in the three runs before and which GitLab's fake does not send. The app ignores the members it
does not know, and every test passed. The fake is code, so it was not changed after the gate's
passes: phase 8b brings the member into it with its first run of the live command, the one before
the gate's pictures (D335).

### The search of run.txt, and the fakes

After each run the lead searched its three run.txt, fully decoded (as written, percent-decoded and
every base64 run), for the three tokens, their halves and their Basic forms, the Azure DevOps
organization's and repository's value and GitLab's namespace and repository value: nothing was
found. The command's screen writes the organization and the namespace as placeholders in angle
brackets (D372, D384). The first three runs' console outputs (`…/gate/live-before/run.log`,
`…/gate/round-e4b323c/live.log` and `…/gate/round-0f9099a/live.log`; 11, 13 and 13 lines) hold no
line of a test's own: the runner's summary and the lines of the lock and of the run's start and end
alone. The lead searched the three and the two later runs' offline logs in the same way on
2026-11-27, after the runs: nothing was found. The fourth run's search took its three run.txt and
its two logs (`…/gate/round-68e13d1/live.log` and `live-offline.log`) for 25 such values, as
written, percent-decoded, entity-decoded, with `\u` escapes decoded and out of base64: nothing was
found.

Set side by side with ids, times, hashes, counts, the pull and merge requests' numbers, the
branches' time stamps and the made-up organization's name taken out, the first three runs differ
only in one of the app's nine requests of GitLab's `Check_3`, answered 200 in the first counted
round's run where the other two runs had 304: a conditional request, which either answer serves. The
fourth run, set beside that of 2026-11-27 in the same way, differs in GitLab's new member
`lock_version` alone. So the gate's runs showed no difference from the fakes beyond those phase 7b
accepted but that member, and nothing in the fakes changed at phase 8a's gate (ruling 112 for the
first run; rulings 116 and 144).

## What the checks share

### Conventions of every part

What every part of phase 8a relies on; each part's conventions add to these.

- **Parts and the project** (design 0.3, 0.5, 1.1, 1.15; D416, D230). One project,
  `tests/VisualCommit.VisualTests.Phase8a` (WP0's), about 45 checks for the phase, one class per part,
  `Phase8aChecks<Part>` (`Phase8aChecksL`, `Phase8aChecksI`, …, in `Phase8aChecks.<Part>[.<topic>].cs`)
  on the base `Phase8aChecks` and its support `Phase8aChecks.Support.cs`. What a part compares against
  is in `Phase8aExpectations.<Part>.cs` (`Phase8aExpectations.L`, `Phase8aExpectations.I`: texts,
  colours, ids, picture names and, for §12, each R step's session), written from this report and not
  from the app's texts, and its tests in `Phase8aExpectationTests.<part>.cs`;
  `Phase8aExpectations.Common.cs` holds `Phase = "8a"`, the sizes 1100×700 and 1920×1080,
  `PictureName` and `PinnedVersion`. The real-window pass links `Phase8aExpectations*.cs`, so those
  files use nothing of the 8a project. 8a's tests that start the app through `ShellDriver` are in this
  project (D416). Check names are the part's letter and its number in its design list; test methods
  are `Check_<ids>_<what>`. Each method stays under about 40 s alone, timed with
  `bash scripts/time-scripted-check.sh "<method>" 8a`; if part L alone passes 8 minutes, the lead moves
  it into a project of its own, as D230 did for phase 6.
- **One test method per app start** (phase 3's rule, `FreshApplication`), each on a fresh copy of its
  scenario and a fresh data folder. A notice shown through `InstanceNoticeHost` starts no session.
- **Defaults** (0.5). Dark and 1100×700 unless a check names light, 1920×1080 or the notice's own
  size. Every session has what phase 6's 17.2 and 7b give it: `GitIsolation`'s variables, the three
  providers off, `VISUALCOMMIT_KEYCHAIN=memory`, and since 8a the stand-in's three variables
  (`VISUALCOMMIT_GIT_STAND_IN`, `…_VERSION`, `…_FAILURE`) removed by `GitIsolation.MachineIndependence`
  (1.14). No test reads the machine's `PATH`, home folder, git or settings (section 1's rules).
- **The version** (1.6, 1.15; ruling 59). Every headless start gets `TestIdentity.Pinned`, so a
  scripted picture that shows the version shows `0.1.0 (1a2b3c4)` (`Phase8aExpectations.PinnedVersion`,
  in `Phase8aExpectations.Common.cs`) on every commit; the real window shows the built commit's, seven
  characters apart from its twin (part A). Parts L and I show no version.
- **Made-up data only** (ruling 63). Authors at `example.com`, paths under `/home/demo` or
  `C:\Users\demo`; the owner's name only where D409 and `LICENSE` put it (About, part A), never with an
  e-mail address. A picture that shows a temporary folder's name varies by nature, and its Notes say so.
- **Texts** (section 1's rules; ruling 58). On screen the American spelling ("License", "color").
  Every text the app shows is a constant of one texts class per area (`InstanceNoticeTexts` for part
  I), which the part's expectation tests compare with this report word for word. `…` is the single
  character U+2026. Keys are written as Windows shows them; the headless platform's command modifier is
  Control on every platform, CI's macOS job included (phase 6's rule). On screen the spelling is American
  for every text phase 8a adds, and the app's earlier texts stay as they are (`Fetch origin cancelled`,
  D113, which part K reads).
- **The guard in the harnesses** (1.11; D421). The single-instance guard runs only in `Program.Main`:
  `ShellDriver` calls `AppSession.Start` itself and never meets it, and each real-window launch has a
  data folder of its own, which gains `instance.lock` and `instance.json` and one Info line in its log
  (4.7). No check lists a data folder's files but I2's real-window launch.
- **Pictures** (0.3). `Shot(app, name)` saves under `artifacts/visual/phase-8a/scripted/` (step times
  under `artifacts/visual/phase-8a/timings/`); the real window's captures, their difference pictures and
  `run.txt` land under `artifacts/visual/phase-8a/real-window/`. The guide's pictures
  (`artifacts/guide/pictures/`) and the performance series (`artifacts/perf/phase-8a/`) lie outside
  every list of pictures. Names match `Phase8aExpectations.PictureName`,
  `^[abfgiklu]\d{1,2}[a-z0-9]{0,3}-[a-z0-9]+(-[a-z0-9]+)*$`: the part's letter, the check's number
  (`l1a`, `i2c`), a step letter running on through the check's methods in the order of its part's
  methods table, then words. Every name is unique in the report, and `Shot` refuses one saved twice in a
  run. Before a capture with no menu open and no hover asked for, `Shot` rests the pointer at the
  neutral point (760, 687 at 1100×700, in the status bar); "pointer kept" (`keepPointer`) leaves it
  where the step put it. "Rest the pointer on X until its tooltip shows" is `RestPointerOnAsync(X)` in
  the scripted run and `RealApp.RestPointerOn(X, its tooltip)` in the real window: one move onto X's
  centre, then a wait until X's tooltip is open; the capture keeps the pointer there and shows the
  tooltip, and the phrase is written only where a tooltip opens. "Move the pointer onto X" is
  `MoveMouse(X)` (the real window's `SetPointer`) alone, with no wait, written only where no tooltip
  opens there or where no picture is taken before the pointer moves on (phase 6's conventions). "Rest
  the pointer at the neutral point" is `MoveToNeutral()`. Every window picture passes
  `LayoutAudit.FindClippedText` (shortened text that shows whole in its tooltip is allowed). Part B's
  pictures carry no step letter: they keep the design's names (`b1-icon-sizes-dark`; 7.5, 12.3.4),
  which the pattern allows (open point 53).
- **Colours** (2.3, 2.5; phase 6's part L). Written by token with their values, dark and light. A
  text's colour is asserted by `TextInk.Problems` (`tests/VisualCommit.Testing/TextInk.cs`, tolerance 8:
  within the text's rectangle each channel's extreme toward the text colour lies within 8 of it, and
  more than 8 from the "replaced" colour where one is given) and by the control's brush read in the
  tree; a background as the exact colour at a sampled point clear of text; a backdrop within ±8 per
  channel of the blend. A box's rectangle holds its text alone: the template's `PART_Placeholder` (or the
  typed text), less the caret's column while the box has the focus. Ratios are WCAG 2's
  (`tests/VisualCommit.Testing/Contrast.cs`); the figures quoted are 1.5's.
- **Waits** are on conditions, never on a fixed time (`WaitUntilReadyAsync`, `WaitForIdleAsync`,
  `WaitForDialogAsync<T>()`, `Menu()`, `WaitForSettingsReadsAsync()`, the theme's `ShowsDarkTheme`).
- **Nothing confirmed** (2.5). A check that opens and cancels takes its repository's
  `ExactStateAsync()` before its first step and asserts it unchanged after each cancelled dialog and at
  its end.
- **R steps** (0.5, 1.15, 12). A step marked R is repeated in the real window. Its picture names,
  texts, colours and the session it starts from are constants in `Phase8aExpectations.<Part>.cs`, and its
  state is built only by code both projects compile.
- **The real window** (design 12; D33, D58, D224, D442, D443 as D448 amends it, D444). `Phase8aRealWindowPass`
  runs 13 methods, one launch each, in `Phase8aOrder` (L 2, A with B 1, I 3, F 4, K 2, U 1), and I1's
  second process. Each method first reads `RealApp.HighContrastIsOn()`; when it is on, the method fails,
  and run.txt says, `Windows' high contrast is on. The pass needs it off and never changes it (D224):
  turn it off and run again.` Each launch starts on a new data folder whose session holds exactly its
  twins' tabs and starting theme (D442), written before the start (`RealApp.Launch(D, session)`; a
  launch that shows the notice writes none, since its twin has none), sized 1100×700 (`Sized`; 200 %
  on the laptop) unless it shows the notice, with the scenario's copy declared before the app; it
  waits on named conditions with a limit; it rests the real pointer at the neutral point before a
  capture unless a menu is open or the step hovers; it captures the client area under the scripted
  twin's name and compares it with the twin, at most 3 % of the pixels different (the share in
  run.txt), the twin having to exist on the machine; and it ends with the app closed by its window and
  exit code 0, unless the method asserts another.
  The notice's captures go through `CompareMasked`: the capture's height divided by the scaling must lie
  within 3 px of the twin's (D459: the notice sizes itself to its content, and at 200 % its rows round
  to half pixels where the twin's round to whole ones), else the method fails with `The notice is {h}
  high and its scripted twin {t}: their layouts differ, so the masked comparison cannot hold.`; then
  `InstanceNoticeFolder`'s UI Automation bounds are painted one flat colour in the capture and, divided
  by the scaling, in a copy of the twin in the test's temporary folder (the scripted file never
  changes), and the two are compared at 5 %, the notice's own limit (D459: a small window that holds
  little but text); the folder's text is asserted through UI Automation, and so are the notice's
  heading, its body texts and its buttons' names, each of which fails the launch when UI Automation does
  not give it. Ink in a capture (`InkOf`, 12.3.3) is
  `TextInk.Of`'s rule at the capture's scale, with `TextInk.Tolerance` and the twin's "replaced"
  colour, in the element's UI Automation bounds inset to hold the text alone; a box is read unfocused,
  except the text typed into the focused `FilterBox` in launch 1 (L1's and L2's `sea`), which is read
  less the caret's column (12.3.3; the lead's ruling of 2026-11-20). Every text read has its
  rectangle: `LabelArea`, `BoxTextArea` and `TypedArea` always give one (a label whose text element UI
  Automation does not give is read in the element's inset bounds, and run.txt says so); for L6 a to c,
  read in the rectangle of `main`'s text element, a missing rectangle is a problem, noted in run.txt and
  asserted after the picture's comparison, because the comparison matches colours within 48 a channel
  (D58) and cannot tell `#7C8CFF` from `#8B9AFF` (step 19's fix, `c80689d` and `902288e` on
  `wip/p8a-realwindow`; ruling 100). A miss is reported to the lead, never met by a
  wider tolerance. No step presses anything that leaves the app (12.3.2); parts L and I touch none of
  its controls. No key is sent to a window that is not the foreground window: launch 3 (part A) and
  part I's launches 5 and 6, whose first input is a key, assert first that their window, the main
  window or the notice, is the foreground window (12.3.3, 12.3.4).
  Part B's six real-window captures have no scripted twin and are compared with none; they are
  inspected (7.5, 12.5).
- **The lagged list** (0.4, D262). 8a's project is on it: at each wave's last merge and at the merges
  of §5, §6, §9 and §10 the lead runs it whole under `VISUALCOMMIT_WATCHER_LAG_MS=1500`. A failure under
  the lag gets a fix, never a looser test.
- **Earlier pictures** (0.7; D419; ruling 3). Nothing earlier changes but what rulings 3, 13, 40, 54
  and 62 name. §2's comparison runs phase 7b's references
  (`D:/Projects/Personal/phase7b-work/gate/round-3dc0887/visual/`) against wave 1's whole run with the
  scan's boxes as the expected regions; a difference outside them is a finding. Once it passes, that
  run's scripted pictures are the references (`D:/Projects/Personal/phase8-work/references/wave1/`) of
  the later merges until wave 2's close; from then every later merge and the gate compare against the
  references of the last closed wave (wave 2's from its close,
  `D:/Projects/Personal/phase8-work/references/wave2/`, and after wave 3's close wave 3's; open point
  68) with `scripts/compare-pictures.py --expected <file>`, whose summary has the headings "Changed
  outside the expected regions", "Changed, not expected", "Expected, not changed" and "Changed size".
  Two of part L's own pictures change at later merges, `l3a-palette-placeholder` (§8's and §11's) and
  `l3f-settings-name-placeholder` (§5's and §8's), and the lead's `--expected` file for each names them
  (0.7). A third picture of 8a's own changes at later merges, part K's `k3a-palette-cancel`, at §8's
  and §11's in the palette's scroll thumb, and the lead's `--expected` file for each of those merges
  names it (0.7). Three more change at §8's merge, part F's `f12a-row-next-start`, `f12b-row-too-old`
  and `f14a-netrc-note`, in the About button's region (x 140–317, y 255–285 at 1100×700): §8's merge
  changes six of 8a's own pictures, and the lead's `--expected` file for it names all six (0.7; open
  point 67). The real-window captures are compared with phase 7b's at the gate. Every picture is
  inspected (D247).

### Part L: the contrast round

Part L covers D410's three fixes with D418's tokens (design 1.5, 2.1, 2.3): every text box's
placeholder in its own token at full opacity, in both themes (L1 to L3); the dark danger colour on
hovered, selected and control backgrounds (L4) and the dark label on the danger button (L5); and
`VcAccentOnRowBrush` on HEAD's name and on a renamed file's "R" while the row is hovered or selected, in
the five views that take it (L6). Checks L1 to L6, design 2.5's list. Its R steps are L1, L2, L4 a, L5
dark and L6 a to c (2.5, 12.3.4 launches 1 and 2): nine captures in two launches.

#### Conventions of part L

- **Code** (2.2): `Phase8aChecks.L.cs` and `Phase8aChecks.L.Helpers.cs`; `Phase8aExpectations.L.cs`
  (the colours below, the colours they replace, the texts, the picture names, and for §12 the two
  launches' sessions, names and colours); `Phase8aExpectationTests.L.cs`, which asserts each new
  colour's ratio of 4.5:1 or more on every background a check reads it on, that each new colour is
  more than 8 from the one a check tells it from (placeholder and secondary 12, accent on a row and
  accent 15, danger and lane 3 29), and that every name matches 0.3's pattern; `ShellDriver.Phase8a.Colours.cs`
  only if a helper is needed.
- **Colours by token** (1.5, D418; `Theme/Tokens.axaml`, whose other values the round keeps):

  | Token | Dark | Light | Replaced (dark; light) | Ratio (1.5) |
  |---|---|---|---|---|
  | `VcTextPlaceholderBrush` and the three `TextControlPlaceholderForeground…` keys | `#8F97A4` | `#68707D` | `#616773`; `#ADB2B8` (the secondary at Fluent's opacity 0.5) | 4.75 on `#272C36`; 5.00 on `#FFFFFF` |
  | `TextControlPlaceholderOpacity` | 1 | 1 | 0.5 | |
  | `TextControlBackground` (a box) | `#272C36` | `#FFFFFF` | kept | |
  | `TextControlForeground` (typed text) | `#E4E7EC` | `#1B1F27` | kept | 11.30; 16.51 |
  | `VcTextSecondaryBrush` (the Summary counter) | `#9BA3B0` | `#5C6572` | kept | 5.51; 5.90 |
  | `VcDangerBrush` | `#EA7D86` | `#B7323D` | `#E5606B`; kept | dark 4.55 hover, 4.70 selection, 5.18 control; light 4.57 hover |
  | `VcDangerTextBrush` (the danger button's label) | `#10121A` | `#FFFFFF` | `#FFFFFF`; kept | 6.92; 5.94 |
  | `VcAccentOnRowBrush` (new) | `#8B9AFF` | `#4353D8` | `#7C8CFF` (`VcAccentBrush`); the same as light `VcAccentBrush` | dark 4.78 hover, 4.94 selection; light 4.66 hover |
  | `VcAccentBrush`, `VcLane3Brush` | `#7C8CFF`, `#E5606B` | `#4353D8` (accent) | kept | |
  | `VcPanelBackgroundBrush` | `#1A1D24` | `#F5F6F8` | kept | |
  | `VcHoverBackgroundBrush` (a hovered row, a highlighted menu item) | `#2F3542` | `#DEE2E9` | kept | |
  | `VcSelectionBrush` (a selected row, the palette's highlighted row) | `#2A3150` | `#DDE1FA` | kept | |
  | `VcControlBackgroundBrush` (`VcActionButton` at rest) | `#272C36` | `#FFFFFF` | kept | |
  | `VcBackdropBrush` | `#99000000` | `#66000000` | kept | |

- **How each colour is read.** A step names the text, its colour, the background it lies on and, where
  the round changed it, the colour it replaces. The background is the exact colour at a point of the
  row, box or button clear of text; the text's ink is `TextInk.Problems` in its rectangle; its brush is
  read in the tree: a box's `PART_Placeholder` is visible, with `Opacity` 1 and `Foreground` the
  token's colour; a status letter's, a ref name's, a menu item's, a palette row's and a button's
  `Foreground` resolve to the colour the step names. A colour unchanged by the round (the typed text,
  the counter) is asserted without a "replaced" colour. `CommitSummary`'s rectangle ends at the box's
  right padding, 40 px from its right edge, so that `SummaryCounter`, drawn over the box's right end,
  lies outside it, in both harnesses: the scripted `PART_Placeholder` ends there already, and the real
  window's inset takes the 40 px (the counter's ink lies further toward the foreground than the
  placeholder's in both themes, so a rectangle that held it would read the counter).
- **Shown by no check** (13.4 item 2, settled). Of the dark danger's uses (2.3), part L shows the "D"
  letter (L4 c), a destructive menu item (L4 a), a destructive palette entry (L4 b), the Remotes dialog's
  "Remove" (L4 d) and the danger button (L5); the "U" letters of the stage panel and the resolver, the
  failures in the status bar, the activity log and the dashboard, the error paths and the settings
  section's error dot are proven by `ThemeTokensTests`' table (danger text on window, panel, chrome,
  control, hover, selection and row hover) and by the masked comparison over the scan's 360 dark-danger
  pictures, and shown by no check. Of the 19 boxes with a placeholder (2.3), part L shows eleven
  (`FilterBox`, `CommitSummary`, `CommitDescription`, `CommandPaletteBox`, `SearchBox`, `PickFilter`,
  `NameBox`, `RemoteNameBox`, `RemoteUrlBox`, `UserNameBox`, `UserEmailBox`); the other eight
  (`MessageSummary`, `MessageDescription`, the Name dialog's message box, the GitHub browser's filter,
  `PullRequestTitle`, `PullRequestDescription`, `PushBranchBox`, `RunnableExtraBox`) take the same keys,
  which `ThemeTokensTests.The_placeholder_has_its_own_token_at_full_opacity` and `PanelViewTests`'
  placeholder test prove reach the template, and the comparison covers their earlier pictures. A
  disabled box keeps Fluent's background (ruling 29) and no check shows one. All five styles of
  `VcAccentOnRowBrush` are shown (L6).
- **Routes** are those earlier checks use: the working-changes row by a click on graph row 0 (phase
  2); `Ctrl+Shift+E` to the left panel's filter (phase 6's keys); a branch's menu from its row in the
  left panel (phase 3); the palette by `Ctrl+Shift+P` with the pointer at the neutral point (phase 6's
  L31); the search bar by `Ctrl+F` (phase 3); "Set upstream…" (phase 3's check 28), "Create branch
  here…" (phase 3's check 1) and "Manage remotes…" (phase 3's check 22); the settings screen by
  `Ctrl+,` and its `Git` section (phase 6's part S); the comparison by a drop of one label on another
  (phase 5's FD11); "File history" from a file row's menu (phase 5). Every dialog is closed unconfirmed.

#### Test methods and app starts (part L)

Seven methods, seven starts, each on a fresh data folder. Methods 1 and 2 are the twins of the real
window's two launches and take their steps in the same order.

| # | Test method | Checks | Start and what is set before it | Window, theme | Pictures |
|---|---|---|---|---|---|
| 1 | `Check_L1_L5_L2_changes_placeholders_and_danger_button` | L1, L5 dark, L2, L5 light | one tab on a fresh "changes" (`Scenarios.ChangesAsync()`) | 1100×700, dark; light from step 8 (`ThemeSwitch`) | `l1a`, `l1b`, `l5a`, `l2a`, `l2b`, `l5b` |
| 2 | `Check_L4a_L6_graph_danger_item_and_head_row` | L4 a, L6 a to c | one tab on a fresh "graph" (`Scenarios.GraphAsync()`) | 1100×700, dark | `l4a`, `l6a`, `l6b`, `l6c` |
| 3 | `Check_L3_placeholders_in_every_other_box` | L3 | one tab on a fresh "graph" | 1100×700, dark | `l3a` to `l3f` |
| 4 | `Check_L4_danger_text_on_rows_and_controls` | L4 b to d | one tab on a fresh "graph" | 1100×700, dark | `l4b` to `l4f` |
| 5 | `Check_L6_renamed_file_on_rows` | L6 d to f | one tab on a fresh "graph" | 1100×700, dark | `l6d` to `l6h` |
| 6 | `Check_L6_staged_rename_on_rows` | L6 g | one tab on a fresh "changes" | 1100×700, dark | `l6i`, `l6j` |
| 7 | `Check_L6_head_row_light` | L6 h | one tab on a fresh "graph"; `settings.json` `{"theme": "Light"}` | 1100×700, light | `l6k`, `l6l`, `l6m` |

#### Steps and expected results (part L)

A step numbered in a method runs on from that method's last step in an earlier check.

**L1. Placeholders in their own token, dark** (R; D410, D418; design 1.5, 2.3, 2.5). Method 1.

Steps:
1. Open the tab on the fresh "changes"; wait until it is ready and the graph drawn. Take `ExactStateAsync()`.
2. Click graph row 0, the working-changes row; wait for the stage panel and its lists. Screenshot
   (`l1a-placeholders-dark`).
3. Press `Ctrl+Shift+E`; wait until `FilterBox` has the keyboard focus. Capture a frame (`app.Capture()`,
   not saved).
4. Type `sea`. Screenshot (`l1b-filter-typed-dark`).
5. Empty the filter (`Ctrl+A`, `Backspace`); wait until the left panel lists `main` again.

Expected:
- After step 2: `FilterBox`, `CommitSummary` and `CommitDescription` are empty, none has the focus, and
  each shows its placeholder, `Filter`, `Summary` and `Description`. In each box `PART_Placeholder` is
  visible, `Opacity` 1, `Foreground` `#8F97A4`; its ink is `#8F97A4` on the box's `#272C36`, more than 8
  from `#616773`. `TextControlPlaceholderOpacity` resolves to 1 in the dark variant. `SummaryCounter`
  reads `72`, its ink `#9BA3B0`, more than 8 from `#8F97A4`, so the counter does not read as the
  placeholder (D418).
- After step 3: `FilterBox` has the focus and is still empty; its placeholder's ink is as after step 2,
  the caret's column left out.
- After step 4: `FilterBox` holds `sea`, its ink `#E4E7EC` on `#272C36`; its `PART_Placeholder` is not
  visible.
- After step 5: `FilterBox` is empty.

**L2. Placeholders in their own token, light** (R; as L1). Method 1, after L5's step 7.

Steps:

8. Click `ThemeSwitch`; wait until the window shows the light theme (`ShowsDarkTheme` false). Screenshot
   (`l2a-placeholders-light`).
9. Press `Ctrl+Shift+E`; wait until `FilterBox` has the focus; capture a frame (not saved). Type `sea`.
   Screenshot (`l2b-filter-typed-light`).
10. Empty the filter as in step 5.

Expected:
- After step 8: the three boxes empty and unfocused, each placeholder's `PART_Placeholder` visible,
  `Opacity` 1, `Foreground` `#68707D`, its ink `#68707D` on `#FFFFFF`, more than 8 from `#ADB2B8`;
  `TextControlPlaceholderOpacity` 1 in the light variant; `SummaryCounter` `72`, ink `#5C6572`, more
  than 8 from `#68707D`.
- After step 9: on the frame before typing, the focused, empty `FilterBox`'s placeholder as after step 8,
  the caret's column left out; after typing, `sea` in ink `#1B1F27` on `#FFFFFF`, no placeholder.
- After step 10: `FilterBox` empty.

**L3. The placeholder in every other kind of box, dark** (not R; design 2.3, 2.5). Method 3.

Steps:
1. Open the tab on the fresh "graph"; wait until ready. Take `ExactStateAsync()`. Rest the pointer at
   the neutral point.
2. Press `Ctrl+Shift+P`; wait until the palette is open and `CommandPaletteBox` has the focus.
   Screenshot (`l3a-palette-placeholder`). Press Esc; wait until the palette has closed.
3. Press `Ctrl+F`; wait until the search bar shows with `SearchBox` focused, its mode `Commits`.
   Screenshot (`l3b-search-placeholder`). Press Esc; wait until the search bar has closed.
4. Click `Local branches › feature` (the folder opens); right-click `Local branches › feature › login`;
   click `Set upstream…`; wait for the Pick dialog `Set upstream for feature/login` with `PickFilter`
   focused. Screenshot (`l3c-pick-filter-placeholder`). Press Esc; wait until no dialog shows.
5. Right-click the graph row of "Add settings page" (HEAD's commit); click `Create branch here…`; wait
   for the dialog `Create branch` with `NameBox` focused. Screenshot (`l3d-branch-name-placeholder`).
   Click `CancelButton`; wait until no dialog shows.
6. Right-click the left panel's `Remotes` header; click `Manage remotes…`; wait for the Remotes dialog
   listing `origin`; click `AddRemoteButton`; wait until `RemoteNameBox` has the focus. Screenshot
   (`l3e-remote-form-placeholders`). Press Esc until no dialog shows.
7. Rest the pointer at the neutral point; press `Ctrl+,`; click `SettingsNavGit`; wait for the
   section's reads. Screenshot (`l3f-settings-name-placeholder`). Press Esc; wait until the screen has
   closed.

Expected:
- In each picture the named boxes are empty; each placeholder's `PART_Placeholder` is visible, `Opacity`
  1, `Foreground` `#8F97A4`, and its ink `#8F97A4` on `#272C36`, more than 8 from `#616773`, the caret's
  column left out of a focused box: `l3a` `CommandPaletteBox` (focused), `Search commands, branches,
  tags, stashes, remotes, repositories and workspaces`; `l3b` `SearchBox` (focused), `Message, author or
  SHA`; `l3c` `PickFilter` (focused), `Filter`; `l3d` `NameBox` (focused), `Branch name`; `l3e`
  `RemoteNameBox` (focused), `Name`, and `RemoteUrlBox`, `URL`; `l3f` the Git section on `All
  repositories (global)`, `UserNameBox` and `UserEmailBox`, unfocused, both `Not set` (the session's
  global file holds neither, as phase 6's `s14c-git-global` shows).
- After each closing step: no palette, search bar or dialog shows; `ExactStateAsync()` unchanged. After
  step 7 `settings.json` is unchanged and the session's global git file was not written (phase 6's L31
  step 5).

**L4. Danger text on hovered, selected and control backgrounds, dark** (R: a; D410; design 2.3, 2.5).
Method 2 (a), then method 4 (b to d).

Steps, method 2:
1. Open the tab on the fresh "graph"; wait until ready. Take `ExactStateAsync()`.
2. Click `Local branches › feature` (the folder opens); click `Local branches › feature › login` (the row
   is selected and has the keyboard focus). Press `Shift+F10`; wait for the menu headed `feature/login`.
   Press Down until `Delete feature/login…` is highlighted. Screenshot, pointer kept
   (`l4a-delete-item-menu`). Press Esc; wait until no menu shows.

Steps, method 4:
1. Open the tab on the fresh "graph"; wait until ready. Take `ExactStateAsync()`. Rest the pointer at
   the neutral point.
2. Press `Ctrl+Shift+P`; type `delete main`; wait until the first row reads `Delete main on origin…`
   and is highlighted. Screenshot (`l4b-delete-entry-palette`). Press Esc; wait until the palette has
   closed.
3. Click the graph row of "Add settings page"; wait for its details. Rest the pointer on the details'
   row of `docs/notes.txt` until its tooltip, `docs/notes.txt`, shows. Screenshot, pointer kept
   (`l4c-deleted-file-hovered`).
4. Click that row; wait for its diff. Screenshot (`l4d-deleted-file-selected`).
5. Right-click the left panel's `Remotes` header; click `Manage remotes…`; wait for `origin`'s row.
   Screenshot (`l4e-remove-button-at-rest`).
6. Move the pointer onto `origin`'s `RemoteRemoveButton` (it has no tooltip). Screenshot, pointer kept
   (`l4f-remove-button-hovered`).
7. Press Esc until no dialog shows.

Expected (every ink more than 8 from `#E5606B`, every `Foreground` `#EA7D86`):
- Method 2, step 2: the menu's highlighted item is `Delete feature/login…`, enabled and destructive; its
  label's ink `#EA7D86` on the highlight `#2F3542` (4.55:1).
- Method 4, step 2: the palette's first row `Delete main on origin…`, its detail `origin/main`, enabled,
  destructive (`ShowsDanger`) and highlighted: its label's ink `#EA7D86` on `#2A3150` (4.70:1).
- Step 3: the "D" (`FileStatus`) of `docs/notes.txt`, its row hovered: ink `#EA7D86` on `#2F3542`; the
  row's tooltip open, reading `docs/notes.txt`.
- Step 4: the same row selected (its diff open), the pointer at the neutral point: ink `#EA7D86` on
  `#2A3150`.
- Step 5: `RemoteRemoveButton` `Remove` at rest: ink `#EA7D86` on `#272C36` (5.18:1).
- Step 6: the same button hovered: ink `#EA7D86` on `#2F3542`.
- `VcLane3Brush` still resolves to `#E5606B` in the dark variant (the graph's lane 3 is unchanged).
- At each method's end: `ExactStateAsync()` unchanged; no backup ref, no remote removed.

**L5. The danger button: the dark label, and light kept** (R: dark; D410, D418; design 2.3, 2.5).
Method 1, after L1's step 5 (dark) and after L2's step 10 (light).

Steps, dark, after L1's step 5:

6. Move the pointer onto the unstaged list's row of `src/Calculator.cs`; wait until its
   `RowDiscardButton` shows; click it; wait for the confirmation. Screenshot (`l5a-discard-dialog-dark`).
7. Click `CancelButton`; wait until no dialog shows.

Steps, light, after L2's step 10:

11. As step 6. Screenshot (`l5b-discard-dialog-light`).
12. As step 7.

Expected:
- After step 6: the confirmation `Discard changes?` with the question `Discard the changes to
  Calculator.cs?` and the note `A snapshot is saved first, so the changes can be restored.`, over the
  backdrop; `CancelButton` `Cancel` has the keyboard focus; `ConfirmButton` `Discard` has the class
  `danger`. Its background, at a point clear of its label, is `#EA7D86` (replaced `#E5606B`); its
  label's ink `#10121A` on it (6.92:1), more than 8 from `#FFFFFF`; its `Foreground` is
  `VcDangerTextBrush`, resolving to `#10121A`. The backdrop `#99000000` over the window, asserted as
  phase 6's L31 asserts it.
- After step 11: the same dialog in light: the background `#B7323D`, the label's ink `#FFFFFF` (5.94:1),
  `VcDangerTextBrush` resolving to `#FFFFFF`, the backdrop `#66000000`, `Cancel` focused.
- After steps 7 and 12: no dialog; `src/Calculator.cs` still modified and unstaged; `ExactStateAsync()`
  unchanged.

**L6. The accent on hovered and selected rows** (R: a to c; D410, D418; design 2.2, 2.3, 2.5). Methods
2, 5, 6 and 7.

Steps, method 2, after L4 a:

3. Rest the pointer at the neutral point. Screenshot (`l6a-head-idle`).
4. Move the pointer onto the centre of `Local branches › main`'s row (`MoveMouse`, design 2.5 b). The
   centre lies right of `main`'s text, and `RefName`'s tooltip opens only over its text
   (`ShellDriver.RefRowNamePoint`), so no tooltip opens. Screenshot, pointer kept (`l6b-head-hovered`).
5. Click the row; rest the pointer at the neutral point. Screenshot (`l6c-head-selected`).

Steps, method 5:
1. Open the tab on the fresh "graph"; wait until ready. Take `ExactStateAsync()`.
2. Click the graph row of "Add settings page"; wait for its details; rest the pointer at the neutral
   point. Screenshot (`l6d-renamed-idle`).
3. Rest the pointer on the details' row of `src/main-app.txt` (from `src/app.txt`) until its tooltip,
   `src/main-app.txt` and `renamed from src/app.txt` on two lines, shows. Screenshot, pointer kept
   (`l6e-renamed-hovered`).
4. Click the row; wait for its diff; rest the pointer at the neutral point. Screenshot
   (`l6f-renamed-selected`).
5. Close the diff (`CloseDiffButton`). Drag `main`'s label in the graph onto `origin/main`'s and choose
   `Compare main with origin/main` (From `origin/main`, To `main`); wait for the comparison's file list.
   Click its row of `src/main-app.txt`; wait for its diff; rest the pointer at the neutral point.
   Screenshot (`l6g-compare-renamed-selected`).
6. Close the diff (`CloseDiffButton`), then the comparison (`CompareClose`); wait until the graph shows
   (`ShowsGraph`): closing the comparison alone leaves its diff in the graph area. Click the graph row of
   "Add settings page"; right-click its details' row of `src/main-app.txt`; click `File history`; wait
   for the page's rows. Click the row of "Add settings page", the page's first; wait until the page's
   diff of that row is read (its side label the row's short SHA, its file `src/main-app.txt`, its body
   no longer loading); rest the pointer at the neutral point. Screenshot
   (`l6h-history-renamed-selected`).

Steps, method 6:
1. Open the tab on the fresh "changes"; wait until ready. Take `ExactStateAsync()`.
2. Click graph row 0; wait for the stage panel and its lists. Rest the pointer on the staged list's row
   of `src/helpers.py` (from `src/util.py`) until its tooltip, `src/helpers.py` and `renamed from
   src/util.py` on two lines, shows. Screenshot, pointer kept (`l6i-staged-renamed-hovered`).
3. Click the row; wait for its diff; rest the pointer at the neutral point. Screenshot
   (`l6j-staged-renamed-selected`).

Steps, method 7 (light from the start):
1. Open the tab on the fresh "graph"; wait until ready, the window light. Take `ExactStateAsync()`.
2. to 4. As method 2's steps 3 to 5. Screenshots (`l6k-head-idle-light`, `l6l-head-hovered-light`,
   `l6m-head-selected-light`).

Expected:
- `main`'s name (`TextBlock.refName.head`), method 2: step 3, the row neither hovered nor selected: ink
  `#7C8CFF` (`VcAccentBrush`) on `#1A1D24`, more than 8 from `#8B9AFF`; step 4, hovered: `#8B9AFF`
  (`VcAccentOnRowBrush`) on `#2F3542` (4.78:1), more than 8 from `#7C8CFF`, and no tooltip is open
  (`ToolTip.GetIsOpen` of `RefName` false); step 5, the row `selected` (and `feature/login`'s no
  longer): `#8B9AFF` on `#2A3150` (4.94:1), more than 8 from `#7C8CFF`. Its `Foreground` is the colour
  of each step.
- The "R" (`FileStatus`) of `src/main-app.txt`, method 5: step 2 idle, `#7C8CFF` on `#1A1D24`, more than
  8 from `#8B9AFF`; step 3 hovered (its tooltip open), `#8B9AFF` on `#2F3542`; step 4 selected,
  `#8B9AFF` on `#2A3150`; in steps 2 to 4 the "D" of `docs/notes.txt` stays `#EA7D86`. Step 5: the
  comparison lists `src/main-app.txt` as renamed from `src/app.txt` (2.5 asks the builder to confirm
  it), its "R", selected, `#8B9AFF` on `#2A3150`. Step 6: the file history's row of "Add settings page"
  shows "R", selected (`ListBoxItem:selected`), `#8B9AFF` on `#2A3150`, and the page's diff shows
  `No changes to the file's content.`, as `l6f` does for the same file at the same commit (the commit
  only renames the file). Each hovered or selected "R" more than 8 from `#7C8CFF`.
- The "R" of `src/helpers.py`, method 6: step 2 hovered (its tooltip open), `#8B9AFF` on `#2F3542`;
  step 3 selected, `#8B9AFF` on `#2A3150`.
- Method 7: `main`'s name `#4353D8` in all three states (light `VcAccentOnRowBrush` equals light
  `VcAccentBrush`): on `#F5F6F8` idle, `#DEE2E9` hovered (4.66:1; no tooltip open, as in method 2),
  `#DDE1FA` selected.
- At each method's end `ExactStateAsync()` unchanged.

#### Texts these checks rely on (part L)

The round shows no new text (2.3). The texts the steps pass through, as the code has them on
`bea1bfb`: the placeholders `Filter` (`FilterBox`, `PickFilter`), `Summary`, `Description`, `Search
commands, branches, tags, stashes, remotes, repositories and workspaces`
(`CommandPaletteViewModel.Placeholder`), `Message, author or SHA` (`SearchViewModel.Placeholder`,
`Commits`), `Branch name`, `Name`, `URL`, `Not set` (`SettingsTexts.NotSet`); the counter `72`
(`WorkingChangesViewModel.SummaryLimit`); the items `Set upstream…`, `Create branch here…`, `Manage
remotes…`, `Delete feature/login…`, `File history`, `Compare main with origin/main`; the Pick dialog's
title `Set upstream for feature/login`; the Name dialog's `Create branch`; the palette's row `Delete main
on origin…` with `origin/main`; the Remotes dialog's `Remove` and `Add remote`; the settings scope `All
repositories (global)`; the discard confirmation `Discard changes?`, `Discard the changes to
Calculator.cs?`, `A snapshot is saved first, so the changes can be restored.`, `Cancel`, `Discard`; the
file rows' tooltips (`ChangedFileRow.ToolTip`, `CommitDetailsRows.cs:144`, the path and, for a rename,
its origin on a second line) `docs/notes.txt`, `src/main-app.txt` / `renamed from src/app.txt` and
`src/helpers.py` / `renamed from src/util.py`.

#### The real window (part L)

Two launches (12.3.4 launches 1 and 2), each with exactly its twin method's tab and starting theme
(D442), 1100×700, dark; nine captures, each compared with its scripted twin by name (at most 3 %), and
the inks read by `InkOf`.

1. `Check_L_changes_placeholders_and_danger_button` (twin: method 1; "changes", one tab). L1: a real
   click on graph row 0; the ink of `FilterBox`, `CommitSummary` and `CommitDescription`, each
   unfocused, is `#8F97A4` on `#272C36` (`CommitSummary`'s rectangle ending at its right padding,
   40 px, so that `SummaryCounter` lies outside it); capture `l1a-placeholders-dark`. `Ctrl+Shift+E` and
   `sea` on the real keyboard: its ink `#E4E7EC`, read in the focused `FilterBox` less the caret's
   column; `l1b-filter-typed-dark`; the filter emptied. L5 dark: the discard of `src/Calculator.cs`
   asked as method 1 asks it (the real pointer moved onto the row, a real click on `RowDiscardButton`
   once it shows); a spot of the danger button `#EA7D86` (`AssertColour`), its label's ink `#10121A`;
   `l5a-discard-dialog-dark`; Cancel; `git status --porcelain` still lists `src/Calculator.cs`
   modified. A real click on
   `ThemeSwitch`; L2: the same three boxes, unfocused, `#68707D` on `#FFFFFF`; `l2a-placeholders-light`;
   `Ctrl+Shift+E` and `sea` on the real keyboard: its ink `#1B1F27` on `#FFFFFF`, less the caret's
   column; `l2b-filter-typed-light`.
2. `Check_L_graph_danger_item_and_head_row` (twin: method 2; "graph", one tab). L4 a: `feature/login`'s
   menu by a real `Shift+F10`, real Down until `Delete feature/login…` is highlighted: its ink
   `#EA7D86` on `#2F3542`; `l4a-delete-item-menu` (pointer kept); Esc. L6: `main`'s row a) the pointer
   at the neutral point: `#7C8CFF`; `l6a-head-idle`; b) the pointer at the row's centre: `#8B9AFF` on
   `#2F3542`; `l6b-head-hovered` (pointer kept); c) a real click on the row, the pointer at the neutral
   point: `#8B9AFF` on `#2A3150`; `l6c-head-selected`.

Unverified until D246's runs (2.9 item 6, 12.9): full-coverage ink at 200 % under ClearType, and that
no tooltip opens over `main`'s row in the real `l6b`, as none does in its twin.

### Part I: one instance per data folder

Part I covers the single-instance guard and its notice (design 1.11, 4.3; D421, D422, D448): a second
start on the same data folder hands over to the first and exits 0 (I1, real window only, since no
harness runs `Program.Main`); and the notice shown when the first does not answer, with its "Try
again", in dark on Windows (I2) and in light on Linux (I3). Its R steps are I1 and I2 (4.6, 12.3.4
launches 4 to 6): three launches, I1's second process and three captures, each compared with its
folder line masked.

#### Conventions of part I

- **Code** (4.2): `InstanceNoticeHost.cs` (1.11), `Phase8aChecks.I.cs`, `Phase8aExpectations.I.cs`
  (`Phase8aExpectations.I`: the texts below word for word, the ids, the picture names, the made-up
  folders, the log lines' fragments §12 reads, and `InstanceNoticeFolder`, the element D448 masks),
  `Phase8aExpectationTests.I.cs` (`InstanceNoticeTexts`' texts equal `Phase8aExpectations.I`'s; every
  name matches 0.3's pattern); §12's methods in `Phase8aRealWindowPass.I.cs`.
- **The notice in the headless app** (4.6; 1.11). `InstanceNoticeHost.Show(GuidancePlatform platform,
  string folder, ThemeVariant theme)` shows `InstanceNoticeWindow` over `InstanceNoticeViewModel` with
  the platform's sentence, the folder given and the theme set on the window's own
  `RequestedThemeVariant`, and a fake try in place of the guard, which a step holds and answers; §4's
  builder may give the host optional parameters after these three for that try (1.11; the lead's
  ruling of 2026-11-20). No guard, no session, no data folder. A picture is the notice's own frame
  (`CaptureRenderedFrame`), 480 wide, as high as its content, at scale 1. The folders are made up
  (ruling 63): `C:\Users\demo\AppData\Roaming\VisualCommit` (I2) and `/home/demo/.config/VisualCommit`
  (I3). §9's sweep shows the notice the same way.
- **The notice** (4.3.4). Window `InstanceNotice`, `Title` `VisualCommit`, width 480, `SizeToContent`
  height, not resizable, centred on the screen, background `VcPanelBackgroundBrush`, text
  `VcTextPrimaryBrush`, font size 12.5, padding 20. Top to bottom: the heading `InstanceNoticeHeading`
  (`dialogTitle`); the folder `InstanceNoticeFolder` (`TrimmedTextBlock`, class `dialogRepository`,
  `TextTrimming` `LeadingCharacterEllipsis`: one line, never wrapped; its text, `ToolTip.Tip` and
  automation name the data folder's full path, D448); the body `InstanceNoticeBody` (`dialogText`); the
  platform's sentence `InstanceNoticeIfNoWindow` (`dialogText`); the status `InstanceNoticeStatus`
  (`dialogWarning`), only after an unanswered try; then `dialogButtons`, right-aligned, left to right,
  `InstanceNoticeClose` `Close` (`VcActionButton`) and `InstanceNoticeTryAgain` `Try again`
  (`VcPrimaryButton`, `IsDefault`), which has the focus at open. Tab goes round the two buttons; Enter
  is "Try again"; Esc, the title bar's close and Alt+F4 are "Close". Each button's automation name is
  its text; the window's `AutomationProperties.Name` is the heading and its `AutomationProperties.HelpText`
  the body, one space and the platform's sentence (4.3.4; the lead's ruling of 2026-11-20). While a try
  runs, "Try again" reads `Trying…` and is disabled; an unanswered try shows the status and enables
  "Try again", which gets the focus back, described by the status: its `AutomationProperties.HelpText`
  is the view model's `StatusLine`, empty before an unanswered try (D463 (3)).
- **Colours** (tokens the round keeps; 1.5's rule that new views set no colour of their own):
  background `#1A1D24` dark, `#F5F6F8` light; the heading, body and sentence `#E4E7EC` dark, `#1B1F27`
  light; the folder line (`VcTextSecondaryBrush`) `#9BA3B0` dark, `#5C6572` light; the status
  (`VcWarningBrush`) `#E0A23B` dark, `#895A17` light.
- **Outcomes and exit codes** (4.3.4; ruling 67; D422). The headless checks read the notice's outcome
  from its view model (`NoticeOutcome` `HandedOver`, `StartHere` or `Closed`); the exit codes and the
  start after a freed lock are proven in the real window alone: 0 after a hand-over before any window
  (launch 4, I1's second process), 2 after "Close" (launch 5), and 0 after "Try again" starts the app in
  the same process once the lock is freed (launch 6, D422). The notice's own hand-over (`HandedOver`,
  exit 0) has no real-window run: `InstanceNoticeViewModelTests` prove the outcome, and the lead reads
  the code that gives it exit code 0 in review (4.3.4, 4.9).
- **By hand at the gate** (0.5, 4.6): a second start while the app is behind another window. The lead
  gives the owner a `.cmd` file outside the repository that sets CLAUDE.md's isolating variables
  (`VISUALCOMMIT_DATA_DIR` to a folder of its own, `GIT_CONFIG_NOSYSTEM=1`, `GIT_CONFIG_GLOBAL` to an
  empty file of its own, `XDG_CONFIG_HOME` to an empty folder, `VISUALCOMMIT_KEYCHAIN=memory`, and
  `VISUALCOMMIT_GITHUB_URL`, `VISUALCOMMIT_AZURE_DEVOPS_URL` and `VISUALCOMMIT_GITLAB_URL` set to `none`)
  and starts the Release build; the owner starts it twice, the second time while another window is in
  front of the first, and the report notes what came to the front. macOS's second start (`open -n`,
  Terminal) goes to 8b's Mac checklist.

#### Test methods and app starts (part I)

| # | Test method | Checks | Start | Window, theme | Pictures |
|---|---|---|---|---|---|
| 1 | `Check_I2_notice_dark_try_unanswered` | I2 | `InstanceNoticeHost.Show(GuidancePlatform.Windows, @"C:\Users\demo\AppData\Roaming\VisualCommit", ThemeVariant.Dark)`, its try held | the notice, 480 wide, dark | `i2a`, `i2b`, `i2c` |
| 2 | `Check_I3_notice_light_by_keys` | I3 | `InstanceNoticeHost.Show(GuidancePlatform.Linux, "/home/demo/.config/VisualCommit", ThemeVariant.Light)` | the notice, 480 wide, light | `i3a` |

I1 is the real window's `Check_I1_second_start_hands_over` alone (`Phase8aRealWindowPass.I.cs`).

#### Steps and expected results (part I)

**I1. A second start on the same data folder hands over** (real window only; D421, D448; design 4.3.1
to 4.3.5, 4.6, 12.3.4 launch 4). `Check_I1_second_start_hands_over`: a new data folder D, a session of
one empty tab, 1100×700, dark. Not scripted: no harness runs `Program.Main`.

Steps:
1. `RealApp.Launch(D, session)` with a session of one empty tab, written into D before the start (D442),
   so that step 2 has a `session.json` to read; `Sized` 1100×700; wait until the welcome page shows.
2. `Minimise()` the app's window; wait until `IsIconic`. Read the bytes of D's `session.json` and
   `instance.json`.
3. `StartBeside(D, …)` with the same executable and the same environment.
4. Close the app by its window.

Expected:
- After step 1: D holds `instance.lock` and `instance.json`, whose `v` is 1 and `pid` the app's; D's log
  has `This VisualCommit holds the data folder {D}: a second start on it is sent here.` once.
- After step 3: the second process exits with code 0 within 10 s, having shown no window; within 2 s
  the app's window is not iconic and is visible on the desktop (`IsIconic` false,
  `IsVisibleOnDesktop` true). `ForegroundIsThis` is written to run.txt, not asserted: the test host is
  not the foreground process, so Windows may flash the taskbar button instead (4.3.3). D's log holds the
  second's `VisualCommit already runs on the data folder {D} (process {the app's pid}); it was asked to
  come to the front, and this start ends.` and the app's `A second VisualCommit (process {the second's
  pid}) started on this data folder: answered activated.` `session.json`'s and `instance.json`'s bytes
  are those read in step 2: a `Held` guard's `Dispose` touches no file (1.11, D448).
- After step 4: the app exits with code 0.

**I2. The notice, dark, and a "Try again" left unanswered** (R; D421, D422, D448; design 4.3.4, 4.6,
12.3.4 launches 5 and 6). Method 1.

Steps:
1. Show the notice (the method's start); wait until it is shown and `InstanceNoticeTryAgain` has the
   keyboard focus. Screenshot (`i2a-notice-dark`).
2. Press Enter; the fake try is held. Wait until `InstanceNoticeTryAgain` reads `Trying…`. Screenshot
   (`i2b-notice-trying`).
3. Answer the held try with no answer (`NoticeRetry.NoAnswer`); wait until `InstanceNoticeStatus`
   shows. Screenshot (`i2c-notice-no-answer`).
4. Press Esc.

Expected:
- After step 1: the frame is 480 wide; the background `#1A1D24` at a point clear of text. Top to
  bottom, as the conventions give them: `VisualCommit is already running`; the folder line
  `C:\Users\demo\AppData\Roaming\VisualCommit`, one line high, whole (it fits: no ellipsis), its ink
  `#9BA3B0`, its `ToolTip.Tip` and automation name the same path; the body `Another VisualCommit uses the
  same data folder but did not answer. Switch to its window, or close it and start VisualCommit
  again.`; the sentence `If no VisualCommit window is open, end VisualCommit in Task Manager, then
  choose Try again.`; the heading, body and sentence in ink `#E4E7EC`; no `InstanceNoticeStatus`
  (not visible); then `Close` and `Try again`, right-aligned in that order, both enabled, `Try again`
  with the keyboard focus. The window's automation name `VisualCommit is already running`, its help
  text the body, one space and the Windows sentence; the buttons' automation names `Close` and `Try
  again`. Read in the tree, since neither the frame nor the real capture shows the title bar: the window
  `InstanceNotice` has `Title` `VisualCommit`, `CanResize` false and `SizeToContent` `Height`;
  `InstanceNoticeClose` has the theme `VcActionButton`, `InstanceNoticeTryAgain` the theme
  `VcPrimaryButton` and `IsDefault` true; `InstanceNoticeFolder` is a `TrimmedTextBlock` with
  `TextTrimming` `LeadingCharacterEllipsis` and `TextWrapping` `NoWrap`. No text cut. The view model has
  no outcome yet.
- After step 2: `InstanceNoticeTryAgain` reads `Trying…` and is disabled, and it and `InstanceNoticeClose`
  have the bounds they had after step 1 (the button keeps its width through a try); `Close` enabled; no status;
  the frame as high as after step 1.
- After step 3: `InstanceNoticeStatus` reads `It still did not answer.`, below the sentence and above
  the buttons, its ink `#E0A23B`; `InstanceNoticeTryAgain` reads `Try again`, enabled, with the keyboard
  focus; the frame taller than after step 1 by the status's line and its margin.
- After step 4: the outcome is `Closed`; the window has closed.

**I3. The notice, light, on Linux, by the keys** (not R; design 4.3.4, 4.6). Method 2.

Steps:
1. Show the notice; wait until `InstanceNoticeTryAgain` has the focus. Screenshot (`i3a-notice-light`).
2. Press Tab. 3. Press Tab. 4. Press Shift+Tab. 5. Press Space.

Expected:
- After step 1: as I2 after step 1, in light: the background `#F5F6F8`, the heading, body and sentence in
  ink `#1B1F27`, the folder line `/home/demo/.config/VisualCommit` in ink `#5C6572`, and the sentence `If
  no VisualCommit window is open, end VisualCommit in your system monitor, then choose Try again.`; the
  help text the body, one space and that sentence.
- After steps 2, 3 and 4 the keyboard focus is on `InstanceNoticeClose`, `InstanceNoticeTryAgain` and
  `InstanceNoticeClose`; the fake try was never asked; "Try again" still reads `Try again`.
- After step 5: the outcome is `Closed`; the window has closed; the fake try was never asked.

#### Texts these checks rely on (part I)

`InstanceNoticeTexts` (4.3.4), word for word: the title `VisualCommit`; the heading `VisualCommit is
already running`; the body `Another VisualCommit uses the same data folder but did not answer. Switch to
its window, or close it and start VisualCommit again.`; the sentences, Windows `If no VisualCommit window
is open, end VisualCommit in Task Manager, then choose Try again.`, macOS `If no VisualCommit window is
open, quit VisualCommit in Activity Monitor, then choose Try again.` (no check shows it) and Linux `If no
VisualCommit window is open, end VisualCommit in your system monitor, then choose Try again.`; the
buttons `Try again`, `Trying…` and `Close`; the status `It still did not answer.`

The log lines the real window reads (4.3.5), `{folder}` the data folder and `{pid}` a process id: `This
VisualCommit holds the data folder {folder}: a second start on it is sent here.`; `VisualCommit already
runs on the data folder {folder} (process {pid}); it was asked to come to the front, and this start
ends.`; `A second VisualCommit (process {pid}) started on this data folder: answered activated.`;
`VisualCommit holds the data folder {folder} but did not answer (no instance.json).`

#### The real window (part I)

Three launches (12.3.4 launches 4 to 6), each on a data folder D of its own, and I1's second process.
The notice is never sized; its captures are compared with `CompareMasked`.

4. `Check_I1_second_start_hands_over`: I1's steps and results above.
5. `Check_I2_notice_and_exit_code_2`. The test opens D's `instance.lock` (`AppPaths.InstanceLockFile`)
   with `FileShare.None` and holds it, with no `instance.json`. `RealApp.Launch(D)` without a session:
   neither `session.json` nor `settings.json` is written into D before the start, since the notice's
   twin has none (the notice is then dark, 4.3.4). Within 15 s the process's main window is the notice.
   `InstanceNoticeFolder`'s automation name is D's path. Before the first picture and any key (D459; the
   first runs took `i2a` with the notice behind another window): the notice is the foreground window
   (`ForegroundIsThis`) and `InstanceNoticeTryAgain` has the keyboard focus (UI Automation's focused
   element). If either fails, a real click on the notice's title bar (its non-client area, which gives
   no control the focus) and both asserted again within 5 s; else the method fails before any picture
   and any key, with `The notice is not the foreground window with Try again focused: a real Enter would
   reach another window.` Then the notice's words are read by name through UI Automation and held to the
   twin's (`InstanceNoticeHeading`, `InstanceNoticeBody`, `InstanceNoticeIfNoWindow`,
   `InstanceNoticeClose`, `InstanceNoticeTryAgain`; a word that is not given fails), and `CompareMasked`
   with `i2a-notice-dark`. Then a real Enter, as the scripted twin presses it (4.6; the lead's ruling of
   2026-11-20); while `InstanceNoticeTryAgain` reads `Trying…` and is disabled, `CompareMasked` with
   `i2b-notice-trying`. Within 10 s `InstanceNoticeStatus` reads `It still did not answer.`;
   `CompareMasked` with `i2c-notice-no-answer`. A real click on `InstanceNoticeClose`: the process exits
   with code 2 within 5 s; D holds `instance.lock`, `logs/` and the launch's own `harness/`, nothing
   else (no session started, nothing written); D's log holds the Warning `VisualCommit holds the data
   folder {D} but did not answer (no instance.json).`
6. `Check_I2_notice_try_again_starts_here`. As launch 5 up to the notice, without a session as there.
   The test releases the lock; the guard of launch 5 (the notice the foreground window and
   `InstanceNoticeTryAgain` focused, the title-bar click only if not, no key until both hold); a real
   Enter, as the twin presses it: within 15 s `OtherWindowOfProcess` finds the main window, with
   `GitStatus` in it, and the notice has closed; `instance.json`'s `pid` is the app's. That window
   closed by its window: exit code 0 within 15 s (D422).

### Part F: first run: git's detection, guidance and setting

Part F covers the first run (R4; D405, D423, D424, D449, D453; design 5): one screen, `GitSetup`, in the
welcome page's place on every empty tab while git is missing, chosen and gone, too old or not working,
or while the askpass helper is missing (git working); its texts by state and platform (Windows, macOS,
Linux, the guidance's), git's own words for a git that does not work, a broken `~/.gitconfig` named by
its line; "Check again" without a restart, reopening a tab whose restore failed; "Choose git.exe…" and
the `gitExecutable` setting; winget on Windows, after a confirm, for a missing and for a too-old git
(D453); the Command Line Tools on macOS and the distribution's package on Linux; the status bar's git
box with its tooltip and `GitSetupButton`; the settings screen's "Git program" row; and the Accounts
section's netrc note (D424). Checks F1 to F14, design 5.5's list, F6b inside F6. Its R steps (5.5, 12.3.4
launches 7 to 10): F1 dark, F2's confirm and its Cancel, F13, F4 through the native Open dialog, F5 to
its first picture through the stand-in, F6 through the stand-in and F6b through real git: four
launches, five captures.

#### Conventions of part F

- **Code** (5.2, 1.15): `Phase8aChecks.F.cs` (`Phase8aChecksF : Phase8aChecks`, with a `.F.Helpers.cs`
  if needed), `Phase8aExpectations.F.cs` (`Phase8aExpectations.F`: every text below word for word, the
  ids, the fake's answers and made-up values, the picture names, and for §12, 5.5's list: F1's and F4's
  scenario and session, F5's and F6's, F13's focus order with winget found, the picker's title `Choose
  git.exe`, F5's version line `git version 2.29.0`, F6's failure text, the confirm's title),
  `Phase8aExpectationTests.F.cs` (`GitSetupTexts`' texts equal `Phase8aExpectations.F`'s; every picture
  name matches 0.3's pattern), `ShellDriver.Phase8a.FirstRun.cs` (the part's driver helpers),
  `FakeGitSetupProbe.cs` (Testing, 1.15) and, beside the checks in 8a's project, `GitSetupShellTests`
  (5.4; no picture). §12's methods are in `Phase8aRealWindowPass.F.cs`.
- **The seam and the fakes** (1.2, 1.15, 5.3). `FakeGitSetupProbe` stands for the machine's search for
  git and for the screen's guidance facts. It sees every lookup as one `DetectAsync(GitLookup, …)`. A
  `ProbeAsync` (a file the picker gave, on the screen or in the settings row) reaches it as
  `new GitLookup(path, null)`, the same call as the session's search once the setting holds that path
  (1.2, 1.10; a headless test gives a probe and never sets the stand-in, so its `StandIn` is null,
  1.17), so the fake cannot tell the two apart. A lookup whose `ChosenPath` has an
  `AnswerFor(path, answer)` entry gets that answer, every time. Any other lookup takes the next answer
  of a queue: the first answer for the start's search and the next for each "Check again", the last
  repeated. It records every lookup it receives, probes included, in `Lookups`, in order. Its
  `GitGuidance` (platform, `WingetPath`, distribution) is fixed for the start. `RealAt(path, source,
  version?)` is the machine's git, found the harness's usual way and run for every git call, reported
  at the made-up path and source given and, if given, at that version (else the
  machine git's own, as the status bar of every earlier picture shows it). An answer with a path has the
  source `Path` unless a step names another. The made-up values are 5.3's: `C:\Program Files\Git\cmd\git.exe`,
  `C:/Users/demo/.gitconfig`, Ubuntu 22.04 (`ubuntu`, [`debian`], `Ubuntu 22.04.5 LTS`) and Alpine; and
  this report's, under `C:\Users\demo` and `/home/demo` (ruling 63; open points 8 and 9):

  | Value | Windows | macOS and Linux |
  |---|---|---|
  | winget's path (the Windows guidance's `WingetPath`) | `C:\Users\demo\AppData\Local\Microsoft\WindowsApps\winget.exe` | the same (the guidance's platform is Windows) |
  | the chosen git (F3 gone; F8 and F12 found), design 5.5's | `D:\Tools\PortableGit\cmd\git.exe` | `/home/demo/tools/PortableGit/cmd/git.exe` |
  | the too-old file chosen (F8, F12) | `C:\Users\demo\Tools\OldGit\cmd\git.exe` | `/home/demo/tools/OldGit/cmd/git.exe` |
  | the git of the macOS and Linux states (F9 b, F10 c) | `/usr/bin/git` | `/usr/bin/git` |
  | every too-old git's version (F5's, 1.14's stand-in default) | `2.29.0` | `2.29.0` |
  | Alpine's os-release | `ID` `alpine`, no `ID_LIKE` | the same |
  | the helper looked for in F11 (`askPassHelper`, no file there) | `C:\Users\demo\AppData\Local\Programs\VisualCommit\visualcommit-askpass.exe` | `/home/demo/.local/share/VisualCommit/visualcommit-askpass` |

  Below, `{chosen}` and `{old}` stand for the running platform's column. `FakeFileLauncher` records each
  start (`Starts`, each the `LaunchCommand` the app built), address (`OpenUrl`) and reveal (`Revealed`) in
  `Requests` and starts nothing; `FakeFolderPicker` answers the file dialog (`AnswerFile`) and records its
  titles (`FileTitles`); `FakeClipboard` holds what Copy gives. No test starts `cmd.exe`, winget,
  `xcode-select`, a terminal or a browser (1.3, 5.4, 5.8).
- **The platform** of the screen's texts and buttons is the guidance's (`GitGuidance.Platform`; 5.3's W,
  M, L), not the machine's: a Windows state shows the same on CI's macOS and Linux jobs as on the laptop.
  The lookup's rule for a chosen path (a full path, on Windows ending in `.exe`, D449) is the running
  platform's, hence the two columns above (open point 9).
- **Starts.** One test method per app start, each on a fresh data folder (and a fresh scenario copy
  where it opens one). A method that gives the session a tab writes it with `ShellDriver.StartWithTabs`;
  "one empty tab" is a start with no session written, where the app opens its one empty tab (`New tab`),
  as the real window's twin does. Every start but F6b's gives `gitProbe` a `FakeGitSetupProbe`; F6b's
  (method 6) gives the check's own `MachineSearchProbe`, whose search for git is the machine's, as in
  every earlier check, and whose guidance is fixed (`new GitGuidance(GitAccess.RunningPlatform, null,
  null)`), so that the check reads neither the `PATH` for `winget.exe` nor `/etc/os-release` (the lead
  at wave 2's merge, `fc123ec`; no expected result changed). `askPassHelper` is left
  null (the helper next to `VisualCommit.Git`, which the build puts there) but in F11.
- **Where things are read** (1.2's ids). The screen by its ids: `GitSetup` (the view), `GitSetupTitle`,
  `GitSetupBody`, `GitSetupPath`, `GitSetupGitSaid`, `GitSetupGuidance`, `GitSetupCommand`, the buttons
  `GitSetupWingetButton`, `GitSetupDownloadButton`, `GitSetupCltButton`, `GitSetupShowFileButton`,
  `GitSetupChooseButton`, `GitSetupUsePathButton`, `GitSetupCheckAgainButton`, `GitSetupContinueButton`,
  `GitSetupCopyButton`, `GitSetupError`, the links `GitSetupMoreLink` and `GitSetupGuideLink`; the status
  bar's `GitStatus` (its text, `ToolTip.Tip` and help text) and `GitSetupButton`; the settings row's
  `GitProgramPath`, `GitProgramNote`, `GitProgramStatus`, `GitProgramBrowseButton`,
  `GitProgramUsePathButton`; the Accounts section's `AccountsNetrcNote` and `AccountsNetrcDismiss`.
  "Shown" is `IsEffectivelyVisible` with a laid-out size; an element a state has no text for is not
  shown. Each button's and link's automation name is its text (5.3, 1.12: §5's controls take their
  names from their own texts). Three buttons that get the focus back after an outcome are also described
  by it, as their help text (`AutomationProperties.HelpText`; D463 (3)): `GitSetupChooseButton` by the
  error line, `GitSetupCheckAgainButton` by the title, and `GitProgramBrowseButton` by the row, its
  status while it has one, else its path and its note (`GitProgramViewModel.BrowseHelpText`). No check
  of part F reads them: `OutcomeAtFocusTests` and `FirstRunFocusTests` hold them, and the Narrator
  walk-through's steps 21 and 21a listen for the first two. Beside the tree: the launcher's `Requests`,
  the probe's `Lookups`, the picker's `FileTitles`, the clipboard, method 1's merge-tool `Requests` (its
  `HeldMergeTools`), `settings.json` in the data folder (parsed; `gitExecutable` is written only when
  set, 1.4), `session.json`, the log (`LogMark`, `LogLinesSince`) and the git calls (`GitCalls()`;
  presence and order only).
- **Waiting for the screen** (5.3: the guidance is read once per session, off the UI thread, the first
  time a state shows the screen, and the screen shows only once it is read; the waits stay, open point
  29). "Wait until `GitSetup` shows" always means until `GitSetup` shows with its guidance applied; so do
  F1's "the start-up work has ended and `GitSetup` shows" and F11's step 3. Concretely, all of these
  hold:
  - `GitSetupGuidance` reads the state's guidance as the check's expected result gives it (F6b: it
    starts with `Git cannot read line 1 of`);
  - where the state shows `GitSetupChooseButton`, it reads the guidance platform's text: `Choose
    git.exe…` in every Windows state, `Choose the git program…` in F9 and F10, in F6b the running
    platform's;
  - where the expected result has them, `GitSetupWingetButton` shows (F1, F5) and so does
    `GitSetupCommand` (F9 a and b, F10 a).

  Never wait on `GitSetup`'s visibility alone, nor on `WaitUntilReadyAsync` alone. A wait that times
  out names which of these did not come. A button's absence (F8's winget button, F6's) is asserted
  only after this wait (open point 29).
- **The screen** (5.3). `GitSetupView` sits in `CommitGraphView`'s row 0 in place of the welcome page
  (`ShowsWelcome` false: `No repository open` and `WelcomeError` not shown), laid out as the welcome page,
  `MaxWidth` 520. Top to bottom: the title (`GitSetupTitle`, font size 16, `SemiBold`); the body
  (`GitSetupBody`, class `secondary`); the path (`GitSetupPath`, a `PathTextBlock`); "Git said:" over
  `GitSetupGitSaid` (a `SelectableTextBlock` in `VcCodeFontFamily`, bordered in `VcBorderBrush`, six lines
  high at most, then a scroll bar); the guidance (`GitSetupGuidance`); the command (`GitSetupCommand`)
  with `GitSetupCopyButton`; the buttons (`VcActionButton`); `GitSetupError`; the links (`VcFlatButton`,
  their text in `VcAccentBrush`). The view is a Group
  (`AutomationProperties.ControlTypeOverride="Group"`), its `AutomationProperties.Name` the screen's
  message as it shows, the state's title, then `. ` and its body, then a space and its path where
  one shows (`GitSetupViewModel.ScreenName`), and it has no `AutomationProperties.HelpText` (since
  2026-12-06, D490, which amends D450; until then the name was the state's title and the help text
  its body; the reason: "Changes to expected results", 2026-12-06). The first button is the graph
  area's focus target (`KeyRegion.IsMain`); the view itself takes no focus. Since D490, as the
  screen first shows in a window in which nothing has had the keyboard focus, and since D492 on
  Windows once the window is in front, its first button takes the focus without the keyboard's frame
  (`NavigationMethod.Unspecified`), so no picture changes; of
  part F only launch 7 reads that focus, and `GitSetupStartFocusTests` holds it. No Windows state
  shows a command (13.5): on Windows git-scm.com's winget line shows in the confirm alone. Buttons
  are listed below in the order of 5.3's table, which this report takes as their order on the
  screen, left to right (open point 7).
- **Colours** (tokens only, 5.3; 1.5's rule that new views set no colour of their own), each asserted as
  the brush read in the tree resolving to the token's colour in the active theme, as the support's
  `AssertStatus` does: the body `VcTextSecondaryBrush`, `#9BA3B0` dark, `#5C6572` light; the links
  `VcAccentBrush`, `#7C8CFF` dark, `#4353D8` light; "Git said:"'s border `VcBorderBrush`, `#323845` dark;
  the netrc note `VcWarningBrush`, `#E0A23B` dark.
- **The versions.** `{min}` is `GitVersion.Minimum` read when the check runs, 2.34.1 since `bba59c7`
  (D420), never a literal in a check (1.2). `{v}` is the version the state names: `2.29.0` for every
  too-old git; for a `RealAt` without a version, the machine git's (the laptop's 2.56.0; each CI job's
  own, the floor job's 2.34.1).
- **The status bar** (5.3; today's texts `MainWindowViewModel.Describe` keeps). `GitStatus` reads `Git
  {v}`, `Git {v} is too old (needs {min} or newer)`, `Git not found`, `Git is not working` (today's), or
  the new `Chosen Git not found` and `Git {v} (helper missing)`; `Looking for Git...` (three full stops,
  today's) while a search runs. Its `ToolTip.Tip`, and its help text, equal (open point 14): `{path}, found
  on the PATH`, `{path}, found in Git for Windows' install folder` (else `{path}, found in a usual install
  folder`), `{path}, chosen in Settings` or `{path}, from VISUALCOMMIT_GIT_STAND_IN (a test switch)`; none
  without a path. `GitSetupButton` (`VcFlatButton`) shows only in the screen's states: `Set up Git…`, or
  `Details…` in HelperMissing.
- **Pictures.** Dark and 1100×700 unless a check names light (F1's `f1b`). Each picture passes
  `AssertNoClippedText`, and in each no tooltip is open and `GitSetupButton` is not hovered (open point
  19: the neutral point lies in the status bar). The pointer rests at the neutral point before every
  picture (no part F picture keeps it). Two pictures rest it at part F's own point instead, (400, 687), on the status bar clear of every control: `f5a` and `f10c`, where the neutral point lies on `GitStatus`'s text, whose tooltip a real pointer resting there would open in `f5a`'s real-window twin (design 12.3.5's first ruling); the two scripted pictures are the same files as before.
- **Routes** are those earlier checks use: the settings screen by `Ctrl+,` (`OpenSettingsAsync(SettingsOpening.Key)`)
  and a click on `SettingsNavGit` or `SettingsNavAccounts`, waiting for the screen's reads; its Save, a
  click on `ConfirmButton` (`Save`); Esc closes it unsaved (phase 6's part S); the scope switch's
  `GitScopeGlobal` and `GitScopeRepository`. The confirmation is phase 2's dialog (`ConfirmationDialog`:
  `ConfirmTitle`, `ConfirmQuestion`, `ConfirmDetail`, `CancelButton` with the focus as it opens,
  `ConfirmButton`). The sign-in of F14 is phase 7a's (`SignInAsync`, A11's step 1).
- **Nothing confirmed but against the fakes.** A method with a repository takes its `ExactStateAsync()`
  before its first step and asserts it unchanged at its end. The scripted checks press the winget confirm's
  `Install`, `Download Git for Windows`, `Copy`, `Show the file` and `Install the Command Line Tools`
  only against the fakes, and never a link (part G's); the real window presses none of them (12.3.2).
- **The lagged list** (5.7, 0.4): part F and `GitSetupShellTests` run in 8a's project under
  `VISUALCOMMIT_WATCHER_LAG_MS=1500` at §5's merge and at each later merge that runs the list.
- **CI** (5.8): part F runs in CI's six jobs, F6b on the floor job's git 2.34.1 among them; the macOS and
  Linux jobs' pictures are read under the report's "Other platforms".

#### Test methods and app starts (part F)

Fifteen methods, fifteen starts. Method 1 is the twin of the real window's launch 7 and takes its steps
in the same order (F1, F2, F13, F4; its F4 by "Check again", the real window's by Choose, design 5.5 and
12.3.4); methods 4, 5 and 6 are the twins of launches 8, 9 and 10.

| # | Test method | Checks | Start and what is set before it | Window, theme | Pictures |
|---|---|---|---|---|---|
| 1 | `Check_F1_F2_F13_F4_missing_offers_keys_and_found_again` | F1 dark, F2 (confirm, Cancel), F13, F4 | one tab restored on a fresh "graph" (`Scenarios.GraphAsync()`); `tools:` a `HeldMergeTools`' `Catalogues`, released (`Release()`) before the start, so that it answers `ToolCatalogues.FixedMergeTools` at once and counts each request in `Requests` (`Fixed`'s editors and `PATHEXT`, so no picture changes); the probe: Windows, `WingetPath` winget's; answers `Missing`, `Missing`, `RealAt(C:\Program Files\Git\cmd\git.exe, Path)` | 1100×700, dark | `f1a`, `f2a`, `f4a` |
| 2 | `Check_F1_F2_light_install_and_download` | F1 light, F2 (Install, Download) | as method 1, but with the fixed tool catalogues and the theme Light written before the start (the support's `UseTheme`, `JsonSettingsStore.Update`); answers `Missing` | 1100×700, light | `f1b` |
| 3 | `Check_F3_chosen_gone_use_the_git_it_found` | F3 | one empty tab; `gitExecutable` `{chosen}` written before the start through `JsonSettingsStore.Update(settings => settings with { GitExecutable = {chosen} })`, as the support's `UseTheme` writes the theme; the probe: Windows, `WingetPath` winget's; answers `ChosenMissing` with the candidate `C:\Program Files\Git\cmd\git.exe`, then `RealAt(C:\Program Files\Git\cmd\git.exe, Path)` | 1100×700, dark | `f3a` |
| 4 | `Check_F5_too_old_update_offer` | F5 | one empty tab; the probe: Windows, `WingetPath` winget's; answers `TooOld` at `C:\Program Files\Git\cmd\git.exe`, `Path`, `2.29.0` | 1100×700, dark | `f5a`, `f5b` |
| 5 | `Check_F6_config_fault_show_the_file` | F6 | one empty tab; the probe: Windows, `WingetPath` winget's; answers `ConfigFault`: not working at `C:\Program Files\Git\cmd\git.exe`, `Path`, exit 128, git's words `fatal: bad config line 1 in file C:/Users/demo/.gitconfig`, `ConfigFault("C:/Users/demo/.gitconfig", 1)` | 1100×700, dark | `f6a` |
| 6 | `Check_F6b_real_git_broken_config` | F6b | one empty tab; the check's own probe (the machine's search for git, fixed guidance); the session's global file `GitIsolation.SessionGlobalConfigFile(data)` holds `[user` on its line 1 | 1100×700, dark | none |
| 7 | `Check_F7_not_started` | F7 | one empty tab; the probe: Windows, `WingetPath` winget's; answers `NotStarted` at `C:\Program Files\Git\cmd\git.exe`, `Path` | 1100×700, dark | `f7a` |
| 8 | `Check_F8_choose_too_old_then_found` | F8 | one empty tab; the probe: Windows, no `WingetPath`; answers `Missing`; `AnswerFor({old}, TooOld 2.29.0 at {old})`, `AnswerFor({chosen}, RealAt({chosen}, Setting))`; the picker's files `{old}`, then `{chosen}` | 1100×700, dark | `f8a` |
| 9 | `Check_F9_macos_tools_missing_then_broken` | F9 | one empty tab; the probe: macOS; answers `CommandLineToolsMissing`, then `NotWorking` at `/usr/bin/git` with git's words starting `xcrun: error` | 1100×700, dark | `f9a`, `f9b` |
| 10 | `Check_F10_ubuntu_missing` | F10 a | one empty tab; the probe: Linux, Ubuntu (`ubuntu`, [`debian`], `Ubuntu 22.04.5 LTS`); answers `Missing` | 1100×700, dark | `f10a` |
| 11 | `Check_F10_alpine_missing` | F10 b | one empty tab; the probe: Linux, Alpine; answers `Missing` | 1100×700, dark | `f10b` |
| 12 | `Check_F10_ubuntu_too_old` | F10 c | one empty tab; the probe: Linux, Ubuntu; answers `TooOld` at `/usr/bin/git`, `Path`, `2.29.0` | 1100×700, dark | `f10c` |
| 13 | `Check_F11_helper_missing_continue_and_details` | F11 | one empty tab; the probe: Windows; answers `RealAt(C:\Program Files\Git\cmd\git.exe, Path)`; `askPassHelper` the helper path of the conventions' table (no file there) | 1100×700, dark | `f11a` |
| 14 | `Check_F12_settings_row` | F12 | one tab on a fresh "graph"; the probe: Windows; answers `RealAt(C:\Program Files\Git\cmd\git.exe, Path)`; `AnswerFor({chosen}, RealAt({chosen}, Setting))`, `AnswerFor({old}, TooOld 2.29.0 at {old})`; the picker's files `{chosen}`, then `{old}` | 1100×700, dark | `f12a`, `f12b` |
| 15 | `Check_F14_netrc_note` | F14 | one empty tab; GitHub's fake served in process on a copy of `Scenarios.HostingAsync()` (`Scenarios.ServeHostingAsync(copy, inProcess: true, ownsCopy: true)`), the session started with `hosting: new HostingOptions(fake.Endpoints, fake.CreateHandler)` as Hosting.Tests' `SignInEntryTests.Start` does, never `gitHub:` (no port, ruling 20); the probe: Windows; answers `RealAt(C:\Program Files\Git\cmd\git.exe, Path, 2.43.0)`; the session's home (`GitIsolation.SessionHomeFolder(data)`) empty | 1100×700, dark | `f14a` |

F10's three pictures take three starts because the probe's guidance, and so the distribution, is fixed
for a start (1.15), and the step letters run on in the table's order (`f10a` Ubuntu missing, `f10b`
Alpine, `f10c` Ubuntu too old, 5.5's names).

#### Steps and expected results (part F)

A step numbered in a method runs on from that method's last step in an earlier check.

**F1. Git missing on Windows, winget found** (R: dark; D405, D423, D453; design 5.3, 5.5, 12.3.4 launch
7). Methods 1 (dark) and 2 (light).

Steps, method 1:
1. Take the scenario's `ExactStateAsync()`. Start (the tab restored on it); wait until the start-up work
   has ended and `GitSetup` shows in the tab. Screenshot (`f1a-missing-windows`).

Steps, method 2:
1. As method 1's step 1, light. Screenshot (`f1b-missing-windows-light`).

Expected, after method 1's step 1:
- The tab strip holds one tab, `New tab`: the restore failed and the tab keeps its folder
  (`session.json` still lists the scenario's path, today's `FailedPath`). The welcome page is not shown.
- `GitSetup` shows: `GitSetupTitle` `VisualCommit needs Git`; `GitSetupBody` `VisualCommit works through
  the Git installed on this computer, and it found none: not on the PATH, nor in Git for Windows' usual
  install folders.`; `GitSetupGuidance` `Install Git for Windows, then press Check again. VisualCommit
  does not need to restart.`; `GitSetupPath`, "Git said:", `GitSetupGitSaid`, `GitSetupCommand`,
  `GitSetupCopyButton` and `GitSetupError` not shown.
- The buttons, in order, each enabled, each named by its text: `GitSetupWingetButton` `Install with
  winget…`, `GitSetupDownloadButton` `Download Git for Windows`, `GitSetupChooseButton` `Choose git.exe…`,
  `GitSetupCheckAgainButton` `Check again`; `GitSetupCltButton`, `GitSetupShowFileButton`,
  `GitSetupUsePathButton` and `GitSetupContinueButton` not shown. The links: `GitSetupGuideLink` `How
  VisualCommit finds Git`; `GitSetupMoreLink` not shown (none on Windows: the download button opens
  that page, 5.9).
- `GitSetup`'s automation name the screen's message, `VisualCommit needs Git. VisualCommit works
  through the Git installed on this computer, and it found none: not on the PATH, nor in Git for
  Windows' usual install folders.`, and no help text (since 2026-12-06, D490, where the name was
  `VisualCommit needs Git` and the help text the body; the reason: "Changes to expected results",
  2026-12-06). The title at font size 16, `SemiBold`; the body `#9BA3B0`; the link `#7C8CFF`;
  `MaxWidth` 520.
- The status bar: `GitStatus` `Git not found`, no tooltip and no help text (no path); `GitSetupButton`
  `Set up Git…`.
- No git call since the start (`GitCalls()` empty); the probe's `Lookups` holds one search, with
  `ChosenPath` and `StandIn` null; the launcher has no request; no `settings.json` was written.

Expected, after method 2's step 1: as after method 1's step 1, in light, but `settings.json` holds what
the start was given, unchanged (byte for byte); the body `#5C6572`, the link `#4353D8`; the window's
`ActualThemeVariant` Light.

**F2. The winget offer and the download** (R: the confirm and its Cancel; D449, D453; design 1.3, 5.3,
5.5, 12.3.2, 12.3.4 launch 7). Methods 1 (confirm, Cancel) and 2 (Install, Download).

Steps, method 1, after F1's step 1:

2. Click `GitSetupWingetButton`; wait for the confirmation. Screenshot (`f2a-winget-confirm`).
3. Click its `CancelButton`; wait until no dialog shows.

Steps, method 2, after F1's step 1:

2. Click `GitSetupWingetButton`; wait for the confirmation; click its `ConfirmButton` (`Install`); wait
   until no dialog shows and the launcher holds one start.
3. Click `GitSetupDownloadButton`; wait until the launcher holds one address.
4. Take `ExactStateAsync()` again.

Expected:
- Method 1, after step 2: the confirmation over the backdrop: `ConfirmTitle` `Install Git with winget?`;
  `ConfirmQuestion` `VisualCommit opens a terminal window that runs winget install --id Git.Git -e
  --source winget`; `ConfirmDetail` `winget downloads Git for Windows from its community repository,
  which the Git for Windows project does not maintain, and runs the installer; Windows may ask for
  permission. When it has finished, close the window and press Check again.`; no `DialogRepository`;
  `CancelButton` `Cancel` with the keyboard focus; `ConfirmButton` `Install`, without the class
  `danger` (`IsDestructive` false: the primary button). The launcher has no request.
- Method 1, after step 3: no dialog; the launcher's `Requests` empty; the log has no `Started in a
  terminal:` line; the screen, the status bar and `Lookups` (one) as after F1.
- Method 2, after step 2: the launcher's `Starts` holds exactly one command (1.3): `FileName` `cmd.exe`;
  `Arguments` empty; `CommandLine` `/S /K ""C:\Users\demo\AppData\Local\Microsoft\WindowsApps\winget.exe"
  install --id Git.Git -e --source winget"`; `WorkingDirectory` `Path.GetDirectoryName` of winget's path:
  on Windows the literal `C:\Users\demo\AppData\Local\Microsoft\WindowsApps`, elsewhere that expression's
  value (open point 10); `InNewTerminal` true.
  The screen is still Missing, as after F1, with no `GitSetupError`; `Lookups` still one (Install starts
  no search). The log has `Started in a terminal: cmd.exe /S /K ""C:\Users\demo\AppData\Local\Microsoft\WindowsApps\winget.exe"
  install --id Git.Git -e --source winget"` once, where the screen's view model writes it (open point 11).
- Method 2, after step 3: the launcher's `Requests` gain one `OpenUrl`, `https://git-scm.com/install/windows`,
  and nothing else; the screen unchanged.
- Method 2, after step 4: `ExactStateAsync()` unchanged; no git call since the start.

**F3. A chosen git that is gone** (not R; ruling 41, D423; design 1.2, 1.4, 5.3, 5.5). Method 3.

Steps:
1. Start; wait until `GitSetup` shows. Screenshot (`f3a-chosen-gone`).
2. Click `GitSetupUsePathButton`; wait until `GitSetup` is gone.

Expected:
- After step 1: `Lookups` holds one search, its `ChosenPath` `{chosen}`. `GitSetupTitle` `The chosen Git is
  gone`; `GitSetupBody` `VisualCommit was set to use the Git at this path, and there is no file there
  now:`; `GitSetupPath` `{chosen}`; `GitSetupGuidance` `VisualCommit found another Git at C:\Program
  Files\Git\cmd\git.exe.`. The buttons, in order: `Choose git.exe…`, `GitSetupUsePathButton` `Use the
  Git it found`, `Check again`; no `GitSetupWingetButton` and no `GitSetupDownloadButton` (shown only for
  ChosenMissing without a candidate). The links: `How VisualCommit finds Git`; no `GitSetupMoreLink`.
  `GitStatus` `Chosen Git not found`; `GitSetupButton` `Set up Git…`. No git call: the app falls back to
  no other git (ruling 41).
- After step 2: `settings.json` holds no `gitExecutable` (its other content unchanged); `Lookups` holds
  two, the second's `ChosenPath` null; `GitSetup` gone and the welcome page shown, with no `WelcomeError`;
  `GitStatus` `Git {v}`, its tooltip and help text `C:\Program Files\Git\cmd\git.exe, found on the PATH`;
  `GitSetupButton` not shown.

**F4. Found again by "Check again"** (R: through the native Open dialog; D423, ruling 5; design 1.2,
5.3, 5.5, 12.3.4 launch 7). Method 1, after F13.

Steps:

9. Read `Requests` of the start's `HeldMergeTools`. Click `GitSetupCheckAgainButton`; wait until
   `CheckGitAgainCommand.IsRunning` is false, `GitSetup` is gone and the tab's repository has loaded
   (`WaitForRepositoryAsync`, then `WaitForWatchersQuietAsync`). Screenshot (`f4a-found-again`).
10. Take `ExactStateAsync()` again.

Expected:
- While the search ran: `GitSetupCheckAgainButton` read `Checking…` and was disabled, and `GitStatus`
  read `Looking for Git...` (open point 12).
- After step 9: `Lookups` holds three. `GitSetup` is not shown; the tab shows the scenario's graph, its
  title the repository folder's name: the folder the failed restore kept was opened again (`ReopenAsync`),
  without a new entry in the recent list. `GitStatus` `Git {v}` (the machine git's version), its tooltip
  and help text `C:\Program Files\Git\cmd\git.exe, found on the PATH`; `GitSetupButton` not shown. The
  merge tools were asked again (5.3: `ForgetToolLookup`, then the merge tools' lookup after the
  reopenings): the `HeldMergeTools`' `Requests` is exactly one more than at step 9's reading. No
  `git mergetool --tool-help` runs in either harness (the scripted one gives the session tool
  catalogues, here the `HeldMergeTools`', `ToolCatalogues.Fixed` otherwise; the real window sets
  `VISUALCOMMIT_TOOL_CATALOGUES=fixed`): that the lookup asks the new git is for `CheckGitAgainTests` and
  `GitConfigurationForgetTests` to prove (5.4), not this check. `settings.json` has no `gitExecutable`.
- After step 10: `ExactStateAsync()` unchanged.

**F5. Too old on Windows: the update offer** (R: to `f5a`, through the stand-in; D453, D449; design 5.3,
5.5, 12.3.4 launch 8). Method 4.

Steps:
1. Start; wait until `GitSetup` shows. Screenshot (`f5a-too-old`).
2. Click `GitSetupWingetButton`; wait for the confirmation. Screenshot (`f5b-winget-update-confirm`).
3. Click its `CancelButton`; wait until no dialog shows.

Expected:
- After step 1: `GitSetupTitle` `Git 2.29.0 is too old`; `GitSetupBody` `VisualCommit needs Git {min} or
  newer. It found Git 2.29.0 at:`; `GitSetupPath` `C:\Program Files\Git\cmd\git.exe`; `GitSetupGuidance`
  `Update Git for Windows, then press Check again. Its installer updates it in place.`. The buttons, in
  order: `GitSetupWingetButton` `Update with winget…` (the git was found on the machine, not chosen,
  D453), `Download Git for Windows`, `Choose git.exe…`, `Check again`; no `GitSetupUsePathButton` (not
  chosen). The links: `How VisualCommit finds Git`; no `GitSetupMoreLink`. `GitStatus` `Git 2.29.0 is too
  old (needs {min} or newer)`, its tooltip and help text `C:\Program Files\Git\cmd\git.exe, found on the
  PATH`; `GitSetupButton` `Set up Git…`. No git call.
- After step 2: `ConfirmTitle` `Update Git with winget?`; `ConfirmQuestion` `VisualCommit opens a
  terminal window that runs winget install --id Git.Git -e --source winget`; `ConfirmDetail` `winget
  downloads the newest Git for Windows from its community repository, which the Git for Windows project
  does not maintain, and runs the installer, which updates the one installed; Windows may ask for
  permission. When it has finished, close the window and press Check again.`; `CancelButton` `Cancel`
  focused; `ConfirmButton` `Update`, without the class `danger`.
- After step 3: no dialog; the launcher's `Requests` empty; no `Started in a terminal:` line; the
  screen as after step 1.

**F6. A broken configuration names its line** (R: F6 through the stand-in, F6b through real git; plan
767; design 1.2, 5.3, 5.5, 12.3.4 launches 9 and 10). Methods 5 (F6) and 6 (F6b).

Steps, method 5:
1. Start; wait until `GitSetup` shows. Screenshot (`f6a-config-fault`).
2. Click `GitSetupShowFileButton`; wait until the launcher holds one request.

Steps, method 6 (F6b):
1. Start; wait until `GitSetup` shows. No picture: the git's path and the session's file name differ
   from machine to machine.

Expected:
- Method 5, after step 1: `GitSetupTitle` `Git is not working`; `GitSetupBody` `VisualCommit found Git at
  the path below, but it did not report its version.`; `GitSetupPath` `C:\Program Files\Git\cmd\git.exe`;
  `Git said:` over `GitSetupGitSaid` `fatal: bad config line 1 in file C:/Users/demo/.gitconfig` (one line of git's words, wrapped to the box's width, in `VcCodeFontFamily`, selectable); `GitSetupGuidance` `Git cannot read line 1 of
  C:/Users/demo/.gitconfig. Correct that line, or rename the file, then press Check again.`. The
  buttons, in order (5.3's table order, open point 7): `GitSetupDownloadButton` `Download Git for
  Windows` (a git that does not work gets the download, D405, D453), `GitSetupShowFileButton` `Show the
  file`, `GitSetupChooseButton` `Choose git.exe…`, `GitSetupCheckAgainButton` `Check again`; no
  `GitSetupWingetButton` (never for a git that does not work, D453), no `GitSetupUsePathButton` (not
  chosen). The links: `How VisualCommit finds Git`. `GitStatus` `Git is not working`, its tooltip and
  help text `C:\Program Files\Git\cmd\git.exe, found on the PATH`; `GitSetupButton` `Set up Git…`.
- Method 5, after step 2: the launcher's `Revealed` is exactly `C:/Users/demo/.gitconfig` (one request,
  nothing else); the screen unchanged; `Lookups` still one.
- Method 6, after step 1: `GitSetupTitle` `Git is not working`; `GitSetupGitSaid` starts with `fatal: bad
  config line 1 in file` and names the session's global file (`GitFileNames.SamePath`: separators and
  case aside); `GitSetupGuidance` `Git cannot read line 1 of {that file, as git names it}. Correct that
  line, or rename the file, then press Check again.`; `GitSetupShowFileButton` shown; `GitSetupPath` the
  git the machine's search found; `GitStatus` `Git is not working`. The log holds a Warning that names
  git's first line (5.3). On every CI job, the floor's git 2.34.1 among them (5.8).

**F7. Git that cannot be started** (not R; design 5.3, 5.5). Method 7.

Steps:
1. Start; wait until `GitSetup` shows. Screenshot (`f7a-not-started`).

Expected: `GitSetupTitle` `Git is not working`; `GitSetupBody` `VisualCommit found Git at the path below,
but it could not be started: {message}`, `{message}` the fake's start failure (open point 8);
`GitSetupPath` `C:\Program Files\Git\cmd\git.exe`; `GitSetupGuidance` `Repair or reinstall Git for
Windows, then press Check again.`; "Git said:" and `GitSetupGitSaid` not shown (open point 13). The buttons,
in order: `Download Git for Windows`, `Choose git.exe…`, `Check again`; no
`GitSetupWingetButton`, `GitSetupShowFileButton` or `GitSetupUsePathButton`. The links: `How VisualCommit
finds Git`. `GitStatus` `Git is not working`; `GitSetupButton` `Set up Git…`.

**F8. "Choose git.exe…": a refusal, then a git that works** (not R; ruling 4; design 1.4, 5.3's Choose,
5.5). Method 8.

Steps:
1. Start; wait until `GitSetup` shows.
2. Click `GitSetupChooseButton`; the picker gives `{old}`; wait until `GitSetupError` shows the refusal.
   Screenshot (`f8a-choose-too-old`).
3. Click `GitSetupChooseButton`; the picker gives `{chosen}`; wait until `GitSetup` is gone.

Expected:
- After step 1: Missing on Windows without winget: the screen, the status bar and the links as F1's
  after its step 1, the tab strip one `New tab` (an empty start, no restore), without
  `GitSetupWingetButton` (5.3: only with `WingetPath` set); the buttons `Download Git for Windows`,
  `Choose git.exe…`, `Check again`; `Lookups` one.
- After step 2: the picker was asked once, its title `Choose git.exe` (`FileTitles`); `GitSetupError`
  reads `Git 2.29.0 at this path is too old: VisualCommit needs {min} or newer.` (while the probe ran it
  read `Checking…`, open point 12); no `settings.json` written; the state still Missing; `Lookups` two,
  the second's `ChosenPath` `{old}` (the probe); no git call.
- After step 3: the picker asked again, `Choose git.exe`; `settings.json`'s `gitExecutable` is
  `{chosen}`; `Lookups` four: the probe of `{chosen}`, then the search that Choose's Check again starts,
  both with `ChosenPath` `{chosen}`; `GitSetup` gone, the welcome page shown with no `WelcomeError`;
  `GitStatus` `Git {v}`, its tooltip and help text `{chosen}, chosen in Settings`; `GitSetupButton` not
  shown.

**F9. macOS: the Command Line Tools missing, then damaged** (not R; ruling 45; design 1.3, 5.3, 5.5).
Method 9.

Steps:
1. Start; wait until `GitSetup` shows. Screenshot (`f9a-macos-missing`).
2. Click `GitSetupCltButton`; wait until the launcher holds one start.
3. Click `GitSetupCopyButton`.
4. Click `GitSetupCheckAgainButton`; wait until `Lookups` holds two, `CheckGitAgainCommand.IsRunning` is
   false and the title reads `Git is not working`, the screen with its guidance (the conventions'
   "Waiting for the screen"). Screenshot (`f9b-macos-broken`).

Expected:
- After step 1: `GitSetupTitle` `VisualCommit needs Git`; `GitSetupBody` `VisualCommit works through the
  Git installed on this Mac, and it found none. Apple's Command Line Tools, which include Git, are not
  installed.`; `GitSetupPath` not shown; `GitSetupGuidance` `Install the Command Line Tools, which macOS
  asks you to confirm, or install Git with Homebrew, then press Check again. With Homebrew, in
  Terminal:`; `GitSetupCommand` `brew install git` with `GitSetupCopyButton` `Copy`. The buttons, in
  order: `GitSetupCltButton` `Install the Command Line Tools`, `GitSetupChooseButton` `Choose the git
  program…`, `Check again`; no winget or download button. The links, in order: `GitSetupMoreLink` `Other
  ways to install Git`, `GitSetupGuideLink` `How VisualCommit finds Git`. `GitStatus` `Git not found`;
  `GitSetupButton` `Set up Git…`.
- After step 2: no confirmation opened; the launcher's `Starts` holds exactly one command,
  `/usr/bin/xcode-select` with the one argument `--install`, no `CommandLine`, `InNewTerminal` false
  (1.3); the log has `Started: /usr/bin/xcode-select --install` once, where the view model writes it
  (open point 11); the screen unchanged.
- After step 3: the clipboard holds `brew install git`, and only that.
- After step 4: `GitSetupTitle` `Git is not working`; `GitSetupBody` `VisualCommit found Git at the path
  below, but it did not report its version.`; `GitSetupPath` `/usr/bin/git`; `GitSetupGitSaid` the fake's
  text starting `xcrun: error` (open point 8); `GitSetupGuidance` `Apple's Command Line Tools look
  damaged. Install them again, or select them in Terminal, then press Check again:`; `GitSetupCommand`
  `sudo xcode-select --switch /Library/Developer/CommandLineTools` with `Copy`. The buttons, in order:
  `Install the Command Line Tools`, `Choose the git program…`, `Check again`. The links: `How VisualCommit
  finds Git`; no `GitSetupMoreLink` (not for a git that does not work). `GitStatus` `Git is not working`,
  its tooltip and help text `/usr/bin/git, found on the PATH`. The launcher still holds one start.

**F10. Linux: Ubuntu missing, Alpine missing, Ubuntu too old** (not R; D449; design 5.3, 5.5). Methods
10, 11 and 12.

Steps, method 10: 1. Start; wait until `GitSetup` shows. Screenshot (`f10a-ubuntu-missing`).
Steps, method 11: 1. As method 10. Screenshot (`f10b-alpine-missing`).
Steps, method 12: 1. As method 10. Screenshot (`f10c-ubuntu-too-old`).

Expected:
- Method 10: `GitSetupTitle` `VisualCommit needs Git`; `GitSetupBody` `VisualCommit works through the Git
  installed on this computer, and it found none on the PATH or in the usual folders.`; `GitSetupGuidance`
  `Install it with your distribution's package manager, in a terminal, then press Check again. On Ubuntu
  22.04.5 LTS:`; `GitSetupCommand` `sudo apt install git` with `Copy`. The buttons, in order: `Choose the
  git program…`, `Check again`; no winget, download or tools button. The links, in order: `Other ways to
  install Git`, `How VisualCommit finds Git`. `GitStatus` `Git not found`; `GitSetupButton` `Set up Git…`.
- Method 11: as method 10, but `GitSetupGuidance` `Install the package named git with your
  distribution's package manager, then press Check again.` and no `GitSetupCommand` and no
  `GitSetupCopyButton` (`alpine` names no command, 5.3).
- Method 12: `GitSetupTitle` `Git 2.29.0 is too old`; `GitSetupBody` `VisualCommit needs Git {min} or
  newer. It found Git 2.29.0 at:`; `GitSetupPath` `/usr/bin/git`; `GitSetupGuidance` `Install a newer Git
  from your distribution, or choose another Git, then press Check again.`; no `GitSetupCommand` and no
  `GitSetupCopyButton` (the generic Linux text, whatever `ID` or `ID_LIKE`; no third-party package source,
  D449). The buttons, in order: `Choose the git program…`, `Check again`. The links, in order: `Other ways
  to install Git`, `How VisualCommit finds Git`. `GitStatus` `Git 2.29.0 is too old (needs {min} or
  newer)`, its tooltip and help text `/usr/bin/git, found on the PATH`.

**F11. The askpass helper missing** (scripted only, ruling 43; ruling 9; design 1.10, 5.3, 5.5).
Method 13.

Steps:
1. Start; wait until `GitSetup` shows. Screenshot (`f11a-helper-missing`).
2. Click `GitSetupContinueButton`; wait until the welcome page shows.
3. Click `GitSetupButton`; wait until `GitSetup` shows.

Expected:
- After step 1: `GitSetupTitle` `Part of VisualCommit is missing`; `GitSetupBody` `Git works, but
  VisualCommit's helper for git's questions is missing. It was looked for at:`; `GitSetupPath` the
  helper path given (the conventions' table); `GitSetupGuidance` `Without it, git and ssh cannot ask for
  a password, a passphrase or a host key here, and a signed-in account cannot be used for git. Install
  VisualCommit again to restore it.`. The buttons, in order: `Check again`, `GitSetupContinueButton`
  `Continue without it`; no `GitSetupChooseButton` (all states but this one), no winget or download
  button. The links: `GitSetupGuideLink` `What the helper does`. `GitStatus` `Git {v} (helper missing)`,
  its tooltip and help text `C:\Program Files\Git\cmd\git.exe, found on the PATH`; `GitSetupButton`
  `Details…`.
- After step 2: `GitSetup` gone; the welcome page (`No repository open`) with no `WelcomeError`;
  `GitStatus` still `Git {v} (helper missing)`; `GitSetupButton` still `Details…`; no `settings.json`
  written (5.9: Continue lasts for the session).
- After step 3: `GitSetup` back in the same tab, as after step 1; the tab strip still holds one tab
  (5.3: `Details…` undoes Continue and activates the first tab showing the screen).

**F12. The settings screen's "Git program" row** (not R; rulings 40, 42; design 1.4, 5.3, 5.5, 5.6).
Method 14.

Steps:
1. Open the tab on the fresh "graph"; wait until ready. Take `ExactStateAsync()`. Press `Ctrl+,`; click
   `SettingsNavGit`; wait for the section's reads.
2. Click `GitScopeRepository`; then click `GitScopeGlobal`.
3. Click `GitProgramBrowseButton`; the picker gives `{chosen}`; wait until `GitProgramPath` reads `{chosen}`.
   Screenshot (`f12a-row-next-start`).
4. Click `ConfirmButton` (`Save`); wait until the screen has closed.
5. Press `Ctrl+,`; click `SettingsNavGit`; wait for the reads.
6. Click `GitProgramUsePathButton`.
7. Click `ConfirmButton`; wait until the screen has closed.
8. Press `Ctrl+,`; click `SettingsNavGit`; wait for the reads. Click `GitProgramBrowseButton`; the picker
   gives `{old}`; wait until `GitProgramStatus` shows the refusal. Screenshot (`f12b-row-too-old`).
9. Press Esc; wait until the screen has closed. Take `ExactStateAsync()` again.

Expected:
- After step 1: on the global scope (`All repositories (global)` selected), last in it, below the merge
  tool's note, the row `Git program` (a `Grid` `132,12,*`, top margin 18, its label in the first column
  as `Name`, `Email`, `Pull` and `Merge tool` are): `GitProgramPath` `C:\Program Files\Git\cmd\git.exe` (a
  `TrimmedTextBlock` that shortens at its start); `GitProgramNote` `Found on the PATH.`;
  `GitProgramBrowseButton` `Browse…`; `GitProgramUsePathButton` not shown; no `GitProgramStatus` text.
  `Lookups` one. (No fit is asserted here: open point 20.)
- After step 2: on `This repository` no part of the row is shown; back on the global scope it is as
  after step 1.
- After step 3: the picker's title `Choose git.exe` on Windows, `Choose the git program` on macOS and
  Linux (open point 17); `GitProgramPath` `{chosen}`; `GitProgramNote` `Chosen here. VisualCommit uses it
  from its next start.`; `GitProgramUsePathButton` `Use the Git on the PATH`; no refusal in
  `GitProgramStatus`; `settings.json` not yet written; `Lookups` two, the second's `ChosenPath`
  `{chosen}` (Browse's probe).
- After step 4: `settings.json`'s `gitExecutable` is `{chosen}`, its other keys unchanged. The git in use
  is still the first (ruling 42): `Lookups` still two, no search ran; `GitStatus` `Git {v}`, its tooltip
  `C:\Program Files\Git\cmd\git.exe, found on the PATH`.
- After step 5: `GitProgramPath` `{chosen}`, `GitProgramNote` `Chosen here. VisualCommit uses it from its
  next start.` and `GitProgramUsePathButton` `Use the Git on the PATH` (the saved choice still differs from
  the git in use; open point 16).
- After step 6: `GitProgramPath` `C:\Program Files\Git\cmd\git.exe`, `GitProgramNote` `Found on the
  PATH.`, `GitProgramUsePathButton` not shown.
- After step 7: `settings.json` holds no `gitExecutable`; `Lookups` still two.
- After step 8: the picker's title as after step 3; `GitProgramStatus` `Git 2.29.0 at this path is too
  old: VisualCommit needs {min} or newer.`; `GitProgramPath` `C:\Program Files\Git\cmd\git.exe` and
  `GitProgramNote` `Found on the PATH.`, unchanged; `Lookups` three, the third's `ChosenPath` `{old}`.
- After step 9: `settings.json` unchanged since step 7; `ExactStateAsync()` unchanged; the session's
  global git file not written (no Git field was edited).

**F13. The screen by keys** (R; keyboard.md D-a; design 5.3, 5.5, 12.3.2, 12.3.4 launch 7). Method 1,
after F2's step 3.

Steps:

4. Press F6 once without looking, then again while `GitSetupWingetButton`, the screen's first button,
   does not have the keyboard focus, at most four presses in all (one per region of
   `KeyRegionNavigator`'s order); the number of presses is not asserted, and if the button does not
   have the focus after the fourth, the check fails. F6 goes round the shown regions in 6.6's order
   (the left panel, the graph area, the right panel, the activity log), the region that holds the focus
   coming last (`KeyRegionNavigator.Move`). After F2's step 3 the focus is either on
   `GitSetupWingetButton` without the outline (D104: `MainWindow.OnDialogRemoving` gives it back with
   `NavigationMethod.Unspecified`) or, if the button was disabled while its confirm was open, on no
   control (open point 28), so a loop that looked before pressing could send none. The first F6 leaves
   the graph area for the next shown region that takes the focus or, from no control, goes to the
   first shown region that takes it; a later one comes back to the graph area, whose target is
   `GitSetupWingetButton` (the element the region remembers, or its focus target, the screen's first
   button, 5.3), given with `Tab`. Which element of another region a press reaches is not this check's
   concern.
5. Press Tab. 6. Press Tab. 7. Press Tab.
8. Press Enter; wait until the command has ended: `Lookups` holds two, `CheckGitAgainCommand.IsRunning`
   is false, and `GitSetupCheckAgainButton` reads `Check again` and is enabled. Neither `Lookups` nor
   `GitStatus` marks that end: the second lookup is recorded when the search starts, and `GitStatus` reads
   `Git not found` again before the screen and the command end (5.3's order; 1.2; `CheckHelper()` runs only
   while git works and the helper was missing, so not here).

Expected:
- After step 4: at least one F6 was sent; `GitSetupWingetButton` has the keyboard focus, with the
  keyboard outline (`:focus-visible`); no press opened a dialog or made a launcher request, and
  `Lookups` is still one.
- After steps 5, 6 and 7: the focus on `GitSetupDownloadButton`, `GitSetupChooseButton` and
  `GitSetupCheckAgainButton`, in turn, each with `:focus-visible` (F13's order with winget found, open
  point 7); no Tab acted: no dialog, no launcher request, `Lookups` one.
- After step 8: Enter searched once more (`Lookups` two, the second's `ChosenPath` null); while it ran
  `GitSetupCheckAgainButton` read `Checking…`, disabled, and `GitStatus` `Looking for Git...` (open point
  12); the state is still Missing, the screen as after F1; `GitStatus` `Git not found`;
  `GitSetupCheckAgainButton` reads `Check again`, enabled, and has the keyboard focus again with
  `:focus-visible` (5.3: `Tab`, since it had the outline when pressed), asserted once the dispatcher has
  settled after the wait, not waited for, since 5.3 gives it back when the search ends; no launcher
  request; no git call.

**F14. The netrc note** (not R; ruling 8, D424; design 1.10, 5.3, 5.5). Method 15.

Steps:
1. Start; wait until ready. Sign in to the fake as octo with `github_pat_FAKE-octo-1` (`SignInAsync`,
   phase 7a's A11 step 1); wait until `accounts.json`'s record shows `useForGit` true.
2. Press `Ctrl+,`; click `SettingsNavAccounts`; wait for the screen's reads, the netrc question among
   them (open point 18). Press Esc; wait until the screen has closed.
3. Write an empty `_netrc` into the session's home. Press `Ctrl+,`; click `SettingsNavAccounts`; wait
   until `AccountsNetrcNote` shows. Screenshot (`f14a-netrc-note`).
4. Click `AccountsNetrcDismiss`.
5. Press Esc; wait until the screen has closed. Press `Ctrl+,`; click `SettingsNavAccounts`; wait for the
   reads. Press Esc; wait until the screen has closed.

Expected:
- After step 1: no settings screen is open; `accounts.json`'s GitHub record is `octo`'s, with
  `useForGit` true (a new sign-in's default); `GitStatus` reads `Git 2.43.0`.
- After step 2, once the reads have ended and before its Esc: GitHub's block (`AccountsGitHub`) shows
  `AccountLogin` `octo`, with `AccountUseForGit` `Use for git over HTTPS` checked; no `AccountsNetrcNote`
  and no `AccountsNetrcDismiss` (no file in the session's home). After its Esc: the screen has closed.
- After step 3: under the blocks, `AccountsNetrcNote` (its classes include `settingsNote` and `notice`,
  and the brush read on it resolves to `VcWarningBrush`, `#E0A23B` dark; today `notice` alone is
  secondary and the warning colour comes with `.notice.warning`, `SettingsDialogView.axaml:646`; open
  point 27) reads `Your home folder has a .netrc or _netrc file. With Git 2.43.0, an entry in that file
  for a host can answer git's requests to it before your signed-in account. Git 2.46 or later stops this
  for git's own requests; git-lfs reads the file with every version of Git.`, with
  `AccountsNetrcDismiss` `Dismiss`. The file is empty: the note asks only that it exists (5.3).
- After step 4: the note and its button gone; `settings.json` not written by the dismissal (5.9); the
  file still there.
- After step 5, once the reopened section's reads have ended and before its last Esc: `AccountsGitHub`
  still shows `octo` with `AccountUseForGit` checked; no `AccountsNetrcNote` and no
  `AccountsNetrcDismiss` (dismissed for the session; the `_netrc` still there). After that Esc: the
  screen has closed.

#### Texts these checks rely on (part F)

The first-run screen (5.3), word for word. The titles: `VisualCommit needs Git`, `The chosen Git is
gone`, `Git {v} is too old`, `Git is not working`, `Part of VisualCommit is missing`. The bodies:
Missing W `VisualCommit works through the Git installed on this computer, and it found none: not on the
PATH, nor in Git for Windows' usual install folders.`; Missing M `VisualCommit works through the Git
installed on this Mac, and it found none.`, with the tools missing ` Apple's Command Line Tools, which
include Git, are not installed.` after it; Missing L `VisualCommit works through the Git installed on this
computer, and it found none on the PATH or in the usual folders.`; ChosenMissing `VisualCommit was set to
use the Git at this path, and there is no file there now:` (for a setting the lookup does not run, `VisualCommit
was set to use the Git at this path, but it runs Git only from a full path to the program itself:`,
which no check shows); TooOld `VisualCommit needs Git {min} or newer. It found Git {v} at:`; NotWorking
`VisualCommit found Git at the path below, but it did not report its version.`, with no output
`VisualCommit found Git at the path below, but it said nothing and exited with code {n}.` (no check shows
it), not started `VisualCommit found Git at the path below, but it could not be started: {message}`;
HelperMissing `Git works, but VisualCommit's helper for git's questions is missing. It was looked for
at:`. "Git said:". The guidance: Missing W `Install Git for Windows, then press Check again. VisualCommit
does not need to restart.`; Missing M with the tools missing `Install the Command Line Tools, which macOS
asks you to confirm, or install Git with Homebrew, then press Check again. With Homebrew, in Terminal:`
(else `Install Git with Homebrew, then press Check again. In Terminal:`), the command `brew install git`;
Missing L known `Install it with your distribution's package manager, in a terminal, then press Check
again. On {PRETTY_NAME, else ID}:` with the command (`debian`, `ubuntu`: `sudo apt install git`; `fedora`,
`rhel`, `centos`: `sudo dnf install git`; `arch`: `sudo pacman -S git`; `suse`, `opensuse`, `opensuse-*`:
`sudo zypper install git`), unknown `Install the package named git with your distribution's package
manager, then press Check again.`; ChosenMissing `VisualCommit found another Git at {candidate}.`, none
`No other Git was found on the PATH or in the usual install folders. Choose another, or press Check again
once the chosen one is back.`; TooOld W `Update Git for Windows, then press Check again. Its installer
updates it in place.`, M `Update the Command Line Tools in System Settings, General, Software Update, or
install Git with Homebrew, then press Check again. With Homebrew, in Terminal:` with `brew install git`,
L `Install a newer Git from your distribution, or choose another Git, then press Check again.`;
NotWorking with a fault `Git cannot read line {n} of {file}. Correct that line, or rename the file, then
press Check again.`, W `Repair or reinstall Git for Windows, then press Check again.`, M with the tools
broken `Apple's Command Line Tools look damaged. Install them again, or select them in Terminal, then
press Check again:` with `sudo xcode-select --switch /Library/Developer/CommandLineTools`, M `Reinstall
Git, then press Check again.`, L `Reinstall git with your distribution's package manager, then press Check
again.`; HelperMissing `Without it, git and ssh cannot ask for a password, a passphrase or a host key
here, and a signed-in account cannot be used for git. Install VisualCommit again to restore it.`. The
buttons: `Install with winget…`, `Update with winget…`, `Download Git for Windows`, `Install the Command
Line Tools`, `Show the file`, `Choose git.exe…` (W), `Choose the git program…` (M, L), `Use the Git it
found`, `Use the Git on the PATH`, `Check again`, `Checking…`, `Continue without it`, `Copy`; the links
`Other ways to install Git`, `How VisualCommit finds Git`, `What the helper does`. The addresses
`https://git-scm.com/install/windows`, `https://git-scm.com/install/mac`, `https://git-scm.com/install/linux`
(the links' addresses are part G's).

The confirms (5.3): `Install Git with winget?`, `VisualCommit opens a terminal window that runs winget
install --id Git.Git -e --source winget`, `winget downloads Git for Windows from its community repository,
which the Git for Windows project does not maintain, and runs the installer; Windows may ask for
permission. When it has finished, close the window and press Check again.`, `Install`; for a too-old git
`Update Git with winget?`, the same question, `winget downloads the newest Git for Windows from its
community repository, which the Git for Windows project does not maintain, and runs the installer, which
updates the one installed; Windows may ask for permission. When it has finished, close the window and
press Check again.`, `Update`; `Cancel` (today's `ConfirmationRequest.CancelText`).

Choose (5.3): the picker's titles `Choose git.exe` and `Choose the git program`; `Checking…`; the
refusals `Git {v} at this path is too old: VisualCommit needs {min} or newer.`, `This Git did not report
its version. Git said: {first line}`, `This file could not be started: {message}`, and today's
`SettingsTexts.ProgramMissing` `There is no file at this path.` and `SettingsTexts.ProgramNotExe`
`Choose the program itself (an .exe file): a .cmd or .bat file would run through cmd.exe.` (no check
shows the last four); and, added on 2026-11-24, `This file did not report its version within 10 seconds,
so VisualCommit stopped it.` (the review before the gate, concurrency-lifetime-2: the probe of a chosen
file had no time limit, so a program that never answers held Choose for good; it now stops after 10
seconds, with the window, and in the settings row with the screen's Save; no check shows it).

The status bar (5.3, and today's `MainWindowViewModel`): `Looking for Git...`, `Git {v}`, `Git {v} is too old
(needs {min} or newer)`, `Git not found`, `Git is not working`, and the new `Chosen Git not found`, `Git
{v} (helper missing)`; the tooltips `{path}, found on the PATH`, `{path}, found in Git for Windows' install
folder`, `{path}, found in a usual install folder`, `{path}, chosen in Settings`, `{path}, from
VISUALCOMMIT_GIT_STAND_IN (a test switch)`; `Set up Git…`, `Details…`.

The settings row (5.3): `Git program`; `None found`; `Found on the PATH.`, `Found in Git for Windows'
install folder.`, `Found in a usual install folder.`, `Chosen here.`, `Chosen here. There is no file at
this path.`, `Chosen here. VisualCommit runs Git only from a full path to the program itself.`, `From
VISUALCOMMIT_GIT_STAND_IN, a test switch.`, `No Git was found on the PATH or in the usual install
folders.`, each followed, while the choice differs from the git in use, by ` VisualCommit uses it from
its next start.` (git works) or ` VisualCommit looks for Git again when you save.`; after `Use the Git
on the PATH` while the chosen git is the one in use and works, `Chosen here. VisualCommit looks for Git
again at its next start.` (added on 2026-11-24, the review before the gate, firstrun-3: until then the
note read `Chosen here. VisualCommit uses it from its next start.` there, which was false, the choice
being dropped; the words are the lead's, ruling 100: the next start's search looks on the PATH and then
in the usual install folders, so the note names neither; no check shows it); after `Use the Git it
found` while the chosen git is gone and another was found, `VisualCommit looks for Git again when you
save.` alone (the lead's ruling on the review's FD5 and FT8; no check shows it); `Browse…`, `Use the Git
on the PATH`, `Use the Git it found`. The netrc note (5.3): `Your home folder has a .netrc or _netrc
file. With Git {v}, an entry in that file for a host can answer git's requests to it before your
signed-in account. Git 2.46 or later stops this for git's own requests; git-lfs reads the file with
every version of Git.`, `Dismiss`.

Today's texts the steps pass through: `New tab` (`RepoTabViewModel.EmptyTitle`), `No repository open`,
the settings screen's `Git`, `Accounts`, `All repositories (global)`, `This repository`, `Save`, `Cancel`,
the Accounts section's `Use for git over HTTPS`.

The log lines (1.2, 1.14, 5.3): `Using Git {version} at {path}.` (word for word; the real window waits on
it); `Started in a terminal: {the command's DisplayText}`; `Started: /usr/bin/xcode-select --install`;
`{winget|xcode-select} could not be started: {message}` (in `GitSetupError`; no check shows it); the
stand-in's Warnings `VISUALCOMMIT_GIT_STAND_IN is set (a test switch): unless Settings names a Git, Git is
looked for only at {value}.` and `VISUALCOMMIT_GIT_STAND_IN is set (a test switch): unless Settings names
a Git, this computer is treated as having no Git.`; the setting's Warnings `The Git chosen in Settings is
not used: {path} is not a full path.` and `The Git chosen in Settings is not used: {path} is not an .exe
file.` (no check reads them).

#### The real window (part F)

Four launches (12.3.4 launches 7 to 10), each on a data folder D of its own whose session holds exactly
its twin's tabs and starting theme (D442; launches 8 to 10 write none, as their twins have none), sized
1100×700, dark; five captures, each compared with its scripted twin by name (at most 3 %); the path
shown may differ from the twin's, the stand-in's or the machine's for the fake's, and the difference
stays under 3 % (ruling 47). The stand-in is `RealApp.StandInPath`, in `RealWindowTests`' output (a
missing one fails with `The stand-in for git is missing at {path}: build tests/VisualCommit.RealWindowTests,
which references it.`), its variables given by `StandInEnvironment` and set last. run.txt names winget's
path, the stand-in's path and whether it holds a space. Each launch ends closed by its window, exit code
0. No step presses, clicks or sends Enter to the winget confirm's `Install`, `GitSetupDownloadButton`,
`GitSetupMoreLink`, `GitSetupGuideLink`, `GitSetupCopyButton`, `GitSetupShowFileButton` or
`GitSetupCltButton`, nor sends F1 (12.3.2).

7. `Check_F_missing_offers_keys_and_choose` (twin: method 1; one tab on a copy of "graph", restored;
   `StandInEnvironment("none")`). Before the app starts, the test looks for winget as the app does,
   `ProgramSearch.FindOnPath("winget.exe", PATH, ';', File.Exists)` over its own `PATH`, which
   `RealApp.Launch` passes on unchanged; none: the method fails with `winget.exe is not on this
   machine's PATH: F1, F2 and F5 need it (install App Installer from the Microsoft Store).` (D449, D453;
   never "Not run"). F1: the restore fails as the twin's; a wait (12.3.1: `WaitFor` within the pass's
   `StepTimeout`; `Find` alone throws at once) until `GitSetupGuidance`'s UI Automation name is Missing
   W's guidance from `Phase8aExpectations.F`, `GitSetupChooseButton`'s name is `Choose git.exe…` and
   `GitSetupWingetButton` is in the window (the conventions' "Waiting for the screen"); then the
   screen's title, body and buttons as F1's, `GitSetupWingetButton` among them; `GitStatus` `Git not
   found`; `GitSetupButton` `Set up Git…`; since D490 (2026-12-06), once the window is in front (one
   click on its title bar when it is not), UI Automation's focused element, waited for within
   `StepTimeout`, `GitSetupWingetButton`, the screen's first button: the start focus, which shows no
   keyboard frame, so the capture is the same picture as before (since D492 a start found behind
   gets that focus after the click, within the same wait, and after the read the app's front lines
   are written to run.txt in words, noted and not judged: `StartFocusOnFirstButton`); capture
   `f1a-missing-windows`. The log holds the stand-in's Warning for `none` once (this report's
   addition, from 1.14; open point 24). F2: a real click on `GitSetupWingetButton`; the confirm
   `Install Git with winget?`; `f2a-winget-confirm`; a real click on the confirm's `CancelButton`;
   no `ConfirmationDialog` within 5 s, else the method fails before any further key; the log has no
   `Started in a terminal:` line and `NativeMethods.Processes()` lists no `cmd.exe` or `winget.exe`
   whose parent is the app (ruling 6); the screen unchanged. F13: one real F6 without looking, then
   a real F6 again while `GitSetupWingetButton` is not UI Automation's focused element, at most four
   presses, each followed by a wait (within `StepTimeout`) until the focused element is
   `GitSetupWingetButton` or another element than before the press; if the button does not have the
   focus after the fourth, the method fails before any further key. After F2's Cancel the button may
   already hold the focus (D104; open point 28), so the first F6 is always sent. Then real Tab
   through F13's order (`GitSetupDownloadButton`, `GitSetupChooseButton`,
   `GitSetupCheckAgainButton`), each Tab followed by `WaitForFocusedElement` of the next id, whose
   failure ends the method before any further key; Enter only once the focus is on
   `GitSetupCheckAgainButton`: one more search logged, still
   Missing; once it ends `GitSetupCheckAgainButton` has the focus again. F4: a real click on
   `GitSetupChooseButton`; `ChooseFileInDialogGuarded("Choose git.exe", git, 30 s)`, S14's helper in
   a guarded form (the path set through the file box's value alone; the Enter sent only while
   Windows' dialog is the foreground window with that box focused, else nothing is sent and the
   method fails), `git` being D446's, `GitLocator.FindExecutable(GitSearchContext.FromSystem())` in
   the test process; within 60 s the screen is gone and the restored repository's `loaded` and
   working-tree lines are logged; `GitStatus` `Git {v}`, its help text `{chosen}, chosen in
   Settings` and `settings.json`'s `gitExecutable` `{chosen}`, exactly, where `{chosen}` is the path
   the dialog handed the app (the probe's log line `Using Git {v} at {chosen}.`), which is `git`,
   case and separators aside; `f4a-found-again`. Confirming Windows' Open dialog leaves `git.exe`
   and its folder in the user's recent lists of the common file dialog, outside the launch's data
   folder, as phase 6's S14 does; run.txt says so.
8. `Check_F5_too_old_stand_in` (twin: method 4, to `f5a`; one empty tab; `StandInEnvironment(StandInPath,
   version: "git version 2.29.0")`). Winget looked for first, as in launch 7, with the same failure. The
   same wait as launch 7's, with TooOld W's guidance, `Choose git.exe…` and `GitSetupWingetButton` in
   the window; then the title `Git 2.29.0 is too old`, `{min}` from `GitVersion.Minimum`, `GitSetupPath`
   the stand-in's path, `GitSetupDownloadButton` shown, `GitSetupWingetButton` reading `Update with winget…` (D453: the
   stand-in's git counts as found on the machine), not clicked; `GitStatus`'s help text `{path}, from
   VISUALCOMMIT_GIT_STAND_IN (a test switch)`; the log's stand-in Warning `… Git is looked for only at
   {path}.` once (1.14); `f5a-too-old`. The update confirm is not opened (`f5b` is scripted only).
9. `Check_F6_config_fault_stand_in` (twin: method 5; one empty tab; the stand-in with `failure:` F6's
   text, `fatal: bad config line 1 in file C:/Users/demo/.gitconfig`). The same wait as launch 7's, with
   the fault's guidance and `Choose git.exe…`; then `Git is not working`; `GitSetupGitSaid` that line;
   the fault's guidance, `Git cannot read line 1 of C:/Users/demo/.gitconfig. Correct that line, or
   rename the file, then press Check again.`; `GitSetupDownloadButton` and `GitSetupShowFileButton`
   shown, neither pressed (12.3.2); `f6a-config-fault`.
10. `Check_F6b_real_git_broken_config` (twin: method 6; one empty tab; no stand-in; `[user` written into
    `GitIsolation.SessionGlobalConfigFile(D)` before the launch, as phase 6's `globalGitConfig`). A wait
    as launch 7's until `GitSetupGuidance`'s name starts with `Git cannot read line 1 of`; then the
    title `Git is not working`; `GitSetupGitSaid` starts with `fatal: bad config line 1 in file` and
    names that file (separators and case aside); no capture; the line noted in run.txt.

Unverified until §12's first runs and D246's (12.9): F4's dialog title and box in the native dialog
(S14's pattern), the stand-in's runtime files in this project's output, and a path with a space (a run
in the worktree proves none; the main checkout's does).

### Part K: the keyboard pass and the focus fixes

In this part "F1" to "F7", "F5-A", "G7" and "G8" are `keyboard.md`'s findings (design 6.3), not part
F's checks.

Part K covers §6's fixes (design 6.1, 6.3; keyboard.md's F1 to F7) and two of its walks: Tab from the
diff's text to the hunk bars' buttons and Shift+Tab to its toolbar, with chosen lines staged by the
keys (K1; D426); the arrows picking a blame run, and Shift+F10 its menu (K2); the palette's keyless
"Cancel {title}" (K3; D417 as D452 amends it); a stage row's buttons reached by Tab and drawn only
while they have the keyboard's frame, and the focus after a row's action (K4; D425); the focus after
"Choose" in the repository browser (K5; F5-A); a loading diff that no longer takes the focus the user
moved (K6); the commit boxes and Amend while "Committing…" runs (K7; D392); and the long Tab walk to
the status bar's Cancel and a splitter moved by the arrows (K8; G7, G8, D427). Checks K1 to K8,
design 6.5's list, with its 14 pictures. Its R steps are K1 and K2 (6.5, 12.3.4 launches 11 and 12):
six captures in two launches.

#### Conventions of part K

- **Code** (6.2): `Phase8aChecks.K.cs`; `Phase8aExpectations.K.cs` (`Phase8aExpectations.K`: the texts
  below word for word, the ids, the picture names, the key counts of K1's and K2's routes, K1's
  `--numstat` lines after the hunk and after the two lines, K2's file and its count of Down to run 2,
  and for §12 the two launches' sessions and themes, 6.5 and 1.15's last paragraph);
  `Phase8aExpectationTests.K.cs` (every name matches 0.3's pattern and is used once; the texts equal
  the app's constants, `DashboardTexts.CancelTitle("Fetch origin")` and `OperationTexts.Cancelled("Fetch
  origin")` among them; K1's `--numstat` lines and the index's file follow from
  `Scenarios.ChangesFiles.CalculatorCommitted` and `CalculatorWorking`); `ShellDriver.Phase8a.Keyboard.cs`
  for the part's helpers; `HeldGitRunner` (`tests/VisualCommit.Testing/Headless/`, 1.15). The tests that
  prove the fixes first (`KeyboardPassTests` in 8a's project and the App.Tests classes of 6.4) are not
  checks; the report names them under "What proves each Delivers item". §12's methods are in
  `Phase8aRealWindowPass.K.cs`.
- **Scenarios and sessions.** "changes" (`Scenarios.ChangesAsync()`, phase 2's): staged `README.md`,
  `config/settings.json`, `src/helpers.py` (renamed from `src/util.py`); unstaged, in the flat list's
  order, `README.md`, `assets/logo.png`, `data/blob.bin`, `data/large.txt`, `docs/guide.md` (untracked),
  `docs/old-notes.txt` (deleted), `src/Calculator.cs` (two hunks: `return a + b;` becomes `return a + b +
  _offset;` in `Add`, and four lines added before the last `}`: an empty line, `    public int
  Negate(int a) => -a;`, an empty line, `    public int Square(int a) => a * a;`). "history"
  (`Scenarios.HistoryAsync()`, phase 5's): one unstaged file, `src/Reader.cs`, whose working tree's blame
  has 24 lines in 15 runs (phase 5's `ReaderWorkingTreeRuns`): run 0 lines 1 to 2 `1d5a7cf` "Add the
  parser" (Mira Kovac), run 1 line 3 not committed yet, run 2 line 4 `0575c7f` "Rename the parser to
  reader" (Mira Kovac, `mira@example.com`), and so on. "graph" (`Scenarios.GraphAsync()`, phase 1's):
  HEAD's commit "Add settings page", the remote `origin` a bare repository `origin.git` beside the
  working tree, its refs those the tracking refs already hold. One empty tab for K5, beside a copy of
  phase 7a's "hosting" (`Scenarios.HostingAsync()`), which the fake of GitHub serves (below). Every
  start but K5's is `StartEmptyAsync` or `OpenAsync` of 8a's project (1.17) with the theme the methods
  table names and, for K6 and K7, the probe that hands over `HeldGitRunner`. 8a's `StartEmptyAsync`
  takes no fake of GitHub (every provider stays off, `Phase8aChecks.Support.cs`), so K5 starts as 7a's
  `StartEmptyAsync(data, served)` does: `ShellDriver.Start(data.Path, 1100, 700, gitHub:
  served.GitHub)` (dark, `TestIdentity.Pinned`), then `WaitUntilReadyAsync()` and `MoveToNeutral()`,
  through a private helper in part K's own file, `Phase8aChecks.K.cs`; `Phase8aChecks.Support.cs` is
  not changed for it (open point 43).
- **What a fake stands for.** `FetchHold` (`tests/VisualCommit.Testing/FetchHold.cs`, phase 6's design
  17.2) stands for a slow remote: installed in the session's data folder (`FetchHold.Install`) and set
  on the scenario's copy (`HoldIn`) before the start, it makes git's upload-pack at `origin.git` wait for
  its release, so a fetch shows running, without a percentage, with Cancel. A held fetch's shell gives
  up when its rounds are over, `FetchHold.HeldFor` after it started (`rounds` × 0.5 s of `sleep`: 60 s
  for the default 120 rounds, longer on Windows, where each `sleep` is a process, `FetchHold.cs`), at a
  look that finds no release, and leaves a `gave-up-` marker, on which `WaitForHeldAsync` and
  `Release()` fail; `Dispose()` releases and never fails (`84fb824`, open point 94), so each check that
  holds a fetch ends with its own look at the hold (`Assert.Empty(hold.GaveUp())`); a shell that saw
  the release goes on without looking again, so that `Arm()`, which deletes `release`, never makes it
  give up (`f019688`, open point 42). On Linux and macOS a cancel kills git alone (`GitRunner.Kill`,
  D36), so a cancelled held fetch's shell keeps waiting until a release: a cancel does not stop that
  clock. Method 3 therefore installs the hold with `rounds: 300`
  (`FetchHold.Install(data.Path, rounds: 300)`, `HeldFor` 150 s, under the hang watchdog's 3 minutes),
  so that it outlasts K8's walks of up to 200 Tabs on a slow runner; it releases (`Release()`) once each
  cancelled fetch has ended and been checked (K3's step 6, K8's step 9), so that a cancelled fetch's
  shell goes on; `Arm()` holds again before the next fetch (K8's step 7); and the method disposes the
  hold (a release) by its `using`. On Linux and macOS K3's cancelled shell may not look at `release`
  between step 6's release and step 7's `Arm()`, when both fall within one of its sleeps: it then waits
  on through K8's hold until step 9, which does no harm, since its marker is in `Arm()`'s baseline and
  not counted, and its rounds started only seconds before K8's fetch's.
  `HeldGitRunner` (1.15) stands for a slow git: an
  `IGitRunner` over the found git, given to the session as the detection's `Runner` by a probe over
  `MachineGitSetupProbe`, that holds the next call whose first argument is the word the step names
  (`diff-files`, the unstaged diff's read,
  `GitRepository.Changes.cs:201`; `commit`, `GitRepository.Writes.cs:219`) until `Release()`, with
  `Started` to await; a step sets it to hold just before its key, once the app is idle
  (`WaitForIdleAsync`). If a tab's git calls bypass the detection's runner (6.9 item 5), K6 and K7 keep
  their tests and drop their pictures (6.4), and the report says so. `FakeGitHub`
  (`tests/VisualCommit.Testing/Hosting/`, phase 7a's) stands for github.com: the account `octo` with a
  made-up token and its four repositories, served from the copy of "hosting" by
  `Scenarios.ServeHostingAsync(copy, port: 0, ownsCopy: true)` in the test process on a free port (port
  0: no new port, ruling 20; 7a's own checks take 47395), the session's GitHub pointed at it
  (`gitHub: served.GitHub`) as phase 7a's part B points it; disposing it stops the fake and deletes
  the copy.
- **What is read where.** The keyboard focus is the focused element in the tree (`FocusedElement`,
  `FocusedAutomationId()`, `FocusIsWithin(…)`), its region `FocusedRegion()` (D213's regions, 6.6 of phase
  6). "Framed" and "the keyboard's frame" mean the focused element has the pseudo-class `:focus-visible`
  (Avalonia sets it for a focus moved by Tab or the arrows, never for a click or for
  `NavigationMethod.Unspecified`), as phase 6's `FocusVisible` reads it; "no frame" means it has not. A
  stage row's buttons are read in the tree: `IsEffectivelyVisible` and `Opacity` of `RowStageButton`,
  `RowDiscardButton` and `RowUnstageButton`. Git's state is read with git in the scenario's copy, never
  from the app: a `--numstat` line is quoted with its two tabs written as single spaces (`1 1
  src/Calculator.cs`). A colour is read as part L reads a background: the exact colour at a sampled
  point clear of text, and the brush resolved in the tree. A focused box's accent border is Fluent's:
  its `:focus` style sets `TextControlBorderBrushFocused` on the template part `Border#PART_BorderElement`,
  while the box's own `BorderBrush` keeps `TextControlBorderBrush` (`#323845` dark). So a check reads
  that template part's `BorderBrush`, never the TextBox's own, and in a picture the pixel at (the box's
  left + 0.5, its vertical centre), as phase 6's `Phase6ChecksL` reads the clone form's focused
  `CloneUrlBox` (`Phase6Checks.L.Sweep.cs:603-604`).
- **Colours** (tokens no package of 8a changes; `Theme/Tokens.axaml`):

  | Token | Dark | Light | Where part K reads it |
  |---|---|---|---|
  | `TextControlBorderBrushFocused` (a focused box's border) | `#7C8CFF` | `#4353D8` | `CommitSummary`'s template `Border#PART_BorderElement` (`BorderBrush`) and the box's left-border pixel, K6 and K7 (dark); `CommitSummary.BorderBrush` itself stays `TextControlBorderBrush`, since Fluent's `:focus` style sets only the template's border |
  | `VcSelectionBrush` (the picked blame run's gutter) | `#2A3150` | `#DDE1FA` | K2 (light) |
  | `VcPanelBackgroundBrush` (an even run's gutter) | `#1A1D24` | `#F5F6F8` | K2 (light) |
  | `VcWindowBackgroundBrush` (an odd run's gutter) | `#14161B` | `#FFFFFF` | K2 (light) |

  Fluent's focus frame keeps Fluent's own colours: the design names none (6.3.1), so a check asserts
  `:focus-visible` and the gate inspects the frame in the picture.
- **Keys** are written as Windows shows them, Ctrl being the headless command modifier on every
  platform (the report's conventions). F6 and Shift+F6 go round the regions shown (D213:
  the left panel, the graph area, the right panel, the activity log), each giving the focus back to its
  last focused element while that is still shown (`KeyRegionNavigator`); F6 into a region that holds
  nothing focusable skips it. A menu opened by Shift+F10 highlights its first enabled item (D105). A
  key is pressed only after a wait for the condition its previous key leads to, never after a fixed
  time; a walk of Tabs presses one at a time and asserts the focused element after each.
- **Routes** are those earlier checks use, unless a check is about the route: the working-changes row
  by a click on graph row 0 (phase 2); the stage panel's first unstaged row by F6 (phase 6's k12b); the
  commit message by Ctrl+Shift+M and the commit by Ctrl+Enter (phase 6's K12); the blame of the open
  diff's file by Ctrl+Shift+B (phase 6's K12); the palette by Ctrl+Shift+P with the pointer at the
  neutral point (phase 6's L31, part L); `Fetch origin` from the menu of `origin` under Remotes in the
  left panel (phase 3's checks 3 and 17); the clone form by `CloneRepoButton` (`Clone`) and the session
  signed in to the fake (phase 7a's B1). The pointer rests at the neutral point before every Shift+F10, so
  that no item of the menu opens under the pointer hovered (1.17's lesson from L4 a), and the capture
  keeps it there.
- **What changes in git.** K1 stages a hunk and two lines of `src/Calculator.cs`, K4 stages `README.md`,
  K7 commits; each asserts exactly that change. Every other check on a repository takes its
  `ExactStateAsync()` before its first step and asserts it unchanged at its end (the report's "Nothing
  confirmed"); K3 and K8 take it after the hold is set, and also take `git for-each-ref`, which no
  cancelled fetch may move. K5, on an empty tab, has no repository: its "nothing changed" is the call
  log's, no `clone` call.
- **R steps** (0.5, 12.3.4, 12.5). K1 and K2, all of their steps but K1's step 11, which is scripted
  only (open point 40), in methods 1 and 2, which are the twins of launches 11 and 12 and take their
  steps in the same order; their sessions (one tab, the scenario, the theme), picture names, key counts
  and git values are constants in `Phase8aExpectations.K`. K3 to K8 are scripted only (6.5).

#### Test methods and app starts (part K)

Seven methods, seven starts, each on a fresh copy of its scenario and a fresh data folder. Methods 1
and 2 are the twins of the real window's launches 11 and 12.

| # | Test method | Checks | Start and what is set before it | Window, theme | Pictures |
|---|---|---|---|---|---|
| 1 | `Check_K1_hunk_by_keys` | K1 | one tab on a fresh "changes" | 1100×700, dark | `k1a`, `k1b`, `k1c`, `k1d` |
| 2 | `Check_K2_blame_by_arrows` | K2 | one tab on a fresh "history"; `settings.json` `{"theme": "Light"}` | 1100×700, light | `k2a`, `k2b` |
| 3 | `Check_K3_K8_cancel_in_the_palette_and_the_walks` | K3, K8 | one tab on a fresh "graph"; `FetchHold.Install(data.Path, rounds: 300)` in the data folder and `HoldIn` on the copy (the conventions' "What a fake stands for") | 1100×700, dark | `k3a`, `k8a` |
| 4 | `Check_K4_row_buttons_by_tab` | K4 | one tab on a fresh "changes" | 1100×700, dark | `k4a`, `k4b` |
| 5 | `Check_K5_focus_after_choose` | K5 | one empty tab; a copy of 7a's "hosting" (`Scenarios.HostingAsync()`) served by `Scenarios.ServeHostingAsync(copy, port: 0, ownsCopy: true)` (a free port, ruling 20); `ShellDriver.Start(data.Path, 1100, 700, gitHub: served.GitHub)`, then `WaitUntilReadyAsync()` and `MoveToNeutral()`, as 7a's `StartEmptyAsync(data, served)` | 1100×700, dark | `k5a` |
| 6 | `Check_K6_loading_diff_keeps_the_summary` | K6 | one tab on a fresh "changes"; the probe that hands over `HeldGitRunner` | 1100×700, dark | `k6a` |
| 7 | `Check_K7_committing` | K7 | one tab on a fresh "changes"; the probe that hands over `HeldGitRunner` | 1100×700, dark | `k7a`, `k7b` |

#### Steps and expected results (part K)

A step numbered in a method runs on from that method's last step in an earlier check.

**K1. A hunk and chosen lines by the keys** (R; D426; design 6.1 F1, 6.3.1, 6.3.10, 6.5, 12.3.4 launch
11). Method 1.

Steps:
1. Open the tab on the fresh "changes"; wait until it is ready and the graph drawn. Take
   `ExactStateAsync()`.
2. Click graph row 0, the working-changes row; wait for the stage panel and its lists.
3. Press F6; wait until the focus is in the right panel.
4. Press Tab 18 times, one at a time, each followed by a wait for the element step 4's expected result
   names next; after the 18th, `StageFileRow` `src/Calculator.cs` has the focus.
5. Press Enter; wait until the diff of `src/Calculator.cs` shows its text and the focus is in `DiffText`.
6. Press Tab. Screenshot (`k1a-hunk-button`).
7. Press Enter; wait until the stage operation has ended and the diff has been read again.
   Screenshot (`k1b-hunk-staged`).
8. Press Shift+Tab. Screenshot (`k1c-toolbar`).
9. Press Tab; wait until the focus is in `DiffText`. Press Ctrl+Home, then Down four times, then
   Shift+Down twice. Rest the pointer at the neutral point. Press Shift+F10; wait for the menu headed
   `Calculator.cs`. Screenshot, pointer kept (`k1d-lines-menu`).
10. Press Enter; wait until the menu has closed, the operation has ended and the diff has been read
    again.
11. Scripted only (open point 40): press Tab until `DiffText` has the focus, then Shift+Tab until
    `SideBySideDiffButton` has the focus, at most four presses each, each followed by a wait for the
    focused id. Press Enter; wait until `SideBySideDiffButton` is selected.

Expected:
- After step 2: `Unstaged files (7)` and `Staged files (3)`, the rows in the order the conventions give
  (phase 2's `UnstagedFlat` and `StagedFlat`); nothing focused in the right panel.
- After step 3: `StageFileRow` `README.md` (the unstaged list's first row) has the focus with
  `:focus-visible`, `FocusedRegion()` Right: phase 6's `k12b` state. Its row is neither hovered nor
  selected; its `rowActions` panel is shown (`:focus-within`, D425) with `RowStageButton` and
  `RowDiscardButton` effectively visible at `Opacity` 0. Every realized row keeps its buttons in the
  visual tree; no other row's `RowStageButton`, `RowDiscardButton` or `RowUnstageButton` is effectively
  visible (`IsEffectivelyVisible` false, their `rowActions` panels hidden), so none is in UI Automation
  (D425).
- During step 4: after each Tab the focused element is the next stop of 6.3.4's order, a row's
  `StageFileRow` (its automation name the row's path), that row's `RowStageButton`, its
  `RowDiscardButton`, then the next row's `StageFileRow`: `README.md`, `assets/logo.png`, `data/blob.bin`,
  `data/large.txt`, `docs/guide.md`, `docs/old-notes.txt`, `src/Calculator.cs`. Each `RowStageButton` and
  `RowDiscardButton` has `Opacity` 1 and `:focus-visible` while it has the focus, and `Opacity` 0 when the
  focus has moved on within its row; a row the focus has left shows no buttons. Nothing is staged or
  discarded (`ExactStateAsync()` unchanged). After the 18th Tab `StageFileRow` `src/Calculator.cs` has the
  focus with `:focus-visible`.
- After step 5: `DiffFileName` `Calculator.cs` (folder `src`), inline (`InlineDiffButton` selected, the
  default), two hunk bars, each with `Stage hunk` (`StageHunkButton`) and `Discard hunk`
  (`DiscardHunkButton`). In the toolbar, at the left `InlineDiffButton` `Inline` (selected) and
  `SideBySideDiffButton` `Side by side`; at the right `StageFileButton` `Stage file` and
  `DiscardFileButton` `Discard file`, shown and enabled. `StageLinesButton`, `DiscardLinesButton`,
  `UnstageLinesButton` and `UnstageFileButton` are not shown (`IsVisible` false, so not effectively
  visible): the line buttons take the file buttons' place only while lines are selected
  (`ShowsLineStageDiscard`, `DiffView.axaml:125`, `:132`; phase 2's toolbar), and the two unstage
  buttons belong to a staged diff (`ShowsLineUnstage`, `ShowsFileUnstage`, `:139`, `:160`). They are
  hidden, not disabled (their commands have no `CanExecute`): no toolbar button is disabled. The
  keyboard focus is in `DiffText` (its text area), without `:focus-visible`: a diff opened by Enter on
  a row still takes the focus (6.3.6, 6.4). The row `src/Calculator.cs` is selected.
- After step 6 (`k1a`): the first hunk's `StageHunkButton`, on the bar of the change in `Add`, has the
  focus with `:focus-visible`, Fluent's frame drawn around `Stage hunk` (6.3.1); nothing staged.
- After step 7 (`k1b`): in git, `git diff --cached --numstat -- src/Calculator.cs` prints `1 1
  src/Calculator.cs` and `git diff --numstat -- src/Calculator.cs` prints `4 0 src/Calculator.cs`; the
  index's file (`git show :src/Calculator.cs`) is the committed one with `        return a + b +
  _offset;` in `Add` and no other line changed; no other path's state changed. In the app: the diff,
  read again, shows one hunk bar (one `StageHunkButton`, one `DiscardHunkButton`), the four added lines;
  `Staged files (4)` lists `src/Calculator.cs`, which `Unstaged files (7)` still lists. The focus is in
  `DiffText`'s text area without `:focus-visible` (the text took it before the bar left, 6.3.1): no frame
  is drawn and no hunk button has the focus.
- After step 8 (`k1c`): `DiscardFileButton` `Discard file`, the toolbar's last shown button (the hidden
  `UnstageFileButton` after it takes no focus), has the focus with `:focus-visible` (6.3.1).
- After step 9 (`k1d`): before Ctrl+Home the focus is in `DiffText`'s text area. After the keys the
  diff's selected rows are rows 4 and 5 of the remaining hunk, counting its header as row 0: the added
  empty line and `    public int Negate(int a) => -a;` (Shift with the arrows selects whole rows from the
  caret, a last row reached only at its start left out; 6.3.10). The toolbar shows `Stage lines` and
  `Discard lines` (`StageLinesButton`, `DiscardLinesButton` effectively visible and enabled) in place of
  `Stage file` and `Discard file`, which are not shown (`ShowsFileStageDiscard` false once lines are
  selected). The menu, opened by the keyboard: header `Calculator.cs`; `Stage selected lines`
  (highlighted, D105); `Discard selected lines…`; then the file's own items. No item is hovered.
- After step 10: `git diff --cached --numstat -- src/Calculator.cs` prints `3 1 src/Calculator.cs` and
  `git diff --numstat -- src/Calculator.cs` prints `2 0 src/Calculator.cs`; the index's file ends with
  `    }`, an empty line, `    public int Negate(int a) => -a;` and `}`; the diff shows the two lines still
  unstaged, the second empty line and `    public int Square(int a) => a * a;`.
- After step 11 (scripted only): `SideBySideDiffButton` `Side by side` selected; no git change: the two
  `--numstat` lines as after step 10.
- At the method's end: step 1's `ExactStateAsync()` and the end's differ only in `src/Calculator.cs`'s
  lines: its `ls-files --stage` entry (the index's blob) and its `status --porcelain=v2` line. HEAD, the
  refs, every other path's entries and the working files are unchanged.

**K2. A blame run picked by the arrows, light** (R; design 6.1 F2, 6.3.2, 6.5, 12.3.4 launch 12).
Method 2.

Steps:
1. Open the tab on the fresh "history", light from the start; wait until it is ready, the window light.
   Take `ExactStateAsync()`.
2. Click graph row 0, the working-changes row; wait for the stage panel, its one unstaged row
   `src/Reader.cs`.
3. Press F6; wait until `StageFileRow` `src/Reader.cs` has the focus. Press Enter; wait until its diff
   shows its text and the focus is in `DiffText`.
4. Press Ctrl+Shift+B; wait until the blame page shows its text and the focus is in `BlameText`.
5. Press Down three times, one at a time, each followed by a wait until the picked run is the caret's
   and the right panel shows that run's commit (the stage panel for run 1). Screenshot
   (`k2a-blame-run`).
6. Rest the pointer at the neutral point. Press Shift+F10; wait for the menu. Screenshot, pointer kept
   (`k2b-blame-menu`).
7. Press Esc; wait until the menu has closed. Press Esc; wait until the blame page has closed.

Expected:
- After step 4: the page `Blame` in the graph's place: `BlameTitle` `Blame of Reader.cs`, `BlameCaption`
  `in the working tree` (phase 5's `b6a`), 24 lines in the 15 runs of `ReaderWorkingTreeRuns`. No run is
  picked (`BlameGutter.SelectedRun` null: opening picks nothing, 6.3.2); the caret is on line 1; the
  keyboard focus is in `BlameText`'s text area.
- During step 5 (6.3.2: after Up, Down, Left, Right, PageUp, PageDown, Home or End the caret's run is
  picked when it is not the picked one): after the first Down the caret is on line 2 and run 0 (lines
  1 to 2, `1d5a7cf`) is picked, and the right panel shows `1d5a7cf`'s details (`DetailsSubject` `Add the
  parser`); after the second, line 3 and run 1 (not committed yet), the working-changes row selected
  behind the page (`BlameViewModel.Pick`) and the right panel the stage panel (`StagePanel` shown,
  `UnstagedTitle` `Unstaged files (1)`); after the third, line 4 and run 2 (`0575c7f`), the right panel
  `0575c7f`'s details (`DetailsSubject` `Rename the parser to reader`). The focus stays in `BlameText`
  throughout.
- After step 5 (`k2a`): run 2 picked. The gutter beside line 4, at a point 2 px inside the gutter's right
  edge at the line's centre (as phase 5's `b6c` reads it), is `#DDE1FA` (`VcSelectionBrush`, light);
  beside line 1 (run 0, an even run) `#F5F6F8` (`VcPanelBackgroundBrush`) and beside line 3 (run 1, odd)
  `#FFFFFF` (`VcWindowBackgroundBrush`). The graph behind the page has `0575c7f` selected and the right
  panel shows its details, `Rename the parser to reader` by Mira Kovac, `mira@example.com`, as phase 5's
  `b6d` shows them. No menu is open.
- After step 6 (`k2b`): the menu of run 2, opened by the keyboard at the text's top left: header
  `0575c7f Rename the parser to reader`; `Show in graph` (highlighted, D105); —; `Blame before this
  commit`; `File history`; —; `Copy SHA` (phase 5's `RunMenu`, 154 high). Run 2 is still the picked run.
- After step 7: no menu, no page; the graph shows. Nothing in the menu was pressed; `ExactStateAsync()`
  unchanged.

**K3. "Cancel {title}" in the palette** (not R; D417, D452; design 1.8, 6.1 F3, 6.3.3, 6.5). Method 3.

Steps:
1. Open the tab on the fresh "graph", its fetches held (`FetchHold.Install(data.Path, rounds: 300)` and
   `HoldIn` on the copy before the start, so that the hold outlasts the method on every platform; the
   conventions' "What a fake stands for"); wait until it is ready. Take `ExactStateAsync()` and `git
   for-each-ref`. Click the graph row of "Add settings page" (HEAD's commit); wait for its details.
   Rest the pointer at the neutral point.
2. Press Ctrl+Shift+P; wait until the palette is open. Press Esc; wait until it has closed.
3. Right-click `origin` under Remotes in the left panel; wait for the menu headed `origin`; click `Fetch
   origin`. Wait until one fetch is held (`WaitForHeldAsync(1)`) and `OperationCancelButton` shows.
4. Rest the pointer at the neutral point. Press Ctrl+Shift+P; wait until the palette is open.
   Screenshot (`k3a-palette-cancel`).
5. Press Enter; wait until the palette has closed and the fetch has ended.
6. Release the hold (`Release()`), so that the cancelled fetch's shell, which on Linux and macOS the
   cancel left waiting, ends. Press Ctrl+Shift+P; wait until the palette is open. Press Esc; wait until
   it has closed.

Expected:
- After step 2: nothing runs; no palette row's label starts with `Cancel ` (the entry is listed only
  while the tab's operation can be cancelled, 1.8).
- After step 3: `OperationStatus` `Fetching from origin…`, the progress bar without a percentage,
  `OperationCancelButton` `Cancel` shown; one held marker of `origin.git`.
- After step 4 (`k3a`): the palette's first row: label `Cancel Fetch origin`, enabled, highlighted, no
  detail (one tab: dialogs do not name the repository, `NamesRepositoryInDialogs`), no key
  (`CommandPaletteItemKey` not shown), not destructive (no `danger` class); `CommandPaletteBox` empty with
  the keyboard focus. The fetch is still running.
- After step 5: the palette has closed; the fetch ended `Cancelled` (its operation's record);
  `OperationStatus` `Fetch origin cancelled` (`OperationTexts.Cancelled`, 6.3.3), no progress bar, no
  `Cancel`; `git for-each-ref` prints what step 1 read: no remote ref moved. The log has no line `Cancel
  Fetch origin: that operation is no longer running.` (the entry ran while its fetch was the running
  operation, D452).
- After step 6: no palette row's label starts with `Cancel `.

Note (§6's build, `55b8d3a`): before `HoldIn`, method 3 writes the "graph" copy's `origin` URL again
with forward slashes, the same folder (`git remote set-url origin`). Reason: `FetchHold`'s script
(phase 6's harness) names its marker after the remote's path behind its last forward slash
(`${remote##*/}`); on Windows git hands it the copy's `origin.git` path with backslashes, so the
marker's name held the whole path, the script failed (`No such file or directory`) and no fetch was
held. §6's build left `FetchHold.cs` as it was, and no expected result of K3 or K8 changed. Wave 3
changed its script (`f019688`: a fetch that saw its release goes on without looking again; the
conventions' "What a fake stands for", open point 42); no expected result of K3 or K8 changed with it.

**K4. A row's buttons by Tab, and the focus after its action** (not R; D425; design 6.1 F4, 6.3.4,
6.3.5, 6.5). Method 4.

Steps:
1. Open the tab on the fresh "changes"; wait until it is ready. Take `ExactStateAsync()`.
2. Click graph row 0; wait for the stage panel and its lists.
3. Press F6; wait until `StageFileRow` `README.md` has the focus.
4. Press Tab. Screenshot (`k4a-row-stage`).
5. Press Enter; wait until the lists show the result and the focus has moved. Screenshot
   (`k4b-row-staged`).

Expected:
- After step 3: as K1 after its step 3: `README.md`'s row has the keyboard's frame on its own button,
  its `RowStageButton` and `RowDiscardButton` effectively visible at `Opacity` 0, no other row's buttons
  effectively visible, nothing drawn on the row but the frame (`k12b`'s state, 6.3.4).
- After step 4 (`k4a`): `README.md`'s `RowStageButton` has the focus with `:focus-visible` and `Opacity` 1:
  `Stage` drawn and framed; its `RowDiscardButton` `Opacity` 0; nothing staged.
- After step 5 (`k4b`): in git, `git status --porcelain -- README.md` prints `M  README.md` (it printed
  `MM README.md`), `git diff --cached --numstat -- README.md` prints `5 1 README.md` and `git diff
  --numstat -- README.md` prints nothing; no other path changed. In the app: `Unstaged files (6)`, its
  first row `assets/logo.png`; `Staged files (3)`; the focus on `assets/logo.png`'s `StageFileRow`, the
  row now at the staged row's place (6.3.4's first case), with `:focus-visible` (`Tab`, 6.3.5), its row's
  buttons at `Opacity` 0; no diff opened.

**K5. The focus after "Choose"** (not R; F5-A; design 6.1 F5, 6.3.5, 6.5). Method 5.

Steps:
1. Serve a copy of 7a's "hosting" (`Scenarios.HostingAsync()`) by `Scenarios.ServeHostingAsync(copy,
   port: 0, ownsCopy: true)` (a free port, ruling 20). Start on one empty tab with
   `ShellDriver.Start(data.Path, 1100, 700, gitHub: served.GitHub)`, then `WaitUntilReadyAsync()` and
   `MoveToNeutral()`, as 7a's `StartEmptyAsync(data, served)` (the conventions' "Scenarios and
   sessions"). Take the call log's mark. Sign in to the fake as `octo` through the session
   (`SignInAsync`, the fake's made-up token, as phase 7a's B1), which waits until the account is signed
   in and fails otherwise.
2. Click `CloneRepoButton` (`Clone`); wait until the clone form shows, `CloneFromGitHubButton` reads
   `From GitHub…` and `CloneUrlBox` has the focus.
3. Press Shift+Tab; wait until `CloneFromGitHubButton` has the focus.
4. Press Enter; wait until the browser `CloneFromGitHubDialog` is open and lists its rows.
5. Press Tab; wait until the focus is in `CloneFromGitHubList`. Press Home; wait until `octo/hello` is
   selected.
6. Press Enter; wait until the browser has closed and `CloneFromGitHubButton` has the focus. Rest the
   pointer at the neutral point. Screenshot (`k5a-chosen`).

Expected:
- After step 3: `CloneFromGitHubButton` `From GitHub…` has the focus with `:focus-visible` (the button
  lies before `CloneUrlBox` in the Tab order).
- After step 4: the browser over the form, titled `Clone from GitHub`; `CloneFromGitHubFilter` empty
  with the keyboard focus; the list's four rows in phase 7a's order, `octo/hello` first (`Private`);
  `Choose` (`ConfirmButton`) disabled, nothing selected.
- After step 5: `octo/hello` selected; `Choose` enabled.
- After step 6 (`k5a`): the browser has closed; `CloneUrlBox` `http://127.0.0.1:{port}/octo/hello.git`
  (the fake's port), `CloneParentBox` empty, `CloneNameBox` `hello`; `CloneFromGitHubButton` enabled, with
  the keyboard focus and without `:focus-visible`: no frame (F5-A gives the focus back with
  `NavigationMethod.Unspecified` once the command has stopped running, 6.3.5). No `git clone` ran: the
  call log since step 1's mark holds no `clone` call (K5 has no repository to read).
  Inspected against phase 7a's `b06a-chosen` (wave 1's references): the same form and values, the URL's
  port aside.

**K6. A loading diff leaves the moved focus where it is** (not R; design 6.1 F6, 6.3.6, 6.5). Method 6.

Steps:
1. Open the tab on the fresh "changes", `HeldGitRunner` handed over; wait until it is ready. Take
   `ExactStateAsync()`.
2. Click graph row 0; wait for the stage panel and its lists, then until the app is idle.
3. Press F6; wait until `StageFileRow` `README.md` has the focus. Set the runner to hold the next
   `diff-files` call. Press Enter; wait until the held call has started.
4. Press Ctrl+Shift+M; wait until `CommitSummary` has the focus.
5. Release the runner; wait until the diff shows its text. Screenshot (`k6a-summary-kept`).

Expected:
- After step 3: the held call is `diff-files -p`, its arguments ending `-- README.md`; `DiffView` shows
  `README.md`, its body loading (`DiffTextHost` not shown); the focus still on the row.
- After step 4: `CommitSummary` has the keyboard focus, its template's `Border#PART_BorderElement` with
  `BorderBrush` `#7C8CFF` (`TextControlBorderBrushFocused`, dark; `CommitSummary.BorderBrush` itself
  stays `TextControlBorderBrush`, `#323845`, and is not what is read). This step has no picture, so the
  template part's brush is the check.
- After step 5 (`k6a`): the diff shows `README.md`'s unstaged change, its text holding `A small calculator
  for the visual checks.`; `CommitSummary` still has the keyboard focus, its `PART_BorderElement`'s
  `BorderBrush` still `#7C8CFF`, and in `k6a` the pixel at the box's left border at its vertical centre
  (x = left + 0.5, y = centre, as phase 6's `Phase6Checks.L.Sweep` reads `CloneUrlBox`'s focused border)
  exactly `#7C8CFF`; nothing inside `DiffView` has the focus (the read's focus request was dropped once
  the focus had left the element it had at the open, 6.3.6). `ExactStateAsync()` unchanged.

**K7. The commit boxes and Amend while committing** (not R; D392; design 6.1 F7, 6.3.7, 6.5). Method 7.

Steps:
1. Open the tab on the fresh "changes", `HeldGitRunner` handed over; wait until it is ready.
2. Click graph row 0; wait for the stage panel and its lists.
3. Press Ctrl+Shift+M; wait until `CommitSummary` has the focus. Type `First`.
4. Set the runner to hold the next `commit` call. Press Ctrl+Enter; wait until the held call has
   started. Screenshot (`k7a-committing`).
5. Press Ctrl+A; type `Next`.
6. Release the runner; wait until the commit has ended and the lists have been read again.
   Screenshot (`k7b-committed`).

Expected:
- After step 3: `CommitSummary` `First`, `SummaryCounter` `67`; `CommitButton` `Commit 3 files`, enabled;
  `AmendCheckBox` `Amend previous commit` enabled, unticked.
- After step 4 (`k7a`): the held call is `commit --file=- --cleanup=whitespace`. `CommitButton`
  `Committing…`, disabled; `AmendCheckBox` disabled (`CanToggleAmend` false while committing, 6.3.7),
  unticked; `CommitSummary` and `CommitDescription` enabled, the summary `First` with the keyboard focus,
  its `PART_BorderElement`'s `BorderBrush` `#7C8CFF`, and in `k7a` the pixel at the box's left border at
  its vertical centre (x = left + 0.5) exactly `#7C8CFF`. `OperationStatus` `Ready`
  (`OperationStatusViewModel.ReadyText`): a stage-panel write leaves the status bar as it is when idle
  (`ErrorDisplay.StagePanel`, `OperationStatusViewModel.cs:311-315`); `OperationProgress` is not shown
  and `OperationCancelButton` is not shown. HEAD still the scenario's "Add calculator".
- After step 5: `CommitSummary` `Next`, `SummaryCounter` `68`; still `CommitButton` `Committing…`, Amend
  disabled, `OperationStatus` `Ready`.
- After step 6 (`k7b`): in git, `git log -1 --format=%B` prints `First` (the message read when the
  commit started), HEAD's parent is "Add calculator", `git diff --cached --name-only` prints nothing, and
  the unstaged changes are as before. In the app: `CommitSummary` `Next`, not emptied, since it no
  longer holds what was committed (6.3.7), `SummaryCounter` `68`, with the keyboard focus, its
  `PART_BorderElement`'s `BorderBrush` `#7C8CFF`, and in `k7b` the pixel at the box's left border at its
  vertical centre (x = left + 0.5) exactly `#7C8CFF`; `CommitDescription` empty; `AmendCheckBox` enabled
  and unticked; `CommitButton` `Stage files to commit`, disabled; `Staged files (0)` with `No staged
  changes`; `Unstaged files (7)`; the graph's first commit row `First` on `main`, the working-changes row
  above it still selected; no `CommitError`; `OperationStatus` `Ready` (a stage-panel write's result,
  `OperationStatusViewModel.cs:267-273`).

**K8. The walk to Cancel, and a splitter by the arrows** (not R; D427; design 6.1 G7 and G8, 6.3.9,
6.5). Method 3, after K3's step 6.

Steps:

7. Set the hold again (`Arm()`: K3's step 6 released it). Right-click `origin` under Remotes; click
   `Fetch origin`. Wait until one fetch is held (`WaitForHeldAsync(1)`) and `OperationCancelButton`
   shows. The hold installed with `rounds: 300` in K3's step 1 outlasts this step's walk (the
   conventions' "What a fake stands for").
8. Press F6, at most four times, until the focus is in the right panel. Press Tab, one at a time and at
   most 200 times, until `OperationCancelButton` has the focus; write the number of Tabs to the test's
   output. Press Enter; wait until the fetch has ended.
9. Release the hold (`Release()`), as in K3's step 6. Press F6, at most four times, until the focus is
   in the right panel. Press Tab, one at a time and at most 200 times, until `LeftSplitter` has the
   focus; write the number of Tabs to the test's output. Rest the pointer at the neutral point. Press
   Right. Screenshot (`k8a-splitter`).

Expected:
- After step 7: as K3 after its step 3.
- After step 8: the walk reached `OperationCancelButton` within 200 Tabs (6.4's G7 bound), its number
  recorded for the report. After Enter: the fetch ended `Cancelled`; `OperationStatus` `Fetch origin
  cancelled`, no `Cancel`; `git for-each-ref` as step 1 read it.
- After step 9 (`k8a`): `LeftSplitter` has the focus with `:focus-visible`, the walk's number recorded.
  After Right the left panel (`LeftPanel`) is 270 wide (it was 260, `PanelLayout.LeftDefault`): 10 wider
  (6.3.9, keyboard.md's `KeyboardIncrement`); the graph area starts 10 further right and is 10 narrower;
  the right panel keeps its bounds (400 wide). The session's `LeftPanelWidth` is 270: a keyboard move is
  fitted and remembered as a drag's end is (D427). `ExactStateAsync()` unchanged.
- At the method's end: the hold disposed in its `finally` (a release) without failing: no held fetch
  gave up (`FetchHold.GaveUp()` empty).

#### Texts these checks rely on (part K)

New in 8a: the palette entry `Cancel {title}` (`DashboardTexts.CancelTitle`), here `Cancel Fetch origin`,
with no key and no detail on one tab (design 1.8, 6.3.3; D417); the Info line `Cancel {title}: that
operation is no longer running.`, which K3 asserts absent (1.8, 6.3.3; D452). No other text is new: 6.3
changes what the keys do, not what the app says.

Today's texts the steps pass through, as the code has them on `85c76c6`:
- The diff: the hunk bars' `Stage hunk`, `Discard hunk` (`DiffTextView.cs:292-293`; 6.3.1); the toolbar's
  `Inline`, `Side by side`, `Stage lines`, `Discard lines`, `Stage file`, `Discard file`
  (`DiffView.axaml`; 6.3.1 names `Discard file`); the menu's `Stage selected lines`, `Discard selected
  lines…` (`OperationTexts.Menus`; 6.3.10, 6.5), headed by the file's name `Calculator.cs`.
- The blame: `Blame of Reader.cs`, `in the working tree`; the run's menu `0575c7f Rename the parser to
  reader`, `Show in graph` (6.3.2), `Blame before this commit`, `File history`, `Copy SHA` (phase 5's B6).
- The fetch: the remote's menu `Fetch origin` (`OperationTexts.Menus.FetchRemote`), the running text
  `Fetching from origin…` and the result `Fetch origin cancelled` (`OperationTexts.Fetch`,
  `OperationTexts.Cancelled`; 6.3.3), the status bar's `Cancel`. `cancelled` is the app's own spelling
  since phase 3 (D113), which 6.3.3 quotes and no package of 8a changes, so the checks read it word for
  word.
- The stage panel: `Unstaged files (7)`, `Unstaged files (6)`, `Unstaged files (1)` (K2's "history"),
  `Staged files (3)`, `Staged files (4)`, `Staged files (0)`, `No staged changes`, `Commit 3 files`,
  `Committing…` (`CommitButton`'s text alone, `WorkingChangesViewModel.CommitButtonText`; 6.5's K7),
  `Stage files to commit`, `Amend previous commit`, the counter `67` and `68`
  (`WorkingChangesViewModel.SummaryLimit` 72 less the summary's length), the typed `First` and `Next`
  (6.5).
- The status bar: `Ready` (`OperationStatusViewModel.ReadyText`), which K7 reads while the commit is held
  and after it.
- The commit details: the subjects `Add the parser` and `Rename the parser to reader` in
  `DetailsSubject` (K2; phase 5's B6).
- The clone form: `Clone`, `From GitHub…` (`OperationTexts.CloneTexts.FromGitHubButton`; 6.3.5), the
  browser's title `Clone from GitHub`, `Choose`, the row `octo/hello` · `Private`, the URL
  `http://127.0.0.1:{port}/octo/hello.git` and the name `hello` (phase 7a's part B).

#### The real window (part K)

Two launches (12.3.4 launches 11 and 12), each with exactly its twin method's tab and starting theme
(D442), 1100×700, a new data folder, the scenario's copy declared before the app (12.3.1); six
captures, each compared with its scripted twin by name, at most 3 % of its pixels different (D33,
D58). The first input of each launch is a real click, which brings the window to the front, so no key
goes to another window (12.3.3). Every key is a real key, pressed only after the wait its scripted twin
makes; every Tab of a walk is followed by `WaitForFocusedElement` of the id the twin's expected result
names next, whose failure ends the method before any further key (as F13's walk). "The focus in
`DiffText`" (or `BlameText`) is the text's wait: the keyboard focus is then on AvaloniaEdit's
`TextArea` inside the editor, which has no automation id of its own, so in place of
`WaitForFocusedElement("DiffText")` the method waits until UI Automation's focused element is `DiffText`
(`BlameText`) or lies inside that element's bounding rectangle and is no button, and writes to run.txt
which of the two held; in launch 11 the next real Tab's `StageHunkButton` then proves that the text had
the focus. Before each Shift+F10 the real pointer rests at the neutral point, and the capture of the
open menu keeps it there (1.17's lesson from L4 a). No step presses anything of 12.3.2's list: K2's
menu is closed by Esc, `Copy SHA` is never pressed. run.txt gets each launch's start and end and every value below. The UI Automation names
the walk meets are §9's from its merge (`Stage {0}` on a row's button, 1.12); the walk asserts ids and
the rows' names (their paths), not the buttons' names. K1's caret keys (Ctrl+Home, the Downs, the second Shift+Down) wait on the focus in `DiffText` and on the toolbar's buttons, the diff's caret not being in UI Automation, and git's `--numstat` lines prove the rows. In `k2a` the method also reads three spots of the blame's gutter, 2 px inside its right edge at the centres of lines 4, 1 and 3: `#DDE1FA` for the picked run, `#F5F6F8` for an even run and `#FFFFFF` for an odd one, since the 3 % comparison, which matches colours within 48 a channel, cannot tell them apart.

11. `Check_K1_hunk_by_keys` (twin: method 1; "changes", one tab, dark). A real click on graph row 0; a
    real F6, then `StageFileRow` `README.md` focused; 18 real Tabs through the order of K1's step 4,
    ending on `StageFileRow` `src/Calculator.cs`; a real Enter: the focus in `DiffText` (the text's
    wait). A real Tab: `StageHunkButton` focused; `k1a-hunk-button`. A real Enter: `git diff --cached
    --numstat -- src/Calculator.cs` prints `1 1 src/Calculator.cs` (`Phase8aExpectations.K`), the focus in
    `DiffText` (the text's wait); `k1b-hunk-staged`. A real Shift+Tab: `DiscardFileButton` focused;
    `k1c-toolbar`. A real Tab (the focus in `DiffText`, the text's wait), Ctrl+Home, Down four times,
    Shift+Down twice; the pointer at the neutral point; a real Shift+F10: the menu holds `Stage selected
    lines`; `k1d-lines-menu` (pointer kept). A real Enter: `git diff --cached --numstat --
    src/Calculator.cs` prints `3 1 src/Calculator.cs`. run.txt: the focused ids of the walk, which of the
    text's two conditions held at each of its waits, both `--numstat` lines. The app closed by its window,
    exit code 0.
12. `Check_K2_blame_by_arrows` (twin: method 2; "history", one tab, `{"theme": "Light"}`). A real click on
    graph row 0; a real F6 (`StageFileRow` `src/Reader.cs` focused) and Enter (the focus in `DiffText`, the
    text's wait); a real Ctrl+Shift+B: the blame page, the focus in `BlameText` (the text's wait); three
    real Downs (`Phase8aExpectations.K`'s count). After each, the method waits for what its pick shows in
    UI Automation; the caret is not read, because `BlameText`'s peer gives its value alone
    (`BlameTextEditor.cs:204-217`) and `BlameGutter`'s gives no picked run:
    - after the first, `DetailsSubject` reads `Add the parser`;
    - after the second, the stage panel shows (`UnstagedTitle` reads `Unstaged files (1)`, as
      `Phase2RealWindowPass` finds that title), run 1 being not committed yet (`BlameViewModel.Pick`
      selects the working-changes row);
    - after the third, `DetailsSubject` reads `Rename the parser to reader` (as `Phase3RealWindowPass.A`'s
      `WaitForDetails`).

    Then `k2a-blame-run`. The pointer at the neutral point; a real Shift+F10: the run's menu, headed
    `0575c7f Rename the parser to reader`; `k2b-blame-menu` (pointer kept). Esc twice: no menu, no page.
    run.txt: each Down's wait, which of the text's two conditions held at each of its waits, the menu's
    header and items. The app closed by its window, exit code 0.

Unverified until D246's runs: that a capture of Fluent's focus frame at 200 % stays within 3 % of its
twin; what UI Automation reports as focused while AvaloniaEdit's `TextArea` in `DiffText` or `BlameText`
has the focus (the text's wait above; no earlier real-window check reads the focus inside an
AvaloniaEdit text); that the stage panel's `UnstagedTitle` is found in launch 12 only while the stage
panel shows; and every point of 6.9 that the scripted run settles first (open point 37).

### Part B: the icon

Part B covers the icon (R5; D407, D428 to D430, D447; design 7): the owner's mark, Lens, chosen on
2026-11-20 with round 2's three masters (design 1.17, 7.8), in the files the icon's tool makes from
them, each shown at its own pixel size on the dark and on the light window background (B1, B2: a sheet
of the `.ico`'s 14 frames and of nine generated PNGs); and, in the real window, the executable's icon,
the window's two icons, the title bar dark and light, and the taskbar button (design 7.5, 12.3.4 launch
3). Checks B1 and B2, design 7.5's list. Neither scripted check is repeated as it is: the real window has
steps of its own for each, in the launch it shares with part A, and its six captures have no scripted
twin; they are inspected and compared with none (7.5, 12.5). Where section 7 says "the placeholder",
this part reads the owner's mark (7.8): §7 writes no placeholder, so no picture of one ever exists.

#### Conventions of part B

- **Code** (7.2): `Phase8aChecks.B.cs` (`Phase8aChecksB : Phase8aChecks`), `IconSheet.cs` (a harness
  control of 8a's project, not the app's), `Phase8aExpectations.B.cs` (the lists, equal to `IconFile`'s;
  the sheet's layout and its heading `VisualCommit.ico`; the colours below; the tolerance 2; the picture
  names; and for §12 launch 3's facts for part B: the six capture names, the crop and its enlargement,
  the taskbar button's name and limit, and the run.txt line), `Phase8aExpectationTests.B.cs`
  (`Phase8aExpectations.B`'s lists equal `IconFile`'s; every picture name matches 0.3's pattern; the
  sheet's rows fit 1100×700). `IconFile` and `PngHeader` (Testing, plain .NET, 1.15) read the files in
  both harnesses. §12's code is
  `Phase8aRealWindowPass.AB.cs` with `RealApp.Phase8a.cs`'s `ExecutablePath`, `WindowIcons`,
  `CaptureScreen`, `TaskbarButtons` and `DisplayBounds` (12.2; the last two since step 19's fix: §12
  built `TaskbarButton`, which returned one button).
- **The masters, and what each file is made from** (7.3, 7.8; D429, D447). Round 2's three masters,
  copied unchanged into `assets/brand/`, each with the first comment `<!-- VisualCommit's mark, chosen by
  the owner on 2026-11-20 (D407). -->`. The mark (round 2's README): a blue tile `#4C5BE0` with rounded
  corners; a white line across its middle, from the tile's left edge to the eye and from the eye to the
  tile's right edge; the white outline of an eye, pointed at both ends; a round white pupil at the
  centre.

  | Master | viewBox | What it draws | Files made from it (7.3) |
  |---|---|---|---|
  | `icon-small.svg` | `0 0 16 16` | the tile filling its square, transparent at its four rounded corners alone (radius 3.75); the line two units tall (rows 7 to 9), three units in from each edge; the eye an outline one unit thick, with a blue row between it and the pupil above and below; the pupil 4.2 units across | the `.ico`'s 16, 20, 24, 30 and 32; `png/icon-16`, `-24`, `-32` |
  | `icon.svg` | `0 0 1024 1024` | the tile 896 wide with a transparent margin of 64 (one sixteenth) on every side, corner radius 208; the line and the eye's outline each 64 thick; the pupil 192 across | the `.ico`'s 36 to 256; `png/icon-48` to `-512`; `VisualCommit-48.png`, `-96.png` |
  | `icon-macos.svg` | `0 0 1024 1024` | the mark on Apple's opaque rounded square: the plate 832 wide, 96 from each edge, corner radius 187; the line from the plate's edges to the eye; the eye's outline of the same height and thickness as `icon.svg`'s but narrower (its points at x 200 and 824 of 1024, against 184 and 840); the same pupil, 192 across | the `.iconset`'s ten PNGs, and the `.icns` from them |

  What the sizes show by nature, which the inspection reads as round 2's README ("What is still soft")
  says it, with one correction of arithmetic: 16 and 32 are crisp, every edge of the 16 grid on a whole
  pixel (×1, ×2); the README calls 24 crisp too, but at 24 (×1.5) every odd unit of the grid falls on a
  half pixel, so the line (rows 7 to 9 of the grid, 10.5 to 13.5 at 24) shows two solid rows with a
  half-covered row above and below, as round 2's own `small-zoom.png` shows; 20 is the softest small
  size (every edge of the 16 grid falls on a quarter pixel there); the small sizes fill their square
  while the large ones keep the margin, so the tile is 32 pixels wide at 32 and 31.5 at 36; `icon.svg`
  at 48 draws the line as two solid rows with a half-covered row on each side, and at 36 and 40 the
  tile's edge falls on a quarter or half pixel; macOS's 16 (the `.iconset`'s `icon_16x16`) is soft in every set drawn; on a light desk the line's white
  ends blend into it at 16 to 24 pixels.
- **The sheet** (7.5). `IconSheet` in a headless `Window` of 1100×700 with the app's resources, its
  `RequestedThemeVariant` Dark (B1) or Light (B2), `VcWindowBackgroundBrush` behind; no scenario
  repository, no git, no session, no data folder and no `MainWindow`. It reads its files through
  `IconFile.RepositoryPath` (1.15): the `.ico` at `src/VisualCommit.App/Assets/Icon/VisualCommit.ico`, its
  frames by `IconFile.Read`, and row 2's PNGs under `assets/brand/generated/` (none of them is an Avalonia
  resource). Row 1, headed `VisualCommit.ico`: the `.ico`'s 14 frames in `IconFile.IcoSizes`' order, left
  24, gap 12, bottoms aligned, each an `Image` at its own pixel size (`Stretch="None"`, at whole-pixel
  positions), its size below it in `VcTextSecondaryBrush` at font size 11. Row 2: `png/icon-16.png`,
  `-24`, `-32`, `-48`, `-64`, `-128`, then `VisualCommit.iconset/icon_16x16.png`, `icon_32x32.png` and
  `icon_128x128.png`. No row holds `png/icon-256` and `-512`, the `.iconset`'s other seven files or the
  app's two PNGs (About shows the 96 at 48×48, part A). A picture is the sheet's window's own frame at
  scale 1, 1100×700, saved as part I's notice is (the name claimed once in the run, the step's time noted
  under `timings/`); no pointer moves and no key is pressed.
- **Colours** (tokens the round keeps; 1.5): the background `VcWindowBackgroundBrush`, `#14161B` dark,
  `#FFFFFF` light; the sizes under row 1 `VcTextSecondaryBrush`, `#9BA3B0` dark, `#5C6572` light, their
  ink read by `TextInk.Problems` on that background and their `Foreground` in the tree. The mark's own
  colours are the masters' and no check asserts them as fixed values: each image is compared with its
  own file's pixel (D430: Skia's pixels may differ between machines, so the files are never compared by
  pixel).
- **How an image is read.** An image's place is its `Bounds` in the window, at scale 1. "Its centre" is
  the picture's pixel at (its left + N/2, its top + N/2), N its size; "its file's centre pixel" is the
  file's pixel (N/2, N/2), zero-based, top-down: from `IconFrame.Bgra()` for a bitmap entry, decoded for
  the `.ico`'s 256 (a PNG) and for row 2's PNGs. "Composited over" a background is that pixel,
  unpremultiplied, blended over the background by its alpha. With the owner's mark the pixel lies inside
  the white pupil in every file of both rows (at the `.iconset`'s 16 only just), so it reads white;
  the gaps prove the background (open point 47). "Its top-left pixel" is the picture's pixel at (its
  left, its top), which every master leaves transparent, so it equals the row's background: it proves
  the composition over the background, not only the pupil at the centre (open point 47).
- **By hand** (7.8, 1.17; 7.5): the look-alike check, made by eye against Git's logo and the well-known
  Git clients' icons, with no image search (the owner, 2026-11-20; round 2's README), recorded with the
  report's checks by hand; and B2's taskbar button when the real window finds none on the display that
  holds the app's window (below).
- **Shown by no check.** The notice window's icon (§4's window, 7.2) is proven by `WindowIconTests` item
  2; I2's real captures are its client area and show no title bar. The executable's icon in Explorer,
  Start and Alt+Tab is no check's. X11's window icon, an unbundled app's Dock icon and `icon-macos.svg`
  against macOS 26's grey plate are 8b's checklists (7.9 item 6). The `.icns` is `IconFilesTests`' items
  7 and 8 (D447).
- **Time** (7.7): each method about 5 to 10 s alone; part B's steps about 30 to 45 s of launch 3.

#### Test methods and app starts (part B)

Two methods; neither starts the app (`[AvaloniaFact]`, as part I's).

| # | Test method | Checks | Start | Window, theme | Pictures |
|---|---|---|---|---|---|
| 1 | `Check_B1_icon_sizes_dark` | B1 | `IconSheet` in its headless `Window`, `RequestedThemeVariant` Dark; no session, scenario, git or data folder | the sheet, 1100×700, dark | `b1-icon-sizes-dark` |
| 2 | `Check_B2_icon_sizes_light` | B2 | the same, `RequestedThemeVariant` Light | the sheet, 1100×700, light | `b2-icon-sizes-light` |

B1's and B2's real-window steps are part of the real window's `Check_A_and_B_about_and_icon` (12.3.4
launch 3), shared with part A; they have no scripted twin.

#### Steps and expected results (part B)

**B1. The icon at its sizes, dark** (R: steps of its own in the real window, B1 (a) to (c), launch 3;
D407, D428 to D430, D447; design 7.3, 7.5, 7.8). Method 1.

Steps:
1. Show the sheet (the method's start), dark; wait until the window is shown and each of its 23 images
   has its bitmap and a laid-out `Bounds` that is not empty. Screenshot (`b1-icon-sizes-dark`).
2. Close the sheet's window.

Expected:
- After step 1, the frame is 1100×700 and the window's `ActualThemeVariant` is Dark.
- Row 1's heading is a text that reads `VisualCommit.ico` (7.5), `FontSize` 13, `Foreground` `#E4E7EC`
  (`VcTextPrimaryBrush`), wholly above row 1's images; under it,
  row 1: 14 `Image`s, left to right in `IconFile.IcoSizes`' order, 16, 20, 24, 30, 32, 36, 40, 48, 60,
  64, 72, 80, 96 and 256, each showing the `.ico`'s frame of that size as `IconFile.Read` gives it; each
  `Stretch` `None`, its `Bounds` exactly N×N, its left and top on whole pixels, the 14 bottoms on one line, y
  312; their lefts at x 24, 52, 84, 120, 162, 206, 254, 306, 366, 438, 514, 598, 690 and 798 (left 24,
  gap 12), the 256 ending at x 1054. (These lefts, and open point 45's, hold: open point 44 kept the bare
  number, no wider than its
  image.) Under each image its size, the bare number (open point 44): `Foreground` `#9BA3B0`
  (`VcTextSecondaryBrush`), `FontSize` 11, `FontWeight` SemiBold, under its image and within its width
  (the sheet centres it on a whole pixel), its ink `#9BA3B0` on `#14161B`.
- Row 2, wholly below row 1's sizes: nine `Image`s in this order, `png/icon-16`, `-24`, `-32`, `-48`,
  `-64`, `-128`, `VisualCommit.iconset/icon_16x16`, `icon_32x32` and `icon_128x128`, each showing the
  file of that name; each `Stretch` `None`, its `Bounds` exactly its pixel size (16, 24, 32, 48, 64, 128,
  16, 32, 128), on whole pixels, the row laid out as row 1, its bottoms on one line, y 488, its last image ending at
  x 608 (open point 45).
- Every image of both rows lies wholly inside the 1100×700 frame.
- Every image of both rows: its centre equals its file's centre pixel composited over `#14161B`, within
  2 per channel; with the owner's mark, white, the pupil's.
- Every image of both rows: its top-left pixel, which every master leaves transparent, is `#14161B`,
  the row's background (open point 47).
- The gaps: every pixel between two neighbouring images of a row, across the 12 pixels and from the
  taller image's top to the row's bottom line, is `#14161B`.
- No text cut (`LayoutAudit.FindClippedText`).
- Inspected (at §7's merge and at the gate, D247): the owner's mark in all 23 images, the same mark at
  every size: the blue tile, the white line from the tile's edges to the eye, the eye's white outline
  and the round white pupil. Nothing cut off: every tile whole, its four rounded corners inside its
  image. In the images from `icon-small.svg` (row 1's 16, 20, 24, 30 and 32; row 2's first three) the
  tile fills the image but for its rounded corners; at 16 and 20 the tile, the line, the eye's outline,
  the blue row inside it and the pupil are each told apart; 16 and 32 crisp; at 24 the line two solid
  rows with a half-covered row above and below (the conventions); 20 the softest (round 2's README). In
  those from `icon.svg` (row 1's 36 to 256; row 2's 48, 64 and 128) the tile keeps a transparent margin
  of one sixteenth of the image, so the tile at 36 (31.5 px) is narrower than at 32
  (32 px), by design. In the `.iconset`'s three the mark lies on the macOS plate, 832/1024 of the image
  with a margin of 96/1024; `icon_16x16` is soft (round 2's README) and is judged only as the same mark
  (open point 54). The tile's edge holds against `#14161B` all round, and the white line's ends show
  against it at the tile's left and right edges.
- After step 2: the window has closed.

**B2. The icon at its sizes, light** (R: steps of its own in the real window, B2, launch 3; as B1).
Method 2.

Steps:
1. Show the sheet (the method's start), light; wait as B1's step 1. Screenshot (`b2-icon-sizes-light`).
2. Close the sheet's window.

Expected:
- After step 1: as B1 after step 1, over `#FFFFFF`: the window's `ActualThemeVariant` Light; every
  image's centre equals its file's centre pixel composited over `#FFFFFF`, within 2 per channel; every
  image's top-left pixel `#FFFFFF`, the row's background (open point 47); the gaps `#FFFFFF`; the sizes
  under row 1 `Foreground` `#5C6572`, their ink `#5C6572` on `#FFFFFF`; the same images, sizes, order,
  lefts and bottoms; the heading `VisualCommit.ico`, its `Foreground` `#1B1F27`; no text cut.
- Inspected: as B1, on white. The tile's edge holds against `#FFFFFF`; where the white line reaches the
  tile's left and right edges it meets the white background, so the tile's outline is open there, at
  every size (round 2's README: on a light desk the line's white ends blend into it at 16 to 24 pixels).
  That is the mark, not a cut.
- After step 2: the window has closed.

#### Texts these checks rely on (part B)

The app shows no new text (7.3): the window's title stays `VisualCommit`, which the real window's framed
captures show right of the mark; no control gains a name (§9's sweep sees nothing new). The sheet's texts
are the harness's, not the app's: row 1's heading `VisualCommit.ico` and, under each of its frames, its
size (7.5; open point 44): the bare number, `16` to `256`, at 11 in SemiBold in `VcTextSecondaryBrush`,
centred under its image on a whole pixel; the heading at 13 in `VcTextPrimaryBrush`. Row 2 has no heading
and no labels. The files' names and sizes are 7.3's: the `.ico`'s 16, 20, 24, 30,
32, 36, 40, 48, 60, 64, 72, 80, 96 and 256; `assets/brand/generated/png/icon-<N>.png` for 16, 24, 32,
48, 64, 128, 256 and 512; the `.iconset`'s `icon_16x16`, `icon_16x16@2x`, `icon_32x32`, `icon_32x32@2x`,
`icon_128x128`, `icon_128x128@2x`, `icon_256x256`, `icon_256x256@2x`, `icon_512x512` and
`icon_512x512@2x`. The real window's: the taskbar button's UI Automation name, which starts with
`VisualCommit` (7.5); run.txt's line `B2's taskbar button: Not run (no taskbar button named VisualCommit
was found within 10 s).` (12.3.4); and, since step 19's fix, B2's second "Not run" line and its failure
for more than one button (in "The real window (part B)", B2), which are the real-window project's own
texts (`NoTaskbarButtonOnDisplay`, `MoreThanOneTaskbarButtonMessage` in `Phase8aRealWindowPass.AB.cs`),
not `Phase8aExpectations.B`'s.

#### The real window (part B)

One launch, shared with part A (12.3.4 launch 3; 7.5; 12.5: of parts A and B together, 4 of 8 checks
repeated, 2 captures compared, 3 where 1920×1080 fits, and 6 captures without a twin, all six part B's).
`Check_A_and_B_about_and_icon` in `Phase8aRealWindowPass.AB.cs`, the third method of `Phase8aOrder`, uses
`RealApp.Phase8a.cs`'s `ExecutablePath`, `WindowIcons`, `CaptureScreen`, `TaskbarButtons` and
`DisplayBounds` (`TaskbarButton` until step 19's fix), `IconFile`
and, by the link, `Phase8aExpectations.B` (7.5, 12.2). Each capture is saved by `Run.Save` under its
name, compared with none and inspected. Part B presses nothing but `ThemeSwitch` (12.3.2). Its steps, in
the launch's order:

3. `Check_A_and_B_about_and_icon` (its twins part A's A1 and A4 methods: one empty tab, dark).
   `RealApp.Launch(D, session)` with a session of one empty tab written into a new data folder D before
   the start (D442), and no `settings.json` (so dark); `Sized` 1100×700 (200 % on the laptop); wait until
   the welcome page shows.
   - **B1 (a)**, the executable's icon (`ApplicationIcon`): `Icon.ExtractIcon(ExecutablePath, 0, 64)`
     (`ExecutableIconAt`), the built `VisualCommit.exe`'s first icon asked at 64 pixels, a frame the
     `.ico` holds, whatever the display's scaling; the size asked and the size got go into run.txt. The
     `.ico` (`IconFile.Read` of `src/VisualCommit.App/Assets/Icon/VisualCommit.ico` under the `RepoRoot`
     metadata) has a frame of the size got, and every pixel of the extracted icon at alpha 255 equals
     that frame's pixel within 2 per channel (open point 48). Since step 19's fix (`3e32b9b` on
     `wip/p8a-realwindow`; ruling 100); until then the step took `Icon.ExtractAssociatedIcon`, which
     gives the icon at `SM_CXICON` for the test host's DPI (32 scaled by it: 56 at 175 %), a size the
     `.ico` lacks, so the step would have failed there with a correct icon (reasoned, not measured: the
     laptop runs at 200 %, where that size is 64).
     `Phase8aOrderTests.The_executables_icon_comes_at_the_size_asked_and_equals_that_frame` holds the
     extraction at 64, 48 and 96 against their frames, with no app and no window.
   - **B1 (b)**, the window's icons: `WindowIcons()` sends `WM_GETICON` with `ICON_SMALL` and with
     `ICON_BIG` to the app's window, and each gives an icon. Their sizes, the window's DPI, and
     `GetSystemMetricsForDpi` of `SM_CXSMICON` and of `SM_CXICON` at that DPI go into run.txt. Each of
     the two whose size is one of the `.ico`'s equals that frame within 2 per channel, read as (a) reads
     (open point 48).
   - **B1 (c)**, the title bar, dark: the pointer at the neutral point; `CaptureWindow()`, the window
     with its frame, saved as `b1-title-bar-dark-with-frame`; its title bar's left 64 pixels by the
     caption's height (open point 49), enlarged four times nearest-neighbour, saved as
     `b1-title-bar-icon-dark`. Inspected: the owner's mark, sharp, left of the title `VisualCommit`,
     where phase 7b's framed captures show a default icon. Windows draws the window's `ICON_SMALL` icon
     in the title bar at `GetSystemMetricsForDpi(SM_CXSMICON)` for the window's DPI (run.txt, (b)), and
     stretches the handle when its size differs. Drawn at its own size means that `ICON_SMALL`'s size in
     run.txt equals that metric (32 at the laptop's 200 %). The mark at that size is the small drawing
     at 32 pixels or below (the tile filling its square but for the rounded corners) and the full one
     above. Sharp then means, at 16 or 32, that the line's and the outline's straight edges fall on
     whole pixels, which the four-times picture shows as whole blocks with no half-tone row along the
     line (at 20, 125 %, they fall on quarter pixels and at 24, 150 %, the line's on half pixels, 10.5
     and 13.5: soft by nature, not a scaled frame). The picture alone cannot tell a frame drawn at its
     own size from a lower frame doubled pixel for pixel: the straight edges of a 16 doubled to 32 also
     fall on whole pixels. So when the metric is one of the `.ico`'s sizes and `ICON_SMALL`'s size
     differs from it, Windows stretched another frame. That is design 7.9 item 2's miss (Avalonia not
     picking a frame per DPI), a finding for the lead whatever the picture looks like. At a scale whose
     metric is none of the `.ico`'s sizes (175 %: 28), a difference is no miss, and run.txt says which
     frame was handed. Whether Windows draws the title bar active or inactive is not judged (phase 6's
     report found phase 0's framed capture drawn inactive).
   - **A1 and A4**: part A's steps (design 8.5, 12.3.4 launch 3; in "The real window (part A)").
   - **B2**, the title bar, light: once A4 has ended (12.3.4: "Esc, the focus back on the button.
     Esc.", the second Esc closing the settings screen, About with it, which the method waits for as a
     named condition with a limit, 12.3.1; in "The real window (part A)"), with no dialog over the
     toolbar: a real click on `ThemeSwitch`; wait until the window shows the light theme (the condition
     is open point 50); the pointer at the neutral point. `CaptureWindow()` saved as
     `b2-title-bar-light-with-frame`; the title bar's left 64 pixels by the caption's height, four times,
     nearest-neighbour, saved as `b2-title-bar-icon-light`. Inspected: the title bar light (as phase 0's
     check 5 found it turning light with the theme), and the mark, sharp, left of `VisualCommit`, as in
     B1 (c); where the white line reaches the tile's edges it may meet a light title bar (round 2's
     README), which is the mark, not a cut.
   - **B2**, the taskbar button: the pointer at the neutral point, inside the app's window, so no
     preview or tooltip of the taskbar opens. `DisplayBounds`, the display that holds the app's window
     (`MonitorFromWindow`, `GetMonitorInfo`'s `rcMonitor`, in screen pixels), goes into run.txt as `B2's
     taskbar button: the display that holds the app's window at {display} (screen pixels)`, `{display}`
     its rectangle as .NET writes it. `TaskbarButtons("VisualCommit", 10 s, display)` looks every 100 ms
     at the buttons of every taskbar (the visible windows of class `Shell_TrayWnd`, and of
     `Shell_SecondaryTrayWnd` on another display, found in Windows' list of windows and asked of UI
     Automation by their handles; ruling 105) whose UI Automation names start with `VisualCommit`, until
     one lies on that display (its centre inside it) or 10 s have passed. Every button found goes into
     run.txt with its name, bounds, taskbar and whether it lies on the window's display; only those on
     it count. Exactly one there: its bounds asserted not empty, and it is captured from the screen by
     its bounds (`CaptureScreen`) as `b2-taskbar-button`, and four times enlarged, nearest-neighbour, as
     `b2-taskbar-button-enlarged`. Inspected: the owner's mark, not .NET's default icon, whichever frame
     Windows draws (the small drawing at 32 pixels and below, the full one above). None found within 10
     s (a hidden taskbar, or no button): the method does not fail on it, and run.txt says `B2's taskbar
     button: Not run (no taskbar button named VisualCommit was found within 10 s).` When a read through
     UI Automation failed in any of the looks, run.txt says so on a line before that one or any other of
     the step's verdicts: `B2's taskbar button: {n} of the {m} looks at the taskbars found no button
     because a read through UI Automation failed, the last with a {the exception's type}` (ruling 106).
     Found, but none on the window's display: the method does not fail on it either, and run.txt says
     `B2's taskbar button: Not run (taskbar buttons named VisualCommit were found within 10 s, but none
     on the display that holds the app's window, at {display} (screen pixels); each is noted above).` In
     both the report marks B2's taskbar button "Not run" with that reason, and the gate checks the
     button by hand (open point 51). More than one on the window's display: none is captured, each is
     noted, and the launch fails at its end, before the app is closed, with B1's problems if it has any
     and `B2's taskbar button: {n} taskbar buttons named VisualCommit lie on the display that holds the
     app's window, so none was captured: another VisualCommit is running (or is pinned to the taskbar),
     and its button cannot be told from this launch's. Close every other VisualCommit, or unpin it, and
     run the launch again. The buttons: {each one's name, bounds and taskbar}.` Since step 19's fix
     (`e3c0884` and `82922f5` on `wip/p8a-realwindow`; ruling 100); until then the first button named so
     was captured, wherever it lay. Reason: a button does not say whose process it is, and Windows gives
     each executable's path a button of its own, so another running or pinned VisualCommit's button
     could have been captured as this launch's; and Windows shows a window's button on every display's
     taskbar by default ("When using multiple displays, show my taskbar apps on: All taskbars"), so a
     count over every taskbar would fail with no other VisualCommit running. `Phase8aOrderTests`'
     `More_than_one_taskbar_button_named_VisualCommit_fails_naming_each` and
     `B2_counts_only_the_taskbar_buttons_on_the_display_that_holds_the_window` hold the choice with no
     window; the multi-display case is reasoned from Windows' setting, not measured (the laptop has one
     display).
   - The app closed by its window: exit code 0.

Unverified until the builder's first runs and D246's (7.9 items 2 and 5; 12.9): that Avalonia 12.1.3's
Win32 icon takes the `.ico`'s bitmaps and PNG and picks a frame per DPI (B1 (b)'s sizes against
`SM_CXSMICON`, read in (c), show it); `WM_GETICON`'s sizes under per-monitor DPI (B1 (a)'s icon, asked
at 64 since step 19's fix, comes at the size asked whatever the scaling, which `Phase8aOrderTests` holds
with no window; until then `ExtractAssociatedIcon`'s size was on this list); the taskbar button's name
and its reach from the desktop root, and with a second display which taskbars show the window's button
(B2's rule per display, reasoned, not measured); a capture outside the window (the taskbar's). 12.9 no
longer counts the
owner's icon as a risk: the owner chose the mark before §7 was built (1.17, 7.8), so D246's runs
already capture it.

### Part A: About and the third-party notices

Part A covers About (R6; D398, D409, D431 to D434; design 8): the settings screen's sixth and last
section, `About`, with the app's icon and name, "Created by Rahim Khajei", the version with its short
commit (pinned in the harness, ruling 59), the copyright line, "MIT License" with "Show license…", the
notices with "Show third-party notices…", the repository's link and the guide's link, and no e-mail
address; the read-only text dialog that shows the license and the notices (D432), with its switch
between `THIRD-PARTY-NOTICES.md` and the four vendor files and its "Copy all"; and the palette's keyless
"About VisualCommit…" (D417, ruling 54), which opens the section. Checks A1 to A6, design 8.5's list.
Its R steps (0.5, 8.5, 12.3.4 launch 3, 12.5): A1 to its first picture by real keys, with `AboutVersion`'s
automation name read against the built app's version and, where 1920×1080 fits the screen, a second
capture of the section at that size, whose twin is A3's picture; and A4's license dialog by a real Tab
and Enter. Two of the six checks are repeated, A1 and A4 (12.5: "A1, A4; B1, B2 (4 of 8)"). One launch,
shared with part B: two captures compared (three where 1920×1080 fits), no link and no "Copy all"
pressed.

#### Conventions of part A

- **Code** (8.2, 8.4, 8.5, 1.15): `Phase8aChecks.A.cs` (`Phase8aChecksA : Phase8aChecks`, with a
  `.A.Helpers.cs` if needed); `Phase8aExpectations.A.cs` (`Phase8aExpectations.A`: every text below as a
  literal, word for word, the six nav slots and About's place at both sizes, the repository's address,
  the ids, the picture names, and for §12 launch 3's facts for part A: the session (one empty tab, dark,
  1100×700), the palette's query `about` and the row's label, the three capture names in the launch's
  order, `a1a-about-dark`, `a3a-about-1920`, `a4a-license`); `Phase8aExpectationTests.A.cs` (every
  picture name matches 0.3's pattern and is used once; no text holds `@`; the literals equal
  `OperationTexts.AboutTexts`' constants and `AppLinks.Repository`). `Phase8aExpectations.A` uses
  nothing of the 8a project (the real-window project links it). The tests that prove the parts no
  picture shows are not checks: `AboutSectionTests` and `AboutEntryTests` in 8a's project, and App.Tests'
  `ThirdPartyNoticesTests`, `AboutSettingsViewModelTests`, `TextDocumentDialogViewModelTests` and
  `DocumentTextViewTests` (8.4); the report names them under "What proves each Delivers item". §12's
  code is `Phase8aRealWindowPass.AB.cs`, shared with part B.
- **Starts and sessions.** One test method per app start, each on a fresh data folder: "one empty tab"
  is a start with no session written, where the app opens its one empty tab (`New tab`, the welcome
  page), through 8a's `StartEmptyAsync`; A6's tab is a fresh copy of "graph" (`Scenarios.GraphAsync()`,
  phase 1's), opened through 8a's `OpenAsync`. Dark and 1100×700 unless a check names light (A2, through
  the support's `UseTheme`, which writes the settings with `theme` `Light` (`JsonSettingsStore.Update`,
  the other settings at their defaults) before the start: `StartEmptyAsync(theme: AppTheme.Light)`) or
  1920×1080 (A3). `settings.json` is not written by any start but A2's, and nothing is launched unless a
  step names it (8.5). Every start gets `TestIdentity.Pinned` (1.15): `VisualCommit`, `Rahim Khajei`, version `0.1.0`
  with the commit `1a2b3c4d5e6f708192a3b4c5d6e7f8091a2b3c4d`, `Copyright (c) 2026 Rahim Khajei`, so the
  section shows `0.1.0 (1a2b3c4)` (`Phase8aExpectations.PinnedVersion`, in `Phase8aExpectations.Common.cs`)
  on every commit (ruling 59, D431).
- **What a fake stands for.** `FakeFileLauncher` (`app.Launcher`) stands for the browser: an address the
  app opens is recorded in `Requests` as an `OpenUrl` (`FileLaunch.FullPath` the address's
  `AbsoluteUri`) and nothing opens. `FakeClipboard` (`app.Clipboard`) stands for the system clipboard:
  `Text` is what was copied last, `Texts` everything, in order. No test opens a browser or touches the
  machine's clipboard. The texts About shows are the app's embedded resources (1.13); a check compares
  them with the repository's files, `LICENSE`, `THIRD-PARTY-NOTICES.md` and `notices/Avalonia-NOTICE.md`,
  read through `IconFile.RepositoryPath("LICENSE")`, `IconFile.RepositoryPath("THIRD-PARTY-NOTICES.md")`
  and `IconFile.RepositoryPath("notices/Avalonia-NOTICE.md")` with `\r\n` made `\n`, as
  `ThirdPartyNoticesTests` compares the resources with the files. `IconFile.RepositoryPath` is the public
  path under Testing's `RepoRoot` metadata, through which part B reads `assets/brand/` (design 1.15);
  `VisualRun.RepoRoot` is internal to Testing and visible only to App.Tests and Git.Tests.
- **Where things are read** (1.13's ids). The section list `SettingsNav` and its buttons
  `SettingsNavGeneral`, `SettingsNavGit`, `SettingsNavTools`, `SettingsNavShortcuts`, `SettingsNavAccounts`
  and `SettingsNavAbout`; the section `SettingsAbout` and `AboutIcon`, `AboutName`, `AboutCreator`,
  `AboutVersion`, `AboutCopyright`, `AboutLicense`, `AboutShowLicenseButton`, `AboutNoticesNote`,
  `AboutShowNoticesButton`, `AboutRepositoryLink`, `AboutGuideLink`; the rows' labels, which have no id,
  by their text in the form's first column; the text dialog's `DialogTitle`, `TextDocumentSwitch`,
  `TextDocumentPartMain` and `TextDocumentPartAvalonia`, `TextDocumentPartCommunityToolkitMvvm`,
  `TextDocumentPartOnigwrap`, `TextDocumentPartSkiaSharp` (8.3.2: `TextDocumentPart` and the vendor
  file's name before its first `-`, without dots), `TextDocumentText`, `TextDocumentCopyButton` and
  `ConfirmButton`, each found inside the text dialog's own view (the settings screen beneath it has a
  `ConfirmButton` of its own, `Save`); the palette's `CommandPaletteBox`, `CommandPaletteList` and its rows
  (`CommandPaletteItem`, with `CommandPaletteItemLabel`, `CommandPaletteItemDetail`,
  `CommandPaletteItemKey`). The keyboard focus is the focused element in the tree (`FocusedElement`,
  `FocusedAutomationId()`, `FocusIsWithin(…)`, as part K reads it). For `TextDocumentText`, an
  AvaloniaEdit editor (8.3.2: `DocumentTextView : CodeTextEditor`), the focus is on the `TextArea` inside
  it, which has no automation id of its own, so "the focus is in `TextDocumentText`" means that
  `FocusedAutomationId()` (the nearest ancestor with an id) is `TextDocumentText` and the editor's
  `TextArea.IsFocused` is true, as part K reads `DiffText` and `BlameText`. "Framed" means the focused
  element has `:focus-visible`, as part K reads it. A link is "underlined" when the `TextBlock` it shows has
  `TextDecorations` Underline (8.3.1). The repository link that A1's step 9 frames is also read in its
  picture, against `a1a`, where it is not focused (`AssertFramedLink`, by `LinkFrame` in
  `VisualCommit.Testing`): the text's pixels unchanged but for the underline's rows, the underline shown
  across the text (in every column clear of the letters at least half a pixel of the link's colour over the
  background, less only where a piece of the line ends: at the text's first and last columns and in one column
  alone beside a letter that crosses the line, which Avalonia's underline skips), a whole frame in the theme's
  frame colour (Fluent's `SystemControlFocusVisualPrimaryBrush`, part K's conventions) on four sides outside
  the text, and the background between the frame and the text's ink. `TextDocumentText` is read as a
  `CodeTextEditor`: its document's text, its options (`IsReadOnly`, `WordWrap`, `Options.AcceptsTab`), its
  scroll offset (`CodeTextEditor.ScrollOffset`) against its extent and viewport, and which document lines its
  text view shows whole. "Shown" is `IsEffectivelyVisible` with a laid-out size. Places are window coordinates
  at scale 1, within 2, as phase 7a's and 7b's part A assert the section list's places
  (`Phase7aExpectations.A.Tolerance`).
- **The screen's form** (8.3.1). About is laid out as the Accounts section is: rows 18 apart (the stack's
  `Spacing`), each row a `Grid` `132,12,*` with its label (`settingsLabel`) in the first column and its
  value in the third, a note in `settingsNote`, a button (`VcActionButton`) 10 below its row's text; the
  head row a `Grid` `48,16,*`. At 1100×700 the card is at (120, 40), 860×620, the section's text starts at
  x 336 and a row's value at x 480 (phase 7a's `Card`, `SectionX`, `ControlsX`); at 1920×1080 the card is
  at (530, 200), 860×680, the section from x 746, a value from x 890 (`CardFull`, `SectionXFull`,
  `ControlsXFull`). Every text whole (`AssertNoClippedText`), and no text, tooltip or automation name of
  `SettingsAbout` holds `@` (D409, 8.3.5). The notices are shown as their files have them (D431, D432):
  they name third parties, and the vendors' files may hold addresses; the `@` rule is About's own texts',
  not the notices'.
- **Colours** (tokens only, 1.5; each a value the contrast round keeps, `Theme/Tokens.axaml`), each asserted as the brush read in the tree resolving to the token's colour in the active theme,
  and, for a link's text, as its ink (`TextInk.Problems`) on the background named:

  | Token | Dark | Light | Where part A reads it |
  |---|---|---|---|
  | `VcAccentBrush` | `#7C8CFF` | `#4353D8` | `AboutRepositoryLink`'s and `AboutGuideLink`'s text, at rest, on the card (A1, A2) |
  | `VcPanelBackgroundBrush` | `#1A1D24` | `#F5F6F8` | the settings card and the text dialog's card, at a point clear of text |
  | `VcTextSecondaryBrush` | `#9BA3B0` | `#5C6572` | `AboutCreator` (`secondary`), the rows' labels (`settingsLabel`), `AboutNoticesNote` (`settingsNote`) |
  | `VcTextPrimaryBrush` | `#E4E7EC` | `#1B1F27` | `TextDocumentText`'s text; the palette row's label (A6) |
  | `VcControlBackgroundBrush` | `#272C36` | `#FFFFFF` | `TextDocumentText`'s background; a `selected` `VcFlatButton` (the shown section's button, the shown part's switch button) |
  | `VcBorderBrush` | `#323845` | `#D2D6DE` | `TextDocumentText`'s 1 px border |
  | `VcSelectionBrush` | `#2A3150` | `#DDE1FA` | the palette's highlighted row (A6) |
  | `VcBackdropBrush` | `#99000000` | `#66000000` | the text dialog's own backdrop over the settings screen (A4), asserted as phase 6's L31 asserts a backdrop, at a point of the settings card clear of the text dialog's card |

- **The icon** (1.6, 1.17, 8.3.1). `AboutIcon` is an `Image` 48 × 48 whose source is
  `AppIcon.Image96Uri` (`VisualCommit-96.png`, a 96 × 96 bitmap, `icon.svg` at 96 with the owner's mark,
  Lens, D407: the tile `#4C5BE0` inside a transparent margin of one sixteenth, 3 px at 48 × 48, the line,
  the eye's outline and the pupil white), drawn with `BitmapInterpolationMode.HighQuality`, decorative:
  no automation name. As part B reads an image (open point 62): its centre pixel, inside the pupil, is
  white within 2 per channel, and its top-left pixel, in the transparent margin, is the card's
  background within 2. The owner's mark shows from part A's first run (§7 wrote no placeholder, 1.17),
  as design 8.9 item 8 now says (open point 69).
- **Routes** are those earlier checks use: the palette by `Ctrl+Shift+P` with the pointer at the
  neutral point (phase 6's L31, part L's L3); the settings screen by `Ctrl+,` (`OpenSettingsAsync
  (SettingsOpening.Key)`) or by a click on the toolbar's `SettingsButton` (`SettingsOpening.Button`),
  each opening on General with the focus on `SettingsNavGeneral`, framed (the screen gives its first
  focus to the shown section's button, phase 6's 7.1), and waiting for the screen's reads
  (`WaitForSettingsReadsAsync`); a section by a click on its button, or by Up and Down, which move the
  focus only, and Enter, which shows the focused button's section (phase 6's 7.1; 8.3.1: Down from
  Accounts reaches About). The palette's "About VisualCommit…" opens the screen on About with the focus
  on `SettingsNavAbout`, framed (8.3.3, 8.4's `AboutEntryTests`). Esc closes the screen unsaved; a dialog
  over it closes alone on Esc (D104).
- **Pictures.** Dark and 1100×700 unless a check names light (A2) or 1920×1080 (A3). The pointer rests
  at the neutral point before every picture (no part A picture keeps it): at 1100×700 it lies below the
  settings card and below the text dialog's card, on the backdrop, and outside the palette's card; at
  1920×1080 it lies inside the settings card, below About's last row, on no control (open point 71).
  Each picture passes `AssertNoClippedText`, and in each no tooltip is open. `a6a` shows the palette box's
  caret, which varies from run to run by nature (as `k10a`, `k10f` and `l3d` do); no other part A picture
  shows a caret (`TextDocumentText` draws none, 8.3.2).
- **Nothing written, nothing launched** (8.3.1: About saves nothing). Each method asserts at its end that
  `settings.json` is as the start left it (absent, or A2's bytes unchanged), and that the launcher holds
  exactly the requests its steps name (A1's one address; none elsewhere). A6, on a repository, takes its
  `ExactStateAsync()` before its first step and asserts it unchanged at its end.
- **Shown by no check** (8.3, 8.4). The macOS application menu's one item `About VisualCommit`, its
  `Command` and the absence of `About Avalonia` (`AboutEntryTests`, reading
  `NativeMenu.GetMenu(Application.Current)`; on a Mac, 8b's Mac checklist, 0.5, 8.9 item 2). The palette's
  entry on a dashboard tab and its place right after `Follow the system's theme` (`AboutEntryTests`,
  `PaletteEntriesTests`, phase 6's K10). The links disabled without a launcher, a launcher that throws
  (`Opening the repository's page failed.`, `Opening the user guide failed.`), a text that cannot be read
  (`The text {name} could not be read.`) and a failed copy (`Copying the text to the clipboard failed.`)
  (`AboutSettingsViewModelTests`, `TextDocumentDialogViewModelTests`). The texts read off the caller's
  thread, a second press while they are read opening nothing more, and a screen closed during the read
  showing no dialog (`AboutSettingsViewModelTests`'
  `The_texts_are_read_off_the_callers_thread_and_a_second_press_meanwhile_opens_nothing_more` and
  `A_screen_closed_while_the_texts_are_read_shows_no_dialog`). `DocumentTextView`'s keys but End, in
  the headless `DocumentTextViewTests` alone (no picture and no real-window step shows them): Down,
  PageDown and Home, and Home and End with the platform's command key
  (`Down_scrolls_a_line_and_PageDown_the_view_less_a_line`,
  `End_shows_the_last_line_and_Home_the_first`); Tab leaving the view (`Tab_leaves_the_text`); a move
  up after End letting the end go, though the lines it brings in wrap
  (`A_wheel_up_after_End_leaves_the_end_though_the_lines_it_brings_in_wrap`); Enter,
  with or without modifiers, leaving the view where it is, a plain Enter going on unhandled
  (`Enter_with_or_without_modifiers_leaves_the_view_where_it_is_and_plain_Enter_goes_on_unhandled`);
  typed text and every key that would move, extend or use the hidden caret taken and doing nothing
  (`Keys_that_would_move_extend_or_use_the_hidden_caret_or_type_do_nothing`); cut, paste, undo and redo
  changing nothing (`Cut_paste_undo_and_redo_change_nothing_and_leave_the_view_where_it_is`); the
  platform's select-all and copy keys
  (`The_select_all_key_selects_the_whole_text_and_leaves_the_view_where_it_is`,
  `The_copy_key_copies_a_selection_and_nothing_without_one`); another editor still taking its own keys
  (`Another_editor_still_takes_its_keys_line_breaks_typing_deleting_and_moving_its_caret`); and its
  Document peer's value (`The_peer_is_a_document_whose_value_is_the_text_and_whose_name_is_the_title`).
  A held key is shown only as three headless key downs, and no test shows a Mac's Cmd keys: the
  headless platform's command key is Ctrl on every system, and the reading for a real Mac rests on
  Avalonia 12.1.3's and AvaloniaEdit 12.0.0's code. Left as they are by the lead (2026-11-21): PageUp
  and PageDown with Ctrl, Alt or Meta and no Shift, which Avalonia's scroll viewer takes and pages by a
  whole viewport, and Home and End clearing a selection made with the mouse. A plain Enter in the
  license's text closing the dialog as Close does, the focus back on `Show license…` with its frame,
  and Enter with a modifier doing nothing (`AboutSectionTests`'
  `Enter_in_the_licenses_text_closes_the_dialog_as_Close_does_and_gives_the_focus_back`);
  a held Enter on `Show license…` then opens and closes the dialog in turn, as in any dialog with a
  default button that a button opens by Enter (the lead, 2026-11-21), which no test shows. The
  notices' e-mail addresses, only those their copyright lines carry, each inside a fenced block
  (`ThirdPartyNoticesTests.The_notices_files_only_addresses_are_its_copyright_lines`; open point 70).
  The guide link pressed (part G's G3, 11.5). The sweep's names over About (part U, §9). A link's
  underline on hover (open point 63).
- **The lagged list** (8.7, 0.4): part A runs in 8a's project, which is on the list, at wave 3's close
  and at the merges of §9 and §10 under `VISUALCOMMIT_WATCHER_LAG_MS=1500`; the list gains nothing.
- **CI** (8.8): part A runs in CI's six jobs; the macOS and Linux jobs' pictures are read under the
  report's "Other platforms". A5's bound of 1 s stays 8.5's and is asserted wherever the check runs,
  CI's six jobs among them, and the check writes the time it measured to its output; if the whole
  default run or one of CI's jobs fails it, the lead rules then, with the measured times, and no bound
  is loosened ahead of that (open point 60).
- **Time** (8.7): each method under about 40 s alone (`bash scripts/time-scripted-check.sh "<method>"
  8a`); part A about 3 minutes alone; in the real window about 30 s of launch 3.

#### Test methods and app starts (part A)

Five methods, five starts. Method 1 is the twin of the real window's A1 and A4 in launch 3 and takes
their steps in the same order: A4 runs after A1's first Tab, as the launch's A4 follows A1's picture
(12.3.4), and A1's walk goes on after it (open point 57). Method 3 (A3) is the twin of A1's second
capture in launch 3, at 1920×1080, where it fits.

| # | Test method | Checks | Start and what is set before it | Window, theme | Pictures |
|---|---|---|---|---|---|
| 1 | `Check_A1_A4_about_dark_and_license` | A1, A4 | one empty tab | 1100×700, dark | `a1a`, `a4a`, `a1b` |
| 2 | `Check_A2_about_light` | A2 | one empty tab; the theme Light written before the start (`StartEmptyAsync(theme: AppTheme.Light)`) | 1100×700, light | `a2a` |
| 3 | `Check_A3_about_1920` | A3 | one empty tab | 1920×1080, dark | `a3a` |
| 4 | `Check_A5_notices` | A5 | one empty tab | 1100×700, dark | `a5a`, `a5b`, `a5c` |
| 5 | `Check_A6_palette_entry_on_a_repository` | A6 | one tab on a fresh "graph" (`Scenarios.GraphAsync()`) | 1100×700, dark | `a6a` |

#### Steps and expected results (part A)

A step numbered in a method runs on from that method's last step in an earlier check.

**A1. About, dark, from the palette** (R: steps 1 to 3 by real keys, launch 3, with a second capture at
1920×1080 where it fits, whose twin is A3's `a3a-about-1920`; D398, D409, D417, D431; design 1.6, 1.8,
1.13, 8.3.1, 8.3.3, 8.5, 12.3.2, 12.3.4). Method 1.

Steps, method 1:
1. Start; wait until ready, the welcome page shown. Rest the pointer at the neutral point.
2. Press `Ctrl+Shift+P`; wait until the palette is open and `CommandPaletteBox` has the focus. Type
   `about`; wait until the list holds one row.
3. Press Enter; wait until the palette has closed, the settings screen shows (`SettingsDialog`) and its
   reads have ended. Screenshot (`a1a-about-dark`).

Steps, method 1, after A4's step 7:

8. Press Tab; wait until `AboutShowNoticesButton` has the focus.
9. Press Tab; wait until `AboutRepositoryLink` has the focus. Screenshot (`a1b-about-link-focus`).
10. Press Enter; wait until the launcher holds one request.
11. Press Tab; wait until `AboutGuideLink` has the focus.
12. Press Esc; wait until the settings screen has closed.

Expected:
- After step 2: `CommandPaletteBox` holds `about`; the list holds exactly one row, `CommandPaletteItem`
  named `About VisualCommit…`, highlighted (selected), enabled; its `CommandPaletteItemDetail` empty (no
  detail), its `CommandPaletteItemKey` not shown and its `AcceleratorKey` empty (no key); its label not
  `danger`; `CommandPaletteEmpty` not shown (8.3.3: listed on every kind of tab, enabled, no key, no
  detail). The launcher has no request.
- After step 3: the palette closed. The settings screen on the dialog layer over the welcome page, its
  card at (120, 40), 860×620, `SettingsTitle` `Settings`. `SettingsNav` holds six buttons, in order
  `General`, `Git`, `Tools`, `Keyboard shortcuts`, `Accounts`, `About` (`SettingsNavGeneral`,
  `SettingsNavGit`, `SettingsNavTools`, `SettingsNavShortcuts`, `SettingsNavAccounts`, `SettingsNavAbout`),
  each named by its text, each 176 × 30 and 2 below the one above it; `SettingsNavAbout` at (141, 255)
  (8.5; within 2, open point 56), exactly 32 below `SettingsNavAccounts` with the same left, with the
  class `selected` (its background `#272C36` at a point clear of its text) and no other button selected,
  and with the keyboard focus, framed. The section `SettingsAbout` shows, no other section; top to
  bottom, rows 18 apart:
  - the head: `AboutIcon` (the conventions' "The icon") at the section's left; 16 to its right
    `AboutName` `VisualCommit` at font size 20, `SemiBold`, over `AboutCreator` `Created by Rahim Khajei`
    (class `secondary`, `#9BA3B0`);
  - `Version`: `AboutVersion` `0.1.0 (1a2b3c4)`, its automation name the same text;
  - `Copyright`: `AboutCopyright` `Copyright (c) 2026 Rahim Khajei`;
  - `License`: `AboutLicense` `MIT License`; 10 below it `AboutShowLicenseButton` `Show license…`
    (`VcActionButton`), enabled;
  - `Notices`: `AboutNoticesNote` `VisualCommit is built on open-source components, each under its own
    license.` (`settingsNote`, `#9BA3B0`); 10 below it `AboutShowNoticesButton` `Show third-party notices…`
    (`VcActionButton`), enabled;
  - `Source code`: `AboutRepositoryLink` `github.com/RahimPasha/VisualCommit`, its tooltip `Opens the
    repository's page in your browser.`;
  - `User guide`: `AboutGuideLink` `Open the user guide`, its tooltip `Opens the user guide in your
    browser.`.

  Each label (`settingsLabel`, `#9BA3B0`) at x 336 and each value at x 480. The two links enabled, not
  underlined, their text `#7C8CFF` (`VcAccentBrush`), ink `#7C8CFF` on the card's `#1A1D24`. Each button
  and link named by its text (8.3.1). `SettingsSection` (the section's scroll viewer) shows no scroll bar:
  its extent is no taller than its viewport (8.3.1: no scrolling at 1100×700). `CancelButton` `Cancel`
  and `ConfirmButton` `Save` at the card's bottom. Nothing clipped; no `@` in the section. The launcher has
  no request.
- After step 8: `AboutShowNoticesButton` focused, framed; no dialog; the launcher has no request.
- After step 9 (`a1b`): `AboutRepositoryLink` focused, framed, its text underlined (8.3.1: underlined
  while focused; the pointer at the neutral point, so not by hover); `AboutGuideLink` not underlined; no
  tooltip open; the launcher has no request. The check reads the frame and the underline in `a1b` too,
  against `a1a` (the conventions' "Where things are read").
- After step 10: the launcher's `Requests` holds exactly one request, an `OpenUrl` of
  `https://github.com/RahimPasha/VisualCommit` (`AppLinks.Repository`, 1.7), and nothing else; the
  screen still open on About; `AboutRepositoryLink` still focused; the log has no `Opening the
  repository's page failed.`.
- After step 11: `AboutGuideLink` focused, framed, underlined; `AboutRepositoryLink` no longer
  underlined; the launcher still holds the one request (Tab opened nothing).
- After step 12: no dialog; the launcher still holds the one request; no `settings.json` in the data
  folder (8.3.1: About saves nothing).

**A2. About, light** (not R; D409, D431; design 1.5, 8.3.1, 8.5). Method 2.

Steps:
1. Start, light; wait until ready. Read `settings.json`'s bytes.
2. Click the toolbar's `SettingsButton`; wait until the screen shows and its reads have ended.
3. Click `SettingsNavAbout`; wait until `SettingsAbout` shows. Rest the pointer at the neutral point.
   Screenshot (`a2a-about-light`).
4. Press Esc; wait until the screen has closed.

Expected:
- After step 2: the screen on General, `SettingsNavGeneral` selected; the window's
  `ActualThemeVariant` Light.
- After step 3: `SettingsNavAbout` selected (its background `#FFFFFF`, `VcControlBackgroundBrush` light),
  no other button selected; About as in A1 after step 3, A1's texts word for word, places and order, in
  light: `AboutCreator`, the labels and `AboutNoticesNote` `#5C6572`; the links' text `#4353D8`
  (`VcAccentBrush` light, 8.5), not underlined, ink `#4353D8` on the card's `#F5F6F8`; the icon's centre
  white and its top-left pixel `#F5F6F8`, each within 2. No scroll bar; nothing clipped; no `@`.
- After step 4: no dialog; `settings.json` holds the bytes step 1 read; the launcher has no request.

**A3. About at 1920×1080** (not R; its picture is the scripted twin of A1's real-window capture at
1920×1080 where it fits, launch 3; D409; design 8.3.1, 8.5, 12.3.4). Method 3.

Steps:
1. Start at 1920×1080; wait until ready.
2. Press `Ctrl+,`; wait until the screen shows, its reads have ended and `SettingsNavGeneral` has the
   focus.
3. Press Down five times, each waited on by the focus moving to the next button: `SettingsNavGit`,
   `SettingsNavTools`, `SettingsNavShortcuts`, `SettingsNavAccounts`, `SettingsNavAbout`.
4. Press Enter; wait until `SettingsAbout` shows. Screenshot (`a3a-about-1920`).
5. Press Esc; wait until the screen has closed.

Expected:
- After step 2: the card at (530, 200), 860×680; the screen on General.
- After step 3: the focus on `SettingsNavAbout`, framed; the shown section still General (Down moves the
  focus only).
- After step 4: About shows; `SettingsNavAbout` at (551, 415) (8.5; within 2, open point 56), exactly 32
  below `SettingsNavAccounts` with the same left, `selected`, still focused and framed; the six buttons
  as in A1; the section's rows, texts, colours and order as A1's after step 3, the labels at x 746 and
  the values at x 890; no scroll bar; nothing clipped; no `@`.
- After step 5: no dialog; no `settings.json`; the launcher has no request.

**A4. The license** (R: Tab, Enter and Esc, launch 3; "Copy all" scripted only; D432, ruling 58; design
8.3.2, 8.5, 12.3.2, 12.3.4). Method 1, after A1's step 3.

Steps:

4. Press Tab; wait until `AboutShowLicenseButton` has the focus.
5. Press Enter; wait until the text dialog shows and the focus is in `TextDocumentText`. Screenshot
   (`a4a-license`).
6. Click `TextDocumentCopyButton`; wait until the clipboard holds a text. Rest the pointer at the neutral
   point.
7. Press Esc; wait until the text dialog has closed and `AboutShowLicenseButton` has the focus.

Expected:
- After step 4: `AboutShowLicenseButton` focused, framed (the first Tab from `SettingsNavAbout`, 8.3.1);
  no dialog; the launcher has no request.
- After step 5: the text dialog stacked over the settings screen, which stays open on About under the
  dialog's own backdrop (`#99000000`; D104, D432). Its card (`dialogCard document`) 760 × 600 at (170,
  50) (open point 58), on `#1A1D24`. Top to bottom: `DialogTitle` `MIT License` (`dialogTitle`: font
  size 16, `SemiBold`); no `TextDocumentSwitch` (one part); `TextDocumentText`, 12 below the title
  (`TextBelowTitleAlone`, within 0.5; open point 59); then, on one line 20 below the text,
  `TextDocumentCopyButton` `Copy all` at the card's content's left and `ConfirmButton` `Close`
  (`VcPrimaryButton`) at its right. `TextDocumentText`: read-only, word-wrapped, `Options.AcceptsTab`
  false (ruling 52), `VcCodeFontFamily` at 11.5; its text `#E4E7EC` on `#272C36` inside a 1 px border
  `#323845`; its document's text equals `LICENSE` (`\n` line ends): the file's 21 lines, which the
  document holds as lines 1 to 21, with the empty line 22 that AvaloniaEdit counts after the final line
  end (`Document.LineCount` 22, as open point 61 says of the notices); all in view: the view shows line
  1, `MIT License`, line 21 and the empty line 22 whole, and its extent is no taller than its viewport
  (8.5); no caret drawn (8.3.2; open point 66); the keyboard focus is in it (its text area). Its
  automation peer is a Document named `MIT License`. Nothing clipped. The launcher has no request; the
  clipboard is empty.
- After step 6: the clipboard's `Text` equals `LICENSE` with `\n` line ends, whole (8.3.2: the shown text
  whole), and `Texts` holds that one text; the dialog still open; the log has no `Copying the text to the
  clipboard failed.`.
- After step 7: the text dialog closed (Esc closes it alone, D104); the settings screen still open on
  About; `AboutShowLicenseButton` has the keyboard focus (8.3.2: Esc gives it back to the opening button),
  framed (open point 66); the clipboard unchanged; the launcher has no request.

**A5. The third-party notices** (not R; D431, D432; design 8.3.2, 8.3.4, 8.5, 8.9 item 3, 13.4 item 12).
Method 4.

Steps:
1. Start; wait until ready.
2. Press `Ctrl+,`; wait until the screen shows and its reads have ended. Click `SettingsNavAbout`; wait
   until `SettingsAbout` shows.
3. Click `AboutShowNoticesButton`, starting a stopwatch at the click; wait until the text dialog shows
   with its title, its five switch buttons and `TextDocumentText` laid out with its first line in view,
   and stop the stopwatch. Screenshot (`a5a-notices-top`).
4. Press End; wait until `TextDocumentText`'s vertical scroll offset equals its extent less its
   viewport, within 1 (a timeout names the offset, the extent and the viewport). Screenshot
   (`a5b-notices-end`).
5. Click `TextDocumentPartAvalonia`; wait until `TextDocumentText` holds Avalonia's file and is laid
   out. Screenshot (`a5c-notices-avalonia`).
6. Click `ConfirmButton` (`Close`) in the text dialog; wait until it has closed.
7. Press Esc; wait until the screen has closed.

Expected:
- After step 3: the stopwatch reads at most 1 s (8.5's bound, asserted wherever the check runs; open
  point 60); the check writes the time it measured to its output, and the time goes into the report's
  Notes. `DialogTitle` `Third-party notices`. 12 below the title, `TextDocumentSwitch` holds five
  `VcFlatButton`s 28 high, 4 apart, in one row (their tops equal), in order: `TextDocumentPartMain`
  `Components and licenses`, `TextDocumentPartAvalonia` `Avalonia`,
  `TextDocumentPartCommunityToolkitMvvm` `.NET Community Toolkit`, `TextDocumentPartOnigwrap` `Onigwrap`,
  `TextDocumentPartSkiaSharp` `SkiaSharp and HarfBuzzSharp` (8.3.2, 8.3.5: `VendorNotices()` in name order);
  the first `selected` (its background `#272C36`), the other four not. 8 below the switch,
  `TextDocumentText`, as in A4 but its document's text equals `THIRD-PARTY-NOTICES.md` (`\n` line ends),
  scrolled to its top (scroll offset 0), the view's first line the file's first line; the keyboard focus
  is in it (its text area; 8.3.2: it takes the focus at opening). `Copy all` and `Close` as in A4.
  Nothing clipped. The launcher has no request.
- After step 4: `TextDocumentText` scrolled to its end: its vertical scroll offset is its extent less its
  viewport, within 1; the document's last line (the empty line after the file's final line end, open
  point 61) is the view's last visual line, shown whole, and the file's last line that is not empty shows
  whole in the view, with below it only the empty lines that follow it to the document's end (8.3.2: End
  shows the true last line; open points 60 and 61); the file's first line is out of view; the switch as
  after step 3.
- After step 5: `TextDocumentPartAvalonia` `selected`, `TextDocumentPartMain` not; the title unchanged;
  `TextDocumentText`'s document's text equals `notices/Avalonia-NOTICE.md` word for word (`\n` line ends),
  shown from its top: scroll offset 0, the view's first line the file's first line (8.3.2: a switch shows
  the new text from its top).
- After step 6: the text dialog closed; the settings screen still open on About; `AboutShowNoticesButton`
  has the keyboard focus (8.3.2, 8.5; whether framed is not asserted); the clipboard is empty; the
  launcher has no request.
- After step 7: no dialog; no `settings.json`.

Inspected (`a5a` to `a5c`): the switch on one line; the main file's first lines, then its last lines,
then Avalonia's file from its top, each in the code font, wrapped within the view, with no caret.

**A6. "About VisualCommit…" on a repository tab** (not R; D417, ruling 54; design 1.8, 8.3.3, 8.5).
Method 5.

Steps:
1. Open the tab on the fresh "graph"; wait until ready. Take `ExactStateAsync()`. Rest the pointer at the
   neutral point.
2. Press `Ctrl+Shift+P`; wait until the palette is open and `CommandPaletteBox` has the focus. Type
   `about`; wait until the list holds one row. Screenshot (`a6a-palette-about`).
3. Press Enter; wait until the palette has closed, the settings screen shows and its reads have ended.
4. Press Esc; wait until the screen has closed. Take `ExactStateAsync()` again.

Expected:
- After step 2: as A1 after step 2, on a repository tab: one row, `About VisualCommit…`, highlighted, its
  background `#2A3150` (`VcSelectionBrush`) at a point of the row clear of text, its label `#E4E7EC`
  (`VcTextPrimaryBrush`, not `danger`), enabled, no detail, no key; the card 84 high (phase 6's 5.3: 2 +
  16 + 32 + 6 + 28 for one row). The launcher has no request.
- After step 3: the screen on About, `SettingsNavAbout` selected, focused and framed, the section's texts
  as A1's (8.4's `AboutEntryTests`: the command opens About with the focus on `SettingsNavAbout`).
- After step 4: no dialog; `ExactStateAsync()` unchanged; no `settings.json`; the launcher has no
  request.

#### Texts these checks rely on (part A)

About's texts (8.3.5, `OperationTexts.AboutTexts`), word for word: `Section` `About`; `CreatedBy` `Created
by {creator}` (`Created by Rahim Khajei`); the labels `Version`, `Copyright`, `License`, `Notices`, `Source
code`, `User guide`; `MitLicense` `MIT License`; `ShowLicense` `Show license…`; `NoticesNote` `VisualCommit
is built on open-source components, each under its own license.`; `ShowNotices` `Show third-party
notices…`; `RepositoryTip` `Opens the repository's page in your browser.`; `OpenUserGuide` `Open the user
guide`; `GuideTip` `Opens the user guide in your browser.`; `LicenseTitle` `MIT License`; `NoticesTitle`
`Third-party notices`; `MainNotices` `Components and licenses`; `NoticeFileLabel` `Avalonia`, `.NET
Community Toolkit`, `Onigwrap`, `SkiaSharp and HarfBuzzSharp` (else the file's name, which no check
shows); `CopyAll` `Copy all`; `Close` `Close`; `PaletteCommand` `About VisualCommit…`; `MenuItem` `About
VisualCommit` (no check shows it). `…` is U+2026. No text holds an e-mail address (8.3.5).

The identity (1.6, 1.15, `TestIdentity.Pinned`): `VisualCommit`, `0.1.0 (1a2b3c4)`, `Copyright (c) 2026
Rahim Khajei`. The repository's link shows the address's host and path, `github.com/RahimPasha/VisualCommit`
(8.3.1). The addresses (1.7): `https://github.com/RahimPasha/VisualCommit` (`AppLinks.Repository`), which
A1 opens; `https://rahimpasha.github.io/VisualCommit/` (`AppLinks.Guide(GuidePage.Start)`), which no part A
step opens (part G's G3). The files (8.2, 1.13): `LICENSE`, `THIRD-PARTY-NOTICES.md`,
`notices/Avalonia-NOTICE.md`, `notices/CommunityToolkit.Mvvm-ThirdPartyNotices.txt`,
`notices/Onigwrap-THIRD-PARTY-NOTICES.txt`, `notices/SkiaSharp-THIRD-PARTY-NOTICES.txt`.

The log lines (8.3.1, 8.3.2), which no check shows; A1 and A4 assert the absence of the one their step
could cause: the Error `The text {name} could not be read.`; the Warnings `Opening the repository's page
failed.`, `Opening the user guide failed.`, `Copying the text to the clipboard failed.`.

Today's texts the steps pass through: `New tab`; the settings screen's `Settings`, `General`, `Git`,
`Tools`, `Keyboard shortcuts`, `Accounts`, `Cancel`, `Save` (`OperationTexts.SettingsTexts`,
`HostingTexts.AccountsSection`).

#### The real window (part A)

Part A's steps are in launch 3, `Check_A_and_B_about_and_icon` (12.3.4; `Phase8aRealWindowPass.AB.cs`),
after part B's B1 (a) to (c) and before its B2: a data folder D of its own whose session holds one empty
tab, written before the start, and no `settings.json`, as its twins' (methods 1 and 3; D442); sized
1100×700 (200 % on the laptop); dark. Two captures, `a1a-about-dark` and `a4a-license`, each compared
with its scripted twin by name, at most 3 % (D33, D58), and, where 1920×1080 fits, A1's second capture
`a3a-about-1920`, compared with A3's picture; the scripted twins must exist on the machine. No step
presses, clicks or sends Enter to `AboutRepositoryLink`, `AboutGuideLink` or `TextDocumentCopyButton`,
nor sends F1 (12.3.2). Every wait is on a named condition
within the pass's `StepTimeout` (12.3.1). In the launch's order:

3. `Check_A_and_B_about_and_icon` (part A's twins: method 1 for A1 and A4; method 3, A3's, for A1's
   capture at 1920×1080).
   - **Before the first key.** B1 presses nothing, so A1's `Ctrl+Shift+P` is the launch's first input, a
     key: the method first asserts `ForegroundIsThis`, as launches 5 and 6 do (12.3.3 reads "launches 3,
     5 and 6"). If it does not hold, one real click on the window's title bar (after B1 (a) and (b) and
     before B1 (c)'s capture, so that the dark title bar's picture shows the active caption as the light
     one does), away from its left end (where the icon opens the system menu) and from the caption
     buttons, then `ForegroundIsThis` asserted again within 5 s, else the method fails before any key
     (12.3.5's second ruling, for the main window too). No click at the neutral point. run.txt says
     whether the click was needed (open point 72).
   - **A1.** The pointer at the neutral point; a real `Ctrl+Shift+P`; a wait until `CommandPaletteBox` is
     UI Automation's focused element; `about` typed on the real keyboard; a wait until
     `CommandPaletteList` holds one `CommandPaletteItem`; the selected row's name asserted to be
     `About VisualCommit…` before a real Enter (12.3.2; else the method fails before the key); a wait
     until `AboutVersion` is shown (`ShownElements("AboutVersion")` holds one: a text only About shows,
     as `RealApp.ShownSettingsSection` tells a section by such a text; the section's panel
     `SettingsAbout` is a plain `StackPanel`, as `SettingsAccounts` is, and so not a UI Automation
     control element, phase 3's design, section 0) and `SettingsNavAbout` is UI Automation's focused
     element. `AboutVersion`'s automation name equals `RealApp.BuiltVersionDisplay()`
     (`AppVersionInfo.Parse` of the built `VisualCommit.dll`'s `ProductVersion`; ruling 59, 12.2) and
     ends with ` (`, seven hexadecimal digits and `)`; if the pass's Release build carries no commit,
     the launch fails saying so, and the lead rules then. run.txt names both the `ProductVersion` and
     the name (open point 65). The pointer at the neutral point; capture `a1a-about-dark`, compared with
     the scripted twin, which shows `0.1.0 (1a2b3c4)`, seven characters apart (1.6).
     - **A1 at 1920×1080** (twin: A3's picture, method 3; 12.3.4: "at 1920×1080 too when
       `app.Fits(1920, 1080)`"). When `app.Fits(1920, 1080)`: the window sized 1920×1080; a wait until
       `SettingsNavAbout`'s place in the client area at scale 1
       (`app.BoundsOf(app.Find("SettingsNavAbout"))`, UI Automation's bounds relative to the client area
       divided by `Scaling`) is `Phase8aExpectations.A`'s place at 1920×1080, (551, 415) within 2 (8.5's
       A3; open point 56); the settings card itself is no UI Automation element (a plain `Border` with
       only an `x:Name`, `SettingsCard`). The pointer at the neutral point; capture `a3a-about-1920`,
       compared with A3's picture; then the window sized 1100×700 again and a wait until
       `SettingsNavAbout`'s place is its 1100×700 place, (141, 255) within 2 (8.5's A1; open point 64). Otherwise run.txt says, in phase 0's form, `A1 (1920x1080): not run. A
       1920x1080 window does not fit the {w}x{h} work area at {scaling} scaling.`, and the report's A1
       says "Not run" for its capture at 1920×1080 with that reason (plan.md's Visual test gate, step 4).
   - **A4.** A real Tab; `WaitForFocusedElement("AboutShowLicenseButton")`, whose failure ends the method
     before any further key; a real Enter; a wait until `DialogTitle` reads `MIT License` and the focus
     is in `TextDocumentText` by part K's text's wait: UI Automation's focused element is
     `TextDocumentText`, or lies inside that element's bounding rectangle and is no button
     (AvaloniaEdit's `TextArea`, which takes the focus, has no automation id of its own, so
     `WaitForFocusedElement("TextDocumentText")` cannot be used), with the helper §12 writes for part K's
     launches 11 and 12; run.txt says which of the two held. The pointer at the neutral point; capture
     `a4a-license`, compared with the scripted twin. A real Esc; a wait until no `TextDocumentText` is in
     the window and `AboutShowLicenseButton` is UI Automation's focused element again, `AboutVersion`
     still shown (Esc closed the dialog alone). "Copy all" is never pressed.
   - **The screen closed.** A real Esc; a wait until no `SettingsDialog` is in the window, the named
     condition B2 waits on before its real click on `ThemeSwitch` (part B's B2).
   - B2 follows (part B); the launch ends closed by its window, exit code 0.

Unverified until §12's first runs and D246's (8.9 item 7, 12.9): that `ProductVersion` carries
`+<commit>`, so that `BuiltVersionDisplay()` holds the short commit (else it reads the assembly's
attribute with `System.Reflection.Metadata`), and that the pass's Release build carries a commit at
all (else launch 3 fails saying so and the lead rules then, open point 65); what UI Automation reports
as focused while the `TextArea` in `TextDocumentText` has the focus (the text's wait above, as part
K's; open point 66).

### Part U: screen readers: the graph's row, the names and the sweep

Part U covers §9 (D411, D435 as D450 amends D445, D49 as D435 amends it; design 9, 1.12) and the
route D474 gave the graph's row and what takes no focus (design 15; ruling 117): the commit graph as
a UI Automation List whose one child, the ListItem `GraphSelectedRow`, is the exposed row (the focus
row while several are selected; with none selected the row the first Down selects, exposed not
selected, D481), named by its subject, author, date and refs, its short SHA its help text; while a
row is exposed and the keyboard focus is in the graph, the focus rests on that list item, one of the
graph's two row cursors, and each move gives the focus to the other cursor, keyed to the new row
(U1); a name on every interactive control, proven by the sweep `AutomationSweep` over 14 states of
the app (U2); the fixed names of 1.12's table, read with every tooltip, help text and key as they
were (U3); and what takes no focus, announced on Windows 10 1709 and later by a UI Automation
notification from the app's own provider: the status bar's start and result of what the user
started, a selected row that changes while the focus is not in the graph, the command palette's
highlighted entry, with a disabled entry's reason, and its "No matches", the first-run screen's
title and body (since D490 only where the keyboard focus does not carry a showing) and its error
line, the single-instance notice's status (U4). Since 2026-12-01 it also covers two repairs of that
route: a focus event's route to the window, mended for every control before each focus event (D485;
design 13.1's ruling 122), which launch 13 holds at the resolver's close; and, until 2026-12-06, the
first-run screen's title and body at a start, said again until a raise of each was delivered to a
client and released when a window that started behind another came to the front (D486, D487, D488;
design 15.8 to 15.10), which the cold listener's four first-run facts of then held. Since 2026-12-06
(D490; design 15.13) a first-run start is told by the focus instead: in a window in which nothing
has had the keyboard focus, the screen's first button takes it as the screen first shows once the
window is in front, without the keyboard's frame (D492, designed on 2026-12-06 and merged on
2026-12-07, design 15.14: on Windows a window that starts behind another gives no focus and says
nothing until a read of the foreground finds it in front); the screen is a group named by its
message, with no help text; a showing whose focus lies inside the screen announces nothing; D486's
and D488's rules are retired and D487's release stays; the cold listener's three first-run facts
hold it. Checks U1 to U4, with design 9.5's six pictures and none more. Its R steps: U1's rows, U3's
names and the resolver's close on a stopped merge in launch 13 (12.3.4), one launch, no capture;
U1's rows and U4's announcements in the cold listener, `Phase8aColdListener`, eleven launches
(twelve from D486 to D490), no capture (design 15.4, 15.8.6, 15.9.4, 15.10.6, 15.13.4, 15.14.4). The
Narrator walk-through, 21 steps and step 21a by the owner, is this part's check by hand (9.3.9;
D411, D450, D474).

#### Conventions of part U

- **Code** (9.2, 1.12, 1.15): `Phase8aChecks.U.cs` (`Phase8aChecksU : Phase8aChecks`);
  `Phase8aExpectations.U.cs` (`Phase8aExpectations.U`: the names and hints below word for word, U1's
  rows, the names of 1.12's table and today's tooltips, help texts and keys they keep, the picture
  names, the scenarios' extra state (open point 79), and for §12 launch 13's facts: its scenario and
  session, the untracked file's name and content, the three rows' names and hints, the names it reads,
  the 5 s it waits for each event; 9.5's last paragraph; since D474 also the announcements' activity
  ids and processings, the palette's words and moves and the speech variable, design 15.4.2);
  `Phase8aExpectationTests.U.cs` (the names equal `AutomationNames`' constants and formats; the
  words equal `GraphRowSpeech`'s constants; every picture name matches 0.3's pattern and is used
  once; since D474 the announcements' constants equal the app's); `AccessibleNameSweepTests.cs`
  (8a's project,
  ruling 37; 14 facts, 9.3.8: 13 start the app once each, and state 14 shows §4's notice window
  alone); `ShellDriver.Phase8a.Uia.cs` (`GraphRowPeer()`, the window's peer made once,
  `RecordNameChanges(AutomationPeer)`; 1.15); since D474 `ShellDriver.Phase8a.RowFocus.cs`
  (`RecordFocusEvents()`, `RecordSpeech()`, `GraphFocusNow()`, `WaitForGraphFocusAsync`; design
  15.1.6); `AutomationSweep` (Testing: `FindProblems`, `AssertNamed`, `AutomationProblem`; 1.12).
  The App.Tests classes of 9.4 (`GraphRowSpeechTests`, `CommitGraphControlAutomationTests`,
  `AutomationSweepTests`, `StatusBarTests.The_operation_text_is_a_polite_live_region`), since D474
  those of design 15.2.10 and 15.3.6 (`RuledSpeechBackendTests` among them, 29 facts since D490, 62
  from D488 to D490), since D485 `ResolverFocusReturnTests` (14 facts) and `AutomationRouteTests`
  (5), with their model of a client and of the bridge's walk (`ClientModel.cs`), and since D490
  `GitSetupStartFocusTests` (41 tests since D492, 27 from D490; its reader of the window's front
  `FakeWindowFront`, Testing's) and `GitSetupControlViewTests` (1) in 8a's project, are not checks;
  "What proves each Delivers item" names them. §12's method is in
  `Phase8aRealWindowPass.U.cs`, recording with the cold listener's `RealApp.ColdListener`; the cold
  listener is `Phase8aColdListener` with `ColdHearing`, whose rules `ColdListenerRuleTests` holds
  (103 tests since D492, 92 from D490, 96 before; no window), and `RealApp.Front.cs`, which decides
  by Win32 alone who has the front at a first-run start and, at the start kept behind, waits for the
  app's wait's line before the click (design 15.4, 15.9.4, 15.14.4).
- **Scenarios and sessions.** "ops" (`Scenarios.OperationsAsync()`, phase 3's G0; its SHAs pinned by
  `ScenarioTests`, phase 3's report): commits by Test Author on 2026-01-01, HEAD on a clean `main`;
  with a working change the graph's display rows are 0 the working-changes row, 1 the stash
  `stash@{0}` "On main: Experiment" (12:07, `0e95aca`), 2 "Conflicting change" `feature/conflict`
  (12:06, `078ef05`), 3 "Fast-forward me" `feature/ff` (12:05, `d93814d`), 4 "Main work" `main` ✓,
  `origin/main`, `v1.1` (12:04, `88d6b91`), 5 "Alpha two" `feature/alpha`, `origin/feature/alpha`
  (12:03, `ce5ea6a`), 6 "Alpha one" (12:02, `dff8fbf`), 7 "Add core" `v1.0` (12:01, `8beca34`), 8
  "Initial commit" (12:00, `4ef1f7c`). Its left panel: Local branches with the closed folder `feature`
  (`alpha`, `conflict`, `ff`) and `main`; Remotes with `origin` open, its closed folder `feature`
  (`alpha`) and `main`; Tags `v1.0`, `v1.1`; Stashes `On main: Experiment`. Method 1 changes README.md
  in the copy's work tree before the start; method 3 also changes `src/core.txt` and stages it
  (`git add`), and writes the untracked `u-untracked.txt` (the contents `Phase8aExpectations.U`'s; open
  point 79). The stopped merge (`Scenarios.ConflictsStoppedAsync(ConflictsStop.Merge)`, phase 4's GC-M):
  `git merge feature/theirs` stopped on `main` with `notes.txt` both modified; the banner above the
  column headers; display row 0 the working-changes row "Working changes · 1 conflict", display row 1
  "Ours edits" `main` ✓ (12:09, `da31c97`), display row 2 "Kinds edits" `feature/kinds` (12:08,
  `3a9de3e`), then GC0's other rows. Method 2 writes `u-untracked.txt` into its work tree before the
  start, as launch 13 does (12.3.4), so that the two hold the same session. Every start is 8a's
  `OpenAsync` (one tab, dark, 1100×700, the machine's search for git; 1.17), on a fresh copy and a fresh
  data folder. Dates are UTC in both harnesses (`DateDisplay.TimeZoneVariable`, which `GitIsolation`
  and `RealApp` set to `UTC`), so the names hold 9.3.5's dates.
- **What stands for a screen reader.** The headless run has no UI Automation client and no Windows
  bridge. `RecordFocusEvents()` (`FocusEventRecorder`) makes the window's peer, as a client's first
  read does, and records each of its focus changes with the focused peer and that peer's id, class,
  control type, name, help text and selection read at the event: what Windows' bridge turns into UI
  Automation's focus event, making the focused element's node itself (Avalonia 12.1.3,
  `RootAutomationNode.OnRootFocusChanged`; D474). Methods 1 and 2 start without a recorder of
  announcements, so the headless window has no backend, as on macOS and Linux: a move made with the
  focus outside the graph is the active cursor's Name change, a polite live region (D474 (2)).
  Method 4 starts with `RecordingSpeech` (`OpenAsync`'s `speech`), which stands for Windows' backend
  of D474 (2): with it the window counts as one that announces, so the announced elements' live
  setting is Off, and it records each request (the words, the activity, the processing, whether it
  waits for the front) in order, and the activities withdrawn; it applies none of the Windows
  backend's rules (the foreground and its hold, D475), which `RuledSpeechBackendTests` hold (until
  D490 the backend also said a start text again until a raise of it was delivered, D486, D488, and
  the recorder was never waiting for a client). `GraphRowPeer()` returns the graph's one child,
  the active cursor's peer, and a check reads it again after each move. `RecordNameChanges(peer)`
  stands for a client's handler of a peer's Name changes; part U records both cursors' to hold that
  a move made in the graph raises none. Only the real window asserts UI Automation's focus event and
  the notification (launch 13, the cold listener). Every other name is read through the control's
  own automation peer (`ControlAutomationPeer.CreatePeerForElement`): its name, help text,
  accelerator key, automation id and control type, as a client reads them, never
  `AutomationProperties` alone (a control that sets no help text gives its tooltip as one through
  its peer: U3 says where). No fake stands for git: every check runs on real git.
- **What is read where.** "The exposed row" is the graph peer's one child, the active cursor's peer:
  its automation id `GraphSelectedRow`, class `CommitGraphRow`, control type ListItem, its name, its
  help text, its live setting Off with the recorder in (Polite without one), its `IsSelected` true
  and `SelectionContainer` the graph's peer; the graph's peer `GraphRows`, control type List, name
  `Commit graph`, `CanSelectMultiple` true, `IsSelectionRequired` false, `GetSelection()` exactly
  that one peer. U1's methods read it with a row selected. While the graph has rows and none is
  selected, the exposed row is the graph's entry row, the row the first Down selects (the
  working-changes row while it is shown, else the first commit), its `IsSelected` false, its help
  text its hint without a count, and `GetSelection()` empty (D481; design 15.1.2, the entry row); no
  check of part U meets that state headless, which `GraphRowFocusTests` and
  `GraphRowFocusShellTests` hold (design 15.2.10), and the cold listener's `Cold_rows` and
  `Cold_tab_switch` hold in the real window. "One focus event onto the row" is one more event in the
  focus recorder onto a peer whose id is `GraphSelectedRow`, waited for, then asserted alone once
  the dispatcher has settled (`WaitForIdleAsync`): the row's update is posted at Default, once per
  dispatcher turn (design 15.1.2, R3), so a check never asserts at the key; "by turns" is its peer
  differing from the focus event's before it and, from the second on, the same as the one two before
  (the two cursors). "One Name change" and "one request" are one more change in a cursor's Name
  recorder, or one more request in the recorder of the activity named, asserted the same way. The
  keyboard focus is `GraphFocusNow()` (`Row` while the focus is in a graph that has rows, on a
  selected row or on the entry row; `Graph` while the focus is in a graph with no row at all;
  `Elsewhere` outside the graph; `WrongShape` fails) and `FocusedAutomationId()`, the focused
  control's own automation id or its nearest ancestor's: the cursor carries none, so it reads
  `GraphRows` on the row too, and it names a control, never a peer. Ruling 35 as D474 and D481
  change it: while the graph has rows and the focus is in it, the focus rests on the exposed row's
  list item, selected or the entry row; no control in the window carries the automation id
  `GraphSelectedRow` (the id is the cursor's peer's alone); in the real window UI Automation's
  focused element is then `GraphSelectedRow` (launch 13, the cold listener). The exposed row's
  bounding rectangle is the display row's: 26 high (`WindowLayout.RowHeight`), inside the graph
  control's bounds, its vertical centre the graph's own `RowBounds` (or `WorkingRowBounds`) centre
  in the window's coordinates, `IsOffscreen` false. A sweep's result is
  `AutomationSweep.AssertNamed(window, state)`: no problem of 9.3.8's four rules (`empty`, `type
  name`, `key text`, `duplicate`), as D456 reads them (U2), the `duplicate` rule not applying to
  `RefItem` under `RefList`, the one exemption `AutomationSweep` holds by the automation
  id, with its reason in a comment (open point 81); `AssertNamed`, which methods 2 and 3 run, throws
  `AutomationSweepException` when it finds a problem, naming every problem.
  `AccessibleNameSweepTests` reads each state's problems with `AutomationSweep.FindProblems` instead
  and fails once at the fact's end (U2). Git's state is the scenario's `ExactStateAsync()`, read
  before the first step and at the end.
- **The sweep's states** (9.3.8; 1.17's bullets on wave 2). `AccessibleNameSweepTests`, one
  `[AvaloniaFact]` each, 14 in all, 13 with one start: (1) the welcome page and the palette; (2) the
  settings screen, each section (About's among them, `2: settings, About`), the Git program row,
  Accounts with the three providers' fakes on and each provider's sign-in dialog; (3) About
  (`3: about`), the license's text dialog over it (`3: the license`: one text, no switch) and the
  notices' dialog on Avalonia's file, reached by its switch (`3: the notices, Avalonia's file`), each
  dialog closed before the next opens and the screen before the fact ends (§8's, swept since §9's
  merge, which came after §8's, 0.4; D456 (5), as the lead took the build's correction at that merge:
  only the notices' dialog has a switch, so a vendor file is reached there); (4) every dialog kind
  through its presenter, as `PromptDialogTests` does: through
  the dialog host the remotes, branch name, tag, stash, reset, pick, choice, push, finishing, error and
  message dialogs, the workspace's name, the repository browser over the three providers, the
  add-repositories checklist with two repositories found (`app`, `site`) and the create-pull-request
  form with its base given (a fixed fake of its actions), then the confirmation, and git's six prompt
  kinds through `PromptDialogPresenter` (the palette is state 1's, the settings screen and the sign-in
  dialogs state 2's); (5) the ops tab: two branches hidden, then one soloed, a commit with files and
  parent links, two unstaged and one staged file with one row selected
  and the pointer over another, the diff's hunk bars, the restore bar after a discard, the activity log,
  the graph's row, a context menu on the graph and on a file; (6) search, compare, file history,
  blame, reflog; (7) the rebase list; (8) the resolver, its card, the banner; (9) the dashboard; the
  first run through `FakeGitSetupProbe`: (10) Windows' Missing, then by "Check again" ChosenMissing,
  TooOld and NotWorking with git's words (`FakeGitAnswer.ChosenMissing` throws for a lookup without a
  `ChosenPath`, so the fact writes `gitExecutable` before the start, as F3 does; 1.17), (11) macOS's
  Missing, (12) Linux's Missing, (13) HelperMissing (`askPassHelper` a path without a file), and in
  each state of (10) to (13) `GitSetup`'s automation name the screen's message as it shows, the
  state's title (`GitSetupTitle`'s text), then `. ` and its body (`GitSetupBody`'s text), then a
  space and its path where one shows (`GitSetupViewModel.ScreenName`), and no help text (since
  2026-12-06, D490; until then the name was the title and the help text the body); (14) §4's notice
  window alone, no app, through `InstanceNoticeHost.Show(platform, folder, theme)`, three arguments
  (1.11, 1.17). §5's buttons and links are named by their own texts, bound where the text changes
  (`GitSetupCheckAgainButton` reads `Checking…` during a search; 1.17), and a stage row that holds
  the keyboard focus has its two buttons in UI Automation at `Opacity` 0 (D425; 1.17), so the sweep
  meets a focused row's buttons too.
- **Pictures.** Dark, 1100×700. Every picture passes `AssertNoClippedText`. U1's first picture is taken
  twice: saved as `u1a-graph-row-head` before any peer of the graph is made, then, once the peer is
  made, a frame captured again with the pointer at the same neutral point and not saved (`Shot` refuses a
  name twice in a run): the two frames are the same bytes (9.5, 9.6: names, live settings and peers take
  no part in layout or drawing). A hover that U2 and U3 picture opens the row's tooltip, so those steps
  rest the pointer until it shows and keep it for the capture.
- **Routes** are those earlier checks use: a ref's click in the left panel selects and reveals its
  commit (`RefActivated`, phase 3), and its folder's click opens it; F6 goes round the regions shown
  (D213: the left panel, the graph area, the right panel, the activity log), the graph area's target
  `GraphRows` (phase 6's `k12a`); the graph's keys Down, Up, Home and Shift with an arrow (phase 4's 4h:
  Shift extends from a commit anchor, and from the working-changes row or a stash moves as without,
  `ExtendWithKey`); the working-changes row by a click on display row 0 and the resolver by a double-click
  on the conflicted file in the stage panel (phase 4's C10); `Hide {b}` and `Solo {b}` from a branch's
  menu (phase 5's FL1, FL2); `Compare {b} with {cur}` from a local branch's menu (phase 5's 6.2); Ctrl+F
  for the search bar (phase 3), Ctrl+J for the activity log (phase 6); a row's discard by its
  `RowDiscardButton` and the confirmation's `ConfirmButton` (phase 2's checks 17 and 18).
- **What changes in git.** Methods 1 and 2 change nothing: `ExactStateAsync()` at the end equals the
  first. Method 3 discards README.md to show the restore bar (open point 83): at its end the state differs
  only in README.md, as committed again, and one new ref under `refs/visualcommit/backup/` (D67); the
  hidden and soloed branches are the graph's filter, not git's.
- **Keys** are written as Windows shows them, Ctrl the headless command modifier on every platform (the
  report's conventions). A tooltip or key text that holds a key reads the platform's words on CI's
  macOS job (`ShellToolTips.*For(KeyTexts.Current)`); the checks compare it with the same constants,
  whose Windows words are quoted below. The names hold no key text on any platform (9.3.8's `key text`
  rule).
- **The lagged list** (9.7, 0.4): nothing new; 8a's project is its last line, and part U and
  `AccessibleNameSweepTests` run in it at §9's merge and at each later merge that runs the list.
- **Time** (0.6, 9.7): each method under about 40 s alone; part U, four methods, with the sweep's
  starts about 3 to 5 minutes of 8a's project.

#### Test methods and app starts (part U)

Four methods, four starts (9.7; design 15.4), each on a fresh copy of its scenario and a fresh data
folder; beside them `AccessibleNameSweepTests`, 14 facts: 13 starts of the app, and state 14's
notice window shown alone (9.3.8). Method 2 makes on the stopped merge what the real window's launch
13 reads of the graph's rows (it has no capture, so it has no twin; 12.3.4). Method 4 starts with a
recorder of the window's announcements, as Windows' backend stands for it; methods 1 to 3 have none.
The step letters run on in the table's order: `u3a` in method 2, `u3b` in method 3 (9.5's names).

| # | Test method | Checks | Start and what is set before it | Window, theme | Pictures |
|---|---|---|---|---|---|
| 1 | `Check_U1_graph_row_by_keys` | U1 | one tab on a fresh "ops" (`Scenarios.OperationsAsync()`), README.md changed in its work tree | 1100×700, dark | `u1a`, `u1b`, `u1c` |
| 2 | `Check_U1_U3_stopped_merge_rows_and_resolver` | U1 (the stopped merge's three rows, launch 13's), U3 (the resolver) | one tab on a fresh `Scenarios.ConflictsStoppedAsync(ConflictsStop.Merge)`, `u-untracked.txt` written into its work tree (launch 13's session) | 1100×700, dark | `u3a` |
| 3 | `Check_U2_U3_sweep_and_names_on_the_ops_tab` | U2, U3 (the ops tab) | one tab on a fresh "ops": README.md changed, `src/core.txt` changed and staged, `u-untracked.txt` written (open point 79) | 1100×700, dark | `u2a`, `u3b` |
| 4 | `Check_U4_what_takes_no_focus_is_announced` | U4 | one tab on a fresh "ops", README.md changed; a `RecordingSpeech` at the start | 1100×700, dark | none |

#### Steps and expected results (part U)

A step numbered in a method runs on from that method's last step in an earlier check.

**U1. The graph's selected row, as a screen reader meets it** (R: the stopped merge's three rows in
launch 13, no capture; the rows by the keys and at a switch of tabs in the cold listener; D411,
D474, D49; design 1.12, 9.3.5, 9.5, 15.1.2, 15.2.12, 15.4, 12.3.4 launch 13). Methods 1 and 2.

Steps, method 1:
1. Open the tab on the fresh "ops"; wait until it is ready and the graph drawn, display row 0 the
   working-changes row. Take `ExactStateAsync()`.
2. Click `Local branches › main` in the left panel; wait until "Main work" (display row 4) is the
   graph's one selected row and the right panel shows its details (`DetailsSubject` `Main work`).
   Press F6; wait until the focus is in the graph (`WaitForGraphFocusAsync`). Screenshot
   (`u1a-graph-row-head`).
3. Make the graph's peer and the row's (`GraphRowPeer()`), record the window's focus events
   (`RecordFocusEvents()`) and both cursors' Name changes (`RecordNameChanges`). Capture a frame,
   the pointer at the neutral point (`app.Capture()`, not saved).
4. Press Down; wait for one focus event onto the row.
5. Press Up; wait for one focus event onto the row.
6. Press Shift+Down; wait for one focus event onto the row. Press Shift+Down; wait for one.
   Screenshot (`u1b-graph-rows-three-selected`).
7. Press Up six times, one at a time, each followed by a wait for one focus event onto the row.
   Screenshot (`u1c-graph-working-row`).
8. Click `Local branches › feature` (the folder opens); wait until its rows show and the app is idle.
   Click `Local branches › feature › alpha`; wait for one Name change.
9. Take `ExactStateAsync()` again.

Steps, method 2:
1. Open the tab on the fresh stopped merge (with `u-untracked.txt`); wait until it is ready, the
   banner shown. Take `ExactStateAsync()`. Record the window's focus events (`RecordFocusEvents()`).
2. Click display row 1, "Ours edits" (below the banner; `ShellDriver.GraphRowPoint(0)`, which counts
   commit rows without the working-changes row); wait until it is the graph's one selected row and
   the focus is in the graph (`WaitForGraphFocusAsync`). Make the row's peer (`GraphRowPeer()`) and
   record both cursors' Name changes.
3. Press Up; wait for one focus event onto the row. Press Down; wait for one. Press Down; wait for
   one.

Expected, method 1:
- After step 2 (`u1a`): the graph's rows framed by the keyboard's focus frame (`:focus-visible`, as
  phase 6's `k12a-f6-graph`; the frame of a focused cursor is drawn round the graph, D474 (1)),
  "Main work" selected; `Local branches › main` with the selection background (D98); the right panel
  shows "Main work"'s details. `GraphFocusNow()` `Row`; `FocusedAutomationId()` `GraphRows`.
- After step 3: the frame equals `u1a`'s, the same bytes (9.6). The graph's peer: `GraphRows`, List,
  `Commit graph`, one child, the exposed row: `GraphSelectedRow`, ListItem, class `CommitGraphRow`,
  live setting Polite (no backend), `IsSelected` true, its name `Main work, Test Author, 2026-01-01
  12:04, current branch main, remote branch origin/main, tag v1.1` and its help text `Commit
  88d6b91` (9.3.5's example word for word), its bounds display row 4's; `GetSelection()` that one
  peer; `HasKeyboardFocus` true. No focus event and no Name change is recorded between step 3 and
  step 4's key.
- After each of steps 4 to 7: exactly one focus event since the key, onto a peer whose id is
  `GraphSelectedRow`, ListItem, class `CommitGraphRow`, `IsSelected` true, its name and help text
  the table's as read at the event; its peer by turns (not the peer of the focus event before it,
  and from the second on the one two events before: the two cursors, D474 (1)); no Name change of
  either cursor (a move with the focus in the graph is a focus change alone). Then the graph's peer
  has one child, that event's peer; the exposed row's name and help text the table's, its bounds the
  display row's, `GetSelection()` that one peer, whatever the number of rows selected;
  `GraphFocusNow()` and `FocusedAutomationId()` as the table says; no control in the window carries
  the automation id `GraphSelectedRow`.

  | After | Key | The exposed row (display row); selected | Name | Help text | Focus |
  |---|---|---|---|---|---|
  | step 4 | Down | Alpha two (5); one | `Alpha two, Test Author, 2026-01-01 12:03, branch feature/alpha, remote branch origin/feature/alpha` | `Commit ce5ea6a` | `Row`, `GraphRows` |
  | step 5 | Up | Main work (4); one | `Main work, Test Author, 2026-01-01 12:04, current branch main, remote branch origin/main, tag v1.1` | `Commit 88d6b91` | `Row`, `GraphRows` |
  | step 6, first | Shift+Down | Alpha two (5), the focus row; Main work and Alpha two | `Alpha two, …` as after step 4 | `Commit ce5ea6a, 2 commits selected` | `Row`, `GraphRows` |
  | step 6, second | Shift+Down | Alpha one (6), the focus row; Main work, Alpha two and Alpha one | `Alpha one, Test Author, 2026-01-01 12:02` | `Commit dff8fbf, 3 commits selected` | `Row`, `GraphRows` |
  | step 7, 1st | Up | Alpha two (5); one | as after step 4 | `Commit ce5ea6a` | `Row`, `GraphRows` |
  | step 7, 2nd | Up | Main work (4); one | as after step 5 | `Commit 88d6b91` | `Row`, `GraphRows` |
  | step 7, 3rd | Up | Fast-forward me (3); one | `Fast-forward me, Test Author, 2026-01-01 12:05, branch feature/ff` | `Commit d93814d` | `Row`, `GraphRows` |
  | step 7, 4th | Up | Conflicting change (2); one | `Conflicting change, Test Author, 2026-01-01 12:06, branch feature/conflict` | `Commit 078ef05` | `Row`, `GraphRows` |
  | step 7, 5th | Up | the stash (1); one | `Stash: On main: Experiment, 2026-01-01 12:07, stash@{0}` (9.3.5's example) | `Commit 0e95aca` (open point 78) | `Row`, `GraphRows` |
  | step 7, 6th | Up | the working-changes row (0) | `Working changes` | empty | `Row`, `GraphRows` |
  | step 8 | a click on `alpha` | Alpha two (5); one | as after step 4 | `Commit ce5ea6a` | `Elsewhere`, `RefItem` named `alpha` (the row's text; open point 81); the row's `HasKeyboardFocus` false |

  In the table's rows with `Row` the exposed row's `HasKeyboardFocus` is true. Step 8 gives no focus
  event onto the row: its focus events are onto the left panel's rows. Its click on the folder
  `feature` gives no Name change: the graph's selection did not change. Its click on `alpha` gives
  exactly one Name change, of the active cursor's list item: its old value `Working changes`, the
  words the cursor was keyed with (design 15.2.7; D480), its new value `Alpha two, Test
  Author, 2026-01-01 12:03, branch feature/alpha, remote branch origin/feature/alpha`; none of the
  other cursor. Without a recorder of announcements the window has no backend, as on macOS and
  Linux, so a row moved with the focus elsewhere is this polite live region; U4 holds its
  announcement where the window has one. The exposed row's peer then names Alpha two, read again.
- After step 6 (`u1b`): three rows with the selection background, "Main work", "Alpha two" and "Alpha
  one"; the right panel the multi-selection panel, `3 commits selected` (9.9 item 3); `Local
  branches › main` without the selection background (D98: several selected). The graph's rows still
  framed.
- After step 7 (`u1c`): the working-changes row selected, the right panel the stage panel,
  `Unstaged files (1)` with README.md, `Staged files (0)`; the graph's rows framed.
- After step 9: `ExactStateAsync()` unchanged.

Expected, method 2:
- After step 2: exactly one focus event since the click, onto `GraphSelectedRow` named `Ours edits,
  Test Author, 2026-01-01 12:09, current branch main`, and none onto `GraphRows` (a click from
  outside the graph gives the row the focus in one change; design 15.2.2, D479); the exposed row's
  name that one, its help text `Commit da31c97`; `GraphFocusNow()` `Row`; `FocusedAutomationId()`
  `GraphRows`.
- After step 3, exactly one focus event onto the row after each key, by turns, the table's names
  (`Phase8aExpectations.U`'s for launch 13), and no Name change:

  | Key | The exposed row (display row) | Name | Help text |
  |---|---|---|---|
  | Up | the working-changes row (0) | `Working changes, 1 conflict` (its text `Working changes · 1 conflict`, ` · ` read as `, `, 9.3.5) | empty |
  | Down | Ours edits (1) | `Ours edits, Test Author, 2026-01-01 12:09, current branch main` | `Commit da31c97` |
  | Down | Kinds edits (2) | `Kinds edits, Test Author, 2026-01-01 12:08, branch feature/kinds` | `Commit 3a9de3e` |

  Each time `GraphSelectedRow`, ListItem, live setting Polite, one element in `GetSelection()`, its
  bounds the display row's (below the banner), `GraphFocusNow()` `Row`. `u-untracked.txt` does not
  change the working-changes row's text (it counts conflicts only).

**U2. The sweep: every interactive control named** (not R; D411, D435; design 1.12, 9.3.8, 9.4, 9.5).
Method 3 and `AccessibleNameSweepTests`.

Steps, method 3:
1. Open the tab on the fresh "ops" with its three changes; wait until it is ready. Take
   `ExactStateAsync()`. Rest the pointer at the neutral point.
2. Press Ctrl+F; wait until the search bar shows with `SearchBox` focused, its mode `Commits`. Read the
   search bar's three names (U3). Press Esc; wait until the search bar has closed.
3. Click `Local branches › feature` (the folder opens). Right-click `Local branches › feature ›
   conflict`; click `Compare feature/conflict with main`; wait until `CompareSwap` and `CompareClose`
   show. Read their names (U3). Click `CompareClose`; wait until the comparison has closed (open point
   82).
4. Right-click `Local branches › feature › alpha`; click `Hide feature/alpha`; wait until the graph has
   no row "Alpha one" or "Alpha two" and `alpha`'s row under Local branches shows `RefHiddenToggle`, and
   until the graph has been read again for the hide (`WaitForGraphReloadAsync`, as in step 9). Click
   `Remotes › origin › feature` (the folder opens); wait until its `alpha` row shows `RefHiddenToggle`
   (open point 80).
5. Press Ctrl+J; wait until the activity log shows (`ActivityLogClose` shown).
6. Click display row 0, the working-changes row (`ShellDriver.WorkingRowPoint()`); wait for the stage
   panel and its lists. Click the unstaged list's row of README.md; wait until its diff shows
   (`CloseDiffButton` shown).
7. Rest the pointer on the unstaged list's row of `u-untracked.txt` until its tooltip, `u-untracked.txt`,
   shows. Screenshot, pointer kept (`u2a-sweep-ops-tab`). Run `AutomationSweep.AssertNamed` on the
   window (state `U2: the ops tab`).

Expected:
- `AccessibleNameSweepTests`: each of its 14 facts passes, `AutomationSweep.FindProblems` reporting
  nothing in any state of the 14 (the conventions' list; a fact that finds a problem fails once at
  its end, listing every state's problems), and in states (10) to (13) `GitSetup`'s automation name
  is the screen's message as it shows, the state's title, then `. ` and its body, then a space and
  its path where one shows, and it has no help text (9.3.8; part F's texts). Changed on 2026-12-06
  by D490, where the name and the help text were the state's title and body; the reason is in
  "Changes to expected results" (2026-12-06, D490). The rules are 9.3.8's as D456
  reads them at §9's merge: a control whose control type is ScrollBar, and what lies inside it (its
  thumb, its line and page buttons), is not checked (D456 (1): a scroll bar is a part of a scrolling
  control's template, which a screen reader announces by its type and value); a control's container for
  `duplicate` is the nearest list above it, the search ending at the root of the dialog it lies in
  (`DialogView`), so that two dialogs that lie over each other, a sign-in dialog over the settings
  screen, each have a Cancel of their own (D456 (2)); and a part of a name's last parenthesis is a key
  text also when it is two key texts joined by ` to ` (`Ctrl+1 to Ctrl+8`, the form in which the app's
  own key texts give a run of keys, `ShortcutText.FormatAll`; D456 (4)). Its first run, on the code
  before §9's change (9.4: each new class fails first), reports at least `ActivityLogToggle`
  (`type name`), the three splitters (`empty`), the resolver's five and the search bar's three
  (`key text`), and duplicates of `RowStageButton`, `RowDiscardButton` and `RefHiddenToggle`
  (`duplicate`). This report lists that run's findings, state by state, under U2 at §9's merge (open
  point 90); a control the sweep reports outside 1.12's table is named only at the lead's word, from
  its area's texts class (9.3.6), and any other duplicate the first run finds is the lead's at §9's
  merge (open point 81).
- The first run's findings (§9's build, on the code before 1.12's names; 13 facts then, state 3 not
  yet written; 12 failed, state 14's alone passed): in every state of 1 to 13, `LeftSplitter` and
  `RightSplitter` (`empty`, Thumb) and `ActivityLogToggle` (`type name`, its name
  `Avalonia.Controls.StackPanel`), the dashboard (9) showing the toggle alone; (1) the palette's
  `PART_VerticalScrollBar` (`empty`); (2) Keyboard shortcuts' `PART_VerticalScrollBar` (`empty`), and
  in each provider's sign-in dialog over the settings screen `CancelButton` (`duplicate`); (5) from
  `feature/alpha` hidden on, `RefHiddenToggle` `Hidden in the graph. Click to show it` (`duplicate`),
  with the activity log shown `ActivityLogSplitter` (`empty`), and the stage rows' `RowStageButton`
  `Stage` and `RowDiscardButton` `Discard` (`duplicate`); (6) the search's `SearchPrevious`,
  `SearchNext` and `SearchClose` (`key text`) and the blame's `PART_HorizontalScrollBar` (`empty`);
  (8) the resolver's five (`key text`); (14) nothing. After 1.12's names only the scroll bars and the
  stacked dialogs' Cancel were left, outside the table: D456 (1) and (2) settle them (open point 90).
- After step 2: the search bar's names as U3's table; after its Esc no search bar.
- After step 3: the comparison of `feature/conflict` with `main`, a branch comparison (`IsBranches`), so
  `CompareSwap` and `CompareClose` show (U3's table), and its ends read `From main` and `To
  feature/conflict` (`U.CompareFrom`, `U.CompareTo`; open point 82); after the click on `CompareClose`
  it has closed.
- After step 4: the graph without "Alpha one" and "Alpha two"; under Local branches `alpha` dimmed with
  its `RefHiddenToggle`, and under `Remotes › origin › feature` `alpha` dimmed with its
  `RefHiddenToggle` (phase 5's FL1: the upstream hidden with it); `conflict`, `ff` and `main` as before.
- After step 6: the stage panel `Unstaged files (2)` (README.md, `u-untracked.txt`) and `Staged files
  (1)` (`src/core.txt`); README.md's row selected, its diff in the graph area with `CloseDiffButton`; the
  activity log under it.
- After step 7 (`u2a`): the state 9.5 names, the busiest of the ops tab: the activity log shown, README.md's
  row selected (its `RowStageButton` and `RowDiscardButton` drawn) and `u-untracked.txt`'s row hovered
  (its two buttons drawn, its tooltip `u-untracked.txt` open), the two hidden branches' rows dimmed with
  their eyes. Two rows' `RowStageButton`s and two `RowDiscardButton`s are in UI Automation under
  `UnstagedFileList`, each pair with different names (U3's table), so no `duplicate`. `AssertNamed`
  reports nothing: the left panel's rows that share a name under `RefList` (two `main`, two `feature`,
  two `alpha`) are `RefItem`s, which the `duplicate` rule exempts (open point 81), and the two eyes read
  their full names (U3's table; open point 75). No text cut.

**U3. The names, and every tooltip as before** (R: the names of the resolver, the activity log, the
splitters, the search bar and a stage row in launch 13; D411, D435; design 1.12, 9.3.6, 9.5, 12.3.4
launch 13). Methods 2 and 3.

Steps, method 2, after U1's step 3:

4. Click display row 0, the working-changes row (`ShellDriver.WorkingRowPoint()`); wait for the stage
   panel, its unstaged list holding `notes.txt` (conflicted, its tooltip `Conflict: click to resolve
   it`) and `u-untracked.txt`. Rest the pointer at the neutral point. Double-click the unstaged
   `notes.txt`; wait until the resolver shows it. Rest the pointer at the neutral point. Screenshot
   (`u3a-resolver-names`).
5. Read the resolver's five names. Run `AutomationSweep.AssertNamed` on the window (state `U3: the
   resolver`).
6. Press Esc; the resolver stays: the double-click left the keyboard focus in its result, where Esc is
   the resolver's own and closes nothing (phase 4's design 11.10). Click `ResolverCloseButton`; wait
   until the resolver has closed. Take `ExactStateAsync()` again.

Steps, method 3, after U2's step 7:

8. Read the names of README.md's and `u-untracked.txt`'s `RowStageButton` and `RowDiscardButton`,
   `CloseDiffButton`, `ActivityLogToggle`, `ActivityLogClose`, `LeftSplitter`, `RightSplitter`,
   `ActivityLogSplitter`, and the two `RefHiddenToggle`s. Read the help texts of the two `alpha` rows,
   `Local branches › feature › alpha` and `Remotes › origin › feature › alpha` (`RefItem`), each
   through its own peer.
9. Right-click `Local branches › feature › ff`; click `Solo feature/ff`; wait until `ff`'s row shows
   `RefSoloToggle` and the graph has been read again for the solo (`WaitForGraphReloadAsync`: a solo's reload,
   like a hide's, runs outside the operations queue, phase 5's design 8.2, so no wait for the queue covers
   it).
10. Rest the pointer on the staged list's row of `src/core.txt` until its tooltip, `src/core.txt`, shows.
    Screenshot, pointer kept (`u3b-stage-row-names`). Read the names of its `RowUnstageButton`,
    `RefSoloToggle` and the two `RefHiddenToggle`s. Run `AutomationSweep.AssertNamed` on the window (state
    `U3: the ops tab, one soloed`).
11. Move the pointer onto README.md's row (selected, its buttons drawn); click its `RowDiscardButton`;
    wait for the confirmation `Discard changes?`; click `ConfirmButton` (`Discard`); wait until the
    restore bar shows `Discarded changes to README.md.` (`RestoreBarText`). Read
    `DismissRestoreButton`'s name. Run `AutomationSweep.AssertNamed` on the window (state `U3: the restore
    bar`).
12. Take `ExactStateAsync()` again.

Expected: each control in the window at its step has the name of this table (1.12's, word for word),
and its tooltip (`ToolTip.Tip`), help text and accelerator key as they were (9.3.6: no tooltip, help
text or key changes; ruling 34, whose one exception, the branch rows' help text, D456 (3), method 3
reads at step 8), today's texts as the code has them on `d2318ba`; the Windows words are quoted, CI's
macOS job reading the same constants' own (the conventions). A help text is the peer's
`GetHelpText()`, as a client reads it. Avalonia 12.1.3's `ControlAutomationPeer.GetHelpTextCore` gives
`AutomationProperties.HelpText`, else a data-validation error, else a string `ToolTip.Tip` (the base's
fallback to the tooltip, which design 9.3.3 overrides for the graph's row alone). That fallback rested
on a reading of Avalonia 12.1.3's source and on 9.3.3 until §9's build ran U3: each control the table
gives "by the peer's fallback" gave its tooltip through its peer (design 9.9 item 7). It falls back
only to the control's own tooltip, never to one inside it (open point 81). Where the table says "the
tooltip", the control sets `AutomationProperties.HelpText` to the tooltip's text, as
`ShellToolTipTests` reads it. Where it says "the tooltip, by the peer's fallback", the control sets no
`AutomationProperties.HelpText`, as before §9 (ruling 34), and its peer still gives the tooltip: the
check asserts the peer's value equal to the tooltip and `AutomationProperties.GetHelpText` null there,
as on `d2318ba`, never the second in place of the first. Where the Help text column says "none" (the
splitters), the control has neither, and the peer gives none:

| Control (its row) | Name | Tooltip | Help text | Key |
|---|---|---|---|---|
| `ResolverPreviousConflict` | `Previous conflict` | `Previous conflict (Alt+Up)` (`ShellToolTips.PreviousConflict`) | the tooltip | `Alt+Up` |
| `ResolverNextConflict` | `Next conflict` | `Next conflict (Alt+Down)` | the tooltip | `Alt+Down` |
| `ResolverPreviousFile` | `Previous file` | `Previous file (Alt+Left)` | the tooltip | `Alt+Left` |
| `ResolverNextFile` | `Next file` | `Next file (Alt+Right)` | the tooltip | `Alt+Right` |
| `ResolverCloseButton` | `Close the resolver` | `Close (Esc)` (`ShellToolTips.CloseResolver`) | the tooltip | `Esc` |
| `SearchPrevious` | `Previous match` | `Previous match (Shift+Enter, Shift+F3)` (`SearchViewModel.PreviousToolTip`) | the tooltip | `Shift+F3` |
| `SearchNext` | `Next match` | `Next match (Enter, F3)` | the tooltip | `F3` |
| `SearchClose` | `Close the search` | `Close the search (Esc)` | the tooltip | none |
| `CompareSwap` | `Swap From and To` | `Swap From and To` | the tooltip | none |
| `CompareClose` | `Close the comparison` | `Close the comparison` | the tooltip | none |
| `CloseDiffButton` | `Close the diff` | `Close` | the tooltip, by the peer's fallback | none |
| `ActivityLogToggle` | `Activity log` | `Hide the activity log (Ctrl+J)` (the log shown) | the tooltip | `Ctrl+J` |
| `ActivityLogClose` | `Close the activity log` | `Close the activity log` | the tooltip, by the peer's fallback | none |
| `LeftSplitter`, `RightSplitter`, `ActivityLogSplitter` | `Resize the left panel`, `Resize the right panel`, `Resize the activity log` | none | none | none |
| `RowStageButton`, `RowDiscardButton` (README.md) | `Stage README.md`, `Discard README.md` | `Stage`, `Discard` | the tooltip, by the peer's fallback | none |
| `RowStageButton`, `RowDiscardButton` (`u-untracked.txt`) | `Stage u-untracked.txt`, `Discard u-untracked.txt` | `Stage`, `Discard` | the tooltip, by the peer's fallback | none |
| `RowUnstageButton` (`src/core.txt`) | `Unstage src/core.txt` | `Unstage` | the tooltip, by the peer's fallback | none |
| `RefHiddenToggle` (`feature/alpha`; `origin/feature/alpha`) | `Show feature/alpha in the graph`; `Show origin/feature/alpha in the graph` (open point 75) | `Hidden in the graph. Click to show it` | the tooltip, by the peer's fallback | none |
| `RefSoloToggle` (`feature/ff`) | `Stop soloing feature/ff` (open point 75) | `Soloed. Click to stop soloing it` | the tooltip, by the peer's fallback | none |
| `DismissRestoreButton` | `Dismiss the restore offer` | `Close` | the tooltip, by the peer's fallback | none |

- Method 2, after step 4 (`u3a`): the resolver of `notes.txt` in the graph area, spanning the right
  panel's column (phase 4's design 11.2), as phase 4's C10 shows it after its step 5 (two blocks, at
  lines 2 and 10); the banner above it; no stage panel beside it.
- Method 2, after step 5: the five names, tooltips, help texts and keys of the table; each a Button in
  UI Automation; `AssertNamed` reports nothing.
- Method 2, after step 6: after Esc the resolver still shows; after the click on `ResolverCloseButton`
  no resolver; `ExactStateAsync()` unchanged (`notes.txt` still both modified, `.git/MERGE_HEAD` as
  before, `u-untracked.txt` untracked).
- Method 3, after step 8: the table's rows for the two unstaged rows, `CloseDiffButton`, the activity
  log's two, the three splitters and the two eyes; the two `alpha` rows' help texts, each the ref's
  full name (`RefItemRow.ToolTip`; D456 (3)): `feature/alpha` and `origin/feature/alpha`, and neither
  row's button with a tooltip (`ToolTip.Tip` null), so nothing drawn changes; nothing else of the
  window changed since `u2a`.
- Method 3, after step 9: `ff` soloed: its row shows `RefSoloToggle`; the hidden `alpha` rows keep their
  eyes (in solo mode a hidden branch stays marked hidden).
- Method 3, after step 10 (`u3b`): `src/core.txt`'s row hovered (its `RowUnstageButton` drawn, its tooltip
  open), README.md's row still selected; `ff` with its solo button, every other branch's name dimmed but
  HEAD's `main` (phase 5's 8.3: HEAD's branch is always shown), the two `alpha` rows with their eyes.
  The names of the table for `RowUnstageButton`, `RefSoloToggle` and the two `RefHiddenToggle`s.
  `AssertNamed` reports nothing (the left panel's `RefItem`s exempt from `duplicate`, open point 81; the
  toggles unique by their full names, open point 75). No text cut.
- Method 3, after step 11: the confirmation's title `Discard changes?` and `ConfirmButton` `Discard`
  (class `danger`), as part L's L5 shows it for its file; after Discard, the restore bar
  (`RestoreBar`) with `RestoreBarText` `Discarded changes to README.md.`, `RestoreDiscardButton`
  `Restore` and `DismissRestoreButton` with the table's name and tooltip; README.md no longer in the
  unstaged list. `AssertNamed` reports nothing, as after step 10.
- Method 3, after step 12: `ExactStateAsync()` differs from step 1's only in README.md's entry (the
  file as committed, no longer modified) and one new ref under `refs/visualcommit/backup/`, whose
  commit holds README.md as it was (D67); `src/core.txt` still staged, `u-untracked.txt` still untracked.

**U4. What takes no focus, announced** (R: the cold listener's facts `Cold_row_elsewhere`,
`Cold_ref_click`, `Cold_status_bar`, `Cold_palette`, `Cold_first_run`, `Cold_notice_status`, and
without the backend `Fallback_live_regions`, no capture; D474 (2), D463 (1) as D474 adds to it,
D476, D482, D490 and D492; design 15.1.3 to 15.1.5, 15.3.3, 15.4, 15.13, 15.14). Method 4. The
first-run screen's and the notice's announcements are held headless by `GitSetupSpeechTests` and
`InstanceNoticeSpeechTests`, and since D490 a first-run start told by its focus alone, nothing
announced (since D492 the focus given on Windows only once the window is in front), by
`GitSetupStartFocusTests` and `GitSetupSpeechTests`'
`A_start_whose_focus_is_given_announces_nothing`, the live regions without the backend by
`StatusBarTests`, `GitSetupShellTests` and `InstanceNoticeLiveRegionTests` (design 15.3.6). A
disabled entry of the palette, announced with its reason after its label and key (D482), is held by
`PaletteSpeechTests` alone, not by U4: on U4's "ops", README.md changed, the first disabled entry of
the palette's empty list is its seventh, `Undo` (`Undo, Ctrl+Z, Nothing to undo`; phase 6's K10
order, `Stash changes…` enabled by the change), which the walk-through's step 16 does not reach; U4
repeats step 16, as `Cold_palette` does, and a disabled entry's words are the same join as any
entry's, said by the same request.

Steps, method 4:
1. Open the tab on the fresh "ops", a recorder of the window's announcements given at the start and
   the window's focus events recorded; wait until it is ready. Take `ExactStateAsync()`.
2. Press Ctrl+Shift+P; wait until the palette shows with `CommandPaletteBox` focused and one request
   of `VisualCommit.Palette` has come. Press Down, Down, Up, each followed by a wait for one request
   of `VisualCommit.Palette`. Type `fet`, one letter at a time, each in a dispatcher turn of its
   own, the start of each letter's send noted (`TypeLetterByLetter`); wait until the palette lists
   `Fetch all remotes` first and highlighted and `Fetch origin` after it, the palette's typing pause
   (`TypingPause`, 300 ms) has passed, one request of `VisualCommit.Palette` has come and the app is
   idle. Type `zz` in the same way (the box then holds `fetzz`); wait until the palette shows `No
   matches`, the pause has passed, one request has come and the app is idle. Press Esc; wait until
   the palette has closed.
3. Press Ctrl+F; wait until `SearchBox` is focused. Type `alpha`; wait until the search has counted
   its matches. Press Enter, then F3, then Shift+F3, each followed by a wait for one request of
   `VisualCommit.GraphRow`. Press Esc; wait until the search bar has closed and the focus is in the
   graph.
4. Click `Local branches › main`; wait for one request. Click `Local branches › feature` (the folder
   opens); wait until its rows show and the app is idle. Click `Local branches › feature › alpha`;
   wait for one request. Take `ExactStateAsync()` again.
5. Press Ctrl+Shift+F; wait until the status bar shows the fetch's result.

Expected: the requests since each key, of the activity named, each with the element's own words
(1.12's rule for names: nothing new is worded; the palette's words are the entry's label, then `, `
and its key where it has one, then `, ` and a disabled entry's reason where it has one, and `No
matches` is the palette's own text, design 15.1.4); the keys' words the platform's
(`KeyTexts.Current`), Windows' quoted:

| After | Key | Activity | Requests (words; processing) | Focus |
|---|---|---|---|---|
| step 2 | Ctrl+Shift+P | `VisualCommit.Palette` | one, the entry highlighted as the palette opens, after the focus moved to the box: `Fetch all remotes, Ctrl+Shift+F`; `MostRecent` | `CommandPaletteBox` |
| step 2 | Down | `VisualCommit.Palette` | one: `Pull, Ctrl+Shift+L`; `ImportantMostRecent` | `CommandPaletteBox` |
| step 2 | Down | `VisualCommit.Palette` | one: `Push, Ctrl+Shift+K`; `ImportantMostRecent` | `CommandPaletteBox` |
| step 2 | Up | `VisualCommit.Palette` | one: `Pull, Ctrl+Shift+L`; `ImportantMostRecent` | `CommandPaletteBox` |
| step 2 | `fet` typed | `VisualCommit.Palette` | one, after the typing pause: `Fetch all remotes, Ctrl+Shift+F`; `MostRecent` | `CommandPaletteBox` |
| step 2 | `zz` typed | `VisualCommit.Palette` | one, after the typing pause: `No matches`; `MostRecent` | `CommandPaletteBox` |
| step 2 | Esc | any | none | where it was before the palette |
| step 3 | Enter | `VisualCommit.GraphRow` | one: `Alpha two, Test Author, 2026-01-01 12:03, branch feature/alpha, remote branch origin/feature/alpha`; `MostRecent` | `SearchBox` |
| step 3 | F3 | `VisualCommit.GraphRow` | one: `Alpha one, Test Author, 2026-01-01 12:02`; `MostRecent` | `SearchBox` |
| step 3 | Shift+F3 | `VisualCommit.GraphRow` | one: as after Enter | `SearchBox` |
| step 3 | Esc | `VisualCommit.GraphRow` | none: one focus event onto the row instead, Alpha two's words | `Row`, `GraphRows` |
| step 4 | a click on `main` | `VisualCommit.GraphRow` | one: `Main work, Test Author, 2026-01-01 12:04, current branch main, remote branch origin/main, tag v1.1`; `MostRecent` | `RefItem` `main` |
| step 4 | a click on `feature` | `VisualCommit.GraphRow` | none (the selection did not change) | `RefItem` `feature` |
| step 4 | a click on `alpha` | `VisualCommit.GraphRow` | one: as after Enter | `RefItem` `alpha` |
| step 5 | Ctrl+Shift+F | `VisualCommit.OperationStatus` | exactly two, in order: `Fetching from all remotes…`, `Fetched from all remotes`; each `MostRecent` | `RefItem` `alpha` |

- After every step: no request of an activity the row does not name; no focus event onto
  `GraphSelectedRow` but the one after step 3's Esc; no request waits for the front; no Name change
  of either cursor (one channel where the window announces, D474 (2)).
- After step 2: no focus event onto a row of the palette (they take none; phase 6's 5.8); no request
  between the typed letters; no request with a disabled entry's reason (no entry step 2 meets is
  disabled). As built (proof; design 13.1's ruling 121, "Tests a slow machine failed"), "no request
  between the typed letters" is judged by a bound and not by the order of the sends: a request that
  comes sooner than the typing pause less the dispatcher's clock leeway (300 ms less 20 ms) after
  the start of the send of the letter that left the text the box held at it fails, as the app's,
  which did not wait for the typing to pause; a request that comes no sooner ran out by the app's
  own clock after a letter whose handling took that long or longer, and is the step's one request,
  come early and rightly, its words, activity and processing held as the table's. Such a letter is
  written to the test's output with the request that came at it. So the check holds "no request
  between the typed letters" for letters shorter than the pause.
- After step 4: `ExactStateAsync()` equal to step 1's.
- After step 5: no other request of `VisualCommit.OperationStatus` (no stage, no percentage; this
  local fetch reports none, so `StatusBarSpeechTests` hold that); the status text's peer's live
  setting Off and the exposed row's Off (one channel where the window announces, D474 (2)). Then,
  the window let run for the typing pause and a second more, the method's requests are exactly the
  table's thirteen, in order (six of the palette, three of the search, two of the clicks, two of the
  fetch), with no other request after the fetch; one focus event onto `GraphSelectedRow` in the
  whole method, the search's Esc's; none waits for the front; no Name change of either cursor.

#### The Narrator walk-through by hand (part U)

The owner, at the gate, about 20 minutes (D411, D450, D474; design 9.3.9, 13.3, 15.6); recorded
under "Checks by hand". The lead starts the app by the PowerShell line with CLAUDE.md's isolating
variables and `VISUALCOMMIT_TIME_ZONE=UTC`, `VISUALCOMMIT_SPEECH` cleared (design 15.6), on a data
folder whose session holds two tabs: a copy of "ops" with README.md changed, active, and second a
copy of the stopped merge (`Scenarios.ConflictsStoppedAsync(ConflictsStop.Merge)`, as launch 13's;
open point 85). Narrator: Ctrl+Win+Enter, turned on before the app is started (design 15.8.6), as a
screen reader's user starts it and as the cold listener's facts register before the start; the
first-run screen's start texts at step 20 depended on it until D490 retired them (2026-12-06), and
step 20 still starts with Narrator running, as a user's start does. Narrator's speech recap
(Narrator+Alt+X) may be open beside the app, its text pasted into the record after steps 8, 15 and
21a, so that what was said is on record; since the second listen it is asked for where the owner
can paste it and is not needed for the answer (the lead, 2026-12-01), and after the listen the lead
reads the app's own speech lines in its log instead (design 15.8.6, 15.10.7). The owner comes back
to VisualCommit by Alt+Tab or a click on its title bar, never by a click inside the window, which
would place the focus there or select a row. For each step the owner writes "as expected", or the
words heard: a step whose words differ is written down as heard.
`{date}` is the Date column's own (`yyyy-MM-dd HH:mm`), in UTC, which the start line sets, so that
the dates heard are 9.3.5's (open point 85).

Since D474 (2026-11-29, after the owner's first listen heard no row; design 13.1's ruling 117) the
row is heard because it takes the keyboard focus, and what takes no focus is announced by a UI
Automation notification, where until then both came through polite live regions that Narrator never
reached. Each step names what must be among what is heard, and how it comes: by the focus (the
element that takes the keyboard focus, which Narrator always speaks) or by a notification (D474 (2):
a text that takes no focus, said in its turn or, for a move just made by a key, at once). Narrator
adds words of its own, which no step counts against the app: a window's type ("window"), a
control's type ("button", "edit", "menu item"), "selected" after a list item that is selected and a
word for not selected after one that is not (its strings hold "non-selected"; design 15.6, (e)),
the name of a list, a group or a dialog as context when the focus enters it ("Branches, remotes,
tags and stashes, list", "Commit graph, list", "Command palette"), a list's count of items as
context ("1 item": the commit list holds its focused row alone, design 15.0, "N of M"), a key it
reads from the element ("Ctrl+J"), and "Scan off", its scan mode's state. A help text, such as a
row's `Commit 88d6b91`, is what Narrator's settings call advanced detail: it is read on Narrator+0,
and by itself only when "Read advanced detail, like help text, on buttons and other controls" is on
(on the laptop it is off, as Narrator's settings read on 2026-11-29). If Narrator gives a list item
a position ("1 of 1"), note it: the app gives none (design 15.0, "N of M"). If, as the focus enters
the commit list onto its row (steps 9, 11 and 19), Narrator reads the list as context with its
selected item, so that the row's words come twice, note it as heard: the cold listener's run of the
same build says whether the app gave one focus event there (design 15.6). Coming back to
VisualCommit from the speech recap, Narrator reads the window and the focused element again (for
example "VisualCommit, window" and the row): that is not counted against the step before or after.
Most steps also name what must not be heard; at any step, a row or a text heard twice for one key is
written down as heard. Expected, step by step:

1. The app in front, by the focus: its title, "VisualCommit", and "window" (the owner heard "Visual
   Commit Window" on 2026-11-29), then the focused control, the active tab's button, "repo-ops,
   button". Narrator may add "Scan off". Not to be heard: a row's words or a status text (no row is
   selected and no operation has run).
2. F6 until the graph has the focus. The first F6, by the focus: "Local branches, button", with the
   left panel's list as context ("Branches, remotes, tags and stashes, list"). The second F6 gives
   the graph area: a tab opens with no row selected (the right panel's placeholder), and the graph
   gives the focus to its entry row, the row the first Down selects, not selected (D481; design
   15.1.2). Expected by the focus: the entry row's words, "Working changes"; Narrator may read
   "Commit graph, list" before them as context, with a count of items, "1 item" (the graph lists its
   focused row alone, design 15.0, "N of M"), and may say a word for not selected after them. Note
   what is heard before and after "Working changes". Not to be heard: "No item in view" (on
   2026-11-29 Narrator said it there, the graph then focused with no item in UI Automation, and the
   step was recorded as failed, "Checks by hand"); "selected" after the entry row (no row is
   selected) (open point 86).
3. Down: each next row's name, once, by the focus, which moves to the row (D474 (1)): its subject,
   author, date and refs (9.3.5). The first Down selects the working-changes row on which step 2's
   focus stood: by the focus, "Working changes" again, now selected, with "selected" possibly after
   it (the focus moves to the graph's other row cursor, D481); then "Stash: On main: Experiment,
   {date}, stash@{0}"; "Conflicting change, Test Author, {date}, branch feature/conflict";
   "Fast-forward me, Test Author, {date}, branch feature/ff". Narrator may add "selected" after
   each. Not to be heard: a row twice for one key, "No item in view", "Commit graph" alone in place
   of a row.
4. HEAD's row (one more Down), by the focus: "Main work, Test Author, {date}, current branch main,
   remote branch origin/main, tag v1.1". Narrator+0 here reads its help text, "Commit 88d6b91": note
   whether it does.
5. Home, End, PageDown: each landing row, once, by the focus: Home "Working changes"; End "Initial
   commit, Test Author, {date}"; PageDown on the last row moves nothing, so nothing new is heard (no
   focus change; open point 86). Not to be heard: "Initial commit" again after PageDown.
6. Up until "Main work" is heard (each row once: "Add core…", "Alpha one…", "Alpha two…", "Main
   work…"), then Shift+Down twice, by the focus: "Alpha two, Test Author, {date}, branch
   feature/alpha, remote branch origin/feature/alpha", then "Alpha one, Test Author, {date}".
   Narrator+0 on Alpha one reads its help text, "Commit dff8fbf, 3 commits selected" (9.9 item 3);
   "3 commits selected" is not expected without it. Note what is heard.
7. Down: one row, by the focus, no count: "Add core, Test Author, {date}, tag v1.0".
8. Up to "Working changes": each row once, by the focus, ending "Working changes". Paste the speech
   recap's text, where the owner can.
9. Shift+F10, by the focus: the menu's first item, "Stage all, menu item" (the working-changes row's
   menu, headed `Working changes`, its first item highlighted, D105); Narrator may add its key,
   "Ctrl+Shift+A", a position, and the menu or its heading as context. Esc, by the focus: back on
   the row, "Working changes" (the focus comes back to the row's list item, D474 (1)), with "Commit
   graph, list" as context possibly before it. Not to be heard: "Commit graph, list" alone, or "No
   item in view", which would mean the focus came back to the list and not to its row.
10. A branch clicked in the left panel (`Local branches › feature` opened, then `alpha`). By the
    focus: "feature, button" (the folder keeps its row and its button the name "feature", D462 (3)),
    then "alpha, button", whose help text is the ref's full name, "feature/alpha" (D456 (3));
    Narrator may add the left panel's list as context. By a notification, after the branch row is
    spoken or beside it: its commit's row, "Alpha two, Test Author, {date}, branch feature/alpha,
    remote branch origin/feature/alpha" (D474 (2): the row changed while the focus was not in the
    graph; the folder's click changes no row and gives none). Not to be heard: the row twice;
    "Avalonia.Controls.DockPanel" (open point 93). Note the order of the branch row and the commit's
    row.
11. F6 to the right panel, twice from the left panel. The first F6 gives the graph area, with a row
    exposed, so the focus goes to the row: by the focus, "Alpha two, Test Author, {date}, branch
    feature/alpha, remote branch origin/feature/alpha", with "Commit graph, list" as context
    possibly before it (9.9 item 2 as D474 settles it: the row is the focused element, said once).
    The second F6, by the focus: `FileList`'s first row, the first changed file's row, Alpha two's
    one changed file (phase 6's design 6.6, the mark `FileList`; phase 6's K12 after its step 13).
    That row is a `ChangedFile` button named by the file's own name, not its path: "alpha.txt,
    button" (`ChangedFileRow.Name`; 1.12 and 9.3.6 rename no file row); Narrator may add "Changed
    files, list" as context. Its path, `src/alpha.txt`, is the row's help text (U3's fallback): if
    Narrator reads
    the path, note where. No Tab: Alpha two changed one file, and Tab would leave the list (open point
    86). Not to be heard: Alpha two's row twice at the first F6.
12. Ctrl+Shift+M (the commit message), by the focus: "Summary, edit". By a notification: "Working
    changes" (the command selects the working-changes row while the focus is outside the graph, D474
    (2)); note whether it comes after "Summary, edit" or before it. Shift+Tab to README.md's row, by
    the focus: "README.md, button"; then Tab: "Stage README.md, button" (D425: Tab from a row's own
    button reaches its Stage). Not to be heard: "Working changes" twice.
13. The status bar's toggle, by the focus: "Activity log, button"; Narrator may add "Ctrl+J".
14. Ctrl+Shift+F, by notifications (D474 (2), D463 (1)), whatever has the focus: the result,
    `Fetched from all remotes`, once, and the start, `Fetching from all remotes…`, once before it,
    unless the fetch ended before Narrator had said the start, which the result then replaces (D476:
    a newer text of the status bar takes the place of an unsaid one, and the result names what ran).
    git's stages and percentages are not spoken (D463 (1)), but this local fetch reports none, so
    `StatusBarSpeechTests` alone holds that. Note whether the start is heard. Not to be heard:
    either text twice (the status text's live region is off where the app announces), a percentage,
    the graph's row (the fetch changes no row).
15. Ctrl+F, by the focus: "Search, edit", with the search bar's name as context possibly before it.
    A word (9.3.9 names none; this report takes `alpha`, which matches Alpha one and Alpha two, the
    message search ignoring case; open point 86); Narrator echoes the letters as its settings say.
    Enter, by a notification: the match's row, from the working-changes row the first match, "Alpha
    two, Test Author, {date}, branch feature/alpha, remote branch origin/feature/alpha"; the focus
    stays in `SearchBox`. The row's hint, ", matches the search", is its help text and is not part
    of a notification: it is not expected. Not to be heard: "Search, edit" again after Enter,
    "Commit graph", the row twice. Paste the speech recap's text, where the owner can.
16. Ctrl+Shift+P (the focus in the search box, still open from step 15), by the focus: "Search
    commands, edit", with the palette's name, "Command palette", possibly before it as context.
    Then by a notification, the command highlighted as the palette opens, "Fetch all remotes,
    Ctrl+Shift+F" (D482): the empty list is the commands' own order, Fetch all remotes, Pull, Push
    (phase 6's K10 and 5.6; step 14 ran Fetch all remotes by its key, not from the palette, so it is
    no run of the palette's). Note its order against "Search commands, edit". Down twice, then Up,
    each by a notification, at once: the highlighted command's label and key, "Pull, Ctrl+Shift+L",
    "Push, Ctrl+Shift+K", "Pull, Ctrl+Shift+L". Then "fet", the letters echoed as Narrator's
    settings say, and by a notification, once the typing has paused (300 ms after the last letter):
    the highlighted command, "Fetch all remotes, Ctrl+Shift+F", once ("fet" also lists "Fetch
    origin" after it, which is not said). Then "zz", the box holding "fetzz", which lists nothing:
    by a notification, once the typing has paused, "No matches", once (D482). Esc closes the
    palette, and the focus goes back to the search box: by the focus, "Search, edit". Not to be
    heard: an entry twice for one key, an entry that is not the highlighted one, an entry or "No
    matches" between the typed letters, the same entry twice while the letters keep it highlighted,
    "No matches" twice.
17. Ctrl+,, Down to About, Enter, then Narrator+W: About's texts, the owner's name as `AboutCreator`
    reads it and the version as `AboutVersion` reads it (part A; D398, D409). Each Down is heard by
    the focus, the settings' section buttons. Narrator+W may read more of the window, the graph's
    row among it. Esc closes the settings screen, and the focus goes back to the search box, still
    open from step 15: by the focus, "Search, edit".
18. Ctrl+Tab to the stopped merge's tab. The search bar is the ops tab's and hides with the focus at
    the switch, so the focus goes to the merge's graph area (design 15.2.5, `FocusAfterSwitch`); the
    merge's tab has no row selected, so the focus lands on its entry row: by the focus, "Working
    changes, 1 conflict", not selected, as at step 2 (D481; design 15.1.2, R2), with "Commit graph,
    list" possibly before it as context and a count of items, as at step 2. No status text and no
    notification at the switch (D476: a switch says only a start or a result that ended while its
    tab was not shown, and the merge's tab ran none). Down selects the row: by the focus, the same
    words, "selected" possibly after them, and the stage panel shows. Then the resolver (the
    conflicted file, `notes.txt`, opened from the stage panel): "Next conflict, button", by the
    focus; Narrator may add "Alt+Down". Not to be heard: "selected" after the entry row before the
    Down; a status text at the switch; "No item in view".
19. Back on the graph (the resolver closed by its button `Close the resolver`, the focus given back
    to the graph area), by the focus: the exposed row, "Working changes, 1 conflict". Narrator+Tab:
    the same row's words again, "Working changes, 1 conflict", with "selected" possibly after them
    (ruling 35 as D474 and D481 change it: while the graph has rows the focus is on a row). Not to
    be heard: "Commit graph, list" alone, or "No item in view". Until 2026-12-01 the focus event of
    that return was lost on its way to a client: the row took the focus, but Avalonia 12.1.3 had
    left its automation peer without the route to the window while the resolver hid the graph, so
    a reader would have heard nothing there (launch 13 on 2026-11-30); since D485 the app mends
    that route before each focus event, and the words expected are the same.
20. After step 19 the owner closes VisualCommit by its window (Alt+F4), and the lead waits until the
    window has gone. The lead then makes the second start: the same start line with
    `VISUALCOMMIT_GIT_STAND_IN=none` added beside the isolating variables and
    `VISUALCOMMIT_TIME_ZONE=UTC` (1.14, 13.4 item 16), on the same data folder, which nothing holds
    now. Its two tabs come back, each `New tab` on the first-run screen, as part F's F1 shows a
    restored tab whose git is missing (5.3, "Place"). A start on that folder while the first window
    is still open would only bring that window forward and exit with code 0 (D421; design 4.3.1),
    and show no first-run screen (open point 85). When the window comes to the front by itself, the
    owner touches nothing until Narrator is silent (a window that opens behind another is taken as
    20b, below). Expected since D490 (design 15.13.5), by the focus, once, and no announcement:
    "VisualCommit, window"; then the screen as a group, its name the screen's message, "VisualCommit
    needs Git. VisualCommit works through the Git installed on this computer, and it found none: not
    on the PATH, nor in Git for Windows' usual install folders.", and "group"; then the focused
    button, "Install with winget…, button". In a window in which nothing has had the keyboard focus
    the screen's first button takes it, once and in the active tab, as the screen first shows and
    the window is in front (D492: a window found behind another waits for its front, step 20b),
    without the keyboard's frame, and the app's log says `Start focus front: the window is in
    front.` at Debug and then `Start focus: GitSetupWingetButton.` at Info; the
    screen is a group named by its message, with no help text, so that a reader says the message as
    the focus's context; and a showing whose focus lies inside the screen asks no announcement
    (D490). Noted and no finding: "Scan off"; the window's first element read before the group ("New
    tab, button", or the restored tab's folder name), when Narrator read the window before the focus
    came, as long as the group and the button follow. Not to be heard: the message twice; "custom"
    (the screen's type before D490, which Narrator said in the third listen); "New tab, button" as
    the last words; an announcement of the title or the body after the button. Until 2026-12-06 the
    step expected the window and the tab's button by the focus, then the title and the body by two
    notifications, each said again until a raise of it was delivered to a client (D486, D488); in
    the second and third listens Narrator spoke neither at any start, though each was delivered
    (design 13.1's rulings 129 and 130), and D490 retired that route. Narrator said so in the
    owner's fourth listen (2026-12-06, on the Release build of `140d794`): as expected (design
    13.1's ruling 134). The owner's page for the fifth listen (2026-12-30) asked for the step again
    on the Release build of D492's merged code (About: 0.1.0 (f8a8605)), a start in front, which
    D492 does not change (design 15.14.5): marked as expected, but the sitting's one start without
    git came up behind another window and is 20b's, so a start in front was not heard on that build.
    It stands on the fourth listen and on the cold listener's starts in front on `f8a8605`, and is
    not asked again (design 13.1's ruling 138).

    20a. The control, after step 20 (and after 20b where the owner can): Shift+Tab once, then Tab
    once. Shift+Tab takes the focus out of the group to the element before the screen's first
    button, whose words are noted; Tab brings it back, and Narrator is expected to say the group's
    message and "group" again before "Install with winget…, button" (design 15.13.5). It tells
    whether Narrator says a group's name as the context at all (design 15.13.6's unknown (4)), and
    so a group it does not speak from a start whose own reading left the context out. The owner's
    page for the fifth listen took the control after 20b, as its step 20c: as expected (2026-12-30;
    design 13.1's ruling 138).

    20b. A start behind another window (the owner's page for the fourth listen took it after step
    21a, from a fresh start; the page for the fifth took it right after step 20): the owner closes
    VisualCommit (Alt+F4), starts it again as for step 20 and at once clicks once on the title bar
    of Explorer's window, so that the app's window opens behind it, waits about five seconds, and
    brings it to the front by its button on the taskbar, the way Narrator was heard at in the third
    listen (a click on its title bar, which was measured to send nothing but `WM_NCACTIVATE`, or
    Alt+Tab, is noted as such if used). Since D492 (design 15.14.2's S2 and 15.14.5) the start focus
    is given only once the window is in front: while the window is behind, the app gives no focus,
    raises no focus event and says nothing, and its log says `Start focus front: the window is not
    in front; the start focus waits for its front.` at Info; within one read of the foreground after
    the window comes to the front (a read every 25 ms, every 100 ms once the wait is two minutes
    old) the look runs, the log says `Start focus front: the window is in front after {n} ms.` and
    then `Start focus: GitSetupWingetButton.`, both at Info, and a reader gets the focus event
    there. What Narrator says at this step with D492's build (the merged code's Release build,
    About: 0.1.0 (f8a8605)) was design 15.14.5's expectation, unheard until the owner's fifth listen
    (design 15.14.6 (1)), which heard it so on 2026-12-30: nothing of VisualCommit while the window
    waited behind another, 17.9 s by the app's log, and the window, the group's message and the
    first button as it came to the front (design 13.1's ruling 138). Expected while the window is
    behind: nothing of VisualCommit, however long it stays there (Narrator says Explorer's own
    words). Expected after the taskbar's button, by the focus, once, and with no announcement: the
    same words as at step 20, "VisualCommit, window", the group's message and "group", "Install with
    winget…, button". Noted and no finding: the taskbar's own words before the app's; "New tab,
    button" read first, when Narrator reads the window before the focus comes, as long as the group
    and the button follow; "Scan off". A finding: any word of the app's window, its message or its
    button while Explorer's window is in front; nothing of the screen at the front; the message
    twice; "custom"; "New tab, button" as the last words; an announcement of the title or the body
    after the button. From D490 until D492 (both 2026-12-06) the focus was given at the same moment
    whether or not the window was in front, and this step noted the words heard while the window was
    still behind as no finding; in the owner's fourth listen Narrator said them at once, with
    Explorer's window in front, the owner marked the step DIFFERENT, and the probe start that waits
    for the front was marked as expected (design 13.1's ruling 134; "Changes to expected results").
    Until 2026-12-06 a start behind was step 20's own case, its two start texts held until the
    window came to the front and said after the click (D487); D487's release stays, for a text asked
    while the window is behind, and no text of a start needs it now. Also asked after 20b: the
    speech recap of both starts, and whether "Scan" or "Scan off" was heard at each (design
    15.13.5).

21. From the screen's first button, which has the focus since step 20 (after 20a's Tab, again), Tab
    three times, one at a time, each by the focus: "Download Git for Windows, button", "Choose
    git.exe…, button", "Check again, button", none with the group's message again: the Tabs stay
    inside the group (D490). On "Check again" Narrator may add its description, the screen's title,
    "VisualCommit needs Git", which since D490 no longer repeats the name of the group: noted either
    way. Narrator+0 before Enter, noted and not required: the button's help text is the screen's
    title at all times (D463 (3)), and in the second and third listens Narrator answered "No
    advanced information available" there (design 15.12.5; 13.1's ruling 130). Enter: no "Checking…"
    is read while the search runs (the button's text while it is disabled and without the focus; no
    notification says it); if Narrator names the window as the focus leaves the button, note it. The
    search ends on the same state and the focus is given back to the button, which Narrator, already
    on it, does not read again; then, by a notification, the screen's title, "VisualCommit needs
    Git", once for the press, and once more for a second Enter (D489, which changes D476 here;
    `GitSetupSpeechTests` and the cold listener's `Cold_first_run` hold it, and the third listen
    heard it so). Note what is heard, and, if no description follows on Narrator+0, how Narrator's
    setting "Read advanced detail, like help text, on buttons and other controls" stood. Not to be
    heard: "Checking…", the body, the title twice for one Enter, the title other than after an Enter
    or as "Check again"'s description, the group's message on a Tab inside the screen. Until
    2026-12-06 the step began with Tab from the tab's button, nine Tabs with two tabs restored
    (design 15.13.1), and Narrator could read the screen's name, then its title, as the context when
    Tab entered the screen.

    21a. Shift+Tab to "Choose git.exe…" (the button before "Check again"), by the focus: "Choose
    git.exe…, button". Enter, and in Windows' Open dialog (its own words) choose
    `C:\Windows\System32\whoami.exe`, a program every Windows has, which answers `--version` with an
    error of its own and exits. Choose runs the chosen file itself, whatever the stand-in says
    (`GitAccess.ProbeAsync`), and refuses it: `GitSetupError` shows `This Git did not report its
    version. Git said: {first line}` (`GitSetupTexts.ChooseNoVersionFormat`, `{first line}` the
    first line whoami printed; on the laptop on 2026-12-01 the cold listener's notification read
    `This Git did not report its version. Git said: ERROR: Invalid argument/option - '--version'.`,
    `…/gate/narrator/start/merge/rows-then-first-run-01.run.txt`), nothing is written into
    `settings.json`, and the focus comes back to "Choose git.exe…". As the dialog closes Narrator
    may read the window again, "VisualCommit, window", and, since D490, the group's message and
    "group" before the button, the focus coming back into the group from another window (design
    15.13.5; 15.13.8's limit 2). By the focus: "Choose git.exe…, button", with the refusal as its
    help text (D463 (3); `OutcomeAtFocusTests`). Then by a notification, after the button: the
    refusal, `This Git did not report its version. Git said: {first line}`, once; "Checking…", the
    error line's text while the file is probed, may come before the button, or be replaced by the
    refusal unsaid (D476). Narrator+0 on the button after the refusal: noted, and this time written
    down, the refusal or "No advanced information available" (added on 2026-12-06; in the third
    listen the answer was not written, design 13.1's ruling 130; in the fourth the refusal was not
    produced, ruling 134; the page for the fifth asked for it once more, reaching the button by two
    Tabs from the screen's first button after its step 20c, with `whoami.exe` chosen in the Open
    dialog, and again Windows' dialog chose nothing and no refusal was produced, so the question is
    dropped, and nothing rests on it, ruling 138). Note what is heard and in which order. Not to be
    heard: the refusal twice, the refusal cut short by the button. Paste the speech recap's text,
    where the owner can.

The single-instance notice is not in the walk-through. After an unanswered try its status, `It still
did not answer.`, is announced on Windows (D474 (2)), and Try again gets the focus back, described
by that status (its help text, the notice's `StatusLine`, none before an unanswered try; D463 (3)).
An unanswered try needs a process that holds the data folder's `instance.lock` and answers nothing,
as part I's launch 5 does in its test process (the file opened with `FileShare.None`, no
`instance.json`); the walk-through stages none. What a reader is told there is held by
`InstanceNoticeSpeechTests` (the announcement, headless, with a recorder), the cold listener's
`Cold_notice_status` (the notification in the real window, from the notice's own provider), and,
without the backend, `InstanceNoticeLiveRegionTests` (the status, a polite live region that a client
reaches only once a try went unanswered, and the focus back on Try again); `OutcomeAtFocusTests`
holds the focus event on Try again with the status as its description, as it holds Choose's, Check
again's and the settings row's Browse's, each event read as Windows' bridge takes it
(`ClientWalk.RecordFocus`) and each button's name its own. Browse is described by the row at all times
(`GitProgramViewModel.BrowseHelpText`): by its status while it has one, its refusal or `Checking…`,
else by its path and its note joined by a full stop and a space, so that a reader is told what the
row shows on Tab onto it (for the git found on the PATH, `C:\Program Files\Git\cmd\git.exe. Found on
the PATH.`), after a Browse that passes and after the row's "Use the Git on the PATH" pressed by the
keys, which gives Browse the focus (`FirstRunFocusTests`). Until step 19's second round (`ff510ad`,
merged at
`950ca7d`) none of these buttons had a description, and `InstanceNoticeLiveRegionTests` alone held what
a reader is told at the notice; until its third round (`afa6a5e`, merged at `c9c3279`) Browse had none
without a status.

A second unanswered try announces the status again, as every unanswered try does (D489, 2026-12-06):
Try again is given the focus back, but a reader that is already on it says nothing at that focus
event, as the owner heard at step 21's "Check again" in the second listen, and the status as its
help text is read only on Narrator+0 or with advanced detail on. Until then a second try announced
nothing (a limit the lead had accepted on 2026-11-30, design 15.3.8). Without the backend the limit
stays (design 15.12.5).

Silence where a row is expected after a key with the focus in the graph (steps 2 to 9, 11, 18, 19)
means that Narrator did not speak a focus change onto the row; silence where a notification is
expected (steps 10, 12, 14, 15, 16, 21 after Enter, 21a) means that Narrator did not speak a
notification. Either is the finding that would reopen D474 (ruling 117, "What would reopen it").
Since D490 the first-run screen at steps 20 and 20b is heard by the focus and its context: silence
there, the window and the button without the screen's message, or "New tab, button" last, is a
finding against D490 (design 15.13.6 (a) and (b)); since D492 so is any word of the app's window,
its message or its button at step 20b while another window is in front (design 15.14.5). The cold
listener in the same build's real-window pass says whether the event arrived (its run.txt), the
app's log says whether a notification was raised (its `speech:` lines, which hold no word, design
15.1.8) and, at steps 20 and 20b, whether the start focus was given (`Start focus:
GitSetupWingetButton.` at Info, or at Debug why none was) and, since D492, whether the window was in
front at the look (design 15.14.2's log; the lines' words are `StartFrontWait`'s, and none holds a
word of the screen). A start in front writes `Start focus front: the window is in front.` at Debug
and then the look's line. A start behind writes `Start focus front: the window is not in front; the
start focus waits for its front.` at Info as its wait begins, `Start focus front: the window is in
front after {n} ms.` at Info at the read that finds the window in front, `{n}` the wait's length in
whole milliseconds, and then the look's line; the first two come twice, and no fault, when that read
found the window in front while Avalonia still held it inactive and it was behind again at its
activation. A window closed while it waits writes `Start focus front: the window closed before it
came to the front.` at Debug and no look's line; a read of the foreground that throws writes `Start
focus front: the foreground could not be read ({type}); the start focus looks as if the window were
in front.` at Warning, `{type}` the exception's type's name, and the look follows. A look's line
before the front line at a start behind is a fault of the product, whatever was heard (design
15.14.5). The speech recap, where the owner pasted it, says what Narrator took: so an event that was
never raised is told from one that Narrator did not speak (design 15.13.6 (a)). Until 2026-12-06 the
app's speech lines also said at step 20 how each start text ended (consulted at which try, with
which calls, its "not delivered" lines, or a guard's or bound's Warning; D486, D488; design 15.8.6,
15.10.7), which the lead read after the second and third listens; since D490 a start whose focus is
given asks no start text, and the lines of a start text's tries, its delivery, its drop and the
guard's and bound's Warnings are no longer written. The silences this text expects (step 5's
PageDown on the last row; no "Checking…" at step 21) are no finding; at step 2 "No item in view" is
a finding against D481's route, as silence is. The owner's first listen, on 2026-11-29, is recorded
under "Checks by hand", and the second's, the third's and the fourth's step by step beside it
(2026-12-06, the fourth on the build of D490's merged code), and so is the fifth's (2026-12-30, on
the build of D492's merged code, About: 0.1.0 (f8a8605)).

#### Texts these checks rely on (part U)

New in 8a (§9): the names of 1.12's table, word for word, with the formats `Stage {0}`, `Discard {0}`,
`Unstage {0}` (`StageFileFormat`, `DiscardFileFormat`, `UnstageFileFormat`, over `ChangedFileRow.Key`),
`Show {0} in the graph` and `Stop soloing {0}` (`ShowRefFormat`, `StopSoloingRefFormat`, over the ref's
full name, the string the row's tooltip shows for a branch or a tag, `RefItemRow.ToolTip`, or a
property of its own that holds the same; open point 75), constants of `AutomationNames` (9.3.6). The
row's words, public constants of `GraphRowSpeech` (9.3.5): a commit `{subject}, {author}, {date}`, then
`, {label}` per label in drawing order: `current branch {name}`, `branch {name}`, `remote branch
{name}`, `tag {name}`, a stash's own text (`stash@{0}`), `HEAD, detached`; a label with an open
request ` (pull request #12: Add the login form)`, ` (draft pull request
#2: …)`, ` (merge request !21: …)`, Azure DevOps' ` (pull request !21: …)` (no check shows them: the
providers are off); `No message`; `Stash: {subject}, {date}`; the working-changes row's text with ` · `
read as `, `, else `Working changes`; the hint `Commit {short SHA}`, then `, {n} commits selected` while n
≥ 2, then `, matches the search`. The graph's peer keeps today's name `Commit graph` and id `GraphRows`;
the row's id `GraphSelectedRow`, class `CommitGraphRow` (9.3.3). The sweep's rules `empty`, `type name`,
`key text`, `duplicate`, and `AutomationProblem`'s fields (1.12). The branch rows' help text, the
ref's full name (`RefItemRow.ToolTip`; D456 (3)): `feature/alpha` and `origin/feature/alpha` for the
two `alpha` rows (`Phase8aExpectations.U.RefRowHelpTexts`). New with D474 (design 15.1.3, 15.1.4):
the announcements' activity ids `VisualCommit.OperationStatus`, `VisualCommit.GraphRow`,
`VisualCommit.Palette`, `VisualCommit.GitSetup`, `VisualCommit.GitSetupError` and
`VisualCommit.InstanceNotice` (`SpeechActivities`), their processing `All`, `MostRecent` and
`ImportantMostRecent` (`SpeechProcessing`, UI Automation's names), and the palette's spoken words,
an entry's label, then `, ` and its key where it has one, then `, ` and a disabled entry's reason
where it has one (`PaletteEntry.ToolTip`, the row's own help text), and its `No matches`
(`CommandPaletteViewModel.NoMatchesText`, the palette's own text); no other word is new. The
variable `VISUALCOMMIT_SPEECH` and its value `off` (`Speech.Variable`, `Speech.Off`). New with D486
to D488 (design 15.8.2, 15.10.3), as they stood until D490: no word a reader hears; the cold
listener's first-run facts read the app's speech log lines by their fixed words (`ColdHearing`),
among them a raise's "consulted" with its calls' letters and try, "not consulted at try 1", "not
delivered at try {n} … said again.", "dropped", "withdrawn", "held until the window is in front" and
"the window is in front; {n} held raised.", none of which holds an announced word (design 15.1.8).
New with D490 (design 15.13.2): no word a reader hears but the screen's automation name, its own
words joined as it shows them, its title, then `. ` and its body, then a space and its path where
one shows (`GitSetupViewModel.ScreenName`, with `GitSetupTexts.ScreenNameBodyJoiner` and
`ScreenNamePathJoiner`), and a Group's type word, `group`; the app's log line `Start focus:
{AutomationId}.` at Info, or `Start focus: none ({reason}).` at Debug with one of the reasons `an
element has had the focus`, `the focus is on an element`, `a dialog is open` and `no button to take
it` (`ColdHearing.StartFocusPrefix` and `StartFocusNoneReasons` read them); the app no longer writes
the lines of a start text's tries, its delivery, its drop, the guard and the bound, a raise's line
names no try, and the withdrawn line reads `speech: {activity}: withdrawn, N characters.` without
its count of tries (the cold listener reads both forms). New with D492 (design 15.14.2's log): no
word a reader hears; the app's log lines of the start focus's front, each beginning `Start focus
front: ` and holding no word of the screen, `StartFrontWait`'s constants and formats (quoted in
the walk-through's paragraph on the app's log, after step 21a), which the cold listener reads by
copies of its own (`ColdHearing.StartFrontPrefix`, `StartFrontInFront`, `StartFrontNotInFront`,
`StartFrontClosed` and two patterns, for the front line and for a failed read), tied to the app's
words by `ColdListenerRuleTests.The_harness_reads_the_front_lines_in_the_apps_own_words`.

Today's texts the steps pass through, as the code has them on `d2318ba`: the tooltips, help texts and
keys of U3's table (where a control sets no `AutomationProperties.HelpText`, its help text as a client
reads it is its tooltip, by the peer's fallback); the multi-selection panel's `3 commits selected`
(`MultiSelectionViewModel`); the stage panel's `Unstaged files (1)`, `Unstaged files (2)`, `Staged
files (0)`, `Staged files (1)`; the stage rows' tooltips (`ChangedFileRow.RowToolTip`: the path; on a conflicted row `Conflict: click to
resolve it`); the menus' `Hide feature/alpha`, `Solo feature/ff`, `Compare feature/conflict with main`
(`OperationTexts.MenuTexts`, over the branch's name), the working-changes row's menu `Working changes`
with `Stage all`; the confirmation `Discard changes?` with `Discard`; the restore bar's `Discarded
changes to README.md.` and `Restore`; the empty palette's first three entries before any run, `Fetch
all remotes` (Ctrl+Shift+F), `Pull` (Ctrl+Shift+L) and `Push` (Ctrl+Shift+K) (phase 6's K10,
`Phase6Expectations.K.OpsCommands`); the status bar's `Fetching from all remotes…` and `Fetched from
all remotes` (the walk-through's step 14); the search bar's mode `Commits`; the comparison's ends
`From main` and `To feature/conflict` (`CompareViewModel.FromText` and `ToText`), which method 3's
step 3 reads.

The walk-through's words are the texts above, part F's first-run texts (5.3) and part A's About.

#### The real window (part U)

One launch of the 8a pass and the cold listener's eleven, twelve from D486 to D490 (12.3.4 launch
13; design 15.4, 15.8.6, 15.9.4, 15.10.6, 15.13.4; 12.5: of part U's four checks, U1, U3 and U4
repeated, no capture, no twin).

Launch 13, `Check_U_graph_row_and_names` in `Phase8aRealWindowPass.U.cs`, the thirteenth and last
method of `Phase8aOrder`. It reads `RealApp.HighContrastIsOn()` first (12.3.1), starts on a new data
folder D whose session holds one tab on the scenario's copy, dark (`RealApp.Launch(D, session)`),
sized 1100×700 (`Sized`; 200 % on the laptop), the copy declared before the app; it waits on named
conditions with a limit; it takes no capture; run.txt gets its start, its end, every event and every
name it reads (D445); and it ends with the app closed by its window, exit code 0. It presses nothing
of 12.3.2's list. Before the launch, `u-untracked.txt` is written into the work tree of a copy of
`Scenarios.ConflictsStoppedAsync(ConflictsStop.Merge)` (its name and content
`Phase8aExpectations.U`'s, as method 2 writes it).

13. `Check_U_graph_row_and_names` (method 2 is the scripted counterpart of its rows and resolver; no
    twin). Wait until the graph shows its rows below the merge's banner.
    - **The row.** The listener (`RealApp.ColdListener`, the cold listener's recorder) started, the
      window in front (`EnsureForeground`: a click that activates the window gives two focus events,
      design 15.2.9). A real click on display row 1, "Ours edits" (`GraphRowCentreY(1)`, which takes
      the banner into account); wait until the focus is in the graph on the row
      (`RealApp.WaitForGraphFocus`); exactly one focus event from the app since the click, onto
      `GraphSelectedRow` with its name `Ours edits, Test Author, 2026-01-01 12:09, current branch
      main`, and none onto `GraphRows` (a click from outside the graph gives the row the focus in
      one change; design 15.2.2, D479), nor any with the entry row's words, `Working changes, 1
      conflict` (nothing is selected before the click, so the graph exposes its entry row, and the
      press selects before it gives the focus; D481, design 15.4.6). `GraphRows` has exactly one
      child in UI Automation, `GraphSelectedRow`, UI Automation's focused element, its live setting
      Off. Real Up, then real Down twice, one at a time. After each, within 5 s, exactly one focus
      event onto `GraphSelectedRow`, ListItem, class `CommitGraphRow`, selected, its live setting
      Off, with the row's name, from the other runtime id than the focus event before it (the two
      cursors by turns, D474 (1)), and no LiveRegionChanged or notification with a row's words (one
      channel). Then `GraphSelectedRow`'s name and help text are method 2's table's
      (`Phase8aExpectations.U`): after Up `Working changes, 1 conflict` and an empty help text;
      after the first Down `Ours edits, Test Author, 2026-01-01 12:09, current branch main`, `Commit
      da31c97`; after the second `Kinds edits, Test Author, 2026-01-01 12:08, branch feature/kinds`,
      `Commit 3a9de3e`. Each time: `GraphRows` with one child; its Selection pattern holds one
      element, `GraphSelectedRow`; the row's bounding rectangle `WindowLayout.RowHeight` ± 1 high
      (26 ± 1, in `GraphRowsBounds()`'s units; open point 87) and inside `GraphRowsBounds()`; UI
      Automation's focused element `GraphSelectedRow`, of the last focus event's runtime id (ruling
      35 as D474 changes it). run.txt: each move's events as the cold listener writes them.
    - **The names** (1.12), each read through UI Automation, asserted equal to U3's table's name and
      written to run.txt with its `AcceleratorKey`:
      - the resolver's five: a real click on display row 0, the working-changes row (open point 87), and,
        once the stage panel lists it, a real double-click on `notes.txt`'s row (phase 4's way); once
        the resolver shows, `ResolverPreviousConflict`, `ResolverNextConflict`, `ResolverPreviousFile`,
        `ResolverNextFile`, `ResolverCloseButton`; a real click on `ResolverCloseButton`, and a wait
        until the resolver has closed (a real Esc would leave it open: the double-click leaves the
        focus in its result, phase 4's design 11.10; the lead at §9's merge); then, listened to for
        the whole of 5 s, exactly one focus event from the app onto `GraphSelectedRow` with `Working
        changes, 1 conflict`, one channel (selected, its live setting Off, nothing else spoken with
        a row's words), and none onto `GraphRows`, and UI Automation's focused element after it that
        row, of the focus event's runtime id (the walk-through's step 19: the focus given back to
        the graph area lands on the row and rests there; design 15.4.6, D485); when not exactly one
        such event came, UI Automation's focused element after the listen is written to run.txt,
        its id, control type, name and runtime id;
      - a real Ctrl+J; once the activity log shows, `ActivityLogToggle` `Activity log`,
        `ActivityLogClose` `Close the activity log`, and the three splitters, `Resize the left panel`,
        `Resize the right panel`, `Resize the activity log`;
      - a real Ctrl+F; once the search bar shows, `SearchPrevious` `Previous match`, `SearchNext` `Next
        match`, `SearchClose` `Close the search`; a real Esc, and a wait until it has closed;
      - the real pointer onto `u-untracked.txt`'s row in the unstaged list; once its buttons are in the
        window, `Stage u-untracked.txt` and `Discard u-untracked.txt`; a real click on that
        `RowStageButton`; once the staged list holds `u-untracked.txt`, the real pointer onto its row:
        `Unstage u-untracked.txt`. A row that holds the keyboard focus has its buttons in UI Automation
        too (D425; 12.3.5), and a row's buttons are siblings of its `StageFileRow` there, not its
        descendants (`WorkingChangesView.axaml`: the row's `Panel` holds the `StageFileRow` and the
        `rowActions` panel side by side). So each button is found by its id among the shown elements of
        that id (`ShownElements`), as the one whose bounds lie within the vertical extent of the hovered
        row's `StageFileRow` (`RealApp.StageFileRow(list, path)`), never by its name; its Name is then
        asserted equal to the table's and written to run.txt with its `AcceleratorKey`, and a failure
        quotes the name read.
    - The app closed by its window, exit code 0.

Launch 13's runs since the counted round of 2026-11-27, each the lead's, the owner told in the chat:
- 2026-11-30, phase 8a's real-window part whole on `bab03e2`, whose code is `cd6d96a`'s: 12 of 13 in
  6 min 38 s (486 s with the lock). Launch 13 failed at one step, the resolver's close: after the
  real click on `ResolverCloseButton` no focus event onto the graph's row came; UI Automation was
  told of the focus on the Close button at the press and of nothing after the resolver had gone
  (`…/gate/narrator/runs/phase8a-real-run1-bab03e2.txt`, lines 383 to 415). The cause: the focus
  was placed where the design says, on the working-changes row, but Avalonia 12.1.3 had left that
  row's automation peer without its route to the window while the resolver hid the graph, so the
  focus event found no root and reached no client (design 13.1's ruling 122; D485; "Found by the
  gate").
- 2026-12-01, launch 13 alone (`Check_U_graph_row_and_names`, its record's start 00:34:13), on
  `594956e`'s code, the route's repair merged: passed, 1 min 8 s for the run
  (`…/gate/narrator/route-merge/launch13.run.txt`). At the resolver's close by a real click exactly
  one focus event came onto `GraphSelectedRow`, "Working changes, 1 conflict", selected, its live
  setting Off, 582 ms after the click by the event's own time, and UI Automation's focused element
  after it was that row, of the event's runtime id; the click on "Ours edits" and the three moves
  before it gave one focus event onto the row each.
- Not run on the merged code of 2026-12-01 after `start`'s merge (`933d800`): phase 8a's real-window
  part whole, 13 launches.
- 2026-12-03 from 03:50, phase 8a's real-window part whole on `99a6eb3`, whose code is `933d800`'s:
  13 of 13 in 6 min 30 s (398 s with the lock;
  `…/gate/narrator/start/merge/phase8a-part-01.run.txt`). At the resolver's close by a real click
  exactly one focus event came onto `GraphSelectedRow`, "Working changes, 1 conflict", selected, its
  live setting Off, 505 ms after the click by the event's own time, and UI Automation's focused
  element after it was that row, of the event's runtime id.
- 2026-12-07 from 01:35, phase 8a's real-window part whole on `f8a8605`, D492's merged code: 13 of
  13 in 6 min 24 s (393 s with the lock;
  `…/gate/narrator/runs/d492/phase-8a-real-window-f8a86058.run.txt`; design 13.1's ruling 137). At
  the resolver's close by a real click exactly one focus event came onto `GraphSelectedRow`,
  "Working changes, 1 conflict", selected, its live setting Off, 595 ms after the click by the
  event's own time, and UI Automation's focused element after it was that row, of the event's
  runtime id.
- On the Gate commit, `d89af2ee`, in the real-window pass that stands, 2027-01-01, 22:01:38 to
  22:02:15: passed (`…/gate/round-68e13d1/real-window-attempt-2/phase-8a/run.txt`). The click on
  "Ours edits" and the three moves gave four focus events onto `GraphSelectedRow`, one a step with
  the expected words, UI Automation's focused element each time of the event's runtime id. At the
  resolver's close by a real click exactly one focus event came onto `GraphSelectedRow`, "Working
  changes, 1 conflict", selected, its live setting Off, 633 ms after the click by the event's own
  time, and UI Automation's focused element after it was that row, of the event's runtime id. No
  live region's event and no notification came; the 16 names and keys are as U3's table has them;
  exit code 0. It had passed on `68e13d1a` too, on 2026-12-31, in the last round's first pass, which
  Q1 alone kept from standing ("Run").

The cold listener, `Phase8aColdListener` (`ColdHearing`, `RealApp.ColdListener`; D474 (3), D477 as
D490 amends it; design 15.4, 15.13.4), a real-window class of its own beside the 8a pass, outside
`Phase8aOrder`, in every real-window pass, its eleven facts in `Phase8aColdOrder`'s order. It
listens as a screen reader that never reads below what it is handed: focus changes system-wide,
LiveRegionChanged and notifications on the desktop's subtree, each sender's own properties read as
its event arrives; it counts (F) a focus event onto the row's list item, (N) a notification, (L) a
live region's event, each with the expected words; it refuses to run beside Narrator, Magnifier,
Inspect, AccEvent and the other clients `ColdHearing.WarmClientNames` names, and before Windows 10
1709. Each fact starts the app in a fresh process, ends with the app closed and a verdict in run.txt
(`artifacts/visual/phase-8a-cold/real-window/run.txt`), and copies the app's `speech:` log lines
into run.txt after the app's exit, none of which may hold a word it expected; the three first-run
facts also read the app's log for its start focus line, for any speech line of
`VisualCommit.GitSetup` (D490; from D486 to D490 the four first-run facts read from the speech lines
how each start text ended) and, since D492, for its front lines. On Windows with the app's backend a
step requires one channel: the rows by (F) alone, what takes no focus by (N) alone, with the
activity and processing of U4's table, and no (L) anywhere (`Fallback_live_regions` alone, without
the backend, requires (L) where the others require (N), by the one-channel rule's mode for it,
design 15.4.2). Eight facts end with a control that reads the element on purpose and finds its live
setting Off, then repeats the move, which gives what the fact requires and no (L) (in
`Cold_notice_status` a second unanswered try gives the status's notification once more and no (L),
D489); three do not: `Fallback_live_regions` reads its elements on purpose and finds them Polite;
and `Cold_first_run_behind` and `Cold_first_run_registering` meet their start once in a process, so
that a control would run only after a client had reached the app (D487, D490). The three first-run
facts decide who has the front at the start by Win32 alone, before any call of the test's through UI
Automation but the registering fact's listener (`RealApp.FrontStart`, D487; design 15.9.4): in front
as soon as the window exists (one click on its title bar when another window is in front), or kept
behind until one click on its title bar, which since D492 comes once the app's log holds its wait's
line, a second after that line's stamp and not before 3 s after the window's first sight (at most 15
s for the line, then the click all the same; a look's line, an in-front or front line, or a close's
or a failed read's line seen meanwhile ends the waiting at once). They judge the start by
`ColdHearing.StartFocusProblems` (D490; design 15.13.4): before the first key no notification and no
live region's event of the app's; at most one focus event of the app's, onto the screen's first
button as read from UI Automation in the screen's order (none allowed and noted, the focus having
come before a client asked for the window's root; one more onto it after a click that had to bring
the window back), and none onto another element, the app's own window among them; UI Automation's
focused element that button, and its context in the control view, its first ancestor that a reader
does not pass over as layout (an unnamed Pane of the app's without an id, the screen's own scroll
viewer, is passed over), the element `GitSetup`, a Group ("group"), named by the screen's message,
with no help text; and in the app's log exactly one line `Start focus: {that button}.` and no speech
line of `VisualCommit.GitSetup`. Since D492 (design 15.14.4, as built: design 13.1's rulings 135 and
136) they also judge the app's front lines over the whole log by `ColdHearing.StartFrontProblems`,
against its first look's line: a line of a closed wait, of a failed read or in none of the forms is
a problem, and so is a front line after the first look's line; the in-front line must be at Debug,
the wait's and the front line at Info. At a start in front (`Cold_first_run`,
`Cold_first_run_registering`) the lines hold either of two forms, which one noted: the in-front line
alone (the window in front at the look); or the wait's line and then the front line (the look came
before the window was in front), a pair that may repeat, its count noted, when the window was behind
again at an activation after its front (ruling 135 (1)). For one pair, when the start's own click on
the title bar came after the wait's line, the front line is stamped at or after that click. The
check's click before the first key (`EnsureForeground`) is noted against the two lines and not
judged: the check clicks only when it finds the window behind just before the first key, which can
be after the window came in front and its wait ended (ruling 136 (1)). The start kept behind
(`Cold_first_run_behind`) is judged more strictly. Before its click
(`ColdHearing.BeforeTheClickProblems`): no notification, no live region's event and no focus event
of the app's; no event whose sender's process could not be read and that carries one of the screen's
main buttons' ids, the screen's or the speech window's id or `VisualCommit.GitSetup`'s activity
(ruling 136 (2)); in the log no look's line, no in-front or front line, and exactly one wait's line.
After it: exactly one focus event of the app's, onto the screen's first button
(`ColdStartSeen.FocusEventRequired`); over the whole log the one wait's line stamped before the
click's down, exactly one front line stamped at or after it, the look's line after the front line,
and no in-front line. From D486 to D490 `Cold_first_run_unconsulted` was a fourth first-run fact,
with no listener, reading from the app's log alone that a start text no client consulted was dropped
at its limit; D490 removed it with its subject.

| Fact | Check | What it does | What it requires | Outcome |
|---|---|---|---|---|
| `Cold_rows` | U1, U4 | the walk-through's steps 1 to 9 and 12 on "ops" with README.md changed, the listener registered before the start, then two and five Downs in one input; F6 into the graph first | step 1: no (N) and no (L) before the first key; step 2: one (F) onto the entry row, `Working changes`, not selected, and no focus event onto `GraphRows` (D481; on the old code the graph itself took the focus there, a List named `Commit graph` with no item, `base-run.txt`); each of the 21 moves that land on a row: one (F) with its words, by turns, the first, Down from the entry row, `Working changes` again, selected, UI Automation's focus on the row, at steps 4 and 6 its help text the row's hint; PageDown on the last row nothing; step 9: Shift+F10 a focus event onto `Stage all`, Esc one (F) "Working changes"; step 12: Down to the stash's row, F6 to the right panel, then Ctrl+Shift+M: a focus event onto `CommitSummary`, then one (N) `VisualCommit.GraphRow` "Working changes", and Shift+F6 back into the graph one (F) "Working changes"; two Downs in one input: two (F) in order; five: in order, the last on the row the selection rests on | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); its control held |
| `Cold_tab_switch` | U1 | two tabs on two copies of "ops", the second's history loaded before the first key; Ctrl+Tab between them with the focus in the graph, on their entry rows before any Down, on the working-changes row and on "Main work" in both (one key in both tabs), and with the focus in the left panel | with the focus in the graph: one (F) with the new tab's row at each switch, by turns, also when the key is the same; to a tab with no row selected: one (F) onto its entry row, `Working changes`, not selected, and none onto `GraphRows` (D481); with the focus elsewhere: no row and no status announced | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); its control held |
| `Cold_row_elsewhere` | U4 | the walk-through's step 15: Ctrl+F, `alpha`, Enter, F3, Shift+F3 | each: one (N) `VisualCommit.GraphRow`, `MostRecent`, the row's words; no (F) onto the row; the focus kept in `SearchBox` | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); its control held |
| `Cold_ref_click` | U4 | the walk-through's step 10 by the real mouse: `main`, the folder `feature`, `alpha` | `main` and `alpha`: one (N) each, as above, the branch row's focus event first; the folder: nothing | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); its control held, its steps not cold by design |
| `Cold_status_bar` | U4 | the walk-through's step 14: Ctrl+Shift+F | the start and the result: one (N) each, `VisualCommit.OperationStatus`, `MostRecent`, in order | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); its control held |
| `Cold_palette` | U4 | the walk-through's step 16: Ctrl+Shift+P, Down, Down, Up, `fet`, `zz` | at the opening one (N) `VisualCommit.Palette`, `MostRecent`, `Fetch all remotes, Ctrl+Shift+F`, after the box's focus event; each move one (N) `VisualCommit.Palette`, `ImportantMostRecent`, `Pull, Ctrl+Shift+L`, `Push, Ctrl+Shift+K`, `Pull, Ctrl+Shift+L`; the typed word: none before the last letter, then once the typing has paused exactly one (N) `MostRecent`, `Fetch all remotes, Ctrl+Shift+F`; `zz`: none before the last letter, then once the typing has paused exactly one (N) `MostRecent`, `No matches`; the focus kept in the box | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); its control held |
| `Cold_first_run` | U4 | the walk-through's steps 20 to 21a: a start with no git (the stand-in `none`) on two restored tabs, the listener registered before it, the window in front as soon as it exists; Attach's span noted; Tab to Check again; Check again; Choose with `whoami.exe` | at start, before any key, the start focus (D490): no (N) and no (L) of the app's; at most one focus event of the app's, onto the screen's first button, `GitSetupWingetButton` with winget found; UI Automation's focused element that button, its context `GitSetup`, a Group named by the screen's message, with no help text; exactly one `Start focus: GitSetupWingetButton.` in the app's log and no speech line of `VisualCommit.GitSetup`; when the window came in front against that line noted; since D492 the log's front lines before that line, in one of two forms, which one noted: `Start focus front: the window is in front.` alone, or the wait's line and then the front line, `… in front after {n} ms.` (the look came before the window was in front), a pair that may repeat, its count noted (ruling 135 (1)); for one pair, when the start's own click on the title bar came after the wait's line, the front line at or after that click; the check's click before the first key noted against the lines and not judged (ruling 136 (1)); Tab to Check again in exactly as many presses as the screen's buttons before it, as read (three with winget found), another number a problem judged, not a stop; Check again: no `Checking…`, the focus back on it with the title as its help text, then one (N) `VisualCommit.GitSetup`, `MostRecent`, the title, after that focus event (D489); Choose: the focus back on Choose with the refusal as its help text, then the last (N) `VisualCommit.GitSetupError`, `MostRecent`, the refusal, with no focus event of the app's after it. Until D490 it required at the start one (N) of the title and one of the body and read how each start text ended (D486, D488), and took the Tabs to Check again unjudged, at most twelve | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); its control held; the window in front by itself and the first form of the front lines in both |
| `Cold_first_run_behind` | U4 | a start with no git on one restored tab, kept behind (`LockSetForegroundWindow` before the start, the window made topmost without activation), the listener registered before it; one real click on the title bar once the app's log holds its wait's line (`Start focus front: the window is not in front; the start focus waits for its front.`): a second after that line and not before 3 s after the window's first sight, at most 15 s for the line, a look's line, an in-front or front line, or a close's or a failed read's line seen meanwhile ending the waiting at once (until D492 it waited for the start focus line) | the start's condition: the window not the foreground window at any read, the last just before the click (not met: the fact fails and nothing is clicked); before the click (D492): no (N), no (L) and no focus event of the app's, and no event whose sender's process could not be read that carries one of the screen's main buttons' ids, the screen's or the speech window's id or `VisualCommit.GitSetup`'s activity (ruling 136 (2)); no `Start focus:` line and no in-front or front line in the app's log, and exactly one wait's line there (the start focus waits for the front, and nothing goes out while the window is behind); after the click: no (N), exactly one focus event of the app's, onto the screen's first button, none onto another element; UI Automation's focused element that button in its group, named by the screen's message, with no help text; over the whole log exactly one `Start focus: GitSetupWingetButton.` and no speech line of `VisualCommit.GitSetup`, the wait's line before the click, the front line (`… in front after {n} ms.`) at or after it and the look's line after the front line; noted: the milliseconds from the click to the front line and to the focus event. From D490 until D492 the focus was given while the window was behind: a focus event before the click was noted and not judged, the start focus line was required before the click, and none or one focus event was allowed after it. Until D490 it required the two start texts held until the click and heard once each after it (D475's release at the front, D487) | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); kept behind in both; no control, by design |
| `Cold_first_run_registering` | U4 | a start with no git on one restored tab, in front as soon as the window exists, no listener before the start: the listener's registration begun at the window's first sight, on a thread of its own, so that the start focus is given while a client registers | before any key, the start focus as `Cold_first_run` holds it: UI Automation's focused element the screen's first button in its group, named by the screen's message, with no help text; at most one focus event of the app's onto it (none noted: the focus came before the registration could be told of it); no (N), no (L); the log's `Start focus:` line and no speech line of `VisualCommit.GitSetup`; since D492 the log's front lines before that line, in one of the two forms `Cold_first_run` allows, which one noted; noted, not judged: when the window came in front and the registration's begin and end against that line. Until D490 it required the start texts heard once each and read how they ended (D488) | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); no control, by design |
| `Cold_notice_status` | U4 | an unanswered try at the notice, the data folder's `instance.lock` held by the test, as part I's launch 5 | the focus back on Try again with the status as its help text, then one (N) `VisualCommit.InstanceNotice`, `MostRecent`, `It still did not answer.`, with no focus event of the app's after it; exit code 2 by Close | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); its control held |
| `Fallback_live_regions` | U1, U4 | `VISUALCOMMIT_SPEECH=off`, no backend, as on macOS and Linux: the status text and the row read on purpose, a fetch, the search's F3, Down in the graph | the fetch's start and result: one (L) each from `OperationStatus`, no (N); F3: one (L) from `GraphSelectedRow`, no (N); Down in the graph: one (F) and no (L) | PASS in the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit) and in the class's whole run before it (2026-12-31, on `68e13d1a`); warm by design, no control |

The listener's base run, on `750eb33`'s code on 2026-11-29 (kept outside the repository,
`D:/Projects/Personal/phase8-work/gate/narrator/runs/base-run.txt`), failed in all three of its
facts of then, `Cold_rows` on 21 of the 21 moves that land on a row, `Cold_status_bar` on the start
and the result, `Cold_row_elsewhere` on the search's Enter, while each warm control held with a
LiveRegionChanged once the element was read on purpose: the owner's silence reproduced, and the
proof that the listener hears (design 13.1's ruling 117).

The runs since, each the lead's, the owner told in the chat before each; their records are outside
the repository in `D:/Projects/Personal/phase8-work/gate/narrator/`:
- **The first run on the fix**, the class whole with its nine facts of then, on `ccd0c36` (proof
  merged at `9d469b0`; before D485 to D488), 2026-11-30 from 18:27, 6 min 10 s (380 s with the lock;
  `runs/cold-run1-ccd0c36.txt`): 8 of 9 verdicts PASS. `Cold_rows` held each of its moves as one
  focus event onto the row (two Downs in one input gave exactly two focus events 3 ms apart, five
  gave five within 18 ms, the last on the row the selection rests on); `Cold_tab_switch`,
  `Cold_row_elsewhere`, `Cold_ref_click`, `Cold_status_bar`, `Cold_palette`, `Cold_notice_status`
  and `Fallback_live_regions` held, each on one channel with its control held. `Cold_first_run`
  failed at its start: the first-run screen's title and body were raised (HRESULT 0) 0.57 s after
  the window's backend was made, and the listener, registered before the process started, heard
  neither; what came later in the fact was heard (Check again, Choose's refusal, the control). The
  fault was the app's ("Found by the gate", the start texts).
- `Cold_first_run` alone three times more, on `bab03e2` (code `cd6d96a`'s), 2026-11-30: heard,
  lost, heard (`runs/cold-firstrun-rep1..3-bab03e2.txt`); with the first run, two starts of four
  lost the start texts, 0.57 s and 0.99 s after the window's backend line, where the runs that
  heard them raised them 1.07 s and 1.09 s after it.
- **On scratch merges of `start`'s two builds, never merged** (2026-12-01, 02:17 to 07:50;
  `start/try/`, `start/try2/`, `start/try3/`): the runs that found the hold never released for a
  window started behind (D487) and the consult of four calls taken for a delivery (D488), and then
  nine runs of the first-run facts that passed with each start text heard exactly once (design
  13.1's rulings 124 to 126). They were not the phase's code.
- **On the merged code** (`933d800`'s, `start`'s product and proof merged; 2026-12-01, 09:22 to
  09:25; `start/merge/`), with the project's classes that open no window first, 162 of 162
  (`ColdListenerRuleTests` 96 among them):
  - `Cold_first_run_registering`: PASS (23 s for the run). The window came to the front by the
    start's click on its title bar; the title was raised into the half-made connection and found
    not delivered at tries 1 to 4 (each `OOHO`), delivered at try 5, 693 ms after the wait began
    (`OOHOOO`); the body was delivered at its first raise; each heard by the listener once, the
    title first. The run exercised the amendment (D488) once and met the race.
  - `Cold_first_run_behind`: PASS (23 s). The window was not the foreground window at any of six
    reads after its first sight (`LockSetForegroundWindow` failed, as it does when the test has no
    right to the front, design 15.9.4, and the app started behind all the same); the log held the
    two "held until the window is in front" lines; after one real click on the title bar the log's
    "the window is in front; 2 held raised." came 97 ms after the click's end, each text delivered
    at its first raise and heard once, the title first.
  - `Cold_rows` then `Cold_first_run` in one test process: both PASS (1 min 57 s for the two).
    `Cold_first_run`'s window came to the front by itself; its title and body were delivered at
    their first raise (`OOHOOO`) and heard once each, the title first; Check again and Choose held
    as the row says, the refusal heard as `This Git did not report its version. Git said: ERROR:
    Invalid argument/option - '--version'.`; neither the fix (D486) nor the amendment (D488) was
    exercised in that start.
- **The class whole on the merged code** (2026-12-03 from 03:43, on `99a6eb3`, whose code is
  `933d800`'s; `start/merge/cold-whole-01.run.txt`): 12 of 12 verdicts PASS, in 6 min 33 s (448 s
  with the lock and the build). Eight facts ran there on the merged code for the first time:
  `Cold_tab_switch`, `Cold_row_elsewhere`, `Cold_ref_click`, `Cold_status_bar`, `Cold_palette`,
  `Cold_first_run_unconsulted`, `Cold_notice_status` and `Fallback_live_regions`.
  - `Cold_first_run`, after the six facts before it in the same test process, found the window in
    front by itself; its title and body were delivered at their first raise (`OOHOOO`) and heard
    once each.
  - `Cold_first_run_unconsulted`: the title not consulted at try 1 and dropped after 10,047 ms in
    front and 66 tries, the body dropped with 0 tries, the speech window destroyed with 0
    `WM_GETOBJECT` answered.
  - `Cold_first_run_behind`: `LockSetForegroundWindow` succeeded, and the window was not the
    foreground window at any of six reads after its first sight; after one real click on the title
    bar the log's "the window is in front; 2 held raised." came 53 ms after the click's end, each
    text delivered at its first raise and heard once, the title first.
  - `Cold_first_run_registering`: the window came in front by itself and the run met the race: the
    title was found not delivered at tries 1 and 2 (each `OOHO`), delivered at try 3, 344 ms after
    the wait began, the body at its first raise; each heard once, the title first. The run
    exercised the amendment (D488) once.
- **The two facts D489 changes, on its code** (2026-12-06 at 05:15, on `d7b7c0c`'s tree before its
  commit; `again/cold-two-01.run.txt`; the owner told in the chat, the laptop idle for 22 minutes):
  `Cold_first_run` and `Cold_notice_status` in one command, 2 of 2 verdicts PASS, in 1 min 38 s (109
  s with the lock). `Cold_first_run`'s "Enter on Check again": one more search logged, the focus
  event onto the button 26 ms after the key with the title as its help text, then the title's
  notification (`VisualCommit.GitSetup`, MostRecent) 7 ms after it, counted once.
  `Cold_notice_status`: at the first unanswered try the status's notification 28 ms after the focus
  event onto Try again; at the control's second try the status once more, 7 ms after the focus
  event, and no live region's event. The other ten facts did not run on this code.
- **D490's three first-run facts and `Cold_notice_status`, on its merged code** (2026-12-06 from
  16:04, on `140d794`: `focus` and `retire` merged at `bcc4a40`, `cold` at `1e13baf`, and the lead's
  fix of ruling 131; the owner told in the chat; its run.txt kept as
  `runs/d490/cold-first-run-facts-140d794-1604.run.txt`): 4 of 4 verdicts PASS, in 1 min 54 s (158 s
  with the lock and the build); the other seven facts did not run on that commit. The class with its
  eleven facts first ran whole on 2026-12-31, on D492's code (below).
  - `Cold_first_run`: the window came in front by the click on its title bar; at the start no
    notification and one focus event of the app's, onto `GitSetupWingetButton`; UI Automation's
    focused element that button; one ancestor passed over as layout, an unnamed Pane whose type's
    word is "scroll viewer"; the context `GitSetup`, a Group ("group"), named "VisualCommit needs
    Git. VisualCommit works through the Git installed on this computer, and it found none: not on
    the PATH, nor in Git for Windows' usual install folders.", its help text empty; the log's `Start
    focus: GitSetupWingetButton.` at Info, 517 ms after the first read that found the window in
    front; three Tabs to Check again; at Enter one more search and the title's notification 7 ms
    after the focus event onto the button; Choose's refusal 3 ms after the focus event onto Choose;
    the control held.
  - `Cold_first_run_behind`: kept behind, none of the reads of the foreground after the window's
    first sight, the last just before the click, finding it in front; the start focus line logged
    while the window was behind; one focus event of the app's onto the button while behind, noted
    and not judged; at the click no further focus event (allowed); UI Automation's focused element
    the button in its group, named by the message, its help text empty; no notification.
  - `Cold_first_run_registering`: the window came in front by itself; one focus event of the app's
    onto the button; the start focus line logged while the listener's registration ran, 598 ms after
    its begin and 487 ms before its end; no notification.
  - `Cold_notice_status`: at the first unanswered try the status's notification 32 ms after the
    focus event onto Try again; at the control's second try the status once more, 6 ms after it, and
    no live region's event.
- **D492's three first-run facts and `Cold_notice_status`, on its merged code** (2026-12-07 from
  01:28, on `f8a8605`, whose code is the merges' (`atfront` merged at `109ce4c`, `atfront-proof` at
  `3d318ee`); the owner told in the chat; the display scaling 200 %, the work area 1500×952; its
  run.txt kept as `runs/d492/cold-first-run-facts-f8a86058-0128.run.txt`; design 13.1's ruling 137):
  4 of 4 verdicts PASS, in 2 min 14 s (276 s with the lock and the build), their first run on D492's
  code.
  - `Cold_first_run`: the window came in front by the start's click on its title bar (its down at
    01:30:51.213), and the check before the first key found it in front and clicked nothing; the
    first form, `Start focus front: the window is in front.` at Debug at 01:30:51.947, then `Start
    focus: GitSetupWingetButton.` at Info at 01:30:52.075; one focus event of the app's, onto the
    button; UI Automation's focused element that button, its context past the unnamed scroll viewer
    `GitSetup`, a Group named by the screen's message, its help text empty; three Tabs to Check
    again; at Enter one more search and the title's notification 10 ms after the focus event onto
    the button; Choose's refusal 5 ms after the focus event onto Choose; the control held.
  - `Cold_first_run_behind`: kept behind, `LockSetForegroundWindow` succeeded and another program's
    window was in front at each of the six reads of the foreground after the window's first sight,
    the last just before the click; the app's wait's line at Info at 01:31:43.184, 554 ms after the
    window's first sight, and the log read at +3,000 ms held that one wait's line and no start focus
    line; before the click no focus event, no notification and no live region's event of the app's;
    the click's down at 01:31:46.195, 3.0 s after the wait's line; `Start focus front: the window is
    in front after 3084 ms.` at Info 72 ms after the down, and `Start focus: GitSetupWingetButton.`
    at Info 63 ms after the front line; exactly one focus event of the app's, onto the button, 134
    ms after the down on the listener's clock (on the probe build 104 ms, design 13.1's ruling 132);
    UI Automation's focused element the button in its group, named by the message, its help text
    empty; no notification.
  - `Cold_first_run_registering`: the window in front by itself, no click; the first form, the
    in-front line at Debug at 01:31:58.968; the look's line at 01:31:59.006, 612 ms after the
    listener's registration began and 777 ms before it ended; one focus event of the app's onto the
    button; no notification.
  - `Cold_notice_status`: at the first unanswered try the status's notification 63 ms after the
    focus event onto Try again; at the control's second try the status once more, 6 ms after it, and
    no live region's event; exit code 2 by Close.
- **`Cold_rows` then `Cold_first_run` in one command, on D492's merged code** (2026-12-07 from
  01:32, on `f8a8605`; `runs/d492/cold-rows-first-run-f8a86058-0132.run.txt`): 2 of 2 verdicts PASS,
  in 1 min 58 s (134 s with the lock). `Cold_first_run`'s window came in front by itself, found so
  by the read at its first sight, with no click, as at a user's start: the first form (the in-front
  line at Debug at 01:34:33.532, the look's line at 01:34:33.584); one focus event of the app's onto
  the button; Check again's title 5 ms after the focus event onto the button and Choose's refusal 6
  ms after the focus event onto Choose. No start in front met the second form, a wait before the
  front, in these two runs: it is held by the rule tests alone.
- **Not run on the merged code before the second listen**: design 15.8.6's and 15.10.6's repeated
  runs of the first-run facts.
- **The class whole, and `Cold_rows` then `Cold_first_run` three times, before the gate's pass**
  (2026-12-31, 02:41 to 02:59, on `68e13d1a`, whose code is D492's; the owner told in the chat
  before each; the run.txt files in `…/gate/round-68e13d1/cold-whole/` and `cold-pair-1/` to
  `cold-pair-3/`): 11 of 11 verdicts PASS in 6 min 55 s (571 s with the lock and the build), the
  first whole run of the eleven facts, then 2 of 2 three times, in 2 min 4 s, 2 min 11 s and 2 min 8
  s. The display was the laptop's two external monitors at 100 %. In all four runs `Cold_first_run`
  found its window in front by itself, the first form of the front lines. `Cold_first_run_behind`
  was kept behind at each of its five reads, with one wait's line, and its front line (`… in front
  after 3174 ms.`) came 50 ms after the click's down (design 13.1's ruling 141). The class passed
  whole again in the last round's first real-window pass, that morning.
- **The class whole in the real-window pass that stands** (2027-01-01, 22:09:28 to 22:14:46, on
  `d89af2ee`, the Gate commit; display scaling 200 %, the work area 1500×952;
  `…/gate/round-68e13d1/real-window-attempt-2/phase-8a-cold/run.txt`): 11 of 11 verdicts PASS. None
  of the 13 programs the class looks for (`ColdHearing.WarmClientNames`) was running before a start
  or at the end of a cold part, and every notification raised was consulted, none withdrawn, held
  for the front or not raised.
  - `Cold_rows` (60.0 s), `Cold_tab_switch` (35.1 s), `Cold_row_elsewhere` (29.1 s),
    `Cold_ref_click` (28.2 s), `Cold_status_bar` (16.5 s) and `Cold_palette` (48.3 s): every step
    heard on exactly one channel, each control held.
  - `Cold_first_run` (35.0 s): the window came in front by itself, with no click; the first form,
    the in-front line at Debug at 22:13:08.391, then `Start focus: GitSetupWingetButton.` at Info at
    22:13:08.427; one focus event of the app's, onto the button, its context `GitSetup`, a Group
    named by the screen's message, its help text empty; three Tabs to Check again; the control held.
  - `Cold_first_run_behind` (12.1 s): kept behind, `LockSetForegroundWindow` succeeded and the
    window was not in front at any of the six reads, the last just before the click; the wait's line
    at Info at 22:13:43.187 and no focus event of the app's while behind; the click's down at
    22:13:46.502; `Start focus front: the window is in front after 3380 ms.` at Info 63 ms after it,
    the look's line at 22:13:46.587, and one focus event of the app's onto the button, 85 ms after
    the click's down.
  - `Cold_first_run_registering` (10.5 s): the window in front by itself, no click; the first form,
    the in-front line at Debug at 22:13:55.357 and the look's line at 22:13:55.391, while the
    listener's registration ran (from 1 ms to 509 ms after the window's first sight); no focus event
    of the app's was heard, which the fact allows; UI Automation's focused element the button in its
    named group.
  - `Cold_notice_status` (29.1 s): its step and its control held; exit code 2 by Close.
    `Fallback_live_regions` (13.8 s): held, warm by design, with `VISUALCOMMIT_SPEECH=off` in the
    app's log.

### Part G: the user guide's links: F1, the palette row, the first-run links and About's link

Part G covers the app's links to the user guide (D408; D417 as D452 amends it; design 1.7, 1.8,
11.1, 11.3.1): the palette's command `Open the user guide` with its key F1, which opens the guide's
start page on every tab and nothing while a dialog is open; the shortcuts list's last group `Help`
(ruling 62); the first-run screen's link, which opens its state's section of
`troubleshooting/git.html` (D417); and About's `User guide` link, which opens the start page (1.13,
8.3.1). Checks G1 to G3, design 11.5's list, with its four pictures. Part G has no R step: no real
window opens a browser (0.5, 11.5, 11.7). The guide itself, its 33 pages, its site and its pictures,
is no part of these checks: the guide's workflow builds and checks it (11.3.4 to 11.3.6), the lead
reads it at §11's merge (11.8), and the gate reads its site by hand from the `guide-site` artifact
("Checks by hand").

#### Conventions of part G

- **Code** (11.2, 1.15): `Phase8aChecks.G.cs` (`Phase8aChecksG : Phase8aChecks`, with its
  `Phase8aChecks.G.Helpers.cs`, which holds at least G3's reading of the link frame and the section's
  scroll to its end, since the helpers they copy are private to part A's class and to phase 6's
  project: "The links' look", "Routes"); `Phase8aExpectations.G.cs` (`Phase8aExpectations.G`: every
  text below as a literal, word for word, the addresses as literals, the ids, the query `guide`, the counts of
  the shortcuts list (12 groups, 51 rows), phase 6's click point (484, 207), the fakes' answers and
  the picture names; the made-up values part F already holds, `{chosen}`, the helper's path and git's
  path, are read from `Phase8aExpectations.F`); `Phase8aExpectationTests.G.cs` (every picture name
  matches 0.3's pattern and is used once in the project; the literals equal
  `AppCommands.OpenUserGuideText`, `GitSetupTexts.HowVisualCommitFindsGit`,
  `GitSetupTexts.WhatTheHelperDoes`, `OperationTexts.AboutTexts.OpenUserGuide`, `.GuideTip` and the
  label `User guide`'s constant; each address equals `AppLinks.Guide(page).AbsoluteUri` of its page,
  and the start page's `AppLinks.GuideBase`; the `Help` group and its row equal the last group of
  `AppShortcuts.Groups(CommandKey.Ctrl)`). Part G has no launch, but the real-window project links
  every `Phase8aExpectations*.cs` (0.3), so `Phase8aExpectations.G` uses nothing of the 8a project
  and only the BCL, Avalonia and Core, as `Phase8aExpectations.F` does (1.17). A helper of the
  driver goes only into a new partial `ShellDriver.Phase8a.Guide.cs` (0.4). The tests that prove
  what no picture shows are not checks: App.Tests' `AppLinksTests`, `GuideShortcutsPageTests`,
  `AppShortcutsTests`, `SettingsDialogViewTests`, `PaletteEntriesTests` and
  `CommandPaletteViewTests`, and GuideShots' `GuideCatalogueTests` and `LeakGuardTests` (11.4); the
  report names them under "What proves each Delivers item".
- **Starts and sessions** (0.5, 11.5; the report's "One test method per app start"). Four methods,
  four starts, each on a fresh data folder; dark and 1100×700 everywhere (11.5). G1 and G3: one tab
  on a fresh "ops" (`Scenarios.OperationsAsync()`, phase 3's, as phase 6's K10 has it: HEAD on a
  clean `main` at "Main work"), opened through 8a's `OpenAsync`, which writes no `settings.json` for
  the dark theme. G2: two starts, one empty tab each (8a's `StartEmptyAsync(data, gitProbe:,
  askPassHelper:)`, 1.17's first-run harness), as the sweep's states 10 and 13 (9.3.8) and part F's
  F11 start (open point 101: the second cannot restore "ops", whose repository would open with git
  working; the first could, its restore failing while git is missing, as part F's F1): the first
  with `gitExecutable` `{chosen}` written before the start
  (`JsonSettingsStore.Update(settings => settings with { GitExecutable = {chosen} })`, as part F's
  method 3 writes it), since `FakeGitAnswer.ChosenMissing` throws for a lookup without a
  `ChosenPath` (1.17; open point 102); the second with `askPassHelper` a path without a file (1.10,
  ruling 43). `{chosen}` and the helper's path are part F's (its conventions' table: the running
  platform's column). Every start gets `TestIdentity.Pinned` (1.15).
- **What a fake stands for.** `FakeFileLauncher` (`app.Launcher`) stands for the browser, as in part
  A: an address the app opens is recorded in `Requests` as an `OpenUrl` whose `FileLaunch.FullPath`
  is the address's `AbsoluteUri`, its fragment included, and nothing opens. No request leaves the
  test process, so that the site answers "not found" until GitHub Pages is turned on at the merge
  (1.7, ruling 64) meets no check. `FakeGitSetupProbe` stands for the machine's search for git and
  for the screen's guidance facts, as in part F (its conventions' "The seam and the fakes": a queue of
  answers, the first for the start's search and the next for each "Check again", the last repeated;
  every lookup recorded in `Lookups`; the guidance fixed for the start). In G2's second start
  `RealAt(C:\Program Files\Git\cmd\git.exe, Path)` is the machine's git reported at that made-up
  path (part F's conventions). No test opens a browser, starts a program or reads the machine's
  `PATH` (1.3; section 1's rules).
- **Where things are read.** The palette's `CommandPaletteBox`, `CommandPaletteList`, its rows
  `CommandPaletteItem` with `CommandPaletteItemLabel`, `CommandPaletteItemDetail` and
  `CommandPaletteItemKey`, each row's UI Automation as phase 6's K10 reads it (Name the label,
  ItemStatus the detail, HelpText a disabled entry's reason, `AcceleratorKey` the key, selected while
  highlighted; phase 6's design 5.11) and `CommandPaletteEmpty`; the graph's `GraphRows`; the
  settings screen's `SettingsDialog`, `SettingsNavGeneral`, `SettingsNavShortcuts`,
  `SettingsNavAbout`, the section's scroll viewer, the `ScrollViewer` named `SectionScroller`
  (automation id `SettingsSection`; found by its name as phase 6's part S does, or by
  `SettingsSection` as part A does), with its offset, extent and viewport, the Keyboard shortcuts
  section's `ShortcutList` with its headings `ShortcutGroup` and its rows `ShortcutRow` (a `Grid` of two `TextBlock`s, the action at its left and the keys at its
  right, its automation name `{action}: {keys}`), as phase 6's part S reads them (S14 step 7); About's
  ids (1.13) and the rows' labels, which have no id, by their text in the form's first column (part
  A); the first-run screen's ids (1.2), `GitSetup`, `GitSetupTitle`, `GitSetupGuidance`, the buttons
  of `GitSetupButtons` and the links `GitSetupMoreLink` and `GitSetupGuideLink`, as part F reads them.
  The keyboard focus is the focused element in the tree (`FocusedAutomationId()`), "framed" its
  `:focus-visible`, as part K reads them. A link is "underlined" when the `TextBlock` it shows has
  `TextDecorations` Underline (part A). Beside the tree: the launcher's `Requests`, in order; the
  probe's `Lookups`; `settings.json` in the data folder (its bytes); the log (`LogMark`,
  `LogLinesSince`); and the git calls (`GitCalls()`: presence and order, and on G2's empty tabs,
  which have no watcher, their count; on G1's and G3's "ops" tab, whose watcher is live, a count only
  through `ShellDriver.Budget.cs`'s quiet marks, D280).
- **The links' look** (13.2, 1.17, 5.3, 8.3.1). About's `AboutGuideLink` is a `VcLinkButton`: focused by
  the keyboard it is underlined and framed outside its text (1.17, "At wave 3's close"), and G3 reads
  that frame in its picture as A1's step 9 reads the repository link's (part A's "Where things are
  read"): by `LinkFrame.Problems` (Testing), as part A's private `AssertFramedLink` calls it, in part
  G's own helper (`Phase8aChecks.G.Helpers.cs`; `AssertFramedLink` is a private static of
  `Phase8aChecksA`, in §8's file, 0.4), given the bounds of `AboutGuideLink`'s `TextBlock`,
  `VcAccentBrush`, `VcPanelBackgroundBrush` and the colour `SystemControlFocusVisualPrimaryBrush`
  resolves to in the active theme: against a frame of the same window with the link not focused, no
  problem reported, that is, the text's pixels unchanged but for the underline's rows, the underline
  shown across the text, a whole frame in that colour on four sides outside the text, and the background
  between the frame and the ink. The first-run screen's links are not `VcLinkButton`s: they stay
  `VcFlatButton`s of class `gitSetupLink` (13.2; 1.17, "First run: the screen"), their text in
  `VcAccentBrush`, `VcAccentOnRowBrush` on hover, with no underline; focused by the keyboard they show
  the frame Fluent draws for a focused button. `LinkFrame` asks for an underline, which they do not
  have, so G2 asserts `:focus-visible` in the tree and reads the frame with a helper of its own in
  `Phase8aChecks.G.Helpers.cs` (ruling 80; open point 99): against a capture of the same state taken
  before the focus moved, the pointer at the neutral point in both, no pixel differs inside the tight
  box of the link text's ink (the pixels inside the bounds of the link's `TextBlock` that are not the
  screen's background in the earlier capture), and some pixel differs inside the button's bounds outside
  that box, where the frame is drawn. The gate inspects the frame in `g2a` besides.
- **Colours** (tokens no package of 8a changes again, 1.5), each asserted as the brush read in the
  tree resolving to the token's colour in the dark theme, and, for About's link, as its ink
  (`TextInk.Problems`) on the background named: `VcAccentBrush` `#7C8CFF` (both links' text, not
  hovered); `VcPanelBackgroundBrush` `#1A1D24` (the settings card, behind About's link);
  `VcTextSecondaryBrush` `#9BA3B0` (About's row label `User guide`, the shortcut row's keys);
  `VcTextPrimaryBrush` `#E4E7EC` (the palette row's label); `VcSelectionBrush` `#2A3150` (the
  palette's highlighted row, at a point clear of text). The focus frame's colour is named by its
  key, as part A names it (open point 112).
- **Routes** are those earlier checks use: the graph's focus by a click on "Main work" in its Message
  column (phase 6's K10 step 1, on the same scenario); the palette by `Ctrl+Shift+P` with the pointer
  at the neutral point (phase 6's L31, parts L and A); the settings screen by `Ctrl+,`
  (`OpenSettingsAsync(SettingsOpening.Key)`), which opens on General with the focus on
  `SettingsNavGeneral`, framed, and waiting for its reads (`WaitForSettingsReadsAsync`); a section by a
  click on its button (phase 6's part S), or by Down, which moves the focus only, and Enter (part A's
  A3); a section scrolled to its end with the wheel over it (phase 6's S14 step 7:
  `Phase6Checks.S`' `ScrollSectionToEndAsync`, private to phase 6's project, so its loop is written
  again in part G's helper: three notches down at the section's centre a turn, at most 60 turns,
  until the offset is within 0.5 of its extent less its viewport, then the pointer at rest); Esc
  closes the screen unsaved; the first-run screen's first button by F6 (part F's F13 step 4) and
  "Check again" by a click (part F's F4 step 9). F1 is
  pressed as `PressKey(Key.F1)`, Shift+F1 and Ctrl+F1 with the Shift or the Control modifier.
- **Waiting for the screen** is part F's: a wait until `GitSetup` shows with its guidance applied
  (`GitSetupGuidance` the state's, `GitSetupChooseButton` `Choose git.exe…` where the state shows it
  (every Windows state but the helper's, 5.3's table; part F's "Waiting for the screen"), and
  `GitSetupWingetButton` shown where the state has it), never on `GitSetup`'s visibility alone.
- **Pictures.** Four, dark, 1100×700, under `artifacts/visual/phase-8a/scripted/`, in the gate's
  list of pictures: `g1a-palette-guide`, `g1b-shortcuts-help`, `g2a-first-run-guide-link`,
  `g3a-about-guide-link` (11.5). The pointer rests at the neutral point (760, 687) before each (no
  part G picture keeps it); each passes `AssertNoClippedText`, and in each no tooltip is open. `g1a`
  shows the palette box's caret, which varies from run to run by nature (as `a6a`, `k10a` and `k10f`
  do). The guide's own pictures (`GuideShots`, D439) are no part G picture: they go to
  `artifacts/guide/pictures/` (`docs/guide/src/pictures/` in the workflow), outside every list of
  pictures (0.3, 11.6), and the gate looks at them in the `guide-site` artifact.
- **Nothing written, nothing started.** Each method asserts at its end that `settings.json` is as
  the start left it (absent in methods 1, 3 and 4; method 2's bytes, read after the start, unchanged);
  that the launcher holds exactly the requests its steps name, all `OpenUrl`, with no `Start` and no
  `Revealed`; that no link and no F1 started a search (in methods 2 and 3 `Lookups` unchanged across
  each key; methods 1 and 4 give no probe, and a search there would run `git --version` through the
  session's call log (`GitAccess`, `GitLocator`) and show as a git call that is no whole refresh,
  which the marks below catch); and that no git call came from the palette's row, a link or F1. On
  G2's empty tabs (no repository, so no watcher) the count of `GitCalls()` read before each key equals
  the count after it. On G1's and G3's "ops" tab each such key is marked with `QuietStepMarkAsync()`
  before it and asserted with `AssertNoStepCallsAsync(mark, what)` once its request is there and the
  app is idle (`WaitForIdleAsync`). Only whole refreshes the watchers asked for are set aside, and no
  operation ends (D280; phase 7a's design 5.3, S8) (open point 103). G1 and G3 take the scenario's
  `ExactStateAsync()` before their first step and assert it unchanged at their end.
- **Keys** are written as Windows shows them; the headless platform's command key is Ctrl on every
  platform, CI's macOS job included, so the shortcuts list the checks read is Windows' and Linux's,
  with no macOS note (11.3.1).
- **Shown by no check.** The `Help` group's note on macOS, `On a Mac keyboard F1 needs Fn unless "Use
  F1, F2, etc. keys as standard function keys" is on.` (`AppShortcutsTests`' `MacShortcutTable`,
  `GuideShortcutsPageTests`' Cmd table; open point 109). The palette's row on a dashboard tab
  (`PaletteEntriesTests`' dashboard list, phase 6's K10 method 2). F1 on a dashboard tab and on an
  empty tab with the welcome page (11.3.1, D417): no part G check and no test 11.4 names;
  `AppCommands.Resolve`'s case is `Always`, which does not read the tab (open point 105). F1 with a
  menu open or during a drag (11.3.1; open point 105). The Info `Open the user guide: there is no
  launcher.` and the Error `Open the user guide failed.` (11.3.1; open point 105). `GuidePage.FirstRun`
  (`https://rahimpasha.github.io/VisualCommit/first-run.html`) and `GuidePage.Shortcuts`
  (`https://rahimpasha.github.io/VisualCommit/reference/shortcuts.html`), which no control opens
  (1.7): `AppLinksTests` alone holds that their pages exist. That each page and anchor the app links
  to exists in `docs/guide/src` (`AppLinksTests`, 11.4) and that the shortcuts page's tables are the
  app's (`GuideShortcutsPageTests`). Everything of the site: its pages, pictures, search and hosts
  (the guide's workflow, `check-guide-links.py`, the hand check).
- **The lagged list** (11.7): nothing new; part G runs in 8a's project, which the list runs whole.
- **CI**: part G runs in CI's six jobs, with 8a's project; the macOS and Linux jobs' pictures are
  read under the report's "Other platforms".
- **Time** (11.7): part G under a minute alone; each method under about 40 s alone (`bash
  scripts/time-scripted-check.sh "<method>" 8a`).

#### Test methods and app starts (part G)

Four methods, four starts. None has a real-window twin.

| # | Test method | Checks | Start and what is set before it | Window, theme | Pictures |
|---|---|---|---|---|---|
| 1 | `Check_G1_palette_row_f1_and_the_help_group` | G1 | one tab on a fresh "ops" (`Scenarios.OperationsAsync()`), through 8a's `OpenAsync` | 1100×700, dark | `g1a`, `g1b` |
| 2 | `Check_G2_first_run_links_from_missing_through_check_again` | G2: Missing, the chosen Git gone, too old, not working | one empty tab; `gitExecutable` `{chosen}` written before the start; the probe: Windows, `WingetPath` winget's (`FakeGitSetupProbe.Windows()`, `C:\Users\demo\AppData\Local\Microsoft\WindowsApps\winget.exe`); answers `Missing`, `ChosenMissing` with the candidate `C:\Program Files\Git\cmd\git.exe`, `TooOld` at `C:\Program Files\Git\cmd\git.exe`, `Path`, `2.29.0`, and `ConfigFault`: not working at `C:\Program Files\Git\cmd\git.exe`, `Path`, exit 128, git's words `fatal: bad config line 1 in file C:/Users/demo/.gitconfig`, `ConfigFault("C:/Users/demo/.gitconfig", 1)` (part F's method 5's answer) | 1100×700, dark | `g2a` |
| 3 | `Check_G2_first_run_link_with_the_helper_missing` | G2: the helper missing | one empty tab; the probe: Windows (`FakeGitSetupProbe.Windows()`); answers `RealAt(C:\Program Files\Git\cmd\git.exe, Path)`; `askPassHelper` the helper's path of part F's conventions' table (no file there) | 1100×700, dark | none |
| 4 | `Check_G3_about_guide_link` | G3 | one tab on a fresh "ops", through 8a's `OpenAsync` | 1100×700, dark | `g3a` |

#### Steps and expected results (part G)

**G1. "Open the user guide" in the palette, F1, and the shortcuts list's "Help"** (not R; D417,
ruling 62; design 1.7, 1.8, 11.3.1, 11.5). Method 1.

Steps:
1. Open the tab on the fresh "ops"; wait until it is ready and the graph drawn. Take
   `ExactStateAsync()`. Click the graph row "Main work" (display row 3) in its Message column, (484,
   207), as phase 6's K10 step 1 does; wait until it is the graph's one selected row, the right panel
   shows its details and `GraphRows` has the keyboard focus. Rest the pointer at the neutral point.
2. Take `QuietCallMarkAsync()` and the operation log's count (`Session.Operations.Snapshot().Count`),
   as phase 6's K10 step 2 takes them (`Phase6Checks.K.cs:76-77`). Press `Ctrl+Shift+P`; wait until
   the palette is open, `CommandPaletteBox` has the focus and the call log holds
   `git worktree list --porcelain` since that mark (the palette's worktree read, which the opening
   starts on the thread pool, phase 6's K10); await `PaletteWorktreeRead`. Type `guide`; wait until
   the list holds one row. Screenshot (`g1a-palette-guide`). Read the calls since the mark with the
   watchers quiet (`QuietCallsSinceAsync`). Take `QuietStepMarkAsync()`.
3. Press F1; wait until the app is idle (`WaitForIdleAsync`).
4. Press Enter; wait until the palette has closed and the launcher holds one request, then until the
   app is idle.
5. Press F1; wait until the launcher holds two requests, then until the app is idle.
6. Press Shift+F1; wait until the app is idle. Press Ctrl+F1; wait until the app is idle.
7. Press `Ctrl+,`; wait until the settings screen shows, its reads have ended and
   `SettingsNavGeneral` has the focus. Take `QuietStepMarkAsync()`. Press F1; wait until the app is
   idle.
8. Click `SettingsNavShortcuts`; wait until the Keyboard shortcuts section shows. Scroll the section
   to its end with the wheel over it, as phase 6's S14 step 7 does (the conventions' "Routes"), and
   wait until the offset of the section's scroll viewer (`SectionScroller`, automation id
   `SettingsSection`) is its extent less its viewport, within 0.5; rest the pointer at the neutral
   point. Screenshot (`g1b-shortcuts-help`).
9. Press Esc; wait until the screen has closed, then until the app is idle. Take `ExactStateAsync()`
   again.

Expected:
- After step 1: "Main work" the one selected row; `FocusedAutomationId()` `GraphRows`; the launcher
  has no request.
- After step 2 (`g1a`): the palette over the graph, `CommandPaletteBox` holding `guide` with the
  keyboard focus. The list holds exactly one row (no other command and no item of "ops" holds `guide`
  in its label or its detail: the palette matches every word in a label or a detail, phase 6's design
  5.6): `CommandPaletteItem` named `Open the user guide`, highlighted (selected; its background
  `#2A3150` at a point clear of text), enabled, its label `#E4E7EC` and not `danger`; its
  `CommandPaletteItemDetail` empty and its ItemStatus empty (no detail, 11.3.1); its
  `CommandPaletteItemKey` shown, reading `F1`, and its `AcceleratorKey` `F1`; no HelpText;
  `CommandPaletteEmpty` not shown; the card 84 high (phase 6's design 5.3: 2 + 16 + 32 + 6 + 28 for
  one row). The launcher has no request. Since the mark, read with the watchers quiet
  (`QuietCallsSinceAsync`), git ran `git worktree list --porcelain` exactly once outside every
  operation; besides it there are only whole refreshes (`GitCallBudget.AssertOnlyWholeRefreshes`), and
  no operation ended (the operation log's count as taken with the mark), as phase 6's K10 step 2
  asserts (`AssertOnlyTheWorktreeReadAsync`, `Phase6Checks.K.Helpers.cs:330-341`, and its
  `AssertNoWrite` with the operations' count, `Phase6Checks.K.cs:95`).
- After step 3: F1 opened nothing (the palette is a dialog, `Dialogs.IsOpen`; with a dialog open F1
  goes on and opens nothing, 11.3.1): the launcher has no request; the palette still open,
  `CommandPaletteBox` holding `guide` with the focus, its one row highlighted; no git call of the
  step's own since step 2's mark (`AssertNoStepCallsAsync`; open point 104).
- After step 4: the palette closed; the launcher's `Requests` holds exactly one request, an `OpenUrl`
  of `https://rahimpasha.github.io/VisualCommit/` (`AppLinks.Guide(GuidePage.Start)`, 1.7, 11.3.1);
  the keyboard focus back in `GraphRows` (phase 6's K10: an entry run by Enter closes the palette and
  gives the focus back); no dialog; no git call of the step's own since step 2's mark
  (`AssertNoStepCallsAsync`); the log has neither `Open the user guide failed.` nor `Open the user
  guide: there is no launcher.`.
- After step 5: `Requests` holds exactly two, both `OpenUrl`s of
  `https://rahimpasha.github.io/VisualCommit/` (F1 on a repository tab opens the start page, D417);
  no dialog and no menu; "Main work" still the one selected row; the focus still in `GraphRows`; no
  git call of the step's own since step 2's mark (`AssertNoStepCallsAsync`).
- After step 6: still exactly two requests (Shift+F1 and Ctrl+F1 route nowhere, 11.3.1, D213); no
  dialog and no menu; the selection and the focus as after step 5; no git call of the step's own
  since step 2's mark (`AssertNoStepCallsAsync`; open point 104).
- After step 7: the settings screen open on General; F1 opened nothing (a dialog is open, 11.3.1):
  still exactly two requests; the screen still open on General, `SettingsNavGeneral` focused; no git
  call of the step's own since this step's mark (`AssertNoStepCallsAsync`; the screen's own reads
  come before the mark).
- After step 8 (`g1b`): `SettingsNavShortcuts` selected, the Keyboard shortcuts section shown and no
  other. `ShortcutList` holds 12 `ShortcutGroup` headings and 51 `ShortcutRow`s (11.3.1); its last
  heading is `Help` (font size 12.5, `SemiBold`, as every heading, phase 6's S14), after `Dialogs and
  menus`; under `Help` exactly one `ShortcutRow`, the list's last, named `Open the user guide: F1`, its
  action `Open the user guide` at the row's left and its keys `F1` at its right, in the code font
  (`VcCodeFontFamily`) and `#9BA3B0`, each on one line, the row at least 22 high (phase 6's S14). No
  note under `Help` (11.3.1: the note is macOS's alone, and the headless command key is Ctrl); in the
  whole list the one note is still the Repository group's, `On a dashboard, Fetch and Pull fetch and
  pull every repository of its workspace.` (phase 6's S14). The section scrolled to its end: its
  offset its extent less its viewport, within 0.5; the `Help` heading and its row lie wholly inside
  the bounds of the section's scroll viewer (`SectionScroller`, automation id `SettingsSection`).
  Nothing clipped. The launcher still holds exactly two requests.
- After step 9: no dialog; `Requests` still the two `OpenUrl`s of the start page, in order, and
  nothing else; no git call of steps 7 to 9's own since step 7's mark (`AssertNoStepCallsAsync`);
  `ExactStateAsync()` unchanged; no `settings.json` in the data folder.

**G2. The first-run screen's link in each state** (not R; D417, ruling 43; design 1.7, 5.3, 11.5).
Methods 2 and 3.

Each state, how it is reached, its screen as part F shows it, the Tab stops to its link, and the
addresses the link and F1 open:

| State (method) | Reached by | Its screen as part F has it | The Tab stops, from where the focus starts | `GitSetupGuideLink` | Enter on the link opens | F1 opens |
|---|---|---|---|---|---|---|
| Missing on Windows, winget found (2) | the start (`Lookups` one) | F1 after its step 1: `VisualCommit needs Git`; `Install with winget…`, `Download Git for Windows`, `Choose git.exe…`, `Check again` | F6 to `GitSetupWingetButton`; then Tab to `GitSetupDownloadButton`, `GitSetupChooseButton`, `GitSetupCheckAgainButton`, `GitSetupGuideLink` | `How VisualCommit finds Git` | `https://rahimpasha.github.io/VisualCommit/troubleshooting/git.html#git-missing` | `https://rahimpasha.github.io/VisualCommit/` |
| The chosen Git gone, another found (2) | "Check again" (`Lookups` two) | F3 after its step 1: `The chosen Git is gone`; `Choose git.exe…`, `Use the Git it found`, `Check again` | from `GitSetupCheckAgainButton`, Tab to `GitSetupGuideLink` | `How VisualCommit finds Git` | `https://rahimpasha.github.io/VisualCommit/troubleshooting/git.html#git-chosen-missing` | the start page |
| Too old (the fake's answer: the PATH's git, source `Path`) (2) | "Check again" (`Lookups` three) | F5 after its step 1: `Git 2.29.0 is too old`; `Update with winget…`, `Download Git for Windows`, `Choose git.exe…`, `Check again` | from `GitSetupCheckAgainButton`, Tab to `GitSetupGuideLink` | `How VisualCommit finds Git` | `https://rahimpasha.github.io/VisualCommit/troubleshooting/git.html#git-too-old` | the start page |
| Not working, a broken configuration (2) | "Check again" (`Lookups` four) | F6 (method 5) after its step 1: `Git is not working`; `Download Git for Windows`, `Show the file`, `Choose git.exe…`, `Check again` | from `GitSetupCheckAgainButton`, Tab to `GitSetupGuideLink` | `How VisualCommit finds Git` | `https://rahimpasha.github.io/VisualCommit/troubleshooting/git.html#git-not-working` | the start page |
| The helper missing, git working (3) | the start (`Lookups` one) | F11 after its step 1: `Part of VisualCommit is missing`; `Check again`, `Continue without it` | F6 to `GitSetupCheckAgainButton`; then Tab to `GitSetupContinueButton`, `GitSetupGuideLink` | `What the helper does` | `https://rahimpasha.github.io/VisualCommit/troubleshooting/git.html#helper-missing` | the start page |

The addresses are `AppLinks.Guide` of `GuidePage.GitMissing`, `GitChosenMissing`, `GitTooOld`,
`GitNotWorking` and `HelperMissing`, and of `GuidePage.Start` for F1 (1.7). On Windows no state shows
`GitSetupMoreLink` (5.3, 5.9), so `GitSetupGuideLink` comes right after the last shown button.

Steps, method 2:
1. Start; wait for the screen, Missing on Windows (part F's "Waiting for the screen": `GitSetupGuidance`
   `Install Git for Windows, then press Check again. VisualCommit does not need to restart.`,
   `GitSetupChooseButton` `Choose git.exe…`, `GitSetupWingetButton` shown). Read `settings.json`'s
   bytes. Rest the pointer at the neutral point and capture a frame (`app.Capture()`, not saved).
2. Press F6 as part F's F13 step 4 does: once without looking, then again while `GitSetupWingetButton`
   does not have the keyboard focus, at most four presses in all; if the button does not have the focus
   after the fourth, the check fails. Press Tab three times, one at a time, each waited on by the focus
   moving to the next stop of the table's first row. Press Tab; wait until `GitSetupGuideLink` has the
   focus. Screenshot (`g2a-first-run-guide-link`).
3. Press Enter; wait until the launcher holds one request.
4. Press F1; wait until the launcher holds two requests.
5. Click `GitSetupCheckAgainButton`; rest the pointer at the neutral point. Wait until the command has
   ended (`Lookups` two, `CheckGitAgainCommand.IsRunning` false, `GitSetupCheckAgainButton` reading
   `Check again`, enabled) and the screen shows the chosen Git gone (`GitSetupGuidance` `VisualCommit
   found another Git at C:\Program Files\Git\cmd\git.exe.`, `GitSetupChooseButton` `Choose git.exe…`).
   Once the dispatcher has settled, `GitSetupCheckAgainButton` has the keyboard focus (5.3: it takes the
   focus again when the search ends). Press Tab; wait until `GitSetupGuideLink` has the focus.
6. Press Enter; wait until the launcher holds three requests. Press F1; wait until it holds four.
7. As step 5, to too old: `Lookups` three; `GitSetupGuidance` `Update Git for Windows, then press Check
   again. Its installer updates it in place.`, `GitSetupChooseButton` `Choose git.exe…`,
   `GitSetupWingetButton` shown. Then Tab to `GitSetupGuideLink`.
8. Press Enter; wait until the launcher holds five requests. Press F1; wait until it holds six.
9. As step 5, to not working: `Lookups` four; `GitSetupGuidance` `Git cannot read line 1 of
   C:/Users/demo/.gitconfig. Correct that line, or rename the file, then press Check again.`,
   `GitSetupChooseButton` `Choose git.exe…`. Then Tab to `GitSetupGuideLink`.
10. Press Enter; wait until the launcher holds seven requests. Press F1; wait until it holds eight.
11. Rest the pointer at the neutral point. Press `Ctrl+Shift+P`; wait until the palette is open and
    `CommandPaletteBox` has the focus. Type `guide`; wait until the list holds one row. Press Esc; wait
    until the palette has closed.

Steps, method 3:
1. Start; wait for the screen, the helper missing (`GitSetupGuidance` `Without it, git and ssh cannot
   ask for a password, a passphrase or a host key here, and a signed-in account cannot be used for git.
   Install VisualCommit again to restore it.`). Rest the pointer at the neutral point and capture a
   frame (`app.Capture()`, not saved).
2. Press F6 as method 2's step 2 does, until `GitSetupCheckAgainButton`, the screen's first button in
   this state, has the keyboard focus. Press Tab; wait until `GitSetupContinueButton` has the focus.
   Press Tab; wait until `GitSetupGuideLink` has the focus. Capture a second frame (not saved). Read the
   count of `GitCalls()`.
3. Press Enter; wait until the launcher holds one request.
4. Press F1; wait until the launcher holds two requests.

Expected, method 2:
- After step 1: `Lookups` holds one search, its `ChosenPath` `{chosen}` and its `StandIn` null. The
  screen as part F's F1 after its step 1 (the title, the body, the guidance, the four buttons in that
  order and the one link; this check reads no status bar). `GitSetupGuideLink` shown, reading `How
  VisualCommit finds Git`, named by its text, its text's brush `VcAccentBrush` `#7C8CFF`;
  `GitSetupMoreLink` not shown. The launcher has no request; no git call (`GitCalls()` empty).
- After step 2 (`g2a`): each stop of the table's first row had the focus in turn, framed
  (`:focus-visible`); now `GitSetupGuideLink` has the keyboard focus, framed; its text's brush still
  `VcAccentBrush` (not hovered: the pointer at the neutral point; `VcAccentOnRowBrush` is the hover's,
  5.3); no tooltip open. No key acted: no dialog, no launcher request, `Lookups` one. The frame, read in
  `g2a` against step 1's capture (the conventions' "The links' look"; ruling 80): no pixel differs
  inside the tight box of the ink of `How VisualCommit finds Git`, and some pixel differs inside
  `GitSetupGuideLink`'s bounds outside that box.
- After each Enter on the link (steps 3, 6, 8 and 10): the launcher's `Requests` gained exactly one
  request, an `OpenUrl` of the state's address in the table (D417: the screen's own link opens its
  state's section), and no `Start` and no `Revealed`; `Lookups` unchanged (the link starts no search);
  the screen still the state's (its `GitSetupTitle` unchanged), no `GitSetupError`. This check asserts
  nothing about the keyboard focus after the Enter (ruling 81; open point 100).
- After each F1 (steps 4, 6, 8 and 10): `Requests` gained exactly one more, an `OpenUrl` of
  `https://rahimpasha.github.io/VisualCommit/`: F1 opens the start page on every tab, the first-run
  screen's included, not the state's page (D417, 11.3.1); the screen and `Lookups` unchanged.
- After steps 5, 7 and 9: the state of the table's row, its screen as part F's check of that state
  shows it, from the fake's answer (open point 102): the title, the buttons in that order,
  `GitSetupCheckAgainButton` the last, and the one link after them; `GitSetupGuideLink` has the keyboard focus, framed, after the step's Tab; the
  launcher's requests as after the step before.
- After step 11: the palette's one row `Open the user guide`, highlighted, enabled, no detail, its key
  `F1` (11.3.1: listed on every tab, the first-run screen's included, always enabled); Esc ran nothing:
  the launcher still holds eight requests.
- At the method's end: `Requests` holds exactly eight `OpenUrl`s, in this order:
  `…/troubleshooting/git.html#git-missing`, the start page, `…#git-chosen-missing`, the start page,
  `…#git-too-old`, the start page, `…#git-not-working`, the start page (each address whole as the table
  gives it); `Lookups` holds four, each with `ChosenPath` `{chosen}` and `StandIn` null (the start's
  search and three "Check again"s; no link and no F1 started one); `settings.json` holds the bytes step
  1 read; no git call since the start (`GitCalls()` empty: every answer is the fake's).

Expected, method 3:
- After step 1: the screen as part F's F11 after its step 1 (`Part of VisualCommit is missing`, the
  helper's path, the guidance, the buttons `Check again` and `Continue without it` in that order);
  `GitSetupGuideLink` reading `What the helper does`, named by its text; `GitStatus` `Git {v} (helper
  missing)`; `Lookups` one; the launcher has no request.
- After step 2: `GitSetupCheckAgainButton`, `GitSetupContinueButton` and `GitSetupGuideLink` had the
  focus in turn, each framed; no key acted: the screen still shown (Continue was not pressed), no
  launcher request. The frame, read in step 2's capture against step 1's (ruling 80): no pixel differs
  inside the tight box of the ink of `What the helper does`, whose `p` reaches below the line, and some
  pixel differs inside `GitSetupGuideLink`'s bounds outside that box.
- After step 3: `Requests` holds exactly one, an `OpenUrl` of
  `https://rahimpasha.github.io/VisualCommit/troubleshooting/git.html#helper-missing`; the screen
  unchanged; `Lookups` one; the call log's count as read in step 2.
- After step 4: exactly two, the second an `OpenUrl` of `https://rahimpasha.github.io/VisualCommit/`;
  the screen unchanged; the call log's count unchanged.
- At the method's end: no `settings.json` in the data folder; `Requests` those two and nothing else.

Inspected (`g2a`): the first-run screen, Missing on Windows, as `f1a-missing-windows` shows it but for
the focus: `How VisualCommit finds Git` with the frame Fluent draws on a focused button round it, and
that frame covering none of the link's letters (the fault `a1b-about-link-focus` had before the link
frame's fix, 1.17; open point 99).

**G3. About's guide link** (not R; D409, D417; design 1.7, 1.13, 8.3.1, 11.5). Method 4.

Steps:
1. Open the tab on the fresh "ops"; wait until it is ready. Take `ExactStateAsync()`. Rest the pointer
   at the neutral point.
2. Press `Ctrl+,`; wait until the settings screen shows, its reads have ended and `SettingsNavGeneral`
   has the focus. Press Down five times, each waited on by the focus moving to the next button:
   `SettingsNavGit`, `SettingsNavTools`, `SettingsNavShortcuts`, `SettingsNavAccounts`,
   `SettingsNavAbout` (part A's A3 route, at 1100×700). Press Enter; wait until `SettingsAbout` shows.
   Capture a frame with the pointer at the neutral point (`app.Capture()`, not saved). Take
   `QuietStepMarkAsync()`.
3. Press Tab four times, one at a time, each waited on by the focus moving: `AboutShowLicenseButton`,
   `AboutShowNoticesButton`, `AboutRepositoryLink`, `AboutGuideLink`. Screenshot
   (`g3a-about-guide-link`).
4. Press Enter; wait until the launcher holds one request, then until the app is idle.
5. Press Esc; wait until the screen has closed. Take `ExactStateAsync()` again.

Expected:
- After step 2: About as part A's A1 after its step 3 (8.3.1's rows with the pinned identity, their
  places and colours; nothing clipped; no `@`), over the "ops" tab; `SettingsNavAbout` selected,
  focused and framed (as part A's A3 after its step 4). The row `User guide` (1.13, 13.2): its label
  `User guide` (`settingsLabel`, `#9BA3B0`) in the form's first column, at x 336 within 2; in its third
  column `AboutGuideLink` `Open the user guide`, at x 480 within 2, named by its text, enabled (the
  session has a launcher), not underlined, its text `#7C8CFF` (`VcAccentBrush`), ink `#7C8CFF` on the
  card's `#1A1D24`; its tooltip text `Opens the user guide in your browser.` (8.3.5; not open). The
  launcher has no request.
- After step 3 (`g3a`): each of the four had the focus in turn, framed; now `AboutGuideLink` is
  focused, framed and underlined (8.3.1: the links underline while focused); `AboutRepositoryLink`
  neither focused nor underlined; no tooltip open; no Tab opened anything: the launcher has no
  request. The link read in `g3a` against step 2's frame by `LinkFrame.Problems` (Testing), as part
  A's private `AssertFramedLink` calls it, in part G's own helper (`Phase8aChecks.G.Helpers.cs`; the
  conventions' "The links' look"), given the bounds of `AboutGuideLink`'s `TextBlock`,
  `VcAccentBrush` (`#7C8CFF`), `VcPanelBackgroundBrush` (the card's `#1A1D24`) and the colour
  `SystemControlFocusVisualPrimaryBrush` resolves to in the active theme, dark: no problem reported,
  that is, the text's pixels unchanged but for the underline's rows, the underline across the text, a
  whole frame on four sides outside the text, and the card's background between the frame and the
  ink.
- After step 4: the launcher's `Requests` holds exactly one request, an `OpenUrl` of
  `https://rahimpasha.github.io/VisualCommit/` (`AppLinks.Guide(GuidePage.Start)`, 1.7, 8.3.1; the
  address `AboutSettingsViewModelTests` reads as `AppLinks.GuideBase`), and nothing else; the screen
  still open on About; `AboutGuideLink` still focused and framed (8.3.1: About's link commands allow
  concurrent runs, so their buttons keep the focus, as A1's step 10 reads the repository link); the
  log has no `Opening the user guide failed.`; no git call of the steps' own since step 2's mark
  (`AssertNoStepCallsAsync`).
- After step 5: no dialog; the launcher still holds the one request; no `settings.json` in the data
  folder (8.3.1: About saves nothing); `ExactStateAsync()` unchanged.

Inspected (`g3a`): About with `Open the user guide` underlined inside its frame, the frame clear of
the letters and the underline, as `a1b-about-link-focus` shows the repository link since the fix.

#### Texts these checks rely on (part G)

The palette and the key (1.8, 11.3.1): `Open the user guide` (`AppCommands.OpenUserGuideText`, shared
by the palette and the shortcuts list), its key `F1`, no detail; the query `guide` (this report's).
The shortcuts list (1.8, 11.3.1): the last group `Help`, its one row `Open the user guide` with the
keys `F1`, the row named `Open the user guide: F1` (phase 6's form `{action}: {keys}`); on macOS alone
the note `On a Mac keyboard F1 needs Fn unless "Use F1, F2, etc. keys as standard function keys" is
on.`, which no check shows. The log lines (11.3.1), which no check shows; G1 asserts their absence:
the Info `Open the user guide: there is no launcher.` and the Error `Open the user guide failed.`.

The first-run screen's links (5.3): `How VisualCommit finds Git` in every state but the helper's,
`What the helper does` in the helper's; `Other ways to install Git` (`GitSetupMoreLink`), which no
Windows state shows and no part G check meets. The states' titles, guidance and buttons the steps
pass through are part F's, word for word ("Texts these checks rely on (part F)").

About (8.3.5): the label `User guide`, the link `Open the user guide`, its tooltip `Opens the user guide
in your browser.`; the Warning `Opening the user guide failed.`, whose absence G3 asserts. About's
other texts, which G3 passes through, are part A's.

The addresses (1.7): the start page `https://rahimpasha.github.io/VisualCommit/` (`AppLinks.GuideBase`,
`AppLinks.Guide(GuidePage.Start)`), which the palette's row, F1 and About's link open; the first-run
states' `https://rahimpasha.github.io/VisualCommit/troubleshooting/git.html#git-missing`,
`…#git-chosen-missing`, `…#git-too-old`, `…#git-not-working` and `…#helper-missing`; and
`https://rahimpasha.github.io/VisualCommit/first-run.html` and
`https://rahimpasha.github.io/VisualCommit/reference/shortcuts.html`, which no control opens
(`AppLinksTests` alone). No address has a query string (1.7).

Today's texts the steps pass through: `New tab`; the settings screen's `Settings`, `General`, `Git`,
`Tools`, `Keyboard shortcuts`, `Accounts`, `About`, `Cancel`, `Save`; the Keyboard shortcuts
section's `These keys are fixed.`, the group `Dialogs and menus` and the Repository group's note `On a
dashboard, Fetch and Pull fetch and pull every repository of its workspace.` (phase 6's part S); the
palette's placeholder `Search commands, branches, tags, stashes, remotes, repositories and workspaces`,
hidden once `guide` is typed.

#### The real window (part G)

Part G has no launch in the real window: no real window opens a browser (design 0.5, 11.5, 11.7), and
no real-window step presses a link or sends F1 (12.3.2; parts A and F say so for their launches). The
real-window pass gains nothing from §11 (11.7).

## Checks

Result values: Pass, Fail, Not run (with the reason in Notes). Each check is named by its part's letter
and its place in its part's design list (2.5 for part L, 4.6 for part I, 5.5 for part F, 6.5 for part K,
7.5 for part B, 8.5 for part A, 9.5 for part U, 11.5
for part G). Its steps and expected results are in its part's
section above, its methods and starts in the part's methods table. "R" in Notes marks the steps the
real-window pass repeats (design 2.5, 4.6, 5.5, 6.5, 7.5, 8.5, 9.5, 12.3.4, 12.5; part B's are steps of
its own, with no scripted twin); "Real window" says "n/a" for a check the pass does not repeat.
"Screenshots" lists the planned pictures, the scripted run's and then the real window's.

The results are the last round's ("Run"): "Scripted" is the default run on `68e13d1a`, in which
every method of `Phase8aChecks` passed, with the inspection's verdict of each picture the check
takes (every one passed); "Real window" is the pass on `d89af2ee`, the Gate commit, in which all 13
launches of `Phase8aRealWindowPass` and the cold listener's eleven facts passed, with the verdicts
of their captures. A check with no picture is proven by its method's assertions alone. What the
launches read and measured is in `run.txt`
(`…/gate/round-68e13d1/real-window-attempt-2/phase-8a/run.txt`, the cold listener's in
`phase-8a-cold/` beside that folder). Where the launches of the counted round of 2026-11-27, on
`750eb33`, measured something else, the note gives both.

| # | Check | Scripted | Real window | Screenshots | Notes |
|---|---|---|---|---|---|
| L1 | Placeholders in their own token, dark: `Filter`, `Summary`, `Description` `#8F97A4` on `#272C36`, the counter `#9BA3B0`, typed `#E4E7EC` (D410, D418); "changes", dark, 1100×700 | Pass | Pass | `l1a-placeholders-dark`, `l1b-filter-typed-dark`; real window the same two | R: all of it but the focused empty box and the counter (launch 1). Method 1. Varies by nature: the typed box's caret in `l1b`, drawn in the twin and not in the real capture |
| L2 | Placeholders in their own token, light: `#68707D` on `#FFFFFF`, the counter `#5C6572`, typed `#1B1F27`; "changes", dark switched to light, 1100×700 | Pass | Pass | `l2a-placeholders-light`, `l2b-filter-typed-light`; real window the same two | R: all of it but the focused empty box and the counter (launch 1, after a real click on `ThemeSwitch`). Method 1. Varies by nature: the typed box's caret in `l2b`, drawn in the twin and not in the real capture |
| L3 | The placeholder in every other kind of box: the palette, the search bar, the Pick dialog, the Name dialog, the Remotes form, the settings screen's name and email, each `#8F97A4` on `#272C36`; "graph", dark, 1100×700 | Pass | n/a | `l3a-palette-placeholder`, `l3b-search-placeholder`, `l3c-pick-filter-placeholder`, `l3d-branch-name-placeholder`, `l3e-remote-form-placeholders`, `l3f-settings-name-placeholder` | Not R. Method 3. `l3a` changes at §8's and §11's merges (the palette's scroll thumb), `l3f` at §5's (the Git program row) and §8's (the About nav button): design 0.7 |
| L4 | Danger text `#EA7D86`: a menu item and a palette row highlighted, a "D" hovered and selected, the Remotes dialog's "Remove" at rest and hovered; "graph", dark, 1100×700 | Pass | Pass | `l4a-delete-item-menu`, `l4b-delete-entry-palette`, `l4c-deleted-file-hovered`, `l4d-deleted-file-selected`, `l4e-remove-button-at-rest`, `l4f-remove-button-hovered`; real window `l4a-delete-item-menu` | R: a, the menu by a real `Shift+F10` and Down (launch 2). Methods 2 (a) and 4 (b to d); open point 2. Varies by machine: `origin`'s address in `l4e` and `l4f`, a temporary folder |
| L5 | The danger button: dark `#EA7D86` with the label `#10121A`, light `#B7323D` with white kept; Cancel focused, nothing discarded; "changes", 1100×700 | Pass | Pass | `l5a-discard-dialog-dark`, `l5b-discard-dialog-light`; real window `l5a-discard-dialog-dark` | R: dark (launch 1). Method 1 |
| L6 | The accent on hovered and selected rows: HEAD's `main` in the left panel, the "R" in the commit details, the comparison, the file history and the stage panel, `#8B9AFF` hovered or selected and `#7C8CFF` idle, light `#4353D8` always; "graph" and "changes", 1100×700 | Pass | Pass | `l6a-head-idle`, `l6b-head-hovered`, `l6c-head-selected`, `l6d-renamed-idle`, `l6e-renamed-hovered`, `l6f-renamed-selected`, `l6g-compare-renamed-selected`, `l6h-history-renamed-selected`, `l6i-staged-renamed-hovered`, `l6j-staged-renamed-selected`, `l6k-head-idle-light`, `l6l-head-hovered-light`, `l6m-head-selected-light`; real window `l6a`, `l6b`, `l6c` | R: a to c, `main` by the real mouse (launch 2). Methods 2, 5, 6, 7; one picture per state (design 2.5) |
| I1 | A second start on the same data folder hands over: it exits 0 within 10 s, the minimised first comes back, both log lines, `session.json` and `instance.json` unchanged (D421, D448); one empty tab, dark, 1100×700 | n/a: real window only (no harness runs `Program.Main`) | Pass | none | Real window only (launch 4, with a second process). By hand at the gate: a second start behind another window (part I's conventions; "Checks by hand"). Launch 4: the second start exited with code 0 after 0.5 s with no window of its own, the minimised first window was back after 0.0 s, both log lines found (run.txt quotes them), the holder's line once, `session.json` and `instance.json` unchanged (run.txt) |
| I2 | The notice, dark, on Windows: heading, folder line, body, sentence, Close and Try again focused; `Trying…`; `It still did not answer.`; Esc closes (D421, D422, D448); the notice, 480 wide | Pass | Pass | `i2a-notice-dark`, `i2b-notice-trying`, `i2c-notice-no-answer`; real window the same three, masked | R: the three pictures with the folder line masked, exit code 2 after Close (launch 5), and Try again starting the app once the lock is freed (launch 6); Try again pressed by a real Enter in both, after asserting that the notice is the foreground window. Method 1. The real notice is 216 high against its twin's 218 (237.5 against 240 in `i2c`), within D459's 3; its three captures, masked, differ by 3.18, 2.99 and 2.90 % (at most 5 %; 3.19, 3.00 and 2.90 % in the counted round of 2026-11-27). Varies by nature: the temporary folder's name in the real captures' folder line, which the comparison masks |
| I3 | The notice, light, on Linux, by Tab, Shift+Tab and Space; the notice, 480 wide | Pass | n/a | `i3a-notice-light` | Not R. Method 2 |
| F1 | Git missing on Windows, winget found: `VisualCommit needs Git`, its body and guidance, `Install with winget…`, `Download Git for Windows`, `Choose git.exe…`, `Check again`, `How VisualCommit finds Git`; `Git not found`, `Set up Git…`; the restored tab `New tab`; no git call (R4, D405, D423, D453); one restored tab on "graph", 1100×700, dark and light | Pass | Pass | `f1a-missing-windows`, `f1b-missing-windows-light`; real window `f1a-missing-windows` | R: dark (launch 7, the stand-in `none`, winget looked for on the machine's PATH first; since D490 UI Automation's focused element read before the capture, `GitSetupWingetButton`: the start focus). Methods 1 (dark) and 2 (light). Since D490 (2026-12-06) part F's `AssertScreen`, which part F's methods run on each state the screen shows, holds the screen's name as its message and no help text, where it held its title and its body (the conventions' "The screen"; "Changes to expected results", 2026-12-06); the results of the counted round of 2026-11-27 were of the check before, and the last round's are of the check as it stands: part F's 19 pictures the files of 2026-11-27, and in launch 7 the app's window the foreground window with no click, UI Automation's focused element `GitSetupWingetButton` (Button) "Install with winget…" before `f1a`, the app's front line `Start focus front: the window is in front.` at Debug, and `f1a-missing-windows` differing from its scripted twin in 0.78 % of its pixels (2.09 % compared in place only). Run before that round, by the lead: on D490's merged code, `140d794`, on 2026-12-06 (design 13.1's ruling 132), part F passed in the walk-through's project whole, 394 of 394, its 19 pictures the gate's files, and launch 7 in phase 8a's real-window part whole, 13 of 13: the app's window the foreground window with no click, UI Automation's focused element `GitSetupWingetButton` (Button) "Install with winget…" before `f1a`, and `f1a-missing-windows` differing from its scripted twin in 0.00 % of its pixels; on D492's merged code, `f8a8605`, on 2026-12-07 (design 13.1's ruling 137), part F passed in the walk-through's project whole, 408 of 408, its 19 pictures the gate's files, and launch 7 in phase 8a's real-window part whole from 01:35, 13 of 13 in 6 min 24 s (393 s with the lock): the app's window the foreground window with no click, UI Automation's focused element `GitSetupWingetButton` before `f1a`, the app's front lines noted, `Start focus front: the window is in front.` at Debug, and `f1a-missing-windows` differing from its scripted twin in 0.78 % of its pixels (2.09 % compared in place only), `f5a-too-old` in 1.38 % and `f6a-config-fault` in 1.71 %. That run was made on the laptop's own screen at a display scaling of 200 %, the work area 1500×952, as the gate's rounds were, and the run on `140d794` at 100 % on a work area of 1920×1032, another display that day, so the two do not compare: against the run of 2026-11-30 on `bab03e2`, at 200 %, `f1a`, `f5a` and `f6a` differ by the same shares, and each of the part's 25 compared pictures by the same share to within 0.03 points |
| F2 | The winget offer: the confirm `Install Git with winget?` with git-scm.com's line, `Cancel` focused; Cancel starts nothing; Install starts `cmd.exe /S /K` with winget's full path, in its folder, in a terminal of its own; Download opens `https://git-scm.com/install/windows` (D449, D453); fakes only | Pass | Pass | `f2a-winget-confirm`; real window `f2a-winget-confirm` | R: the confirm and its Cancel, then no `Started in a terminal:` line and no `cmd.exe` or `winget.exe` child of the app (launch 7, 12.3.2); Install and Download never in the real window. Methods 1 (confirm, Cancel) and 2 (Install, Download). Launch 7 found winget on the PATH it passes on (D449) |
| F3 | A chosen git that is gone: `The chosen Git is gone`, its path, `VisualCommit found another Git at …`, `Use the Git it found`; `Chosen Git not found`; the button removes `gitExecutable`, searches again and the screen goes (ruling 41, D423); one empty tab, dark | Pass | n/a | `f3a-chosen-gone` | Not R. Method 3. The path in the guidance's running text breaks at its space, as D227 has it for running text; D472 leaves that line as it is |
| F4 | Found again by "Check again": `Checking…`, then the restored tab reopened with its graph, `Git {v}` with `… found on the PATH`, `Set up Git…` gone, the merge tools asked again (D423, ruling 5); one restored tab on "graph", dark | Pass | Pass | `f4a-found-again`; real window `f4a-found-again` | R: through Choose and the native Open dialog, git by D446 (launch 7): `gitExecutable` written, the tooltip `{git}, chosen in Settings`. Method 1 |
| F5 | Too old on Windows: `Git 2.29.0 is too old`, `{min}` from `GitVersion.Minimum`, the path, `Download Git for Windows`, `Update with winget…`; the confirm `Update Git with winget?` with `Update`; Cancel starts nothing (D453); one empty tab, dark | Pass | Pass | `f5a-too-old`, `f5b-winget-update-confirm`; real window `f5a-too-old` | R: to `f5a`, through the stand-in at `git version 2.29.0` (launch 8); the confirm is scripted only; needs winget on the gate's machine (D449, D453). Method 4. Real window: in the first counted round, on `e4b323c`, the capture was not passed: the stand-in's path, which holds a space, broke at it and inside the folder name `net10.0-windows` (D472, "Found by the gate"); in the counted round of 2026-11-27, on `750eb33`, it is three lines that break only after a separator ("Changes to expected results"), and the capture differs from its twin in 1.38 % of its pixels. The twin's path is short, on one line, and its picture is the first counted round's file |
| F6 | A broken configuration: `Git is not working`, git's own `fatal: bad config line 1 in file C:/Users/demo/.gitconfig`, `Git cannot read line 1 of …`, `Show the file` revealing it, `Download Git for Windows` (D405, D453); F6b: real git with `[user` in the session's global file names that file (plan.md's item from phase 6's design 8.5); one empty tab, dark | Pass | Pass | `f6a-config-fault`; real window `f6a-config-fault`; F6b none | R: F6 through the stand-in's failure text (launch 9), F6b through real git (launch 10); `Download Git for Windows` and `Show the file` never pressed. Methods 5 (F6) and 6 (F6b, on every CI job, the floor's git 2.34.1 among them). Real window: in the first counted round, on `e4b323c`, the capture was not passed, for `f5a`'s reason (D472, "Found by the gate"); in the counted round of 2026-11-27, on `750eb33`, the path is the same three lines as in `f5a`, and the capture differs from its twin in 1.71 % of its pixels. Launch 10 read real git's `fatal: bad config line 1 in file` naming the session's global file, with `Show the file` shown once |
| F7 | Git that cannot be started: `… but it could not be started: {message}`, `Repair or reinstall Git for Windows, then press Check again.`, `Download Git for Windows`; one empty tab, dark | Pass | n/a | `f7a-not-started` | Not R. Method 7 |
| F8 | "Choose git.exe…": a too-old file refused, `Git 2.29.0 at this path is too old: VisualCommit needs {min} or newer.`, `settings.json` untouched; then a working file written as `gitExecutable`, searched again and the screen gone (ruling 4, 1.4); Missing without winget, dark | Pass | n/a | `f8a-choose-too-old` | Not R. Method 8 |
| F9 | macOS: the Command Line Tools missing, `Install the Command Line Tools` starts `/usr/bin/xcode-select --install` with no confirm, Copy gives `brew install git`; then `xcrun: error`, `Apple's Command Line Tools look damaged…` with `sudo xcode-select --switch /Library/Developer/CommandLineTools` (ruling 45); one empty tab, dark | Pass | n/a | `f9a-macos-missing`, `f9b-macos-broken` | Not R; a Mac by hand is 8b's checklist (5.1, 5.9; "macOS checklist for the owner"). Method 9 |
| F10 | Linux: Ubuntu missing, `On Ubuntu 22.04.5 LTS:` `sudo apt install git` with Copy; Alpine missing, the generic text, no command; Ubuntu too old, the generic text, no command or Copy, `Other ways to install Git` (D449); one empty tab, dark | Pass | n/a | `f10a-ubuntu-missing`, `f10b-alpine-missing`, `f10c-ubuntu-too-old` | Not R. Methods 10, 11 and 12 |
| F11 | The askpass helper missing: `Part of VisualCommit is missing`, the path looked at, `Continue without it`, `What the helper does`; `Git {v} (helper missing)`, `Details…`; Continue shows the welcome page, `Details…` brings the screen back (rulings 9, 43); one empty tab, dark | Pass | n/a: scripted only (ruling 43) | `f11a-helper-missing` | Not R. Method 13 |
| F12 | The settings screen's `Git program` row, last in the global scope, never in `This repository`: `Found on the PATH.`; Browse, `Chosen here. VisualCommit uses it from its next start.`, Save writes `gitExecutable` and changes no git in use; `Use the Git on the PATH` removes it; a too-old file refused (rulings 40, 42); "graph", dark | Pass | n/a | `f12a-row-next-start`, `f12b-row-too-old` | Not R. Method 14. `f12a` and `f12b` change at §8's merge in the About button's region (x 140–317, y 255–285 at 1100×700; open point 67): design 0.7 |
| F13 | The screen by keys: F6 to `Install with winget…`, Tab to `Download Git for Windows`, `Choose git.exe…` and `Check again`, Enter searches again and `Check again` keeps the focus with its outline (5.3, keyboard.md D-a); one restored tab on "graph", dark | Pass | Pass | none | R: launch 7, each Tab's focus asserted before the next key, Enter only on `GitSetupCheckAgainButton`. Method 1. Launch 7: F6 twice, to the filter and back to `Install with winget…`, then Tab to `Download Git for Windows`, `Choose git.exe…` and `Check again`; Enter searched once more, still Missing, and gave `Check again` the focus back 0.1 s after the key (run.txt) |
| F14 | The netrc note: signed in with "Use for git over HTTPS", git 2.43.0: no file, no note; `_netrc` in the session's home, `Your home folder has a .netrc or _netrc file. With Git 2.43.0, …` in `#E0A23B`, `Dismiss`; dismissed for the session (ruling 8, D424); one empty tab, dark | Pass | n/a | `f14a-netrc-note` | Not R. Method 15. `f14a` changes at §8's merge in the About button's region (x 140–317, y 255–285 at 1100×700; open point 67): design 0.7 |
| K1 | A hunk and chosen lines by the keys: F6 and a walk of Tabs to `src/Calculator.cs`'s row, Enter, Tab to the first `Stage hunk` (framed), Enter stages that hunk alone and leaves the focus in the text without a frame, Shift+Tab to `Discard file`; Shift with the arrows selects two added lines and Shift+F10's `Stage selected lines` stages them (D426); Tab and Shift+Tab to `Side by side`, Enter selects it (scripted only); "changes", dark, 1100×700 | Pass | Pass | `k1a-hunk-button`, `k1b-hunk-staged`, `k1c-toolbar`, `k1d-lines-menu`; real window the same four | R: all of it but step 11, which is scripted only (launch 11). Method 1. Open points 30, 31 and 40 |
| K2 | A blame run picked by the arrows: three Downs pick run 2 (`0575c7f`), its gutter `#DDE1FA`, its commit in the right panel; Shift+F10 its menu; light, "history", 1100×700 | Pass | Pass | `k2a-blame-run`, `k2b-blame-menu`; real window the same two | R: all of it (launch 12; each Down waited on by the right panel, not the caret). Method 2. Open points 32 and 41 |
| K3 | "Cancel Fetch origin" first in the palette while a held fetch runs, no key, no detail; Enter cancels it: `Fetch origin cancelled`, no remote ref moved; listed only while it applies (D417, D452); "graph", dark, 1100×700 | Pass | n/a | `k3a-palette-cancel` | Not R. Method 3. Open points 36 and 42. `k3a` changes at §8's and §11's merges in the palette's scroll thumb (x 837–838 at 1100×700; ruling 54, D417), as `l3a-palette-placeholder` does: design 0.7 |
| K4 | A stage row's buttons by Tab: F6 leaves them undrawn (`k12b`'s state), Tab draws and frames `Stage`, Enter stages `README.md` and moves the focus to the row now in its place (D425); "changes", dark, 1100×700 | Pass | n/a | `k4a-row-stage`, `k4b-row-staged` | Not R. Method 4 |
| K5 | The focus after "Choose": `From GitHub…` by Shift+Tab and Enter, `octo/hello` by Tab, Home and Enter; the form filled, `From GitHub…` focused without a frame (F5-A), no `clone` call; one empty tab, the fake of GitHub serving a copy of 7a's "hosting" on a free port, dark, 1100×700 | Pass | n/a | `k5a-chosen` | Not R. Method 5. Inspected against phase 7a's `b06a-chosen`, the URL's port aside: in the counted round of 2026-11-27 the two pictures differ in 950 pixels, all inside the URL box (the lead's comparison by pixels). Open points 33 and 43. Varies by run: the fake's port in the URL, the one difference from the first counted round's picture |
| K6 | A held `diff-files` read: Ctrl+Shift+M before the release, and the summary keeps the focus and its focused border `#7C8CFF` (its template's `PART_BorderElement`, and the left-border pixel) once the diff shows; "changes", dark, 1100×700 | Pass | n/a | `k6a-summary-kept` | Not R. Method 6. Its picture depends on `HeldGitRunner` holding the tab's calls (6.4) |
| K7 | A held commit: `CommitButton` `Committing…`, Amend disabled, the status bar `Ready`, the summary still editable and focused; `Next` typed meanwhile stays, HEAD's message `First` (D392); "changes", dark, 1100×700 | Pass | n/a | `k7a-committing`, `k7b-committed` | Not R. Method 7. Its pictures depend on `HeldGitRunner` holding the tab's calls (6.4). Open points 34 and 40 |
| K8 | The walks: from the right panel Tab reaches the status bar's Cancel within 200 Tabs, Enter cancels a second held fetch; Tab reaches `LeftSplitter`, Right widens the left panel by 10, to 270, remembered in the session (D427); "graph", dark, 1100×700 | Pass | n/a | `k8a-splitter` | Not R. Method 3, after K3; the hold installed with `rounds: 300` and released after each cancel. The two walks' numbers of Tabs go here at the gate. Open points 35 and 42. The method writes the two numbers to the test's output, which the default run's log does not keep for a test that passes, so the counted run's are not on record; each walk stayed within its bound of 200 Tabs (`K.WalkLimit`), which the method asserts. §6's build counted 8 and 1 (open point 35) |
| B1 | The icon at its sizes, dark: the `.ico`'s 14 frames (16 to 256) and nine generated PNGs, each at its own pixel size on `#14161B`, its centre its file's own, its top-left pixel `#14161B`, the gaps `#14161B`; the owner's mark, Lens, the same at every size (D407, D428 to D430, D447); the sheet, 1100×700 | Pass | Pass | `b1-icon-sizes-dark`; real window `b1-title-bar-dark-with-frame`, `b1-title-bar-icon-dark` (no twin, inspected) | R: steps of its own, not a repeat of the sheet: (a) the executable's icon and (b) the window's two icons against the `.ico`'s frames, within 2 per channel; (c) the title bar, dark (launch 3, with part A). Method 1. Launch 3 (run.txt): (a) the executable's icon at 64×64, none of its 2,942 opaque pixels more than 2 from the `.ico`'s 64 px frame; (b) `ICON_SMALL` 32×32 and `ICON_BIG` 48×48, each matching its frame in the same way, `SM_CXSMICON` 32 at the window's DPI of 192; (c) the title bar draws `ICON_SMALL` at its own size, 32 |
| B2 | The icon at its sizes, light: the same on `#FFFFFF`; the sheet, 1100×700 | Pass | Pass | `b2-icon-sizes-light`; real window `b2-title-bar-light-with-frame`, `b2-title-bar-icon-light`, `b2-taskbar-button`, `b2-taskbar-button-enlarged` (no twin, inspected) | R: after a real click on `ThemeSwitch`, the light title bar and the taskbar button (launch 3). No button found within 10 s, or none on the display that holds the window: that step "Not run", the button checked by hand at the gate; more than one there: none captured, and the launch fails, saying to close or unpin the other VisualCommit (step 19's fix). Method 2. Launch 3 found one button, `VisualCommit - 1 running window`, on the taskbar of the window's display after 0.1 s (0.0 s in the counted round of 2026-11-27) and captured it; it shows the owner's mark, so the check by hand is not needed ("Checks by hand"). D246's two runs found it too |
| A1 | About from the palette, dark: one row `About VisualCommit…`, no key, no detail; six section buttons, `About` last at (141, 255), selected and focused; the icon, `VisualCommit`, `Created by Rahim Khajei`, `0.1.0 (1a2b3c4)`, `Copyright (c) 2026 Rahim Khajei`, `MIT License` with `Show license…`, the notices' note with `Show third-party notices…`, `github.com/RahimPasha/VisualCommit`, `Open the user guide`; no scroll, nothing clipped, no `@`; Tab to the repository link, underlined, Enter opens exactly `https://github.com/RahimPasha/VisualCommit` (D398, D409, D417, D431); one empty tab, dark, 1100×700 | Pass | Pass; the capture at 1920×1080 Not run: such a window does not fit the work area of 1500×952 at 200 % (run.txt), as the row allows | `a1a-about-dark`, `a1b-about-link-focus`; real window `a1a-about-dark`, and `a3a-about-1920` where 1920×1080 fits | R: steps 1 to 3 by real keys, the highlighted row read before Enter, `AboutVersion`'s name the built version, ending with ` (`, seven hexadecimal digits and `)`, and a second capture at 1920×1080 where `app.Fits(1920, 1080)`, compared with A3's picture, otherwise "Not run" for that capture with run.txt's line (launch 3, with part B); no link pressed. Method 1. Open points 56, 57, 64, 65, 72. Launch 3: the built `ProductVersion` `0.1.0+d89af2e…`, `AboutVersion` named `0.1.0 (d89af2e)`, the one block in which the capture differs from its twin's `0.1.0 (1a2b3c4)` beyond glyph edges |
| A2 | About in light: A1's texts, the links `#4353D8` on `#F5F6F8`, the secondary texts `#5C6572` (D409); one empty tab, light, 1100×700 | Pass | n/a | `a2a-about-light` | Not R. Method 2 |
| A3 | About at 1920×1080 by `Ctrl+,`, five Downs and Enter: `About` at (551, 415), selected and focused, the section whole (D409); one empty tab, dark | Pass | n/a | `a3a-about-1920` | Not R: its picture is the scripted twin of A1's real-window capture at 1920×1080 where it fits (launch 3). Method 3. Open points 56, 64, 71. On the laptop that capture is not run (A1), so 1920×1080 is proven by this scripted picture alone |
| A4 | The license: `Show license…` by Tab and Enter; over the dimmed screen `MIT License`, no switch, `LICENSE`'s 21 lines in view, `Copy all` left, `Close` right, the focus in the text; Copy all puts `LICENSE` (`\n`) on the clipboard; Esc gives the focus back to `Show license…` (D432); one empty tab, dark, 1100×700 | Pass | Pass | `a4a-license`; real window `a4a-license` | R: Tab, a real Enter, Esc (launch 3); Copy all never pressed in the real window. Method 1, after A1's step 3. Open points 58, 59, 66 |
| A5 | The third-party notices: within 1 s the title, five switch buttons in one row, the first selected, `THIRD-PARTY-NOTICES.md` from its top; End shows its last line; `Avalonia` shows `notices/Avalonia-NOTICE.md` from its top; Close gives the focus back (D431, D432); one empty tab, dark, 1100×700 | Pass | n/a | `a5a-notices-top`, `a5b-notices-end`, `a5c-notices-avalonia` | Not R. Method 4. The measured time goes here. Open points 60, 61, 70. The method writes the time to the test's output, which the default run's log does not keep for a test that passes, so the counted run's is not on record; the method asserts it within 1 s (`A.NoticesWithin`), and it held |
| A6 | "About VisualCommit…" on a repository tab: one row, highlighted, no key, no detail; Enter opens About; nothing in the repository changes (D417, ruling 54); "graph", dark, 1100×700 | Pass | n/a | `a6a-palette-about` | Not R. Method 5. `a6a` shows the box's caret, which varies by nature |
| U1 | The graph's selected row in UI Automation: `GraphRows` a List with one child, the ListItem `GraphSelectedRow` (the active row cursor), named by its subject, author, date and refs (`Main work, Test Author, 2026-01-01 12:04, current branch main, remote branch origin/main, tag v1.1`; `Stash: On main: Experiment, …, stash@{0}`; `Working changes`), its help text `Commit {short SHA}` with `, 3 commits selected` on the focus row, live setting Polite without a backend (Off where the window announces); while a row is exposed and the focus in the graph, the keyboard focus on that list item, one focus event per move onto it, the two cursors by turns, and no Name change (Down, Up, Shift+Down twice, Up through the stash to the working-changes row); a branch clicked in the left panel: no focus event onto the row, one Name change of its list item, its old value the cursor's words (no backend; U4 holds the announcement); the focus on `RefItem` after the click; the cursors change no pixel; the stopped merge's working row and next two rows, its click one focus event onto the row (D411, D474, D49); "ops" with README.md changed and the stopped merge, dark, 1100×700 | Pass | Pass | `u1a-graph-row-head`, `u1b-graph-rows-three-selected`, `u1c-graph-working-row`; real window none | R: on the stopped merge with `u-untracked.txt` (launch 13): the click one focus event onto `GraphSelectedRow`; real Up and Down twice, each one focus event onto `GraphSelectedRow` within 5 s, by turns, UI Automation's focused element the row, no live region; and the cold listener's `Cold_rows` and `Cold_tab_switch` (design 15.4); no capture. Methods 1 and 2. Open points 76, 77 and 78. In the counted round of 2026-11-27, on `750eb33`, the check as it stood before D474 passed in both passes (one Name change per move, a polite live region, the focus on `GraphRows`): launch 13 (run.txt): after the graph's first child was read, Up, Down and Down each raised one Name change and one LiveRegionChanged from `GraphSelectedRow`, the focus on `GraphRows`; Narrator spoke no row on that build ("Checks by hand"). The results Pass and Pass are the last round's, of the check as D474 changes it ("Changes to expected results"): methods 1 and 2 in the default run on `68e13d1a`, their three pictures the files of 2026-11-27; and in the pass on `d89af2ee` launch 13, one focus event onto the row for the click and for each of the three moves, and the cold listener's `Cold_rows` and `Cold_tab_switch` ("The real window (part U)"). Run before that round, by the lead, none of it the gate's result: methods 1 and 2 with part U's four methods, 4 of 4, on proof's merged code (2026-11-30), and in the six classes of `VisualCommit.VisualTests.Phase8a` the lead ran on `start`'s merged code, 50 of 50, part U's six pictures the gate's files (2026-12-01); launch 13 alone, passed on `594956e`'s code (2026-12-01; its resolver's close one focus event onto the row since D485); `Cold_rows` passed on the merged code of 2026-12-01 and `Cold_tab_switch` on `ccd0c36`; on 2026-12-03, on `99a6eb3`, whose code is `933d800`'s, both passed in the cold listener's whole run and launch 13 in phase 8a's real-window part whole ("The real window (part U)") |
| U2 | The sweep: `AccessibleNameSweepTests` reports nothing in its 14 states (the first-run screen's name its message and its help text empty in states 10 to 13, since D490; until then its title and its body); the busiest state of the ops tab, the activity log, a selected and a hovered stage row, two hidden branches, swept with nothing reported (D411, D435); "ops" with three changes, dark, 1100×700 | Pass | n/a | `u2a-sweep-ops-tab` | Not R. Method 3 and `AccessibleNameSweepTests`; the first run's findings, on the code before, listed under U2 at §9's merge. Open points 79, 80, 81 and 90. The result Pass is the last round's, of the check as D490 changes it ("Changes to expected results", 2026-12-06), `u2a` the file of 2026-11-27; that day's Pass was of the check as it stood before D490 (the screen named by its title, its help text the body) |
| U3 | The names of 1.12's table with every tooltip, help text and key as before: the resolver's five, the search bar's three, the comparison's two, `Close the diff`, `Activity log` and `Close the activity log`, the three splitters, `Stage README.md`, `Discard README.md`, `Unstage src/core.txt`, `Show feature/alpha in the graph`, `Stop soloing feature/ff`, `Dismiss the restore offer` (D411, D435; ruling 34); the two `alpha` rows' help texts `feature/alpha` and `origin/feature/alpha` (D456); the stopped merge and "ops", dark, 1100×700 | Pass | Pass | `u3a-resolver-names`, `u3b-stage-row-names`; real window none | R: in launch 13, the resolver's five, the activity log's two, the three splitters, the search bar's three and `u-untracked.txt`'s three, each with its `AcceleratorKey` in run.txt; no capture. Methods 2 and 3; method 3 confirms a discard (D67's backup ref). Open points 75, 82, 83 and 84. Launch 13 read all 16 names with their `AcceleratorKey` as the table has them (run.txt). Since D474 launch 13 also holds the resolver's close, one focus event onto the row: it failed there on 2026-11-30 and passed alone on 2026-12-01 after D485, and in phase 8a's real-window part whole on 2026-12-03, on `99a6eb3`'s code, and on 2026-12-07, on `f8a8605`; in the last round's pass, on `d89af2ee`, the close gave its one focus event and the 16 names and keys were read as the table has them ("The real window (part U)") |
| U4 | What takes no focus, announced on Windows by a UI Automation notification from the app's own provider (D474 (2)): the palette's highlighted command as it opens and by the typed word (`Fetch all remotes, Ctrl+Shift+F`, `MostRecent`), by Down and Up (`Pull, Ctrl+Shift+L`, `ImportantMostRecent`), and `No matches` when the typed text leaves none (`MostRecent`); the row moved by the search's Enter, F3 and Shift+F3 and by a branch clicked in the left panel (`VisualCommit.GraphRow`, `MostRecent`), the focus where it was; a fetch's start and result (`VisualCommit.OperationStatus`, `MostRecent`), nothing else of the status bar; the announced elements' live setting Off; in the real window also a first-run start that announces nothing of the screen while its focus carries it, the screen's first button focused in a group named by the screen's message, in front, kept behind (since D492 no focus given while it is behind, and the focus at the click on its title bar) and met while a client registers (D490, D492; until 2026-12-06 the screen's title and body at start, each heard once, also when they met a client still connecting and when the window started behind another and was clicked to the front, D486, D487, D488), the title after Check again (D489) and the refusal, and the notice's status, and without the backend the polite live regions as before (D474, D476, D482); "ops" with README.md changed, dark, 1100×700 | Pass | Pass | none; real window none | R: the cold listener's `Cold_row_elsewhere`, `Cold_ref_click`, `Cold_status_bar`, `Cold_palette`, `Cold_first_run`, `Cold_notice_status` and `Fallback_live_regions` (design 15.4), and `Cold_first_run_behind` and `Cold_first_run_registering`, since D490 the start focus kept behind and met while a client registers (design 15.13.4; since D492 the start kept behind with no focus event of the app's before its click and exactly one after it, and the app's front lines judged in the three first-run facts, design 15.14.4; from D486 to D490 they and `Cold_first_run_unconsulted` held the first-run screen's start texts said again until delivered and released at the front, design 15.8.6, 15.9.4, 15.10.6); no capture. Method 4, with a recorder; its typed letters judged by a bound (ruling 121; part U's U4). The first-run screen and the notice headless: `GitSetupSpeechTests`, `InstanceNoticeSpeechTests`, and since D490 the start focus: `GitSetupStartFocusTests` (41 tests since D492, its wait for the window's front among them); a disabled entry's reason: `PaletteSpeechTests`; the Windows sender's rules: `RuledSpeechBackendTests` (the start texts' among them until D490). The results are the last round's: method 4 in the default run on `68e13d1a`, and the cold listener's eleven facts in the real-window pass on `d89af2ee` ("The real window (part U)"). Run before that round, by the lead, none of it the gate's result: method 4 with part U's four methods, 4 of 4, on proof's merged code (2026-11-30), and the six classes of `VisualCommit.VisualTests.Phase8a` on `start`'s merged code, 50 of 50 (2026-12-01); of the cold listener, on `ccd0c36` (2026-11-30) every fact of U4 held but `Cold_first_run`, which lost its start texts, and on the merged code of 2026-12-01 `Cold_first_run`, `Cold_first_run_behind` and `Cold_first_run_registering` passed, and in the class's whole run on 2026-12-03, on `99a6eb3`'s code, all twelve facts passed; on 2026-12-06 at 16:04, on `140d794`, D490's merged code, `Cold_first_run`, `Cold_first_run_behind`, `Cold_first_run_registering` and `Cold_notice_status` passed, 4 of 4 ("The real window (part U)"), and on the same commit the walk-through's project whole, part U's method 4 among it, 394 of 394 (design 13.1's ruling 132); on 2026-12-07, on `f8a8605`, D492's merged code, the same four facts, 4 of 4 from 01:28, `Cold_rows` and `Cold_first_run` in one command, 2 of 2 from 01:32, and the walk-through's project whole, part U's method 4 among it, 408 of 408 (design 13.1's ruling 137); and on 2026-12-31, on `68e13d1a`, the cold listener whole, its eleven facts, 11 of 11 |
| G1 | "Open the user guide" and F1: `Ctrl+Shift+P`, `guide`: one row `Open the user guide` with the key `F1`, no detail; F1 with the palette open opens nothing; Enter closes the palette and opens `https://rahimpasha.github.io/VisualCommit/` once; F1 on the graph opens it again, Shift+F1 and Ctrl+F1 nothing; F1 over the settings screen nothing; Keyboard shortcuts ends with the group `Help`, its one row `Open the user guide` · `F1` wholly in view, no note; 12 groups, 51 rows; no git call by the command or the key, nothing written (D417, ruling 62); "ops", dark, 1100×700 | Pass | n/a: no real window opens a browser (design 0.5, 11.5) | `g1a-palette-guide`, `g1b-shortcuts-help` | Not R. Method 1. `g1a` shows the palette box's caret, which varies by nature. Steps 3 and 6 are this report's additions from 11.3.1 (open point 104). Open points 103 to 105, settled |
| G2 | The first-run screen's link: Tab to `GitSetupGuideLink` (`How VisualCommit finds Git`) in Missing, the chosen Git gone, too old and not working, each after the one before by "Check again", and to `What the helper does` with the helper missing; each Enter opens only its state's address (`https://rahimpasha.github.io/VisualCommit/troubleshooting/git.html#git-missing`, `#git-chosen-missing`, `#git-too-old`, `#git-not-working`, `#helper-missing`), each F1 the start page; the palette's row listed on the first-run screen; no search started, no git call, nothing written (D417; design 1.7, 5.3); one empty tab per start, Windows' guidance, dark, 1100×700 | Pass | n/a: no real window opens a browser (design 0.5, 11.5) | `g2a-first-run-guide-link` | Not R. Methods 2 and 3. Method 2's last step is this report's addition from 11.3.1 (open point 104). The link's frame is Fluent's, read against a capture taken before the focus moved (ruling 80) and inspected in `g2a`. Open points 99 to 102, settled |
| G3 | About's guide link: `Ctrl+,`, five Downs and Enter to About, four Tabs to `Open the user guide` beside the label `User guide`, underlined and framed outside its text (`LinkFrame`); Enter opens `https://rahimpasha.github.io/VisualCommit/` once, the link keeping the focus (D409, D417; design 1.13, 8.3.1); "ops", dark, 1100×700 | Pass | n/a: no real window opens a browser (design 0.5, 11.5) | `g3a-about-guide-link` | Not R. Method 4 |

## Checks by hand

What the gate checks by hand, outside the scripted run and the real-window pass, by the lead or the
owner; each is recorded here when the gate runs. Result values as under "Checks".

At the gate (2026-11-26 and 2026-11-27) the lead checked the guide's site, and B2's taskbar step
made the look at the taskbar button needless. The owner made the Narrator walk-through first, on
2026-11-29, on the Release build of `750eb33` that the pass of 2026-11-27 made (`0.1.0+750eb33…`):
it failed, and the owner asked for the fix before going on ("Fix the issues and get back to me and I
will test and answer again"). The fix is the narrator package and its two repairs (D474 to D488;
"Found by the gate"). The owner's three checks were made on Release builds of the fix (the second
start, phase 6's System step and the second listen on `c7a4509`'s, the third listen on `8a14f52`'s,
the fourth listen on `140d794`'s, D490's merged code, `0.1.0+140d794…`, which About shows as "0.1.0
(140d794)", and the fifth on `f8a8605`'s, D492's merged code, `0.1.0+f8a8605…`, which About shows as
"0.1.0 (f8a8605)"), before the gate's last round, which followed the owner's answers ("Run") and
whose code is the fifth listen's; they were made from files the lead prepared outside the
repository, in `D:/Projects/Personal/phase8-work/gate/hand/` (its `README.txt` says what each is),
with the steps also on a private page the lead made for the owner. Every check by hand of the gate
is in; the row "After the merge" gives the one that comes after it. The walk-through's steps, what
is heard at each now, what the owner heard on 2026-11-29 and what the machine has shown are in the
table under "The Narrator walk-through, step by step", below this one.

| Check by hand | From | Result | Notes |
|---|---|---|---|
| The icon's look-alike comparison: the owner's mark, by eye, against Git's logo and the well-known Git clients' icons, with no image search (the owner's wish, 2026-11-20) | Part B (design 1.17, 7.8; 13.4 item 11) | Pass (the lead, from memory, 2026-11-27; the owner's own look on 2026-12-06, the page's check C: as expected; see Notes) | By the lead on 2026-11-27, as design 13.4 item 11 settles it (the owner wanted no image search; the lead compares and records it): no look-alike found. The mark is an indigo rounded tile (`#4C5BE0`) with a white eye whose corners run on as one line through the tile, and a white filled pupil; at the small sizes the eye alone, outlined. Held against it, as the lead remembers them and with no picture of them at hand: Git's logo (an orange-red diamond with a white branch of three nodes) and the icons of GitHub Desktop (a purple tile with the Octocat's mark, the nearest in hue), Fork and Sourcetree (blue with a white mark, the nearest in build: a fork, a tree), GitKraken (a teal kraken), Tower (a tower), Sublime Merge, SmartGit, GitButler, Git Extensions, TortoiseGit (a turtle), gitg, SourceGit and lazygit (the research's list, web-brand 1.5). None shows an eye or a line through its tile. Limit: a comparison from memory by the lead, a language model, with no board of the icons side by side; the owner, who chose the mark, can overrule it at any time |
| A second start of the app while another window is in front of the first, from the lead's isolating start file; what came to the front is noted | Part I (design 4.6; part I's conventions, "By hand at the gate") | Pass: as expected (the owner, 2026-12-06, on the Release build of `c7a4509`) | macOS's second start is 8b's Mac checklist ("macOS checklist for the owner"). The owner's, made on 2026-12-06 (design 13.1's ruling 128). The lead's start file is `…/gate/hand/second-start/second-start.cmd`, beside a data folder, an empty git configuration and an XDG folder of its own. It sets the isolating variables design 4.6 lists and, beyond them, clears `VISUALCOMMIT_GIT_STAND_IN` and the six `VISUALCOMMIT_LIVE_*` variables, and it starts the Release build in `src/VisualCommit.App/bin/Release/net10.0/`. Started once, it opens one empty tab; started again while another window is in front of the first, it makes the check's second start |
| The taskbar button's icon, if B2 found no button on the display that holds the window: the owner's mark, not .NET's default icon | Part B (B2; design 7.5, 12.3.4; open point 51) | Not run: not needed | Only if B2's taskbar step is "Not run". It ran: in the pass of 2026-11-27 on `750eb33` launch 3 found one button, `VisualCommit - 1 running window`, on the taskbar of the display that holds the window, after 0.0 s, and captured it (`b2-taskbar-button`, `b2-taskbar-button-enlarged`); the inspection read the owner's mark on it, not .NET's default icon. D246's two runs found it too, and so did the pass that stands, on `d89af2ee`, after 0.1 s, both its captures inspected and passed |
| The Narrator walk-through, 21 steps and step 21a, by the owner (about 20 minutes): the graph's row, the names, the announcements, About, and, started with `VISUALCOMMIT_GIT_STAND_IN=none` after the first app has closed (D421), the first-run screen | Part U (D411, D450, D474; design 9.3.9, 13.3, 13.4 item 16, 15.6) | Fail in the owner's first listen, 2026-11-29: steps 1 to 6 answered DIFFERENT, Narrator speaking no row of the graph at steps 2 to 6; steps 7 to 21a not taken (Notes). The second listen, on the fix, 2026-12-06, on `c7a4509`: 18 of the 22 steps as expected; steps 5, 17, 20 and 21 answered DIFFERENT: step 5 no finding (ruling 128), step 21 two findings, one mended by D489, step 17 open (its recap holds every line the step expects; what differed is asked), step 20 a finding, open (its recap: the window and the focused button, and neither announcement; design 13.1's ruling 129). The third listen, 2026-12-06, on the Release build of `8a14f52` (its code `d7b7c0c`'s), after two starts of the lead's probe build: step 21 mended as heard (each Enter on "Check again" answered by the title, once), its Narrator+0 still "No advanced information available", open; step 21a as expected; step 20 as that build has it, its fault measured by the probe starts: Narrator spoke no notification raised before 4.3 s after the front in one start and before about 5.8 s in the other, and nothing the app sees tells when it begins (design 13.1's ruling 130), so its mend is designed on the focus and heard in a fourth listen; step 17 not answered, asked again. That mend is D490 (2026-12-06): at a start the screen's first button takes the focus, and the screen is a group named by its message. The fourth listen, 2026-12-06 (20:52 to 21:11 local time by the app's log), on the Release build of D490's merged code (`140d794`, `0.1.0+140d794…`, which About shows as "0.1.0 (140d794)"): **step 20 mended as heard**, at a start in front, by the focus, the window, the group's whole message and "group", then "Install with winget…, button"; 20a, 21 and 21a marked as expected (21a's refusal was not produced in this sitting: the app's log holds no chosen program, and its answer to Narrator+0, "No advanced information available", was given with no refusal shown); **20b DIFFERENT, a finding**: at the start behind another window Narrator said the same words at once, while the window was behind, and the probe start of the same sitting that gives the start focus only once the window is in front was heard as expected, nothing while behind and the words as the window came to the front; its mend is the start focus given only in front (design 13.1's ruling 134; D492, designed before its code), heard again on its build; step 17 not answered, taken again whole then (the step table below). The fifth listen, 2026-12-30 (from 16:13 local time), on the Release build of D492's merged code (`f8a8605`, which About shows as "0.1.0 (f8a8605)"), its page's version `1796633029-b248`: steps 20, 20b, the control after 20b (the page's step 20c), 21a and 17 each marked as expected, with no recap. **The start behind is mended as heard**: nothing of VisualCommit while its window waited behind another, and the window, the group's message and the first button as it came to the front; the app's log of the sitting shows the window waiting behind another for 17.9 s with no focus given, and the start focus given 148 ms after the line that finds it in front. That start was the sitting's one start without git, so a start in front was not heard on this build; it stands on the fourth listen and on the cold listener's starts in front on `f8a8605`. At 21a no program was chosen, so no refusal was shown and Narrator+0 after one has no answer; the question is dropped. Step 17 as expected closes the second listen's DIFFERENT there. Nothing more is asked of the walk-through (design 13.1's ruling 138). **The check stands as passed on the fix** (the lead, 2026-12-31): from the second listen on, each step was marked as expected, or was a finding that was mended and heard again (step 20 at the fourth listen, step 21's silence at the third, the start behind, step 20b, at the fifth), or was closed (step 5, no finding; step 17, as expected at the fifth); what was not heard, a start in front on D492's build and Narrator's answer to Narrator+0 after a refusal, is accepted as named here and in plan.md's risk 53 | **The owner's second listen, on the fix (D474 to D488)**, 2026-12-06 (the walk from 03:48 to 04:40 local time by the app's log, in an app started at 22:48 the evening before), on the Release build of `c7a4509` (`0.1.0+c7a450926dca7953a5e85d29c555dc8cebec1ce1`), Narrator turned on before the app (design 15.8.6), the app started from the same two start files, which clear `VISUALCOMMIT_SPEECH` (design 15.6). The steps, what is heard at each now and why, the first listen's answers beside the first expectations, and what the machine has shown at each: the table under "The Narrator walk-through, step by step", below; the full text of each step: part U's "The Narrator walk-through by hand", as D474 changed it ("Changes to expected results", 2026-11-30) and D485 to D488 since (2026-12-01). Step 2 of the first listen ("No item in view", no "Commit graph") is mended by the build: while the graph has rows and none is selected it exposes the row the first Down selects, not selected, and gives it the focus, so that step 2 expects the working-changes row's words, "Working changes", by the focus, and "No item in view" there is a finding (D481; design 15.7.2 item 28, 15.6); the message that asks for this listen says so. The lead's own Narrator pass on the same build before this listen, if the owner allowed it (design 15.6; the five unknowns: a position on the rows, a row twice as the focus enters the list, the hidden sender, a notification's order against the focus speech, and what Narrator says of the entry row, which is not selected): not made: the owner did not answer the question, and the lead did not start Narrator. Each step "as expected", or the words heard: the step table's last column. The speech recap, asked for where the owner can paste it and not needed for the answer (the lead, 2026-12-01), after steps 8, 15 and 21a: not given; the owner kept recaps of steps 17 and 20 instead, taken again after a restart of Narrator, and pasted them on 2026-12-06 (design 13.1's ruling 129). Step 20's, a fresh start of Narrator and then of the app: "VisualCommit window, New tab, button," and nothing after it. Step 17's: "Settings pane, General, button", the five other section buttons, "Theme", the five section buttons once more, then the window read from its title bar to the settings screen's Save, About's texts among them ("VisualCommit", "Created by" with the owner's name, "Version", "0.1.0 (c7a4509)"), and nothing after it. The app's speech lines of the listen, read by the lead afterwards in the walk's data folder (`…/gate/hand/narrator/data/logs/`): each start text's ending line at step 20, its "not delivered" and "asked for" lines, and any guard's or bound's Warning (design 15.8.6, 15.10.7): four starts without git, each start text raised once and consulted in full at its first raise, no "not delivered" line, no guard's and no bound's Warning, each of those eight raises with six calls (`OOHOOO`) and two answers where the thirteen raises Narrator spoke in the listen have nine (`OOHOOOOOO`) and six (ruling 129); twelve searches at step 21 and no speech line; the error line's two texts at step 21a (design 13.1's ruling 128). The cold listener of the real-window pass that stands (2027-01-01, on `d89af2ee`, the Gate commit): all eleven facts PASS, by its run.txt (part U's "The real window (part U)"). **The owner's first listen, 2026-11-29** (Windows 11 build 26300, Narrator, the pass's Release build of `750eb33` started from `narrator-walk.cmd`; steps 1 to 6, as the owner wrote them down, then stopped: "Fix the issues and get back to me and I will test and answer again"). Step 1: "Visual Commit Window", then "Repo ops button", then "Scan off". Step 2: after the first F6 "Branches remotes tags and smashes list" (the owner's spelling; the list's name is `Branches, remotes, tags and stashes`), then "Local branches button"; after another F6 the graph had the focus and Narrator said "No item in view", where "Commit graph, list" was expected. Step 3: nothing on any Down. Step 4: nothing. Step 5: silence after Home, End and PageDown. Step 6: nothing. Steps 7 to 21a were not taken. The silence on the rows is the finding that 9.9 item 1 and D460 name: Narrator does not read below the graph by itself, so the selected row's live region, whose UI Automation node Avalonia makes only for a client that reaches it (D455), raises nothing that Narrator hears; launch 13 passed because it reads the graph's first child before it listens. By D460 the route gets a new decision, its fix is code, the gate's passes run again on the fix's commit, and the owner listens again; what the route became is recorded here and under "Found by the gate" when it is built. What follows is the row as it stood before the listen. The steps and the words expected at each: part U's "The Narrator walk-through by hand". Each step "as expected", or the words heard. Started on two tabs (the ops copy active, the stopped merge second) with `VISUALCOMMIT_TIME_ZONE=UTC`. Silence where a row's name is expected (step 3's rows, step 5's Home and End) is a finding that reopens the route (9.9 item 1); step 2's "Commit graph, list" alone, no row being selected, is none. Open points 85 and 86. The owner's, still to come. Prepared by the lead in `…/gate/hand/narrator/`, built from the tests' own scenarios by a small program beside it (`…/gate/hand/make/`), each file a byte copy, verified by two readers: `repo-ops`, a copy of "ops" with README.md changed and not staged; `repo-ops-origin.git`, its origin, for step 14's fetch; `repo-merge`, the stopped merge with `notes.txt` in conflict; a data folder whose session holds the two tabs, `repo-ops` active; and two start files, `narrator-walk.cmd` (steps 1 to 20's close) and `narrator-walk-no-git.cmd` (step 20's second start, with `VISUALCOMMIT_GIT_STAND_IN=none`). Where they differ from part U's text of the start: they are `.cmd` files, not the PowerShell line; beyond CLAUDE.md's isolating variables and `VISUALCOMMIT_TIME_ZONE=UTC` both set `VISUALCOMMIT_AUTO_FETCH_MINUTES=0`, as every test process has it, so that step 14's fetch never waits behind a fetch in the background, and both clear the six `VISUALCOMMIT_LIVE_*` variables; the first also clears `VISUALCOMMIT_GIT_STAND_IN`; and the stopped merge is a copy without the `u-untracked.txt` that launch 13 writes into its work tree ("Changes to expected results") |
| Phase 6's System step: with System chosen in the settings screen, Windows' app mode switched while the app runs; the window, its title bar and the open views follow within a second | Phase 6 (D224; phase 6's report, "By hand on Windows at acceptance") | Pass: as expected (the owner, 2026-12-06, on the Release build of `c7a4509`) | The owner's, made on 2026-12-06 (design 13.1's ruling 128); its steps are in phase 6's report and on the lead's page for the owner (above) |
| The guide's site, from the `guide-site` artifact of `guide.yml`'s run on the gate commit, or of a `workflow_dispatch` run of it on that commit (`gh run download <id> -n guide-site`, the downloaded folder served by `python -m http.server`), by the lead: every picture of the catalogue (42 shots, 84 files, 11.3.2, less any the lead dropped during §11, 13.4 item 21), the Light and the Navy theme each showing its own image of each picture (D440); the text drawn in them (the graph, the diffs) the demo's alone, which `LeakGuard` does not see (11.9); search finds "rebase"; the browser's network panel shows no request to another host (ruling 18, D441); every `SUMMARY.md` link opens its page; and the five addresses the first-run links open each reach its section of `troubleshooting/git.html` (`#git-missing`, `#git-chosen-missing`, `#git-too-old`, `#git-not-working`, `#helper-missing`; this report's addition, open point 108) | Part G (design 0.5, 11.5, 11.9; rulings 18, 61; D439 to D441, D451) | Pass | By the lead (ruling 114). Read on the `guide-site` artifact of `guide.yml`'s run 45917903593, on `53e07c4`, downloaded on 2026-11-26: 35 HTML files and the 42 shots in both themes, 84 pictures; `scripts/check-guide-links.py` has no finding; the search index holds "rebase", and in headless Edge, with the site served from the laptop, the search listed "22 search results for 'rebase'"; the Light theme showed the light pictures and Navy the dark ones; the pages asked for nothing outside the laptop's own server (Edge itself contacted Microsoft's services, as at any start); the five anchors are in `troubleshooting/git.html`. Two Opus inspectors read the 42 shots in both themes against their pages: 38 passed at once; three doubts were no fault (`first-run-not-working` and `first-run-too-old` show the fake probe's made-up Windows paths, ruling 63, and both inspectors found no other text in their shots than the demo's; `resolver`'s scroll bar across its last line is on ruling 95's list, and its Result pane's first line, cut in half, is the app's own scrolling); one alt text was wrong. Two faults of the pages were corrected in docs (D471, ruling 114; `6035e71`): each of the 92 image tags now carries `width`, half its picture's pixel width, since on a display at 100 % a picture showed at twice the app's size; and the settings page's Git picture's alt text names no path. Run 45953481558, on `6035e71`, downloaded on 2026-11-26: the links' check has no finding, each of the 92 tags carries its width, the 84 pictures are the files read before, and in headless Edge at scale 1 the graph page's picture is 440 CSS pixels wide, the app's own size. Run 45965143205, on `e632e72`, downloaded on 2026-11-27: the links' check has no finding, and the 84 pictures and the pages are the files of run 45953481558. The artifact is kept 14 days (11.3.4), and a gate commit that changes only the real-window project starts no guide run (D451): `750eb33`'s push changed nothing the guide's workflow watches and started none, so the lead started one by hand, as D451 says (`gh workflow run guide.yml --ref phase/8a-release-readiness`: run 46024262689 on `6120f86`, docs alone after `750eb33`; its site downloaded on 2026-11-27 into `…/gate/guide-site-46024262689/`). Its site holds the same 84 pictures and 35 pages as run 45953481558's, each of the 92 picture tags with its width and the five anchors in place, and the links' check has no finding on it: that reading is the check of the guide's site of the counted round of 2026-11-27 (ruling 116). For the last round the lead started the workflow by hand on `d89af2ee`, the Gate commit (D451): run 53253913684, 2027-01-01, its build succeeded and its deploy skipped, as on every branch but `master`; its site, downloaded into `…/gate/guide-site-53253913684/`, holds the same 84 pictures and the same 35 pages by name, two of them changed by the fix's docs (`first-run.md` and `keyboard-and-screen-readers.md`), and `scripts/check-guide-links.py`, its self-test passed (245 of 245 cases), has no finding on it. One sentence was added to `keyboard-and-screen-readers.md` after it, in docs alone, at the cold-read check (ruling 145); that push's run of the workflow is in status.md's CI section. Not measured: Firefox and Safari (ruling 114). Open points 108, 110 |
| After the merge (ruling 64; D408, D451): at "Phase 8a accepted", before `master` is pushed, GitHub Pages' source set to "GitHub Actions" (the owner, or the lead through `gh api` at the owner's word); after the push, the guide's run on `master` read, and run again by `workflow_dispatch` if it ran before the setting; the live address `https://rahimpasha.github.io/VisualCommit/` answers; the `github-pages` environment's branch rule read, and if it admits more than `master`, the owner's leave asked to set it | Part G (design 0.5, 11.5, 11.9, 13.3) | Not yet | At "Phase 8a accepted", not at the gate; the guide's run is recorded beside CI's in `status.md` (11.3.4, D451). Without the owner's answer on the source, `master` is pushed all the same, and the guide's workflow is started by hand once the source is set (CLAUDE.md's "Phase N accepted"). Until then the app's links answer "not found" (1.7, 11.9) |

### The Narrator walk-through, step by step

For the second listen (the Narrator row above): the words the owner should hear at each step now,
beside what was expected and what the owner answered on 2026-11-29. Before step 1 the owner turns
Narrator on (Ctrl+Win+Enter) and only then starts the app by a double-click on `narrator-walk.cmd`,
so that Narrator runs before the app, as a screen reader's user starts it and as the cold listener's
facts register before the start (design 15.8.6). For each step the owner answers "as expected" or
"different", with the words heard where different; the speech recap after steps 8, 15 and 21a is
welcome where the owner can paste it and is not needed for the answer (the lead, 2026-12-01). The
full text of each step, with the words of Narrator's own that count for nothing (a control's type,
"selected" or a word for not selected, a list's name or count as context, a key, "Scan off"), is
part U's "The Narrator walk-through by hand"; this table gives the words that must be among what is
heard. Dates are in UTC, as the start files set them.

The "Why" column names the decisions that made the step sound as it does now; the reasons are in
"Changes to expected results" (2026-11-30, 2026-12-01 and 2026-12-06). The machine's column names
the real-window fact or launch that repeats the step, and its last run before 2026-12-03: "PASS,
2026-12-01" is the lead's run on the merged code of that day (`933d800`'s code, `start` merged);
"PASS on `ccd0c36`" is the class's first whole run, on proof's merge, 2026-11-30, before D485 to
D488. On 2026-12-03, on `99a6eb3`, whose code is `933d800`'s, the class ran whole, its twelve facts
PASS, and phase 8a's real-window part whole, launch 13 among its 13 PASS (part U's "The real window
(part U)"). For steps 20 to 21a the column also names the lead's runs of 2026-12-06: on `d7b7c0c`
for D489, and on `140d794`, D490's merged code, and of 2026-12-07 on `f8a8605`, D492's merged code.
Since then the gate's last round has run every fact and launch the column names: the class whole,
its eleven facts PASS, on `68e13d1a` on 2026-12-31 and in the real-window pass on `d89af2ee`, the
Gate commit, on 2027-01-01, with launch 13 PASS there. A listener that hears an event proves that
the app sent it to a client, not that Narrator speaks it: Narrator was heard on the fix in the
owner's second, third and fourth listens (2026-12-06), on D490's start focus in the fourth, and on
D492's in the fifth (2026-12-30); what it says, and in what order against its own reading of the
focus, only the owner's ears can tell (design 13.1's ruling 117, limit 1; design 15.3.8; 15.8.8's
limit 10).

For the fourth listen (2026-12-06, D490; design 15.13.5): rows 20, 21 and 21a give the words
expected now, and two rows are new, 20a, the control (Shift+Tab, then Tab), and 20b, a start behind
another window, named as on the lead's page for the owner, which takes the steps in the order 20,
20a, 21, 21a, 20b; their machine's column names the lead's run of the three first-run facts and
`Cold_notice_status` on `140d794`, D490's merged code, on 2026-12-06 at 16:04 ("The real window
(part U)"), and their last column keeps the second and third listens' answers and the fourth's
(design 13.1's ruling 134). What a screen reader says at those steps was design 15.13.5's
expectation until the fourth listen, which heard step 20 so and the start behind otherwise (step
20b's row).

For the fifth listen (2026-12-30, its page made on 2026-12-07; D492; design 15.14.5, 13.1's rulings
137 and 138): the owner's page (its version `1796633029-b248`) takes, in this order, step 20, step
20b, the control after 20b (the page's step 20c, this table's row 20a), step 21a with `whoami.exe`
chosen in the Open dialog and Narrator+0 written down after the refusal, and step 17 again whole,
with an optional speech recap, on the Release build of D492's merged code that the lead's desktop
runs built (`f8a8605`, `0.1.0+f8a8605…`, which About shows as "0.1.0 (f8a8605)"), from the same two
start files. Row 20b's expected words are D492's; the other rows' are unchanged. Rows 20, 20b, 21
and 21a add in their machine's column the lead's runs on `f8a8605` of 2026-12-07 ("The real window
(part U)"), and the last column of the five rows the page takes holds the owner's answers. The owner
took the page on 2026-12-30, from 16:13 local time, with Narrator on, and marked each of the five
steps as expected, with no recap. What Narrator says with this build at a start behind was design
15.14.5's expectation until then and was heard so (row 20b). The app's log of the sitting holds that
one start without git and a second start, with git, for step 17; so a start in front was not heard
on this build (row 20), and no program was chosen at step 21a (its row; design 13.1's ruling 138).

| Step | The owner does | Heard now: the words that must be among what is heard | Why | 2026-11-29: the first expectation, and the owner's answer | What the machine has shown, and what only the ears can tell | Second listen |
|---|---|---|---|---|---|---|
| 1 | VisualCommit's window in front: if it did not open in front, one click on its title bar, or Alt+Tab | By the focus: "VisualCommit, window", then the active tab's button, "repo-ops, button"; Narrator may add "Scan off". Not to be heard: a row's words or a status text | Narrator's own words allowed and the focused control named (2026-11-30, "The Narrator walk-through: its start, and how each step is heard") | Expected: "The app in front: its title, `VisualCommit`". Answer: DIFFERENT; heard "Visual Commit Window", then "Repo ops button", then "Scan off", the words the step now expects | `Cold_rows`' step 1: from the start to the first key the app raised no notification and no live region's event (PASS, 2026-12-01). The window's and the button's words are Narrator's reading of the focus on ordinary controls: the ears alone | 2026-12-06, on `c7a4509`: as expected |
| 2 | F6 twice, one at a time | First F6, by the focus: "Local branches, button", the left panel's list possibly named before it. Second F6, by the focus: "Working changes", the graph's first row, not selected; "Commit graph, list" and "1 item" possibly before it, a word for not selected possibly after it. Not to be heard: "No item in view"; "selected" after "Working changes" | D481: with rows and none selected, the graph gives the focus to the row the first Down selects, not selected | Expected: "Commit graph, list" alone. Answer: DIFFERENT; after the first F6 "Branches remotes tags and smashes list" and "Local branches button", after the second "No item in view" | `Cold_rows`' step 2: exactly one focus event onto the entry row, `Working changes`, not selected, its help text empty, and none onto `GraphRows` (PASS, 2026-12-01). What Narrator says round a row that is not selected: the ears (ruling 118, "Still unproven") | 2026-12-06, on `c7a4509`: as expected |
| 3 | Down four times, one at a time | Each by the focus, once: "Working changes", now selected, "selected" possibly after it; "Stash: On main: Experiment, 2026-01-01 12:07, stash@{0}"; "Conflicting change, Test Author, 2026-01-01 12:06, branch feature/conflict"; "Fast-forward me, Test Author, 2026-01-01 12:05, branch feature/ff". Not to be heard: a row twice for one key, "No item in view", "Commit graph" alone | D474 (1), D481: each row takes the keyboard focus | Expected: the same four rows, then through the row's live region. Answer: DIFFERENT; nothing on any Down | `Cold_rows`: each Down one focus event onto the row with its words, from the graph's two cursors by turns, UI Automation's focus on the row (PASS, 2026-12-01). Whether Narrator speaks a focused row, and whether it adds a position ("1 of 1"): the ears | 2026-12-06, on `c7a4509`: as expected |
| 4 | Down once more, then Narrator+0 | By the focus: "Main work, Test Author, 2026-01-01 12:04, current branch main, remote branch origin/main, tag v1.1"; on Narrator+0 its help text, "Commit 88d6b91" | D474 (1); Narrator+0 added on 2026-11-30, the row's help text being read on the focused row alone | Expected: the same row, without Narrator+0. Answer: DIFFERENT; nothing | `Cold_rows`: the move's focus event with the row's words and the help text `Commit 88d6b91` (PASS, 2026-12-01). Whether Narrator+0 reads it: the ears | 2026-12-06, on `c7a4509`: as expected |
| 5 | Home, then End, then PageDown | By the focus: Home "Working changes"; End "Initial commit, Test Author, 2026-01-01 12:00"; PageDown on the last row nothing new. Not to be heard: "Initial commit" again after PageDown | D474 (1) | Expected: the same. Answer: DIFFERENT; silence after all three | `Cold_rows`: Home and End one focus event each with the row's words, PageDown none (PASS, 2026-12-01). Narrator's speech: the ears | 2026-12-06, on `c7a4509`: marked DIFFERENT, with the step's own words: Home and End as expected; PageDown moved nothing and Narrator was silent. Beyond the step the owner pressed PageUp, "Working changes", then PageDown, "Initial commit, Test Author, 2026-01-01 12:00". No finding (design 13.1's ruling 128) |
| 6 | Up until "Main work" is heard; Shift+Down twice; Narrator+0 | By the focus, each once: "Add core…", "Alpha one…", "Alpha two…", "Main work…"; Shift+Down: "Alpha two, Test Author, 2026-01-01 12:03, branch feature/alpha, remote branch origin/feature/alpha", then "Alpha one, Test Author, 2026-01-01 12:02"; on Narrator+0 "Commit dff8fbf, 3 commits selected", which is not expected without it | D474 (1); Narrator+0 added on 2026-11-30 | Expected: the same rows, and a note whether "3 commits selected" was heard. Answer: DIFFERENT; nothing | `Cold_rows`: each move one focus event, at the second Shift+Down with the help text `Commit dff8fbf, 3 commits selected` (PASS, 2026-12-01). Narrator's speech: the ears | 2026-12-06, on `c7a4509`: as expected |
| 7 | Down | By the focus: "Add core, Test Author, 2026-01-01 12:01, tag v1.0". Not to be heard: a count of selected commits | D474 (1) | Not taken | `Cold_rows` (PASS, 2026-12-01). Narrator's speech: the ears | 2026-12-06, on `c7a4509`: as expected |
| 8 | Up until "Working changes"; the speech recap, where the owner can | By the focus, each once: "Alpha one…", "Alpha two…", "Main work…", "Fast-forward me…", "Conflicting change…", "Stash…", "Working changes" | D474 (1) | Not taken | `Cold_rows` (PASS, 2026-12-01). Narrator's speech: the ears | 2026-12-06, on `c7a4509`: as expected |
| 9 | Shift+F10, then Esc | Shift+F10, by the focus: "Stage all, menu item", its key, a position or the menu's heading possibly added; Esc, by the focus: "Working changes", "Commit graph, list" possibly before it. Not to be heard: "Commit graph, list" alone, "No item in view" | D474 (1): the menu gives the focus back to the row | Not taken | `Cold_rows`' step 9: a focus event onto `Stage all`, then at Esc one focus event onto the row, "Working changes" (PASS, 2026-12-01). Whether the row's words come twice there: the ears | 2026-12-06, on `c7a4509`: as expected |
| 10 | With the mouse, under Local branches: the folder `feature` (it opens), then `alpha` | By the focus: "feature, button", "alpha, button", the left panel's list possibly named; by an announcement: "Alpha two, Test Author, 2026-01-01 12:03, branch feature/alpha, remote branch origin/feature/alpha". Not to be heard: the commit's row twice; "Avalonia.Controls.DockPanel" | D474 (2), D476: a row changed with the focus elsewhere is announced | Not taken | `Cold_ref_click`, by the real mouse and not cold by design: the branch row's focus event, then one notification of the commit's row, the folder nothing (PASS on `ccd0c36`; not run on the merged code of 2026-12-01). Whether Narrator speaks the announcement, and its order against "alpha, button": the ears | 2026-12-06, on `c7a4509`: as expected |
| 11 | F6 twice, one at a time; no Tab | First F6, by the focus: "Alpha two, Test Author, 2026-01-01 12:03, branch feature/alpha, remote branch origin/feature/alpha", "Commit graph, list" possibly before it; second F6, by the focus: "alpha.txt, button", "Changed files, list" possibly before it. Not to be heard: Alpha two twice at the first F6 | D474 (1): the graph gives its focus to its row | Not taken | An F6 into the graph onto its row: `Cold_tab_switch`'s control (PASS on `ccd0c36`). The second F6 lands on an ordinary button, held headless by the keyboard pass. Whether Narrator reads the row twice as the focus enters the list: the ears | 2026-12-06, on `c7a4509`: as expected |
| 12 | Ctrl+Shift+M; Shift+Tab until "README.md, button"; Tab | By the focus: "Summary, edit"; by an announcement: "Working changes"; by the focus: "README.md, button", then "Stage README.md, button". Not to be heard: "Working changes" twice | D474 (2), D476: Ctrl+Shift+M selects the working-changes row while the focus is outside the graph | Not taken | `Cold_rows`' step 12: a focus event onto `CommitSummary`, then one notification "Working changes" (PASS, 2026-12-01). The announcement's order against "Summary, edit": the ears | 2026-12-06, on `c7a4509`: as expected |
| 13 | The focus onto the status bar's "Activity log" button | By the focus: "Activity log, button"; Narrator may add "Ctrl+J" | No change of route; Narrator's reading of a key allowed (2026-11-30) | Not taken | No real-window fact: an ordinary button, held headless by the sweep and the keyboard pass. Narrator's speech: the ears | 2026-12-06, on `c7a4509`: as expected |
| 14 | Ctrl+Shift+F | By announcements, wherever the focus is: "Fetching from all remotes…" once, then "Fetched from all remotes" once; the first may be replaced by the second when the fetch ends before Narrator has said it. Not to be heard: either twice, a percentage, a row | D474 (2), D476 | Not taken | `Cold_status_bar`: the start and the result one notification each, in order (PASS on `ccd0c36`; not run on the merged code of 2026-12-01). Narrator's speech: the ears | 2026-12-06, on `c7a4509`: as expected |
| 15 | Ctrl+F; type `alpha`; Enter; no Esc (the search bar stays open for steps 16 and 17); the speech recap, where the owner can | By the focus: "Search, edit"; Enter, by an announcement: "Alpha two, Test Author, 2026-01-01 12:03, branch feature/alpha, remote branch origin/feature/alpha"; ", matches the search" not expected. Not to be heard: "Search, edit" again, "Commit graph", the row twice | D474 (2), D476 | Not taken | `Cold_row_elsewhere`: Enter, F3 and Shift+F3 one notification each, the focus kept in the search box (PASS on `ccd0c36`). Narrator's speech: the ears | 2026-12-06, on `c7a4509`: as expected |
| 16 | Ctrl+Shift+P; Down, Down, Up; `fet` and a pause; `zz` and a pause; Esc | By the focus: "Search commands, edit", "Command palette" possibly before it; by announcements: "Fetch all remotes, Ctrl+Shift+F"; Down "Pull, Ctrl+Shift+L"; Down "Push, Ctrl+Shift+K"; Up "Pull, Ctrl+Shift+L"; after `fet` and the pause "Fetch all remotes, Ctrl+Shift+F"; after `zz` and the pause "No matches"; Esc, by the focus: "Search, edit". Not to be heard: an entry twice for one key, an entry or "No matches" between the letters, "No matches" twice | D474 (2), D476, D482 | Not taken | `Cold_palette`: each of these one notification, the typed words' after the pause alone (PASS on `ccd0c36`). Narrator's speech and the opening's order against "Search commands, edit": the ears | 2026-12-06, on `c7a4509`: as expected |
| 17 | Ctrl+, ; Down to About; Enter; Narrator+W; Esc | Each Down, by the focus: a section's button; on Narrator+W, among the rest: "VisualCommit", the owner's name after "Created by", the version "0.1.0 (…)"; Esc, by the focus: "Search, edit" | No change of route since 2026-11-30 | Not taken | No real-window fact repeats it: ordinary controls; About's version read in launch 3 (part A). Narrator's speech: the ears | 2026-12-06, on `c7a4509`: DIFFERENT; the owner restarted Narrator, took the step again and kept its speech recap, pasted on 2026-12-06: it holds every line the step expects (the section buttons, About's texts, the version in the window's reading), and besides them "Theme" after "About, button" with the five section names once more, and nothing after the window's reading, where Esc's "Search, edit" belongs (in the recap's take the focus before Ctrl+, was on the tab's button). Which of these the owner meant is asked (2026-12-06). The step by the keys in the headless window that day: each Down moves the focus alone, Enter shows About with the focus kept, Esc gives the focus back to the search box (ruling 129). Asked again on the pages for the third and the fourth listen and not answered: the question is dropped, and the step is taken again whole on the page for the next listen (ruling 134). Fifth listen, 2026-12-30, on the Release build of D492's merged code (About: 0.1.0 (f8a8605)), on the sitting's second start, with git: taken again whole (Ctrl+, , Down to About, Enter, Narrator+W, Esc): as expected, which closes the second listen's DIFFERENT, never described (ruling 138). |
| 18 | Ctrl+Tab to the second tab, `repo-merge`; Down; a double-click on `notes.txt` in the right panel; the focus onto the resolver's "Next conflict" | At the switch, by the focus: "Working changes, 1 conflict", not selected, "Commit graph, list" and a count possibly before it; Down, by the focus: the same words, "selected" possibly after them; then "Next conflict, button", "Alt+Down" possibly added. Not to be heard: "selected" before the Down, a status text at the switch, "No item in view" | D474, D476, D481 | Not taken | `Cold_tab_switch`: a switch onto a tab's entry row, one focus event, not selected, none onto `GraphRows` (PASS on `ccd0c36`, between two copies of "ops" with the focus in the graph); this switch, from the search box, is held headless alone. Narrator's speech: the ears | 2026-12-06, on `c7a4509`: as expected |
| 19 | A click on the resolver's "Close the resolver" button; Narrator+Tab | By the focus: "Working changes, 1 conflict"; Narrator+Tab: the same words, "selected" possibly after them. Not to be heard: "Commit graph, list" alone, "No item in view" | D474 (1), D481; D485 (2026-12-01): the focus event of the return reaches a client again | Not taken | Launch 13: after a real click on that button exactly one focus event onto the row, "Working changes, 1 conflict", and UI Automation's focused element that row (failed on 2026-11-30, no focus event came; PASS alone on 2026-12-01, `594956e`'s code). Narrator's speech there: the ears | 2026-12-06, on `c7a4509`: as expected |
| 20 | Alt+F4; a few seconds after the window has gone, a double-click on `narrator-walk-no-git.cmd`; then nothing touched until Narrator is silent (a window that opens behind another is taken as 20b) | By the focus, once, and no announcement: "VisualCommit, window"; the group's name, the screen's message, "VisualCommit needs Git. VisualCommit works through the Git installed on this computer, and it found none: not on the PATH, nor in Git for Windows' usual install folders.", and "group"; then "Install with winget…, button". Noted, no finding: "Scan off"; "New tab, button" (or the tab's folder name) read before the group, when the group and the button follow. Not to be heard: the message twice; "custom"; "New tab, button" as the last words; an announcement of the title or the body after the button | D490 (2026-12-06): the screen's first button takes the focus at a start, the screen a group named by its message with no help text, a showing told by that focus alone; D486 and D488 retired. D492 (designed 2026-12-06, merged 2026-12-07): the focus given only once the window is in front, which changes nothing at a start in front. Until then: D474 (2), D475; D486, D488: each text said again until delivered to a client, for at most 10 s in front; D487: released when a window started behind comes to the front | Not taken | On `f8a8605`, D492's merged code, 2026-12-07: `Cold_first_run` PASS from 01:28, the window in front by the start's click on its title bar, and from 01:32, after `Cold_rows` in the same process, in front by itself; `Cold_first_run_registering` PASS from 01:28, in front by itself; each start in the first form, `Start focus front: the window is in front.` at Debug before the look's line, with one focus event of the app's onto `GitSetupWingetButton`; no start met the second form, a wait before the front (design 13.1's ruling 137). On `140d794`, D490's merged code, 2026-12-06 at 16:04: `Cold_first_run` PASS, the window in front by the click on its title bar: no notification at the start; one focus event of the app's, onto `GitSetupWingetButton`; UI Automation's focused element that button, its context past an unnamed Pane (the screen's scroll viewer, passed over as layout) `GitSetup`, a Group ("group") named by the screen's message, its help text empty; `Start focus: GitSetupWingetButton.` at Info, 517 ms after the front. `Cold_first_run_registering` PASS, in front by itself: the same, the line logged while the listener's registration ran. Until D490 the facts held the start texts: on the merged code of 2026-12-01 `Cold_first_run` (in front by itself; each text heard once), `Cold_first_run_registering` (the title not delivered at tries 1 to 4, delivered at try 5; each heard once) and `Cold_first_run_behind` (released 97 ms after the click; each heard once), all PASS; before D486 the texts were lost in two starts of four (2026-11-30), and before D487 they were not released for a window started behind until a later activation (2026-12-01). Whether Narrator says the group's message with the button: the ears (design 15.13.6) | 2026-12-06, on `c7a4509`: DIFFERENT; the owner kept the speech recap of a fresh start of Narrator and the app, pasted on 2026-12-06: "VisualCommit window, New tab, button," and nothing after it. **Neither announcement was spoken: a finding, open** (ruling 129; its mend waits for the probe starts). The app's log of the listen holds four starts without git (04:26:52, 04:29:30, 04:30:36 and 04:33:31, local time): in each the title and the body raised once each and consulted in full (`OOHOOO`) at the first raise, 0.4 to 0.7 s after the window opened, with four requests for the speech window's provider after them: each delivered once to a client by D488's rule, with six calls (`OOHOOO`), where every raise Narrator spoke in the listen has nine (`OOHOOOOOO`): a listener took them that does not speak them, and D488's rule took it for the reader. Third listen, 2026-12-06, on `8a14f52`'s build, the step only opening the screen for step 21 (the page said this build does not mend it): as expected, the window and the tab's button and no announcement. The app's log: the window started behind another, the two texts held 16 s, raised once each as it came to the front, six calls each. The probe starts of the same sitting and what they settle: ruling 130. Fourth listen, 2026-12-06, on the Release build of `140d794` (About reads 0.1.0 (140d794)): **as expected: step 20 is mended as heard.** The app's log: the sitting's five starts of this build each with `Start focus: GitSetupWingetButton.`, 261 to 783 ms after the window opened, and no announcement at a start (ruling 134). Fifth listen, 2026-12-30, on the Release build of D492's merged code (About: 0.1.0 (f8a8605)), the page's version `1796633029-b248`: marked as expected. The app's log of the sitting holds one start without git, whose window opened 28.4 s after its process began and came up behind another: that start is taken as 20b (its row), and a start in front was not heard on this build. It stands on the fourth listen, which heard it on D490's build, and on the cold listener's three starts in front on `f8a8605`, each in the first form with one focus event: D492 changes nothing that a start in front raises. The lead accepts that and does not ask again (ruling 138). |
| 20a | After step 20 (and after 20b where the owner can): Shift+Tab once, listen, then Tab once | Shift+Tab, by the focus: the element it reaches outside the screen, noted. Tab, by the focus: the group's message and "group" again, then "Install with winget…, button" | D490: the control of the group as the focus's context (design 15.13.5); it tells whether Narrator says a group's name at all | Not taken (new on 2026-12-06) | No real-window fact takes it. `GitSetupControlViewTests` holds the buttons' context in the control view headless, the screen past its own scroll viewer alone, and the first-run facts read that context at the start on the desktop (`Cold_first_run`, PASS on `140d794`, 2026-12-06). Whether Narrator says the group's message as the focus comes back into it: the ears | Not taken (new on 2026-12-06). Fourth listen, 2026-12-06: as expected. Fifth listen, 2026-12-30, on the Release build of D492's merged code (About: 0.1.0 (f8a8605)): taken after 20b, as the page's step 20c (Shift+Tab, then Tab, the group's message before the button): as expected; the app's log holds nothing of a Tab (ruling 138). |
| 20b | Alt+F4; a double-click on `narrator-walk-no-git.cmd` and at once one click on the title bar of Explorer's window, so that VisualCommit opens behind it; about five seconds; then VisualCommit's button on the taskbar (a click on its title bar or Alt+Tab, if used, noted) | While behind: nothing of VisualCommit, however long (D492). After the taskbar's button, by the focus, once, and with no announcement, as at step 20: "VisualCommit, window", the group's message and "group", "Install with winget…, button". Noted: the taskbar's own words first; "New tab, button" read first, as long as the group and the button follow. A finding: any word of VisualCommit's window, message or button while it is behind; nothing of the screen at the front; the message twice; the window and the button without the message | D492 (2026-12-06), after the fourth listen: the start focus is given only once the window is in front, so nothing of the screen goes out while it is behind (from D490 until then it was given at the same moment whether or not the window was in front, and the words heard behind were noted, no finding); D487's release stays, for a text asked while the window is behind | Not taken (new on 2026-12-06) | On `f8a8605`, D492's merged code, 2026-12-07 from 01:28: `Cold_first_run_behind` PASS under D492's rules: kept behind, none of the six reads of the foreground after the window's first sight, the last just before the click, finding it in front (another program's window was in front); the wait's line at Info 554 ms after the window's first sight; before the click no focus event, no notification and no live region's event of the app's, and no look's line; the click's down 3.0 s after the wait's line; the front line, `Start focus front: the window is in front after 3084 ms.`, 72 ms after the down; the look's line, `Start focus: GitSetupWingetButton.`, 63 ms after the front line; exactly one focus event of the app's, onto `GitSetupWingetButton`, 134 ms after the down on the listener's clock; UI Automation's focused element the button in its group, named by the message, its help text empty. On `140d794`, 2026-12-06 at 16:04, under D490's rules: `Cold_first_run_behind` PASS: kept behind, none of the reads of the foreground after the window's first sight finding it in front; the start focus line logged while behind; one focus event of the app's onto `GitSetupWingetButton` while behind, noted and not judged; at the click no further focus event (allowed); UI Automation's focused element the button in its group, named by the message, its help text empty; no notification. Until D490 the fact held the two start texts held for the front and released at the click (PASS, 2026-12-01 and 2026-12-03). Narrator speaks a focus event of a window behind another (the fourth listen, design 13.1's ruling 134); whether it says the window, the group's message and the button as the focus comes at the front with D492's build: the ears (design 15.14.6 (1)) | Not taken (new on 2026-12-06; the third listen's start behind is in step 20's row). Fourth listen, 2026-12-06, on the Release build of `140d794`: **DIFFERENT, a finding.** In the owner's words: "Right from the beggining it started to narrate. Even though I clicked on the explorer title window but it did not stp narrating." Narrator's words after the double-click: "VisualCommit window, VisualCommit needs Git. VisualCommit works through the Git installed on this computer, and it found none: not on the PATH, nor in Git for Windows' usual install folders. group, Install with winget…, button,". What it said after the taskbar's button was not written. This row allowed the words while behind as noted; the lead's page told the owner to expect nothing of VisualCommit then. The probe starts of the same sitting, by the same procedure, on the lead's probe build (`ce7f144`, never merged): with the product's look and the focus given again at the front (`front-refocus`), DIFFERENT, the same words at once, the app's log holding the start focus with the window behind at the look and the window in front 40.4 s later; with the start focus given only once the window is in front (`at-front`), as expected, nothing of VisualCommit while behind and the same words as the window came to the front, the log's start focus 12.6 s after the first look and 29 ms after the window was found in front. So Narrator speaks a focus event of a window behind another (design 15.13.6's (5)), and the mend is the start focus given only in front (design 13.1's ruling 134; D492, designed before its code). Heard again on the mend's build. Fifth listen, 2026-12-30, on the Release build of D492's merged code (About: 0.1.0 (f8a8605)), the page's version `1796633029-b248`: **as expected: the start behind is mended as heard.** Nothing of VisualCommit while its window was behind, and the window, the group's message and the first button as it came to the front. The app's log of the sitting: one start without git, its window opened at 16:14:20 local time; the look at 16:14:21.151 found the window not in front and wrote the wait's line; `Start focus front: the window is in front after 17898 ms.` at 16:14:39.047 and `Start focus: GitSetupWingetButton.` 148 ms after it; no other front line and no speech line of the screen (ruling 138). |
| 21 | From "Install with winget…": Tab three times, one at a time; Narrator+0 on "Check again"; Enter; Enter once more | By the focus: "Download Git for Windows, button", "Choose git.exe…, button", "Check again, button", none with the group's message again; on "Check again" its description, "VisualCommit needs Git", possibly after it, noted either way; Narrator+0, noted; Enter: nothing while it searches, then by an announcement "VisualCommit needs Git", once for each Enter. Not to be heard: "Checking…", the body, the title twice for one Enter | D474 (2); D476 as D489 changes it (2026-12-06); D463 (3); D490 (2026-12-06): three Tabs from the screen's first button, the group named by the message, not the title | Not taken | `Cold_first_run`'s Check again: no `Checking…`, no title announced, the focus back on the button with the title as its help text (PASS, 2026-12-01). Since D489 the step requires the title's notification after that focus event: PASS on `d7b7c0c`, 2026-12-06 (the focus event 26 ms after the key, the notification 7 ms after it; `again/cold-two-01.run.txt`). On `140d794`, D490's merged code, 2026-12-06 at 16:04: three Tabs to "Check again", as many as the screen's buttons before it, each one focus event, Check again's with the title as its help text; at Enter one more search, then the title's notification 7 ms after the focus event onto the button (PASS). On `f8a8605`, D492's merged code, 2026-12-07 from 01:28 and from 01:32: the same, the title's notification 10 ms and 5 ms after the focus event onto the button (PASS). Narrator's speech: the ears | 2026-12-06, on `c7a4509`: against that day's expectation ("Check again, button" again when the search ends; on Narrator+0 the title): DIFFERENT; "Check again" on Tab; nothing after Enter; on Narrator+0 "No advanced information available". The app's log: twelve searches from 04:34:48 to 04:35:42 and no speech line, as designed then. Two findings: the silence, which D489 mends ("Heard now" is the new expectation); the missing description, its cause not established (design 15.12.5). Third listen, 2026-12-06, on `8a14f52`'s build (its code `d7b7c0c`'s): marked DIFFERENT, for Narrator+0 alone. "Check again, button" after several Tabs; Narrator+0 before Enter: "No advanced information available"; the first Enter: "VisualCommit needs Git"; the second Enter: "VisualCommit needs Git". **D489 is heard: each press is answered once.** The app's log: four searches (12:06:31, 12:07:00, 12:13:24 and 12:13:27), the title raised after each, MostRecent, nine calls each. The description on Narrator+0 stays open; one reading that fits what was heard, untested: Narrator gives no help text that repeats a name it has given, here the screen's (ruling 130). Fourth listen, 2026-12-06, on the Release build of `140d794`: as expected; what Narrator+0 said on "Check again" was not written. The app's log: four searches (20:56:47, 20:56:54 and two 94 ms apart at 20:57:19), the title raised once after each, MostRecent, nine calls each. |
| 21a | Shift+Tab to "Choose git.exe…"; Enter; in Windows' Open dialog `C:\Windows\System32\whoami.exe`; Narrator+0 on the button after the refusal, written down (added on 2026-12-06); the speech recap, where the owner can | By the focus: "Choose git.exe…, button"; after the dialog the window and, since D490, the group's message possibly again, then by the focus "Choose git.exe…, button"; then by an announcement: "This Git did not report its version. Git said: " and whoami's first line (on the laptop `ERROR: Invalid argument/option - '--version'.`); "Checking…" possibly before the button; Narrator+0: the refusal or "No advanced information available", written down. Not to be heard: the refusal twice, the refusal cut short by the button | D474 (2), D476; D490: the focus comes back into the group from the dialog | Not taken | `Cold_first_run`'s Choose, not cold by design: the focus back on Choose with the refusal as its help text, then one notification with the refusal (PASS, 2026-12-01). On `140d794`, D490's merged code, 2026-12-06 at 16:04: the same, the focus event onto Choose 3 ms before the refusal's notification (PASS). On `f8a8605`, D492's merged code, 2026-12-07 from 01:28 and from 01:32: the same, the focus event onto Choose 5 ms and 6 ms before the refusal's notification (PASS). Narrator's speech and its order: the ears | 2026-12-06, on `c7a4509`: as expected. The app's log: `Checking…` (9 characters) and the refusal (92) raised on `VisualCommit.GitSetupError`, each consulted. Third listen, 2026-12-06, same build: as expected; which of the two answers the page allowed Narrator+0 gave on the button after the refusal (the refusal, or "No advanced information available") the owner did not write, and no recap was pasted: asked again (ruling 130). The app's log: `Checking…` (9 characters) and the refusal (92) raised at 12:14:48, nine calls each. Fourth listen, 2026-12-06, on the Release build of `140d794`: marked as expected, with "Narrator + 0: No advanced information available". The app's log of the sitting holds no chosen program, no `git --version` line and no raise on `VisualCommit.GitSetupError`: the refusal was not produced this time, and the answer to Narrator+0 was given with no refusal on the screen (ruling 134). Narrator+0 after a refusal is asked once more, on the page for the next listen. Fifth listen, 2026-12-30, on the Release build of D492's merged code (About: 0.1.0 (f8a8605)), the page asking for two Tabs from the screen's first button to "Choose git.exe…", Enter, `C:\Windows\System32\whoami.exe` chosen in the Open dialog, the refusal, then Narrator+0 written down: marked as expected, with no answer of Narrator+0 written. The app's log holds no `git --version` of a chosen program and no raise on `VisualCommit.GitSetupError`: as at the fourth listen, Windows' Open dialog chose nothing, so no refusal was on the screen. The question, asked at the third, fourth and fifth listens, is dropped, and nothing rests on it: the buttons keep their descriptions whatever the answer (D463 (3)), the refusal's announcement was heard as expected at the second and third listens, and the cold listener holds it on `f8a8605` (ruling 138). |

## What proves each Delivers item

The rows of the Delivers items of parts L, I, F, K, B, A, U and G, of the git floor and the
performance pass, which have no part (design 0.1, 3.5, 10.5), and of the two items done in the
phase's first code commit, `e04762b` (design 0.1). Each row names plan.md's item by its words,
which stay, and not by its line, which moves as plan.md changes. Where a row names a page of the
guide, the page is read in the `guide-site` artifact by hand ("Checks by hand").

| Delivers item | Checks | Elsewhere |
|---|---|---|
| The contrast fixes in one round (D410; with plan.md's two items from phase 6 that it takes: the dark theme's text below 4.5:1, and every text box's placeholder) | L1 to L6; real window L1, L2, L4 a, L5 dark, L6 a to c | `ThemeTokensTests` (`Every_text_reaches_4_5_to_1_on_every_background_it_lies_on`, `The_contrast_rounds_values_are_the_designs`, `The_placeholder_has_its_own_token_at_full_opacity`, `Both_themes_hold_the_same_keys`; and, for the three texts the owner kept under 4.5:1 as recorded exceptions (D469), the eight facts of `ThemeTokensTests.DimmedTexts.cs`, which pin their figures and guard the dimmed colour and the search's dimming against any other use); `PanelViewTests`' three tests; `Phase8aExpectationTestsL` (a class of its own, in `Phase8aExpectationTests.L.cs`, which a filter `*Phase8aExpectationTests` does not match); wave 1's masked comparison against phase 7b's references with the scan's boxes, and the scan's eight lists in `docs/test-reports/phase-8a-contrast/` (design 0.7, 2.6) |
| Two instances; the macOS data folder (plan.md's item from the repo readers of 2026-11-18) | I1 (real window), I2 (and real window), I3; by hand: a second start behind another window | `SingleInstanceGuardTests`, `InstanceNoticeViewModelTests`, `MainWindowBringForwardTests`, `InstanceNoticeLiveRegionTests` (the notice's status a polite live region that a client reaches only once a try went unanswered); `AppPathsTests.The_default_data_folder_is_the_platforms_documented_one`, read in CI's macOS job's log; `Phase8aExpectationTests.I` |
| First-run experience (R4, D405; D423, D449, D453): git missing, too old or not working, each state with its own text; "Check again" without a restart; "Choose git.exe"; winget on Windows after a confirm, in a visible terminal, where winget exists; the Command Line Tools or Homebrew on macOS, the distribution's package on Linux; the missing askpass helper; with plan.md's visual check of the first-run states (missing, too old, not working, found again by "Check again") | F1 to F13, G2 (the first-run links' five addresses); real window F1, F2, F4, F5, F6, F6b, F13 | `GitSetupShellTests` (each state: no clipped text at 1100×700 and 1000×560; the view's name and help text); `FirstRunSearchTests` (a git saved in Settings while the start's search runs is searched for once that search has ended; a probe of a chosen file ends with the window); Git.Tests' `GitLocatorTests`, `OsReleaseTests`, `GitStandInTests`, `GitConfigurationForgetTests`, `GitSetupStatesTests` (the screen's state of a search's result: git's states before the helper's, `HelperMissing` only with a usable git, `Searching` before any search has ended); App.Tests' `GitAccessTests`, `CheckGitAgainTests`, `GitSetupTextsTests`, `GitSetupViewModelTests` (since the gate's fix, D472, `The_screens_path_breaks_only_after_a_separator_also_across_a_space_and_a_hyphen` among them), `PathTextBlockTests` (`IsOnePath`, D472: `As_one_path_the_stand_ins_path_breaks_only_after_a_separator_at_the_first_run_screens_width` among its eight new tests), `GitProgramViewModelTests`, `FileLauncherTests` (`ResolveStart`, `ToStartInfo` of the winget command, the one real `StartAsync`), `JsonSettingsStoreTests`, `MainWindowViewModelTests`, `SettingsDialogViewTests`; `Phase8aExpectationTests.F`; §9's sweep in the states (10) to (13) and the Narrator walk-through's steps 20, 21 and 21a (part U, by hand); the guide's `first-run.md` and `troubleshooting/git.md` with its five anchors (`AppLinksTests`; 11.3.2); the lead's by-hand `cmd.exe /S /K ""<the path found>" --version"` before §5's merge (13.4 item 7; done on 2026-11-20: the console's window stays open where Windows Terminal is the default console) |
| The git floor (D406, D420; plan.md's item "The git floor"): `GitVersion.Minimum` 2.34.1, with the "too old" texts, `requirements.md`, the README and CLAUDE.md's prerequisites; D277's branch for a git below 2.31 and the fallbacks the floor makes dead gone; a CI job on stock Ubuntu 22.04 runs the default tests on git 2.34.1, and what it found is fixed (design 0.1, 3.1) | none: §3 has no part (design 3.5); the "too old" texts, which read `GitVersion.Minimum`, are part F's (F5, F8, F10, F12) | CI's job "ubuntu 22.04 container, git 2.34 (the floor)" (`ci.yml`'s `git-floor-container`, whose step stops the job unless git is 2.34), required since `bba59c7` (no `continue-on-error`): first green in run 44727459663 (7,989 tests on git 2.34.1), green in run 46007767846 of the counted round of 2026-11-27 (8,933 tests, 7 skipped, none failed) and in run 47778230618, whose code is the Gate commit's (9,189 tests, 7 skipped, none failed; "Other platforms"); Git.Tests' `GitVersionTests.IsSupported_is_true_from_the_minimum_version_up` (`Minimum` is `new GitVersion(2, 34, 1)`); App.Tests' `MainWindowViewModelTests.The_status_bar_names_the_version_that_is_too_old_and_the_one_that_is_needed`; `GitWordsTests` (git's words on either side of 2.35 and 2.36) and `TempRepoTests` (the scenarios' stashes, `A_stash_on_a_branch_with_a_slash_names_the_whole_branch_has_git_2_36s_id_and_applies` among them); P1 in Git.Tests' `BranchOperationTests` (`A_fast_forward_is_refused_for_a_branch_checked_out_in_a_linked_worktree_and_for_a_non_fast_forward`, `A_branch_checked_out_in_a_worktree_whose_folder_is_gone_is_refused_the_same_way`, `A_branch_checked_out_nowhere_costs_one_worktree_list_before_the_fetch`, `A_worktree_path_with_a_line_break_keeps_its_branch_and_the_path_up_to_the_break`) and App.Tests' `RepositoryOperationsBranchesTests` (`A_fast_forward_git_refuses_says_why_in_its_own_sentences`, `A_fast_forwards_failure_reads_gits_refusal_in_either_case`); `ActivityLogViewTests.A_repository_opened_through_a_link_shows_its_openings_reads_under_Show_reads` (the second common-dir call, design 3.6); the files: `requirements.md`'s Git engine row ("Minimum Git 2.34.1"), the README's prerequisites and CLAUDE.md's ("Git 2.34.1 or newer"); a grep of `src/` finds none of design 3.8's names (`BindingsVersion`, `GitThatUsesTheAccount`, `UsesTheAccount`, `AccountUseForGitOldGit`, `_noDiffMergesOption`, `new(2, 31, 0)`, "before Git 2.31") |
| A broken `~/.gitconfig` shows its own message (plan.md's item from phase 6's design 8.5) | F6 (the fake), F6b (real git, also in CI's floor job on 2.34.1); real window F6 (the stand-in), F6b (real git) | `GitLocatorTests.Real_git_with_a_broken_global_file_names_its_line` (in `GitLocatorTests.Lookup.cs`): real git with `[user` on line 1 of the session's global file (`GIT_CONFIG_GLOBAL`) is `Broken` with exit code 128 and gives `GitConfigFault(file, 1)` as its `ConfigFault`, on every CI job, the floor's 2.34.1 among them; `GitLocatorTests.A_bad_config_line_is_read_from_gits_words` reads git's words |
| OpenSSH older than 8.4 ignores `SSH_ASKPASS_REQUIRE` (plan.md's item from phase 3, risk 15; ruling 7 as ruling 100 amends it, D424) | none: a log line, nothing on screen | `AskPassBrokerHelperTests` (the Info line once per session, at the first Ask or Deny scope, `AskPassBroker.AskPassRequireLineFor` the running system's: on Windows `AskPassRequireLineWindows`, `Git and ssh get SSH_ASKPASS_REQUIRE=force, so that ssh asks through VisualCommit; OpenSSH older than 8.4 ignores it, and on Windows no terminal shows its question: cancel the operation if it waits.`, on macOS and Linux `AskPassRequireLineUnix`, ruling 7's words, `Git and ssh get SSH_ASKPASS_REQUIRE=force, so that ssh asks through VisualCommit; OpenSSH older than 8.4 ignores it and asks in the terminal VisualCommit was started from, if there is one.`; `Each_system_has_its_own_words_and_only_macOS_and_Linux_name_a_terminal`); the guide's `troubleshooting/sign-in-and-ssh.md`, with its section "An old OpenSSH does not ask through VisualCommit", a bullet for Linux and macOS (answer in the terminal VisualCommit was started from, if there is one, or cancel) and one for Windows (no terminal shows the question: cancel if it waits) (11.3.2). Until step 19's fix (2026-11-24, the review's security-privacy-1 and guide-2) the line and the page gave ruling 7's sentence on every system; ruling 100 amends ruling 7, because the app starts every git without a console window, so that on Windows ssh never reaches the terminal the app was started from |
| The netrc note (plan.md's item from phase 7a's D340, risk 35; ruling 8, D424) | F14 | `AccountsNetrcNoteTests`; the guide's `accounts.md` and `troubleshooting/sign-in-and-ssh.md` (ruling 8; 11.3.2) |
| Keyboard gaps (R7; plan.md's keyboard-accessibility item, its visual check of the keyboard paths and its "Done when": every main action reached by keyboard): a hunk and chosen lines from the diff, a blame run and its menu, "Cancel {title}" in the palette, the stage rows' buttons on keyboard focus; Tab out of every read-only text view; a panel resized by the keys (design 0.1, 6.1, 6.3.9) | K1, K2, K3, K4, K8, G1 (F1 and the shortcuts list's `Help`, D417); real window K1, K2 | `KeyboardPassTests` (among them `Tab_and_Enter_on_Discard_hunk_confirmed_leave_the_focus_in_the_text`, `A_keyboard_Stage_held_while_the_user_moves_to_the_summary_leaves_the_focus_there`, `A_keyboard_Stage_held_while_the_user_goes_to_another_tab_leaves_that_tabs_lists_alone` (since step 19's fourth round it expects the other tab's graph, framed, once the stage has ended, where it expected the focus where the switch of tabs left it, on nothing, Stage being disabled by its run; D462 (4)), `A_rows_Discard_by_the_keys_cancelled_in_its_question_gives_the_focus_to_the_rows_own_button_with_the_frame` and, for the activity log's splitter, `Up_on_the_activity_logs_splitter_reached_by_Tab_heightens_the_log_by_10_and_keeps_it`; the tests of where a change of the active tab leaves the focus (since step 19's fix the window gives a focus that the switch took away to the same panel's target in the tab now shown, else to the graph area's target, and to nothing while that tab still opens, D462 (1); until then a stage row's focus was left on nothing): `Ctrl_Tab_from_a_focused_stage_row_gives_the_focus_to_the_other_tabs_first_row_with_the_frame` and `Ctrl_Tab_from_a_stage_rows_Stage_reached_by_Tab_gives_the_focus_to_the_other_tabs_first_row_with_the_frame`, renamed and rewritten by step 19 (they were `…_leaves_the_focus_on_nothing_and_F6_then_starts_at_the_left_panel`), the graph's and the summary's two as they were, and the ten facts of `KeyboardPassTests.TabSwitch.cs`; the focus kept or given back after a cancelled question, a row's menu and Amend in `KeyboardPassTests.FocusReturns.cs` (D462 (2)), and after a toggled section or folder and an eye or solo button that hides itself in `KeyboardPassTests.Toggles.cs` (D462 (3)); since step 19's third round a button whose own command hides it, pressed by the keys, giving the focus on (the settings row's drop button and the netrc note's Dismiss by `FocusReturn.AfterKeyboardPressThatHides`, D462 (2); the first-run screen's "Use the Git on the PATH" by its own view at its search's end), in `FirstRunFocusTests`: `The_rows_drop_button_pressed_by_the_keys_gives_the_focus_to_Browse_with_the_frame` (the settings row's "Use the Git on the PATH" by Enter and by Space, and "Use the Git it found" by Enter: Browse, framed, described by the row's path and note), `The_netrc_notes_Dismiss_pressed_by_Enter_gives_the_focus_to_the_Accounts_button_with_the_frame` (`SettingsNavAccounts`, framed) and `The_first_run_screens_drop_button_pressed_by_Enter_gives_the_focus_where_the_search_puts_it` (the first-run screen's "Use the Git on the PATH": Check again, framed and described by `VisualCommit needs Git`, when the search ends on Missing; the graph area's target when the search finds git and the screen goes), with `A_click_on_the_rows_drop_button_gives_the_focus_to_nobody` for the mouse, whose click on a button without the keyboard's frame arms nothing (a click on a button that still shows its frame counts as a press by the keys, ruling 102); since step 19's fourth round the window's one rule for an action by the keys that takes the focus away (`FocusReturn.FollowKeyboardPresses`, D462 (4)), in the seven files `KeyboardPassTests.AfterPress*.cs`: 122 facts (104 single ones and nine theories of two cases each), most of them pressing by the keys a control that its own press hides, removes or disables, or opening a menu by the keys, or pressing Enter in a dialog's box or a key of the router on a framed element, and holding where the focus then is, with the frame when the pressed control had it (the diff's text, which the diff's Stage lines, Unstage lines and "Show the diff" name to stand in their place, has the focus without the frame); 24 of them are guards, which passed before their round's fix (21 named `Guard_…`), 20 of them holding the place alone, with or without the frame as the app gives it there (the graph area's closers give the graph the focus without it, ruling 103); `Esc_in_the_diffs_text_gives_the_focus_to_the_graph` holds the graph's focus without the frame after Esc in a diff, the window's own return for Esc there (`MainWindow`), not the rule's, and the one place where earlier phases' checks meet a changed focus (ruling 103); and `KeyboardPassTests.AfterPress.Reading.cs` holds the second reading's 15 (no look while the window is inactive, a hold ended by a focus the user moved or by a press of the mouse, a text box's caret and selection kept, a failed Stage lines or Unstage lines, a closed tab let go, one follower for a key repeated twenty times); CI's run 45515065583 was their first on macOS and Linux, where all passed but `Open_pressed_by_the_keys_choosing_a_folder_another_tab_shows_gives_the_focus_to_that_tabs_graph` on macOS, which had answered the folder dialog with the temporary folder's path through macOS's link (`/var` for `/private/var`), which the app does not take for the tab's spelling; it now answers with the tab's own path (ruling 104)); `DiffTextViewTests`, `ConflictPanesTests`, `BlameViewTests` (`An_arrow_with_Cmd_or_Option_picks_the_carets_run` among them), `WorkingChangesTests` (`Tab_walks_every_row_of_a_list_longer_than_its_view_and_Shift_Tab_walks_back` among them), `StatusBarTests` (6.4's fail-first tests); `Phase8aExpectationTestsK` (a class of its own, in `Phase8aExpectationTests.K.cs`: part K's picture names, its texts against the app's constants, K1's `--numstat` lines and index from the "changes" scenario's files); `RadioFocusFrameTests` (a radio button's keyboard frame only drawn, never hit, and moving nothing); since step 19's second round the Tab order of the lists whose rows hold stops, in the rows' order after rows were inserted or the list scrolled, in `KeyboardPassTests.RowOrder.cs` (the left panel's list, the commit details' and the comparison's file trees, the unstaged list, the step from the unstaged list straight into the staged one, and as guards the activity log's and the interactive rebase's lists, one stop each; `RowOrderStackPanel`, D466); `RegionKeysTests`, `CommandPaletteViewTests`, `PaletteEntriesTests`, `AppShortcutsTests` passing alone (6.8 item 1); phase 2's `Check_17` and phase 5's `Check_A4_real_keys` alone in the real window at §6's merge (6.8 item 5); the inventory of main actions (design 6.3.9) in the report, from §6's merge report, with its rows "Inline or side by side", proven by K1 (its scripted-only step 11: Tab and Shift+Tab to `SideBySideDiffButton`, Enter), and "Amend", proven by K7 (disabled while committing) and `KeyboardPassTests` (focused by Tab, the focus given back), as the lead settled open point 40, and since step 19's fix the user's path, the palette's Commit, by `Amend_focused_when_a_commit_starts_from_the_palette_gets_the_focus_back` (the focus given back without the frame, D104; D462 (2)); the guide's `keyboard-and-screen-readers.md` with each item of 6.3.10 (ruling 53; 1.17's "For the guide") |
| Focus after "Choose" (plan.md's item from phase 7a's design 17 item 5) | K5 | `KeyboardPassTests` (after Choose, reached by Home and Enter in the list, and after Esc in the browser; `Enter_in_the_repository_browsers_list_with_no_row_selected_chooses_nothing`; D454's Enter in the other dialogs' lists: `Enter_on_a_selected_row_of_a_pick_list_confirms_it_as_its_button_does`, `Enter_on_a_choice_dialogs_checked_option_confirms_it_as_its_button_does`, `Enter_on_the_push_dialogs_checked_remote_pushes_as_its_button_does`; the create form's Pick, ruling 51) |
| The loading diff (plan.md's item from phase 7a's design 17 item 11) | K6 | `DiffTextViewTests` (`FocusBody(() => false)`), `KeyboardPassTests` (a held read, an `Empty` body turning to `Text`, a diff opened by Enter still taking the focus) |
| The commit boxes (plan.md's item from phase 7b's review before the gate; D392) | K7 | `WorkingChangesTests` (a held `CommitAsync`, `CanToggleAmend`), `KeyboardPassTests` (Amend focused by Tab gets the focus back; `Amend_focused_by_Tab_leaves_the_focus_the_user_moved_while_the_commit_ran`; since step 19's fix `Amend_focused_when_a_commit_starts_from_the_palette_gets_the_focus_back`, the user's path, the two before starting the commit from the code: D462 (2)) |
| Icons and branding (R5, D407; plan.md's icons item): the icon's SVG, the tool that makes the `.ico`, the `.icns` and the PNG files, the window's and the executable's icon; with plan.md's visual check of the icon in the window and the taskbar | B1, B2; real window B1 (a) to (c) and B2 (the executable's icon, the window's two icons, the title bar dark and light, the taskbar button) | `IconFilesTests` (items 1 to 8: the masters' rules, the manifest's hashes, the `.ico`, the `.iconset`, `png/`, `Assets/Icon`, the `.icns` (item 7, D447) and `iconutil` both ways (item 8, in CI's macOS job, whose log shows it passed, not skipped)); `WindowIconTests` (the main window's and the notice window's `Icon`, `AppIcon`'s three URIs); `Phase8aExpectationTests.B`; the files: the masters in `assets/brand/`, the generated files, `tools/VisualCommit.IconBuilder` (built in CI's six jobs; a second run of it leaves `git status` clean, 7.8 item 2); the owner's choice recorded in `docs/brand/icon/round-1/` and `round-2/` (D447); the look-alike check by eye, with the checks by hand |
| The README's "Name" note names the icon (D412; plan.md's icons item) | none | The README's "Name" note, design 7.3's text, written by the lead at §7's merge: proven by the file (design 0.1). No check of part B proves it; it stands here because it lands at §7's merge |
| Third-party notices, complete for what the app ships and reachable from the app (plan.md's notices item; R6; D431, D433, D434; design 0.1, 8.1, 8.3.4) | A5 (the notices file and the vendors' files in the app's text dialog); A4 (the license) | `ThirdPartyNoticesTests` (`Every_shipped_package_is_named_with_its_version`, `Every_shipped_file_is_named`, `Every_named_package_ships`, `Every_grammar_and_theme_is_listed`, `Every_license_named_has_its_text`, `The_app_embeds_the_texts_word_for_word`, `The_identity_matches_LICENSE`, `The_notices_files_only_addresses_are_its_copyright_lines`), red on the base first and green in CI's six jobs (8.8; the macOS and Linux natives proven only in CI's macOS and Linux jobs, 8.9 item 5); `TextDocumentDialogViewModelTests`, `DocumentTextViewTests` (the text's keys, part A's "Shown by no check": `The_copy_key_copies_a_selection_and_nothing_without_one`, `The_select_all_key_selects_the_whole_text_and_leaves_the_view_where_it_is`, `Keys_that_would_move_extend_or_use_the_hidden_caret_or_type_do_nothing`, `Cut_paste_undo_and_redo_change_nothing_and_leave_the_view_where_it_is`, `Enter_with_or_without_modifiers_leaves_the_view_where_it_is_and_plain_Enter_goes_on_unhandled`, `Another_editor_still_takes_its_keys_line_breaks_typing_deleting_and_moving_its_caret`, `A_wheel_up_after_End_leaves_the_end_though_the_lines_it_brings_in_wrap` among them); `AboutSectionTests` (the notices' switch shows Avalonia's file; `Enter_in_the_licenses_text_closes_the_dialog_as_Close_does_and_gives_the_focus_back`); the files `THIRD-PARTY-NOTICES.md` and `notices/` (the vendors' files byte for byte as the vendors ship them, `notices/** -text` in `.gitattributes`: two with CRLF, two with LF; 8.2, 8.8); `ci.yml`'s `paths`, which take the notices and `LICENSE` as build inputs (D433; unverified until a push changes only the notices, 8.9 item 6) |
| The About screen (plan.md's About item and its item from the owner's answer of 2026-11-18; R6, D398, D409; with plan.md's visual check "The About screen") | A1 to A6, G3 (About's guide link); real window A1 (with a 1920×1080 capture where it fits) and A4 | `AboutSettingsViewModelTests` (the texts, the dialogs, the links' addresses, no launcher, a throwing launcher; `The_texts_are_read_off_the_callers_thread_and_a_second_press_meanwhile_opens_nothing_more`, `A_screen_closed_while_the_texts_are_read_shows_no_dialog`); `AboutSectionTests` (`Enter_in_the_licenses_text_closes_the_dialog_as_Close_does_and_gives_the_focus_back` among them); `LinkFocusFrameTests` (App.Tests, 42 cases, every `VcLinkButton` of the app: a link focused by the keyboard shows its whole text and its underline inside the frame, not under it, in About, dark and light, and in GitLab's sign-in dialog, `An_About_link_focused_by_Tab_shows_its_text_and_underline_inside_the_frame` and `A_sign_in_link_focused_by_Shift_Tab_shows_its_text_and_underline_inside_the_frame`; since step 19's second round the same at the display scalings 1 to 2 in steps of 0.25, dark, for About's two links, GitLab's two and GitHub's and Azure DevOps' token link, 10 cases each, `An_About_link_keeps_its_frame_clear_of_its_text_at_every_scaling`, `A_sign_in_link_keeps_its_frame_clear_of_its_text_at_every_scaling` and `A_GitHub_or_Azure_DevOps_token_link_keeps_its_frame_clear_of_its_text_at_every_scaling` (S19-18); the frame moves nothing and a link draws outside its bounds only while focused, `The_frame_moves_nothing_and_a_link_draws_outside_its_bounds_only_while_focused`; the frame takes no pointer, `A_pointer_on_the_frame_reaches_what_lies_under_it_not_the_link` (these two in About and in GitLab's, GitHub's and Azure DevOps' sign-in dialogs); a link focused by a click is underlined without the frame, `An_About_link_focused_by_a_click_is_underlined_without_the_frame` and `A_sign_in_link_focused_by_a_click_is_underlined_without_the_frame`); `LinkFrameTests` (App.Tests, 10 cases: `LinkFrame`'s rule, by which A1's step 9, G3 and `LinkFocusFrameTests` read a link's frame, on made pictures, at a scaling of 1 and, since step 19's second round, above it); `AboutEntryTests` (the palette on a welcome, a repository and a dashboard tab; the macOS menu's one item `About VisualCommit`, no `Avalonia`, its `Command` with and without a dialog open); `SettingsDialogViewTests` (Down from Accounts reaches About, Down stays); `PaletteEntriesTests`, `CommandPaletteViewTests` and phase 6's K10 (the entry after `Follow the system's theme`); `AppVersionInfoTests` (WP0) and `The_identity_matches_LICENSE`; `Phase8aExpectationTests.A`; §9's sweep over About (part U); About in macOS's application menu, 8b's Mac checklist (8.9 item 2) |
| An accessible name on every control and the graph's selected row exposed to UI Automation, with one Narrator walk-through by hand (R7, D411, D49 as D435 amends it, D450; plan.md's keyboard-accessibility item's "an accessible name on every control; the graph's selected row exposed to UI Automation (D49); and one walk-through with Windows Narrator by hand", its item from phase 6's design 15.5 on the icon buttons without a name, its visual check "the accessible names read through UI Automation in the real window", and its "Done when"'s "every control has an accessible name"; design 0.1), and the route by which a screen reader hears the graph's row and what takes no focus (D474 to D488, after the owner's first Narrator listen of 2026-11-29; D489 and D490 after the second and third, on 2026-12-06; D492 after the fourth, that evening) | U1, U2, U3, U4; real window U1 and U3 (launch 13, with the resolver's close since D485), U1 and U4 (the cold listener's facts, eleven since D490, twelve before); by hand: the Narrator walk-through | **What is proven, and by what** (2026-12-01; the runs of 2026-12-03, D490's of 2026-12-06, D492's of 2026-12-07, the owner's fifth listen of 2026-12-30 and the gate's last round, "Run", added since): headless, that the row takes the keyboard focus by the graph's two cursors (`GraphRowFocusTests`, `GraphRowFocusShellTests`, `CommitGraphControlAutomationTests`), that what takes no focus is asked once with its words, activity and processing (`SpeechSeamTests`, `SpeechTurnTests`, `StatusBarSpeechTests`, `PaletteSpeechTests`, `GitSetupSpeechTests`, `InstanceNoticeSpeechTests`, part U's method 4), that a first-run start gives the screen's first button the focus without the frame and announces nothing, the screen a group named by its message with no help text (`GitSetupStartFocusTests`, `GitSetupControlViewTests`, `GitSetupShellTests`, since D490), and on Windows only once the window is in front, a start behind another window giving no focus and saying nothing until a read of the foreground finds it in front (`GitSetupStartFocusTests`, 41 tests since D492, 27 from D490, the window's reading of its front a fake's, `FakeWindowFront`), the Windows sender's rules (`RuledSpeechBackendTests`, 29 facts since D490 retired the start texts' rules, 62 before) and its provider (`SpeechProviderTests`, 15), and that a focus event's route to the window is whole after a panel is hidden and shown again (`ResolverFocusReturnTests`, 14, `AutomationRouteTests`, 5, with the model of a client in `ClientModel.cs`); in the real window, that the events reach a client that reads nothing below what it is handed (the cold listener, on `ccd0c36`, on the merged code of 2026-12-01 and whole, its twelve facts, on 2026-12-03, and its three first-run facts and `Cold_notice_status` on D490's merged code, `140d794`, on 2026-12-06, and on D492's, `f8a8605`, on 2026-12-07, with `Cold_rows` and `Cold_first_run` once more; launch 13 alone on 2026-12-01 and in phase 8a's real-window part whole on 2026-12-03; the gate's result, the class whole, its eleven facts, and launch 13 in the real-window pass on `d89af2ee`, the Gate commit, on 2027-01-01, the class whole on `68e13d1a` on 2026-12-31 before it; the runs of 2026-12-03 on `99a6eb3`, whose code is `933d800`'s, and of 2026-12-06 and 2026-12-07: part U's "The real window (part U)"); the headless classes of rows, speech, proof and the route's repair passing in CI's six jobs (runs 46496206533, 46563744808 and 46599052016, status.md's CI section), and those of `start` in the run of `99a6eb3`, success in all six jobs (46691169781, status.md's CI section), and those of D490 in the run of `140d794`, 47718248371 (success in all six jobs at its second attempt; at the first, `macos-latest` failed one test of 9,175 on a font failure that is not D490's, D491), and those of D492 in the run of `f8a8605`, 47778230618 (success in all six jobs at its first attempt), and all of them in the gate's default run on `68e13d1a`; by the owner's ears, what only ears can prove: what Narrator says with those events (the second, third, fourth and fifth listens, the fourth on D490's build and the fifth, on 2026-12-30, on D492's, "Checks by hand"), though the answers single out nothing of a notification's order against Narrator's focus speech (plan.md's risk 53). Beside them: `AccessibleNameSweepTests` (14 states; on the code before §9's names 12 of the first 13 failed, the notice's had nothing to find, and About's came at the merge: U2); `AutomationSweepTests`; `GraphRowSpeechTests`; `CommitGraphControlAutomationTests` (since D474: no peer without a client; the graph a list that exposes its entry row while none is selected; a move with the focus in the graph one focus event on the other cursor and no Name change, with the focus elsewhere one Name change; one selected peer for a Shift+End over 100,000 rows; bounds; the request's words; the same bytes after ten moves back); `ColdListenerRuleTests` (103 since D492, 92 from D490, 96 before; no window), `GraphFocusShapeTests`, `AvaloniaPinTests` (Avalonia held at 12.1.3, D477); `CommitGraphControlTests.The_graph_is_a_ui_automation_list_with_its_name`; `StatusBarTests.The_operation_text_is_a_polite_live_region` (the status bar's live region, ruling 36) and, since step 19's fix, `StatusBarTests.The_operation_texts_live_region_speaks_the_start_and_the_result_not_the_progress` (two Name changes for twenty progress values, D463 (1)), and since step 19's second round `OutcomeAtFocusTests` (the notice's Try again after an unanswered try, the first-run screen's Choose after a refusal and its Check again after a search, the settings row's Browse after a refusal: each gets the focus back with its own name and the outcome as its help text, the focus event read as Windows' bridge takes it, D463 (3); since its third round Browse is described by the row at all times, by its status while it has one, else by its path and note, which `The_rows_Browse_is_described_by_its_status_or_else_by_the_rows_path_and_note_when_the_focus_comes_to_it`, renamed from `The_rows_Browse_is_described_by_its_status_and_gets_the_focus_back_with_the_refusal`, holds on Tab, while a file is probed, after a refusal, after a Browse that passes and after "Use the Git on the PATH", and App.Tests' `GitProgramViewModelTests.Browse_is_described_by_its_status_while_it_has_one_and_else_by_the_rows_path_and_note` in the view model); `Phase8aExpectationTestsU` (a class of its own, in `Phase8aExpectationTests.U.cs`); the spike's events in §9's merge notes (9.3.1); 9.6's grep (only `AutomationProperties.*` and `xmlns` lines in the `.axaml` hunks; no `Render`, `AffectsRender`, `InvalidateVisual`, measure or arrange in the graph's diff; no `IEmbeddedRootProvider`, `[PrivateApi]` or window peer in `src/` without a decision); the guide's `keyboard-and-screen-readers.md` (ruling 39, D411; 11.3.2); to the Backlog at the close, an item status on the left panel's rows (ruling 36) and the hunk bars' repeated names (13.4 item 15) |
| User guide (D408; plan.md's Delivers item "Markdown pages in the repository, a site on GitHub Pages built by a workflow, pictures in both themes from the walk-through's harness, and the app's links to it", and "Done when"'s "the user guide exist[s]"; D417, D434, D439 to D441, D451; design 0.1, 11.1) | G1, G2, G3 (the app's links: the palette's row and F1, the shortcuts list's `Help`, the first-run links, About's link); by hand: the guide's site from the `guide-site` artifact (done at the gate, "Checks by hand"), and after the merge the live site and the environment's branch rule | The files: `docs/guide/book.toml`, `docs/guide/guide.css`, `docs/guide/src/SUMMARY.md` and its 33 pages in 11.3.2's order, each saying its row, those of rulings 7, 8, 19, 39, 46, 50, 53 and D411 among them (11.8 item 1, read by the lead at §11's merge), in American spelling (D434); `.github/workflows/guide.yml` (its run green after the merge's push, its step "App's links" included, no deploy job off `master`, `guide-site` looked at, 11.8 item 4) with mdBook 0.5.4 pinned by its Linux archive's SHA-256 `3f28de05dafca9d0f2eab99c662116b0e37b89b1d96a08f8f430b9eeae958cd7`, the digest GitHub shows for release `v0.5.4`, downloaded and checked on 2026-11-23 (13.4 item 20); `scripts/check-guide-links.py` with its `--self-test` (D441, D451); `tests/VisualCommit.GuideShots` (built by CI's Windows job; `GuideCatalogueTests`, `LeakGuardTests`, `GuideSettingsTests` (which folder may be the demo's root: absolute, outside the temporary folder and the repository, and empty or marked by the project); the lead's run on the laptop through `scripts/heavy-run.sh`, `LeakGuard` silent and every picture looked at, 11.8 item 3); App.Tests' `AppLinksTests` (each `GuidePage`'s page under `docs/guide/src`, linked from `SUMMARY.md`, its anchor once) and `GuideShortcutsPageTests` (the shortcuts page's tables made from `AppShortcuts.Groups`), also run by the guide's workflow (D451); `OpenUserGuideCommandTests` (without a launcher an Info line and nothing opened, a launcher that throws the command's Error line, F1's route opening the start page on a dashboard tab and on a welcome tab; ruling 82); `AppShortcutsTests` (F1 bound, routed on Ctrl and Cmd; `Help` with its note on a Mac), `SettingsDialogViewTests`, `PaletteEntriesTests`, `CommandPaletteViewTests`, phase 6's part S and K10 (the earlier tests 11.4 changes); `Phase8aExpectationTests.G`; `compare-pictures.py` at §11's merge showing only 11.6's changes (11.8 item 3) |
| Performance pass (plan.md's Delivers list; D436 to D438, D457; design 0.1, 10.5) | none: §10 has no part (design 0.5, 10.5) | `Phase8aPerformance` (RealWindowTests, opt-in through `VISUALCOMMIT_PERF_RUNS`: the measures M2 to M7, each counted run held to its bound; no part of the gate, D457, so the pass skips its five facts); this report's section "The performance series" and its table (design 10.3.6's step 5); `PerformanceSeriesTests` (RealWindowTests, no window: the median of odd and even counts, the range, the bound's rounding, `ParseRuns`, the summary line); App.Tests' `StartupTimelineTests` (the start-up lines), `RepositoryViewModelTests` and `RepositoryViewModelFilterTests` (the reload's and the heap's log lines) and `RepositoryOperationsPullTests` (a Pull's git calls held to their budgets), design 10.4's classes; Q1 in phase 1's real-window pass (`Phase1RealWindowPass.Checks_8_and_9_the_100k_commit_repo_and_Q1`; D50, D436; 1,862 ms in the gate's pass that stands and 1,626 ms in that of 2026-11-27, "Run"); ruling 76's restore order, merged at `aedb12f`: App.Tests' `RestoreOrderTests`, `RepositoryFirstPageTests`, `RestoreOrderShellTests` and `SettingsEntryTests`, and the proof by its alternated series and the lead's probe ("The restore order's proof"; D457, D458; the series taken again by D461); the guide's `troubleshooting/large-repositories.md`, with the report's numbers as indications (10.3.6 step 5; 1.17, "At wave 3's close") |
| `Authors` and `Copyright` in `Directory.Build.props` take the owner's name as `LICENSE` has it (D397; plan.md's item from the owner's licence answer) | none | The file `Directory.Build.props` (`<Authors>Rahim Khajei</Authors>`, `<Copyright>Copyright (c) 2026 Rahim Khajei</Copyright>`), changed in the phase's first code commit, `e04762b` (design 0.1); the copyright line the build stamps on the app's assembly is held by `AppVersionInfoTests.The_app_assemblys_identity_is_its_product_creator_version_and_copyright` and `ThirdPartyNoticesTests.The_identity_matches_LICENSE`; no test reads `Authors`, which the file alone proves |
| `VisualCommit.slnx`'s comment on the live project (plan.md's item from the 7b handoff's Known issues; D346) | none | The file `VisualCommit.slnx`: its comment says that `VisualCommit.LiveHostingTests` acts on the owner's accounts of GitHub, Azure DevOps and GitLab (D250, D346); changed in `e04762b` (design 0.1); proven by the file |

Plan.md's "Done when" ("the About screen … the complete notices … exist") rests on the rows of the
third-party notices and the About screen.

## Changes to expected results

### Part L: the contrast round (ruling 28, 31; D410, D419; design 0.7, 2.4, 2.6)

The round changes earlier expectations on purpose (ruling 28). Each is named here once, with its
reason. The values are design 1.5's; every lane list keeps `#E5606B`. The package's commits are
`bfd6b61` to `a1a4064` on `wip/p8a-colours`, merged in `3b9d159`.

1. **The dark danger colour, `#E5606B` to `#EA7D86`** (D410, D418: the old colour was 4.15:1 on a
   control's background, 3.64 on a hovered row and 3.76 on a selected one; the new one is 5.18, 4.55
   and 4.70). Changed: `ConflictResolverViewTests`, `ContextMenuAdapterTests`, `PathTextBlockTests`,
   `ThemeTokensTests` (the value moved to `The_contrast_rounds_values_are_the_designs`), the `Danger`
   of `Phase1Expectations` and of the `Expectations.Common` of phases 3, 4, 5, 6, 7a and 7b,
   `Phase7bExpectations.A`, and `Phase6SupportTests`.
2. **The dark danger button's label, white to `#10121A`** (D418: white on `#EA7D86` would be 2.70:1,
   `#10121A` is 6.92). Changed: `DangerText` in the `Expectations.Common` of phases 6, 7a and 7b
   (dark), `Phase6SupportTests`, `Phase6ExpectationTests.L`, and phase 6's L31
   (`Phase6Checks.L.Overlays`), which now compares `VcDangerTextBrush` with the palette's label;
   `l31b-delete-question-dark` shows it.
3. **HEAD's name on a hovered or selected row of the left panel, the row's accent** (D418:
   `VcAccentOnRowBrush`, `#8B9AFF` in dark, where the plain accent `#7C8CFF` was under 4.5:1; light
   keeps `#4353D8`). Changed, with `AccentOnRow` added to the palettes of phases 3, 5 and 6:
   - phase 3's check 32 (`32e`, `32g`), through `Phase3Checks.B.Support`'s `AssertLocalBranchAsync`;
   - phase 3's check 14 (`14d`), through `Phase3Checks.C.Helpers`' `AssertBranchRowAsync`;
   - phase 3's check 6, step 1 (`06a-double-click-local-branch`): `ff` is checked out and its row is
     selected (`Phase3Checks.A.Pointer.cs`; found by the package's review);
   - phase 5's P25, through `Phase5Checks.P.Helpers`' `AssertLeftPanelAsync`;
   - phase 6's G25, step 5: `main` is checked out by a double-click on its row, which leaves the row
     hovered and selected (`Phase6Checks.G.Helpers`' `LeftPanelLines`; found by the review).
   Unchanged, because the row they read is idle and they passed: `Phase3Checks.D.Helpers`,
   `Phase4Checks.A.Helpers`, `Phase4Checks.C`, `Phase5Checks.F.Helpers` and `F.Filters`,
   `PanelViewTests:91`.
4. **A renamed or copied file's letter on the file history's selected row, the row's accent** (D418,
   through `FileHistoryView`'s style for a selected row). Changed: phase 5's B5, steps 4 and 5
   (`b5c-rename-row`, `b5d-from-commit`), through `Phase5Checks.B.Support`'s `AssertHistoryRows`, and
   `Phase5Checks.B.cs:264` (`b5k-side-by-side-light`, where the colour is the same in light). Found
   by the package's review; design 2.4 names three groups, and this is a fourth.
5. **The search box's placeholder, its own colour** (D418: the placeholder has its own token,
   `#8F97A4` in dark, and no longer the secondary text's `#9BA3B0` at half opacity). Changed: phase
   5's F10 and F11, through `Phase5Checks.F`'s `AssertPlaceholderShown`, which read the placeholder as
   the secondary text (design 2.9 item 2's risk, found by running the class).

The files of items 3 to 5 that design 0.4 does not list for the package (`Phase5Checks.F.cs`,
`Phase3Checks.A.Pointer.cs`, `Phase5Checks.B.Support.cs`, `Phase5Checks.B.cs`,
`Phase6Checks.G.Helpers.cs`) belong to no other package; ruling 28 has the round change every earlier
expectation it makes false.

The earlier pictures the round changes are not listed one by one: this report replaces plan.md's 35
danger-label pictures (plan.md's item from phase 6's design 11.3, 11.10, 11.11 and D198) by the
scan's lists (ruling 31, D419), committed in `docs/test-reports/phase-8a-contrast/`
(`colours-any.txt`, `-none`, `-placeholder`, `-placeholder-double-backdrop`, `-danger`,
`-danger-on-row`, `-danger-button`, `-accent-on-row`): 1,333 of phase 7b's 1,350 pictures change
(1,137 scripted, 196 captures; the placeholder 1,293, dark danger text 360, the danger button 41,
the accent on a row 13), and 17 do not (`colours-none.txt`). The lists are the research's, line for
line, which `scripts/scan-contrast.py` reproduces. One thing they understate: the accent on a row
changes in 15 pictures, not 13. In `06a-double-click-local-branch` (phase 3) and
`u18j-checkout-redone` (phase 5) the two-letter name `ff` on HEAD's selected row is taken for the
graph's ring by the scan's rule for round shapes; both are in `colours-any.txt` for their
placeholder, so the total holds, and the scan's `expected.json` gives each a box around `ff`.

The three framed real-window captures, phase 0's `A-first-start-dark-with-frame` and
`B-after-theme-click-light-with-frame` and phase 6's `s15-system-start-with-frame`, also change in the
`FilterBox` placeholder, outside the scan's lists, which leave framed captures out (the scan's
`expected.json` has no `with-frame` key). The gate's `--expected` file gives each the title bar (§7) and
its twin's placeholder box moved by the frame (design 0.7; part B's "Changes to expected results"; open
point 55).

Part L's own pictures: `l4e` and `l4f` show origin's address, a temporary folder under the machine's
user folder, as phase 6's `l27h` does, so they differ between machines by nature. The report's open
points 2 and 3 are confirmed on the "graph" scenario: "delete main" gives "Delete main on origin…"
with the detail `origin/main` as its first row; the comparison from `origin/main` to `main` lists
`src/main-app.txt` renamed from `src/app.txt`; the file history's row of "Add settings page" shows
"R".

### Part I: no earlier picture; one earlier test replaced (design 4.5, 4.7; ruling 68)

No earlier picture changes (4.7). `AppPathsTests.The_default_data_folder_is_a_VisualCommit_folder_in_the_users_app_data`,
which compared the method with its own call, is replaced by
`The_default_data_folder_is_the_platforms_documented_one` (`%APPDATA%\VisualCommit` on Windows,
`<home>/Library/Application Support/VisualCommit` on macOS, on Linux `$XDG_CONFIG_HOME/VisualCommit` when
it starts with `/`, else `<home>/.config/VisualCommit`); `Everything_lives_under_the_data_folder` gains
`instance.lock` and `instance.json`.

No expected result of I2 or I3 was changed by the package (`e6f74e5` to `894829a` on
`wip/p8a-single`, merged in `b70abdb`). Its review found that I3 asserted less than its text says
("as I2 after step 1, in light" includes what is read in the tree: the window's title, that it
cannot be resized, the default button); I3 asserts it now (`79d6ac8`).

### The floor: git's words by version, no picture (design 3.4, 3.6)

The floor's package (`d0d4279`, `3e6f89e` on `wip/p8a-floor`, merged in `a63390c`) changes earlier tests
so that they hold on every git from 2.34.1: where git 2.34 words a message or an exit code otherwise,
the test takes the words through `GitWords`; the scenarios' stashes are rebuilt below 2.36, so that the
ids the earlier reports pin hold on every git; phase 5's U18 finds the undo's stash by `git fsck` where
git names it otherwise. On the laptop's git 2.56 every one of them asserts what it asserted before.
Which of them hold on 2.34.1 is CI's floor job's to say (design 3.3.5); its rounds are recorded in
status.md's CI section and, at the close, here under "Other platforms". No earlier picture changes on
the laptop. Design 3.6 expected that on macOS phase 5's `a2d-show-reads` would show the opening's second
`rev-parse` call with `--path-format=absolute`; this report said so as a fact until 2026-11-24, before
anyone had opened the picture (the review before the gate, floor-2). Read then, in CI's run 45306019513:
the picture shows the activity log's end and cannot show the opening's calls, on any platform;
`ActivityLogViewTests`' test of a repository opened through a link holds the second call on every
platform ("Other platforms"; design 3.6's note).

### Part F: the Git program row in nine of phase 6's pictures; no earlier expectation (design 0.7, 5.4, 5.6; rulings 3, 40)

- **Earlier pictures** (ruling 40; 0.7's row "The Git program row"; 5.6): nine scripted pictures of phase
  6, at the global scope's bottom alone: `s14c-git-global`, `s14i-git-global-1920`, `s18a-name-refused`,
  `s18d-global-repository-sets-its-own`, `s19a-global-ff-only`, `s19d-global-repository-sets-its-own`,
  `s20b-merge-tool-pick`, `l31e-settings-git-dark` and `l31e-settings-git-light` (0.7 wrote `l31e-dark` and
  `l31e-light` before 2026-11-20). From §5's merge each shows, under the merge tool's note, the row `Git
  program` with the git that the harness's machine search found: its path in `GitProgramPath` and its
  note (`Found on the PATH.` on the laptop) in `GitProgramNote`, with `Browse…`. The row shows the first
  git on the test process's `PATH`, which differs by machine and, on one machine, by the shell that
  started the run: on the laptop, through `scripts/heavy-run.sh` (Git Bash),
  `C:\Program Files\Git\ucrt64\bin\git.exe`; from PowerShell, `C:\Program Files\Git\cmd\git.exe`
  (`GitLocator` takes the first on the `PATH`; the status bar's `Git {v}` is the same either way). §5's
  builder and the lead compare only runs started through Git Bash, as wave 1's whole run was (through
  `scripts/heavy-run.sh`, D245), whose pictures are the references. No real-window capture shows the Git
  section, so none changes. Proof (5.6): §5's builder runs `--filter-class "*Phase6ChecksS"` in `VisualCommit.VisualTests.Phase6`, `--filter-method "*Check_L31*"`
  in `VisualCommit.VisualTests.Phase6Look` and `--filter-class "*Phase0Checks" --filter-class
  "*Phase2Checks"` in `VisualCommit.VisualTests`, and compares their pictures with
  `D:/Projects/Personal/phase8-work/references/wave1/` through `scripts/compare-pictures.py`: only the
  nine differ, there; any other difference stops the package (ruling 3). Wave 2's whole run at its close
  covers the rest.
- **8a's own picture** (0.7): part L's `l3f-settings-name-placeholder` gains the same row at §5's merge;
  the lead's `--expected` file for that merge names it (5.6's runs do not take it).
- **No earlier expectation changes** (5.4, 1.4): `ShellTests.The_status_bar_shows_what_the_view_model_reports_about_git`
  (`Looking for Git...`, then `Git not found`) now also shows the screen and passes unchanged; the status
  bar's texts are today's (`GitStatus` keeps its id and its four texts); `GitAccess.GetRunnerAsync`'s
  three texts stay, the too-old one reading `GitVersion.Minimum`; `Using Git {version} at {path}.` stays
  word for word; phase 6's part S still finds its nine properties in `settings.json`, with no
  `gitExecutable` (1.4, 5.8); `FileLauncher.FindOnPath` stays as a forward, so its tests and callers are
  unchanged (5.2); `MergeToolHelpTests.HeldToolHelpRunner` becomes `internal` and asserts nothing new. Two
  earlier tests change their input, not what they assert (D449):
  `GitLocatorTests.FindExecutable_returns_the_first_git_on_the_path` and
  `FindExecutable_prefers_the_path_over_the_usual_install_locations` now give rooted `PATH` folders (`/empty`,
  `/first`, `/second`; `/custom`) instead of relative ones, since the search skips a relative entry
  (`A_relative_path_entry_that_holds_git_is_skipped`).
  Phase 6's S14 asserts that the global scope fits without a scroll bar at `s14c` (1100×700) and `s14i`
  (1920×1080) (`Phase6Checks.S.Helpers`' `AssertFits`); the row must keep that true (in the references'
  `s14c`, wave 1's, about 150 px lie free under the merge tool's note at 1100×700): if it does not,
  §5's builder stops and asks (ruling 3; open point 20).

### Part K: no earlier picture; one earlier helper changed (design 6.4, 6.6; D425; ruling 3)

No earlier picture changes (6.6, ruling 3), by construction: F1 to F3, F6 and F7 draw only after a
Tab, an arrow in the blame, a held operation or a moment no check catches; F4's buttons stay undrawn in
`k12b`'s state; F5-A gives the focus without a frame (`b06a`, `b07a`, `b07b`). The builder proves it by
running phase 2's walk-through, `Phase5ChecksB`, `Phase6ChecksK`, `Phase7aChecksB`, `Phase7aChecksN`,
`Phase7bChecksB` and `Phase7bChecksN` and comparing their pictures with
`D:/Projects/Personal/phase8-work/references/wave1/` (`scripts/compare-pictures.py`): no difference. A
difference stops the package, but in part N of 7a or 7b, where a change from the create form's fix comes
out as a known issue instead (6.3.5, ruling 51).

The comparison for §6's merge, run on `12aa3a4` (the merged app code but for a comment) against wave
1's references, showed no difference the package made, none in part N either: of the 208 pictures 198
were the same files, and the other 10 differ from run to run by nature, like those wave 1's comparison
lists: a caret (`k10a`, `k10f`, 7a's `n06b`), the progress bar without a percentage (7a's `n02b`,
`n07a`, 7b's `n04b`), a temporary folder's name (`k10e`), anti-aliasing one level apart (7b's `n05b`,
`n05d`), and phase 2's `17c-restored`. Phase 2's `17c-restored` flips between two files from run to
run on the branch's base (`fe0d2d4`) as well, so a later comparison that shows it reads it as
run-to-run variance, not as this package's change.

One of part K's own pictures changes at later merges: `k3a-palette-cancel` in the palette's scroll thumb
(x 837–838 at 1100×700), at §8's and §11's merges (ruling 54, D417), as `l3a-palette-placeholder` does;
the lead's `--expected` file for each of those merges names it (design 0.7).

One earlier expectation changes (6.4): `Phase2Checks.Helpers.VisibleRowButtons` counts a button only when
it is drawn (`IsEffectivelyVisible && Opacity > 0.5`). Reason: a row that holds the keyboard focus now
shows its panel with its buttons undrawn, at opacity 0 (D425); check 01's assertion is unchanged.

Not changed, and checked at §6's merge: `AppShortcutsTests`' lists (6.3.3: "Cancel {title}" has no
`AppCommand` value and no key); the real-window helpers that wait for exactly one row button,
`Phase2RealWindowPass.ClickRowButton` and `Phase5RealWindowPass.ClickFileRowButton`, which D425 keeps by
showing the buttons on a focused row only (6.8 item 5 runs `Check_17` and `Check_A4_real_keys` alone);
phase 7a's B6 and 7b's B7, which stay as they are (6.9; K5 answers 7a's report on where the focus
returns). `ActivityLogView.axaml` changes only if 6.3.8's test fails. K10's fourth PageDown (D452) is
§11's, not part K's (0.7).

### Part B: the window's icon in three framed captures; no earlier test (design 0.7, 7.4, 7.6; ruling 3)

- **Earlier pictures** (ruling 3; 0.7's row "The window's icon"): the three framed real-window captures,
  which §7 changes in their title bars alone: phase 0's `A-first-start-dark-with-frame` and
  `B-after-theme-click-light-with-frame`, and phase 6's `s15-system-start-with-frame`. In phase 7b's
  references (`D:/Projects/Personal/phase7b-work/gate/round-3dc0887/visual/`, at 200 %) a default icon
  stands at the title bar's left, before the title `VisualCommit`; from §7's merge the owner's mark
  stands there. `Phase0RealWindowPass.cs` and `Phase6RealWindowPass.S.cs` save the three and compare
  none, and no expected result names a title-bar icon (phase-0.md checks 1 and 5, phase-6.md S15), so no
  expected result changes: this report names the three under ruling 3. At the gate they differ from
  7b's in the title bar (§7; 0.7's region "the title bar"; the mark at its left) and, through §2's
  contrast round (D410, D418, ruling 13; design 1.5, 2.3), in the left panel's `FilterBox` placeholder
  `Filter`: `#8F97A4` at full opacity in dark (was `#9BA3B0` at half opacity) in
  `A-first-start-dark-with-frame`, `#68707D` at full opacity in light (was `#5C6572` at half opacity) in
  `B-after-theme-click-light-with-frame`, and in `s15-system-start-with-frame` the colour of the app
  mode the machine has (light in phase 7b's reference). This is the change their client-area twins
  `A-first-start-dark`, `B-after-theme-click-light` and `s15-system-start` show in
  `docs/test-reports/phase-8a-contrast/colours-placeholder.txt` (lines 1, 2 and 935; besides
  `colours-any.txt`, the union, in no other list). The scan's boxes do not cover the framed captures:
  0.7 leaves them out of the 1,333, and the scan's `expected.json` has no `with-frame` key. So the
  lead's `--expected` file gives each of the three two regions: the title bar, and its twin's
  `expected.json` box (`[29, 203, 99, 235]` in the twin's 2200×1400, at 7b's 200 %) moved to where the
  client area lies in the framed capture. In phase 7b's references (2226×1471) that is 13 pixels in from
  the left and 58 down from the top, so the box is `[42, 261, 112, 293]` there; the lead reads the
  place again on the gate's captures (open point 55). 7.6 adds that the title moves right; the
  references already hold an icon there, so whether the title moves is read at the gate (open point 52).
- **No scripted picture and no client-area capture changes through §7** (7.6): a headless frame has no
  title bar, the app shows no new text and no control gains a name (7.3). Proof (7.6): §7's builder runs
  `dotnet test --project tests/VisualCommit.VisualTests --filter-class "*Phase0Checks"`, then
  `python scripts/compare-pictures.py D:/Projects/Personal/phase8-work/references/wave1 artifacts/visual <out>`:
  no picture changed by §7. At §7's build (2026-11-20) the comparison found 13 pictures the same file,
  `b1-icon-sizes-dark` and `b2-icon-sizes-light` new, and one changed, not by §7: phase 0's
  `06c-restarted-first-frame`, 603 pixels in the status bar, which reads `Git 2.56.0` where the
  reference reads `Looking for Git...`, the first-frame race that phase-0.md's check 6 records. The
  lead's wave-2 run shows nothing from this package.
- **No earlier test changes** (7.4): no test reads a window's `Icon` or the app's resources (the `.Icon`
  hits in `tests/` are the glyph control's); `ShellTests`, `PanelViewTests` and `MainWindowCloseTests`
  make a `MainWindow` and pass unchanged (7.8 item 1).
- **8a's own pictures that show the icon** (7.6, 7.8, 1.17): B1, B2, their real-window captures and
  §8's About (`AboutIcon`, part A) show the owner's mark from their first run, since §7 builds with round
  2's masters and writes no placeholder; no picture of a placeholder ever exists, so none changes with
  the choice. Should the masters change again, those pictures change and are inspected again; part B's
  assertions name no shape (7.6), so none of them changes.

### Part A: the About button in the section list, the palette's scroll thumb, seven earlier tests (design 0.7, 8.4, 8.6; rulings 3, 14, 54; D409, D417)

- **Earlier pictures: the section list** (ruling 14, D409; 0.7's row "The About nav button"; 8.6). The
  83 scripted pictures of `settings-list-pictures.tsv` (`D:/Projects/Personal/phase8-work/research2/notices-data/`;
  phase 6 31, 7a 23, 7b 29) and 8 real-window captures (phase 6's `s14a-general` and
  `l31d-settings-light`; 7a's `a01a`, `a02b`, `a05a`; 7b's `a02d`, `a05b`, `a06b`) with their difference
  pictures show, from §8's merge, a sixth button `About` under `Accounts`, in x 140–317, y 255–285 at
  1100×700 (x 550–727, y 415–445 at 1920×1080; doubled at 200 %); the lead's `--expected` file for §8's
  merge takes the region from x 140 (open point 56). D409 counted "about 80" and "about 5"; 8.6's 83 and
  8 are the scan's.
- **Earlier pictures: the palette's scroll thumb** (ruling 54, D417; 0.7's row "Two palette commands";
  8.6). With one more command the empty palette's list is one row longer: `k10a-palette-commands`,
  `k10f-palette-names-repository`, `l31c-palette-dark`, `l31c-palette-light` and the captures `k10a` and
  `l31c-palette-light`, in the scroll thumb, x 837–838. §11's "Open the user guide" moves it again.
- **8a's own pictures** (0.7; six, open point 67). `l3a-palette-placeholder` and `k3a-palette-cancel` in
  the palette's scroll thumb (x 837–838), and, in the About button's region (x 140–317, y 255–285; open
  point 56), `l3f-settings-name-placeholder` and part F's `f12a-row-next-start`, `f12b-row-too-old` (the
  Git section) and `f14a-netrc-note` (the Accounts section), which show the settings screen's section
  list too (design 5.5, as part F built them): the lead's `--expected` file for §8's merge names all six,
  as the design's 0.7, corrected, does.
- **Nothing else** (8.6): `VcLinkButton` is the sign-in dialogs' `SignInLinkButton` moved unchanged (so
  at §8's merge; its keyboard frame was rebuilt at wave 3's close, `fcf8c1e`, and every picture of an
  unfocused link stayed the same file: "Wave 3's comparison with wave 2's references"), the native menu
  draws nothing on Windows, and no typed query of an earlier check matches the command. Proof (8.6): §8's
  builder runs phase 6's part S, K10 and L31 and 7a's and 7b's part A (the sign-in dialogs among them),
  then `scripts/compare-pictures.py --expected` against the references of the last closed wave, wave 2's
  (`D:/Projects/Personal/phase8-work/references/wave2/`; open point 68), with these regions: every other
  picture the same file. The captures are compared at the gate (0.7).
- **Earlier tests** (8.4; each reason once here):
  1. `SettingsDialogViewTests` (`:176-187` at `27c5109`): Down from Accounts reaches `SettingsNavAbout`,
     Down on it stays, three Ups reach Tools; the comment names About last. Reason: About is the sixth
     and last section (D409).
  2. `PaletteEntriesTests` (`:159`, `:340`): "About VisualCommit…" follows "Follow the system's theme".
     Reason: ruling 54, D417.
  3. Phase 6's K10 (ruling 54): `Phase6Expectations.K`'s `OpsCommands` and `DashboardCommands` end with
     `E("About VisualCommit…")`; `OpsCommandCount` 33 becomes 34, `DashboardCommandCount` 22 becomes 23,
     `WebAppCommandCount` 34 becomes 35, `PageDownRows` [11, 22, 32] becomes [11, 22, 33],
     `FirstRowInViewAtEnd` 21 becomes 22, `WheelRow` 26 becomes 27; `Phase6ExpectationTests.K`'s
     `Assert.Equal([11, 22, 32], PartK.PageDownRows)` follows, and the identity
     `Assert.Equal(PartK.OpsCommandCount - 1, PartK.PageDownRows[^1])` is added (33, the last of 34 rows).
     They follow from that file's identities; K10's run confirms them. Reason: one more command at the
     palette's end. §11 moves them again, with a fourth PageDown (D452).
  4. `Phase7aExpectations.A` and `Phase7bExpectations.A`: `NavButtons` and `NavIds` end with `About` and
     `SettingsNavAbout`; 7a's real-window A1 reads the linked file. Reason: D409.
  5. `ShellDriver.Phase6.Settings.cs`' `ChooseSection` gains `SettingsSection.About` →
     `SettingsNavAbout`, which would otherwise fall to General's default. Reason: D409.
  6. Phase 6's report, K10: its "`Shown` 33 commands" on "ops" reads 34 from §8's merge (and moves again at
     §11's). Reason: ruling 54. Stated here, not edited in phase 6's report.
  7. `CommandPaletteViewTests.The_keys_move_the_highlight_into_view_and_typing_filters` (`:99-116`, "ops"):
     34 commands; PageDown to rows 11, 22 and 33 (its comment drops "clamped": 33 is reached exactly);
     Up from row 0 wraps to 33, then 32. Reason: ruling 54.

  §8's builder Greps for others (`SettingsNavAccounts`, `Follow the system's theme`, `Shown.Count`) and
  names any here. As built (merged at `f014b2b`), no other earlier test's assertion changed; the
  comments these changes made false were corrected with them (K10's PageDown rows in
  `Phase6Checks.K.cs`, the 34 commands in `PaletteEntriesTests`, six buttons in 7a's and 7b's part A
  helpers), and the real-window pass's on K10's rows (`Phase6RealWindowPass.K.cs`) by the lead at the
  merge. `RealApp.Phase6.Settings.cs`' `SettingsNavIds` gains nothing: no real-window step clicks
  About's button (launch 3 opens About from the palette); nor does its `ShownSettingsSection`: launch 3
  waits on `AboutVersion` itself.
- **8a's own expectations.** None changes: parts L, I, F, K and B assert no section list or palette count.

### Part U: no earlier picture; one earlier test renamed, one fact of 8a's own changed (design 9.4, 9.6; 1.12; ruling 3)

- **Earlier pictures: none** (9.6, ruling 3). Names, live settings and peers take no part in layout or
  drawing. Proof (9.6): the grep at the review (each `.axaml` hunk adds only `AutomationProperties.*` or
  an `xmlns` line; the graph's diff has no `Render`, `AffectsRender`, `InvalidateVisual`, measure or
  arrange), U1's same bytes before and after the peer, and `scripts/compare-pictures.py` against the
  current references with the lead's `--expected` file for §8's merge: nothing outside what §8 changes
  (0.7's rows for §8: the About nav button, the palette's scroll thumb in `k10a`, `k10f`, `l31c` and in
  8a's own `l3a-palette-placeholder` and `k3a-palette-cancel`, and `l3f-settings-name-placeholder` and
  part F's `f12a-row-next-start`, `f12b-row-too-old` and `f14a-netrc-note` in the About button's
  region, six of 8a's own pictures in all). The references are those of the last closed wave (wave
  2's from its close, `D:/Projects/Personal/phase8-work/references/wave2/`, and after wave 3's close
  wave 3's; open point 91). No real-window capture changes: launch 13 takes none, and names change no
  pixel of the other launches' captures.
- **8a's own pictures: none.** No picture of parts L, I, F, K or B changes through §9. Part U's six
  pictures are new; no later package of 8a changes them (none of them shows the palette, the settings
  screen or the shortcuts list, which §8 and §11 change).
- **One earlier test renamed, one fact of 8a's own changed** (9.4, 1.12):
  `CommitGraphControlTests.The_graph_is_one_ui_automation_element_with_its_name` becomes
  `The_graph_is_a_ui_automation_list_with_its_name` and asserts the control type `List` (D435
  amends D49: the graph is no longer one element); its builders `Linear`, `Branch` and `Host` become
  `internal`, no assertion changed. One earlier test of 8a's own changes beside the rename:
  `KeyboardPassTests.ReadmesStageFact` becomes `Button RowStageButton "Stage README.md" of README.md in
  UnstagedFileList [Right], framed`. The reason: `FocusFact` reads `AutomationProperties.GetName`, and
  1.12's `StageFileFormat` sets that name as a local value over `ChangedFileRow.Key`, which beats
  `VcIconButton`'s binding to the tooltip (`Theme/Controls.axaml:216`) that gives "Stage" today. The
  test that asserts it is
  `Ctrl_Tab_from_a_stage_rows_Stage_reached_by_Tab_leaves_the_focus_on_nothing_and_F6_then_starts_at_the_left_panel`.
  No other assertion of `KeyboardPassTests` changes: `ReadmesRowFact`, `LeftSectionFact`, `GraphFact`
  and `SummaryFact` read names §9 keeps. The fact and its test came at wave 2's merge (`1355a20`, after
  §6's merge `e463392`; 1.17), after 9.4 was written; 9.4 gains it (open point 92). The pre-gate round
  (status.md's step 19) rewrites that test with the lead's ruling on Ctrl+Tab from a stage row (1.17);
  whatever test then reads `ReadmesStageFact` reads §9's name. (Done on 2026-11-24, D462 (1): the test
  is now
  `Ctrl_Tab_from_a_stage_rows_Stage_reached_by_Tab_gives_the_focus_to_the_other_tabs_first_row_with_the_frame`;
  it still reads `ReadmesStageFact` as the focus placed before the switch, and after the switch it
  expects `ReadmesRowFact`, the other tab's first row, where it expected the focus on nothing.)
  Otherwise as 9.4:
  `ShellToolTipTests` reads tooltips, help texts and keys, which stay; `HideAndSoloTests` reads
  tooltips; `CommitKeyTests`, `RegionKeysTests`, `CommandPaletteViewTests` and
  `Phase6RealWindowPass.K.cs:224` read the focus on `GraphRows`, which stays (ruling 35).
  `StatusBarTests` gains one test and changes none. No other earlier test changes.
- **The left panel's rows: no earlier test, helper or picture changes** (open point 81). A `RefItem` row
  keeps its automation name, the row's text, as every earlier test and every real-window helper finds
  it (`RealApp.RefRow`, `Phase1Checks.Graph`). The lead chose the `duplicate` rule's exemption for
  `RefItem` under `RefList` over naming the rows by their full names, which would have changed those
  helpers' lookups, because a row of the branch list is told apart by its place under its section and
  its folders, and by its help text, the ref's full name. As built that help text was missing: the
  full name was the tooltip of the row's name text alone, and the row's peer gave none. D456 (3) binds
  the row's button's `AutomationProperties.HelpText` to `RefItemRow.ToolTip`, the one exception to
  ruling 34, with no tooltip on the button: it draws nothing, so no picture changes, and no earlier
  test reads a row's help text.
- **No expected result of 8a's earlier parts changes.** Part K's checks assert ids, the rows' names
  (their paths) and the names of buttons outside 1.12's table, which §9 does not touch (`Stage hunk`
  and `From GitHub…` among them); part K's real window: "the UI Automation names the walk meets are
  §9's from its merge". The one row button's name an 8a test holds is `KeyboardPassTests`' above.
  Part F's controls keep the names of their own texts (1.17), which the sweep's states 10 to 13 read;
  the real-window helpers that find a row's button by id (`Phase2RealWindowPass.ClickRowButton`,
  `Phase5RealWindowPass.ClickFileRowButton`) find it by id, which §9 keeps.

### Part G: the palette's scroll thumb, the shortcuts list's end, six earlier tests (one renamed) and two earlier report texts (design 0.7, 11.4, 11.6; rulings 54, 62; D417, D452)

- **Earlier pictures: the palette's scroll thumb** (ruling 54, D417; 0.7's row "Two palette commands";
  11.6). With `Open the user guide` the empty palette's list is one row longer again (§8's `About
  VisualCommit…` lengthened it first): `k10a-palette-commands`, `k10f-palette-names-repository`,
  `l31c-palette-dark` and `l31c-palette-light`, and at the gate their two real-window twins, `k10a` and
  `l31c-palette-light`, change in the scroll thumb, x 837–838 at 1100×700.
- **Earlier pictures: the shortcuts list's end** (ruling 62; 0.7's row "The shortcuts list's 'Help'
  group"; 11.6). `s14f-shortcuts-end` shows the list's end with the group `Help` and its row
  `Open the user guide` · `F1` below `Dialogs and menus`: the section's column changes (11.6: confirmed).
  14e-shortcuts-top` changes at most in the section's scroll bar, whose thumb the longer list shortens;
  §11's builder measures that region and the lead adds it to 0.7 at §11's merge (13.4 item 19; open
  point 107). Measured by the builder and found so at the merge: the thumb's lower end, (955, 260) to
  (957, 265) at 1100×700, 10 pixels. The list's top keeps its look: no settings row links to the guide (11.3.1).
- **8a's own pictures** (0.7). `k3a-palette-cancel` and `l3a-palette-placeholder` change in the
  palette's scroll thumb, x 837–838, at §11's merge, their second move after §8's; the lead's
  `--expected` file for §11's merge names them (open point 106, since 11.6 names neither). No other
  picture of 8a changes: `a6a-palette-about`, `l4b-delete-entry-palette` and part G's own `g1a` show a
  typed query of one or two rows and no scroll bar; part A's pictures show About and part F's the
  first-run screen, neither of which §11 changes; part G's four pictures are new.
- **Nothing else.** The guide's own pictures lie outside `artifacts/visual` and in no list (0.3,
  11.6). Proof (11.6): §11's builder runs, besides 11.4's classes and part G, only `--filter-method
  "*Phase6ChecksS.*" --filter-method "*Check_K10_*"` in `VisualCommit.VisualTests.Phase6` (one command)
  and `--filter-method "*Check_L31_overlays*"` in `VisualCommit.VisualTests.Phase6Look`, never a whole
  project; at the merge the lead runs Phase6 and Phase6Look whole, one after the other, through
  `scripts/heavy-run.sh` (D245), then `scripts/compare-pictures.py --expected` against the references
  current at the merge, wave 3's (`D:/Projects/Personal/phase8-work/references/wave3/`, 1.17), with
  the regions above; any other difference stops the merge.
- **Earlier tests** (11.4; each reason once here):
  1. `AppShortcutsTests`: `OpenUserGuide` leaves the keyless list (WP0 put it there with `About`, 1.17;
     its comment, "Open the user guide has none until F1 is bound to it", goes with it); the router
     table gains `("Open the user guide", true)`; `MacShortcutTable` gains `Help` with its note; a fact
     routes F1 on Ctrl and on Cmd. Reason: F1 is bound to the command, and the shortcuts list gains its
     last group (D417, ruling 62; 1.8, 11.3.1).
  2. `SettingsDialogViewTests.ShortcutTable` gains `new("Help", [new("Open the user guide", "F1")],
     null)` after `Dialogs and menus`. Its comment at `:308` (on `810913e`), "the last group's three
     rows wholly in view once scrolled down", is false from §11's merge, the last group having one row
     (the code, `rows.TakeLast(3)`, still holds the list's last three rows in view: `Help`'s and two
     of `Dialogs and menus`); §11's builder corrects it (open point 111). Reason: ruling 62.
  3. `PaletteEntriesTests`' two lists end `"About VisualCommit…", "Open the user guide · F1"` (`:159`,
     `:340` at `27c5109`); the comment "About VisualCommit… last (D417)" is corrected with them, and so
     are the two that count the commands, `:147` ("K10 step 2's 34 commands") and `:211` ("the 34
     commands above"), which say 35 (`:147`, `:148` and `:211` on `810913e`). Reason: ruling 54, D417.
  4. Phase 6's part S (`Phase6Expectations.S.cs`, `Phase6ExpectationTests.S.cs`, `Phase6Checks.S.cs`):
     `PartS.ShortcutGroups` gains `Help` with its one row; `LastGroup` becomes `Help`; the eleven groups
     and 50 rows become 12 and 51 (`Phase6ExpectationTests.S.cs:363`, `:364` and `:369`, the last the
     count of distinct actions); `AssertLastGroupInView` takes the last group's row count, not 3. The
     texts that state the old counts or the old last group say the new ones (lines on `810913e`):
     `Phase6Checks.S.cs:341-342` (`AssertShortcuts`' summary: eleven groups, 50 rows) and `:409`
     (`AssertLastGroupInView`'s: `Dialogs and menus` with its three rows), `Phase6Expectations.S.cs:805`
     (`ShortcutGroups`' summary: eleven groups, 50 rows) and `Phase6ExpectationTests.S.cs:359` (the
     fact's summary: eleven groups, 50 rows). The fact
     `The_shortcut_list_has_eleven_groups_and_fifty_rows` (`Phase6ExpectationTests.S.cs:361`) is
     renamed `The_shortcut_list_has_twelve_groups_and_fifty_one_rows`, since its name states the counts
     that change, as part U renames the test whose name §9 made false; 11.4 names no rename, so this is
     the report's reading (open point 111). Reason: ruling 62.
  5. Phase 6's K10 (`Phase6Expectations.K.cs`, `Phase6ExpectationTests.K.cs`): `OpsCommands` and
     `DashboardCommands` gain `Open the user guide` with the key `F1` as their last row;
     `OpsCommandCount` 34 becomes 35, `DashboardCommandCount` 23 becomes 24, `WebAppCommandCount` 35
     becomes 36, `PageDownRows` [11, 22, 33] becomes [11, 22, 33, 34], `FirstRowInViewAtEnd` 22 becomes
     23, `WheelRow` 27 becomes 28. The identities `Phase6ExpectationTests.K` asserts hold, with §8's
     `Assert.Equal(PartK.OpsCommandCount - 1, PartK.PageDownRows[^1])`; its literal at `:318`
     (`[11, 22, 33]`) becomes `[11, 22, 33, 34]`. The comments that name the PageDowns and their rows,
     `Phase6Checks.K.cs:97`, `Phase6RealWindowPass.K.cs:73` and `Phase6Expectations.K.cs:277` (lines at
     `27c5109`), say four PageDowns and rows 11, 22, 33 and 34 (open point 111); both loops read the
     constant and change no more. So do the texts that state §8's numbers (lines on `810913e`): the
     summary of `OpsCommandCount` (`Phase6Expectations.K.cs:271-272`: 34 on "ops", 23 on "Web"'s
     dashboard, 35 on web-app, "About VisualCommit…" the last of each), which says 35, 24 and 36 and
     "Open the user guide" the last; those of `WheelRow` and `FirstRowInViewAtEnd` (`:283`, `:286`: rows
     22 to 33 showing), which say rows 23 to 34; and the summary of the real-window twin
     (`Phase6RealWindowPass.K.cs:23`: "PageDown three times"), which says four. Reason: ruling 54 and
     D452: with rows 0 to 34 the third PageDown lands on 33, one row short of the last, and the step's
     Down must wrap from the last row, so the walk takes a fourth PageDown, in the scripted check, its
     real-window twin and `CommandPaletteViewTests`.
  6. `CommandPaletteViewTests.The_keys_move_the_highlight_into_view_and_typing_filters` (`:99-116` at
     `27c5109`, "ops"): 35 commands; PageDown to rows 11, 22, 33 and 34 (a fourth PageDown: `:111-112`
     press Down and expect row 0); Up from row 0 wraps to 34, then 33; its comment "PageDown three
     times" says four. Reason: ruling 54, D452.

  7. `ShortcutTextTests` (App.Tests, phase 6's): its table of every binding's words gains
     `[AppCommand.OpenUserGuide] = ("F1", "F1", "F1", "F1")`. Its fact
     `Every_binding_is_written_in_each_platforms_words` asks a row of every binding and failed once F1
     was bound; 11.4 does not name the class. Reason: D417 (1.8). With it the comments the builder
     corrected beyond 11.4's list: `PaletteEntriesTests` and `CommandPaletteViewTests` (the counts),
     `SettingsDialogViewTests` `:308` and `AppShortcutsTests`' comment on the keyless list.

  Not an earlier test: `KeyRouterTests`' three facts that every key declines while a menu or a dialog is
  open and during a branch drag are unchanged and press every tunnelling key, so from §11's merge they
  hold F1 too (ruling 82's answer); `OpenUserGuideCommandTests` (new, App.Tests) keeps four facts, the
  Info line without a launcher, the Error line when it throws, and F1's route on a welcome tab and on a
  dashboard.

  `AppLinksTests` (WP0's) is extended, not changed (11.4): per `GuidePage`, its `.md` exists under
  `docs/guide/src`, `SUMMARY.md` links it, and its anchor stands once as `{ #anchor }`; its earlier
  assertions stand. Not changed: 8a's `AboutEntryTests`, which asserts the row before `About
  VisualCommit…` (`Follow the system's theme`), not that About is last (8.4: from §11's merge `Open the
  user guide` follows it); and no expectation of parts L, I, F, K, B, A or U, none of which asserts a
  palette count, the shortcuts list or a guide address.
- **Earlier report texts** (11.4, D452), stated here and not edited in phase 6's report, as part A
  states its change 6:
  1. Phase 6's K10, method 1's step 2 and its expected results: "Press PageDown three times, then
     Down, then Up" reads four times. Its "`Shown` 33 commands" on "ops" reads 35 (34 from §8's merge,
     part A's change 6), and its numbered list of rows 0 to 32 gains 33 `About VisualCommit…` (from
     §8's merge) and 34 `Open the user guide` · `F1` (`OpsCommands`' order). After the PageDowns the
     highlight is on row 11 `Show backups`, row 22 `Previous tab`, row 33 `About VisualCommit…`, no
     longer clamped (in place of "row 32 `Follow the system's theme` (clamped at the end)": 33 is
     reached exactly), and after the fourth on row 34 `Open the user guide`, the last (clamped at the
     end); Down wraps to row 0 and Up back to row 34 (not 32), which leaves rows 23 to 34 in view (not
     21 to 32; `FirstRowInViewAtEnd` 23). The wheel's row, the sixth in view, is row 28 `Open
     settings…` (`HighlightedIndex` 28; `WheelRow`), not row 26 `New workspace…`, and after the notch
     "a row before 21 is now in view" reads "before 23". Step 6's "`Shown` 33" (the empty palette after
     the runs) reads 35. Its "`Shown` 22 commands" on "Web"'s dashboard reads 24, its list gaining
     `About VisualCommit…` and `Open the user guide` · `F1` after `Follow the system's theme`, and
     `k10f`'s "`Shown` 34" reads 36 (`DashboardCommandCount`, `WebAppCommandCount`; 23 and 35 from §8's
     merge). Reason: ruling 54, D452.
  2. Phase 6's S14 step 7: "`ShortcutList`'s eleven groups", "exactly the 50 rows" and "the last group
     `Dialogs and menus` with its three rows wholly in view" read twelve groups, 51 rows and "the last
     group `Help` with its one row wholly in view"; "no Moving around note (it is macOS's)" holds, and
     no `Help` note shows either (macOS's too); its "Texts these checks rely on (part S)" gains the row
     `Open the user guide` · `F1` under `Help`. Reason: ruling 62 (this report's reading of 11.4's part
     S change; open point 111).
- **8a's own expectations.** None changes.

### The restore order: no earlier picture; one earlier test rewritten (design 14.4, 14.6; rulings 76, 87; D457 (5))

**Earlier pictures.** None changed. Design 14.6's five targeted walk-through runs, the checks that start
with several restored tabs (phase 1's check 15, phase 6's K13, part L's L33, phase 7a's P2 with P11 and
P13 with P6, phase 7b's P2 on Azure DevOps), were made on the package's branch twice, on `59b3585` and
on `aa83146`, each compared with wave 3's references by `scripts/compare-pictures.py`: every picture a
run wrote is the reference's file (3, 1, 5, 9 and 5 pictures). At the merge the lagged list's runs wrote
399 scripted pictures (phase 2's, phase 6's S, K10, K13, W1 and W8, and phases 7a's, 7b's and 8a's whole
walk-throughs, on `23bea54`); compared with wave 3's references, 379 are the references' files and 20
differ in the five kinds that vary from run to run, none in a tab or in what a graph shows: a text box's
caret (10: `k10a`, `b09a`, `n06b`, 7b's `b03a`, `b03b`, `b06a`, `n01a` and `n04c`, 8a's `l3d` and
`k3a`), a fake's port in a clone form's address (3: 7a's `b06a`, where the fake of GitHub took the
fallback 58984 for its own 47395, 7b's `b07b` and 8a's `k5a`), a temporary folder's name (2: `w1e`,
`k10e`), anti-aliased edge pixels (4: `s18c`, `s18f`, `a09b`, `n05d`) and the status bar's progress bar
(1: `n07a`). The comparison is kept in `D:/Projects/Personal/phase8-work/wave4/restore/merge/compare/`.

**The earlier test that changes.**
`SettingsEntryTests.The_merge_tool_lookup_starts_once_when_the_first_restored_tabs_load_ends`
(App.Tests, phase 6's) asserted that both restored tabs' openings are asked for as soon as
`InitializeAsync` starts (`[first, second]`), and failed the second tab's opening first. Ruling 76 (D457
(5)) opens the active restored tab first and alone, so the test now expects `[first]` at the start and
fails the active tab's opening first: that is the first load to end, and the merge tools' lookup starts
there (D202). It then waits for the second tab's opening, which the order asks for at that release, and
fails it. The test keeps its name, and the lookup's rule (once, when the first restored load ends) is
unchanged. Its class's `Shell` gives the window a restore clock that never moves (ruling 87), and
`HeldRepositories` keeps its record under a lock, since there the order asks for a later tab's opening
from a continuation on the thread pool. A new test beside it,
`Behind_a_closed_active_restored_tab_the_lookup_waits_for_a_load_to_end`, holds that a waiting tab's
drop starts no lookup and that the lookup follows the first load to end, whichever tab's.

**No other earlier test changes.** `TabServices`, `AppSession.Start` and `ShellDriver`'s `Start` and
`StartWithTabs` gain the optional `restoreClock`, last in each list, each passing it on to the next
(ruling 87); no other earlier caller changes.

### §11's merge: the comparison with wave 3's references (2026-11-23; design 11.6, 11.8; ruling 84)

On `57ad86e`, with no agent at work, the lead ran 11.4's App.Tests classes with `KeyRouterTests` and
`ShortcutTextTests` (81 tests), then `VisualCommit.VisualTests.Phase6` (133 tests), `.Phase6Look` (19)
and `.Phase8a` (154, part G's four checks and six expectation tests among them) whole, one after the
other through `scripts/heavy-run.sh`; none failed. Each run's pictures were copied out before the next,
since Phase6 and Phase6Look share a folder that each run empties, and the 287 pictures were compared
with wave 3's references by `scripts/compare-pictures.py --expected` with the builder's boxes
(`D:/Projects/Personal/phase8-work/wave4/guide/expected-guide.json`; the output in
`D:/Projects/Personal/phase8-work/wave4/guide/merge/compare/`). 253 are the references' files; 4 are
new, part G's `g1a`, `g1b`, `g2a` and `g3a`; no picture changed size, and no expected picture stayed
unchanged. **The eight expected pictures changed, each in its boxes**: the palette's scroll thumb at x
837 to 838 in `k10a`, `k10f`, `l31c-palette-dark`, `l31c-palette-light` and 8a's `k3a` and `l3a`; the
section's column and its scroll bar in `s14f-shortcuts-end`; the scroll bar's thumb, (955, 260) to (957,
265), in `s14e-shortcuts-top`. Three of them also differ outside their boxes, in kinds that vary from
run to run: the palette box's caret, 1 by 16 pixels at (268, 111), in `k10a`, `l31c-palette-light` and
`k3a`, and in `k3a` three anti-aliased edge pixels of the palette's card. **22 other pictures differ,
all in those kinds**: a text box's caret (7: `l26b-clone-form-light`, `l27f-name-dialog-light`,
`l27g-push-dialog-light`, `l31e-settings-git-light`, `l31g-credentials-dark`, which also caught the
status bar's progress bar at another moment, `w6a` and 8a's `l3d`); a temporary folder's random name (9:
`k10e`, `l30c` dark and light, `l32a` dark and light, `l32b` dark and light, `w1e`,
`w3a-ten-rows-wide-light`); a fake's port in a clone form's address (1: 8a's `k5a`); anti-aliased edge
pixels, 1 to 8 in a picture, 1 to 22 levels apart (5: `g23i`, `l27e-menu-item-tooltip-dark`,
`l27g-push-dialog-dark`, `l31g-credentials-light`, 8a's `u3b`). Nothing else differs, so nothing stops
the merge (11.6). **The guide's own pictures** lie outside `artifacts/visual`: the lead's run of
`tests/VisualCommit.GuideShots` on the laptop (the root `C:\demo`; 119 tests in 6 min 13 s, `LeakGuard`
silent) wrote 84 pictures that are byte for byte those of the branch's last run, each of which was
opened in the pass before the merge (design 13.1, rulings 94 and 95) or by its checkers; the book built
with mdBook 0.5.4, and `scripts/check-guide-links.py` found nothing in it (its self-test: 117 cases).

### §12, the real-window part: no earlier picture, no earlier test; part F's resting point (design 12.3.5, 12.6; rulings 96 to 98; D459)

**Earlier pictures and tests.** None changed. The package's diff lies under
`tests/VisualCommit.RealWindowTests` but for three files of 8a's walk-through that part F's resting
point changes (`Phase8aExpectations.F.cs`, `Phase8aChecks.F.cs`, `Phase8aChecks.F.Helpers.cs`): the
scripted `f5a-too-old` and `f10c-ubuntu-too-old` rest the pointer at (400, 687) and assert that no
tooltip and no button lies there, and both are the same files as before (SHA-256 `81593fe4…` and
`5c715132…`, from the walk-through of §11's merge and from the one made in the package's worktree).
`RealApp.Launch`'s start information moved into `StartInfoFor` unchanged; phase 0's
`Check_8_the_real_window_matches_the_scripted_walk_through`, run alone on 2026-11-23, passed (0.30 %).

**This report's real-window texts that changed, and why** (the lead, after the part's first runs on
2026-11-23; each is also in "Changed in this report after its first commit"). (1) The notice: its
comparison allows a height within 3 px and 5 % of its pixels, its words are held by name, and its guard
comes before its first picture (D459): at 200 % the notice is 216 high against its twin's 218, and its
three pictures differ by 3.19, 3.00 and 2.90 %, letters' edges throughout. (2) Launch 3's guard and its
click on the title bar come before B1 (c)'s capture: the app's window was not the foreground window at
the launch's start, and a title bar captured then is the inactive one. (3) F4 confirms Windows' Open
dialog only while the dialog is the foreground window with its file box focused, and holds the help text
and the setting exactly to the path the dialog handed the app: a review of the unrun code found the
earlier helper's Enter sent with no look at the foreground window. (4) K2's gutter is read at three
spots: the comparison cannot tell its three light colours apart. (5) Part F's resting point, above.

**The harness's look for a window, changed after the merge** (the lead, 2026-11-24; design 13.1's ruling
105 and 12.10; `14789f7`). No expected result changes, and no picture. The part's first run on merged
code failed launch 6 (I2's Try again): its wait of 15 s for the main window ran out, in that run, in 3
of 4 runs alone and in 2 of 8 alone on the package's own last commit, where the merge changed nothing.
The app's `Close` of the notice had returned within 0.13 s each time and its main window stood within
about a second and a half; the harness looked for that window with a search of the desktop's children
through UI Automation, which asks every program on the desktop, and a slow answer from one of them held
the search for up to 19 s. The harness now takes a process's windows from Windows' own list and asks UI
Automation for each by its handle, in this launch and in every other place that searched the desktop:
the three dialog helpers' fallbacks, B2's taskbars, and I1's look for a window of the second process,
which reads Windows' list alone. By the handle launch 6 passed 16 of 16 and then 6 of 6, the main window
found after 0.6 to 1.2 s, and the whole part 13 of 13 in 4 min 44 s where it had taken 6 min 47 s. Two
readers of the change then asked for hardening, built and merged the same evening (`640f728`; ruling
106), again with no expected result changed: the harness's catches count the exception FlaUI makes of a
COM failure it does not map; launch 6 offers every window of the process to its test for GitStatus, each
read on its own; the guard before a first key reads the focus only while the app's window is in front;
the dialog helpers wait for a dialog's close on its window handle; a list of windows that Windows fails
to give fails the step; and run.txt says more where a step gives up (launch 6's last look, B2's looks
that a failed read emptied). On that code launch 6 passed 6 of 6, the whole part 13 of 13 in 4 min 49 s,
and phase 6's S14 came through the file dialog.

**For the gate's inspection.** The framed captures of the counted round of 2026-11-27 and before it
(`b1-title-bar-dark-with-frame`, `b2-title-bar-light-with-frame`, and phase 0's) show a pale line
about 170 logical pixels long at the screen's top centre, over the window's top edge: it is the
desktop's, not the app's, and was in phase 0's framed capture before this phase. In the last round's
it is absent. A 1920×1080 window does not fit the laptop's work area at 200 %, so A1's capture at
that size is not run there (run.txt says so).

### Changed in this report after its first commit

- **L6, method 5, step 6 and its expected result** (2026-11-20, `24d335f`): the step now waits for the
  file history's diff of the clicked row, and the expected result names what that diff shows. Reason:
  the page selects its first row, this same row, by itself as it opens, so the click starts no read,
  and the wait for "the row selected" passed at once. In wave 1's whole run `l6h` was taken while the
  diff was still loading and showed an empty body; the inspection of the new pictures found it. The
  check asserts the loaded diff now, and that the row is the page's first.
- **I2, after step 2** (2026-11-20, `9a82a8a`): "Try again" and "Close" keep their bounds through a try.
  Reason: "Try again" was 81 px wide and `Trying…` 75, so "Close" moved 6 px to the right during a try
  and back after it, which the inspection of `i2a` to `i2c` showed. The button now never gets narrower
  than it has been drawn; the new assertion failed on the code before. `i2b-notice-trying` changed with
  it; `i2a`, `i2c` and `i3a` are the same files as before.
- **F7, expected result** (2026-11-20, §5's build): "Git said:" and `GitSetupGitSaid` are not shown. The
  report as first committed left them to §5's builder (open point 13); the build puts a start's message
  in the body alone, and F7 asserts it. This completes a result the report left open and reverses none.
- **F13, step 8** (2026-11-20, §5's build): the step's explanation no longer says that `CheckHelper()`
  runs after `GitStatus` reads `Git not found`: as built it runs only while git works and the helper was
  missing. The step's actions, waits and expected results are unchanged.
- **Part F's texts, the settings row's note** (2026-11-20, the lead's ruling on the review's FD5 and
  FT8): after `Use the Git it found` while the chosen git is gone and another was found, the note reads
  `VisualCommit looks for Git again when you save.` alone, since none of 5.3's other texts is true
  there. No check shows it; `GitProgramViewModelTests` pins it.
- **F6b's start** (2026-11-20, the lead at wave 2's merge, `fc123ec`): the check's own probe in place of
  none, so that the check reads the machine only for git. Reason: without a probe the app's own probe
  also looked for `winget.exe` in every folder of the machine's `PATH` and read `/etc/os-release`,
  which no check may depend on. No expected result changed.
- **K3 and K8, step 1** (2026-11-20, §6's build, `55b8d3a`): before `HoldIn` the copy's `origin` URL is
  written again with forward slashes (the note under K3). No expected result changed.
- **K5, step 6** (2026-11-20, the lead at wave 2's merge, `25dd5c8`): the step stands as first written,
  "Press Enter" with the row selected, and passes by a fix of the app: Enter on the selected row of the
  browser's list did nothing before it (Avalonia's list takes Enter on an item for itself), and §6's
  check had gone round it by Tab to `Choose`. The test
  `Enter_in_the_repository_browsers_list_with_no_row_selected_chooses_nothing` holds the other half:
  with no row selected, Enter chooses nothing.
- **B1 and B2, after step 1** (2026-11-20, §7's build, `27c3327`): the sizes under row 1 are the bare
  numbers at 11 in SemiBold, each under its image and within its width; the heading is at 13 in
  `VcTextPrimaryBrush`; row 1's bottoms lie on y 312, row 2's on y 488, and row 2's last image ends at
  x 608. Reason: open points 44 and 45 left the form and the lines to §7's builder; at the regular
  weight `TextInk` could not read the token from `20` and `32` on white (10 off, past its tolerance of
  8), and in SemiBold every size reads its token exactly in both themes.
- **F6, after step 1, a clarification** (2026-11-21, the lead's check of the new pictures): "one line"
  of `GitSetupGitSaid` now reads "one line of git's words, wrapped to the box's width". The box wraps
  a long line by design (5.3), `f6a-config-fault` shows git's one line over two rows, and the check
  asserts one line of text. No expected result changed.
- **Part K's "What a fake stands for", the note under K3 and open point 42** (2026-11-21, the fetch
  hold's fix, `f019688`, merged at `eba3717`): the convention says when a held fetch's shell gives up
  (at a look that finds no release once its rounds are over; one that saw the release never looks
  again) and that on Linux and macOS K3's cancelled shell may wait through K8's hold until step 9,
  which does no harm; the note no longer says that `FetchHold.cs` stays as it is. Reason: CI's run
  44969394972 failed K3 and K8's method on Linux by the script's second look at `release` after
  `Arm()`, and the fix changed the script. No step and no expected result of K3 or K8 changed.
- **Part A's "Shown by no check"** (2026-11-21, §8's build, its review and the lead's ruling on the
  copyright lines, merged at `f014b2b`, and the lead's rulings after that merge on the text dialog's
  keys, merged at `85e2884`): the convention names the tests these brought, and what the lead left
  as it is. §8's review brought `AboutSettingsViewModelTests`' two (the texts read off the caller's
  thread, with a second press meanwhile, AT7; a screen closed during the read, AS3), the move up
  after End that lets the end go (AS2) and the copy test (AS4); the copyright lines quoted with
  their addresses brought `ThirdPartyNoticesTests`' guard of the addresses (open point 70); the
  ruling that Enter in the text is the dialog's brought the Enter tests of `DocumentTextViewTests`
  and `AboutSectionTests`; and the ruling that the text takes no key that would use its hidden caret
  brought the tests of the keys, of cut, paste, undo and redo, and of select-all, and widened the
  other editor's guard. The copy test, first `Ctrl_C_copies_a_selection_and_nothing_without_one`,
  failed CI's macOS job in run 44969394972, where AvaloniaEdit's copy key is Cmd and the headless
  platform's Ctrl; renamed `The_copy_key_copies_a_selection_and_nothing_without_one`, it now presses
  the platform's copy keys. Left as they are by the lead: PageUp and PageDown with Ctrl, Alt or Meta
  and no Shift; Home and End clearing a selection made with the mouse; a held Enter on `Show
  license…` opening and closing the dialog in turn, which no test shows. Reason: these tests and
  rulings came after the convention was written. No step and no expected result changed.
- **U2 and part U's conventions: the sweep's rules, its states and how a sweep fails** (2026-11-21,
  D456 at §9's merge): the rules as D456 reads them (a scroll bar and what lies inside it are not
  checked; a dialog is its own container for `duplicate`; two key texts joined by ` to ` are a key
  text), and the states as built: 14 facts, 13 with one start of the app and state 14 with §4's
  notice window alone (`InstanceNoticeHost`, with no session; the conventions had said one start
  each); state 3 with three sweeps (About, the license's text dialog, the notices' dialog on
  Avalonia's file), state 4 with the add-repositories and create-pull-request dialogs; and the first
  run's findings under U2. Reason: §9's first run left Fluent's unnamed scroll bars and the stacked
  dialogs' Cancel, outside 1.12's table, to the lead (9.3.8); the report's state 3 named About and
  the license's text dialog alone, while a vendor file's text is reached only through the notices'
  dialog, the one with a switch (D456 (5) makes About and its text dialog state 3; the build's
  correction at §9's merge, which the lead took, adds the notices' dialog); and §9's review found
  state 4 without two dialog kinds. Also how a sweep fails, as built: `AutomationSweep.AssertNamed`,
  which methods 2 and 3 run, throws its own `AutomationSweepException`, naming every problem, since
  the Testing project has no xUnit `Assert`; `AccessibleNameSweepTests` does not run `AssertNamed` at
  each state, as U2's expected result first said, but reads each state's problems with
  `AutomationSweep.FindProblems` and fails once at the fact's end, listing them state by state, so
  that one run gives every finding. U2's expected result, nothing reported in each state, is
  unchanged.
- **U3, method 2, step 6 and its expected result, and launch 13's close of the resolver and its read
  of the graph's first child** (2026-11-21, the lead's ruling at §9's merge; the check since
  `96d94bf`): Esc leaves the resolver open, and `ResolverCloseButton` closes it, by a real click in
  launch 13; the check asserts both. Reason: the report misread phase 4: after the double-click on
  `notes.txt` the keyboard focus is in the resolver's result, where Esc is the resolver's own and
  closes nothing (phase 4's design 11.10). The end is unchanged: no resolver, the repository as it
  was. Launch 13 already read `GraphSelectedRow` once before `RecordSelectedRowEvents()`; the step
  now names it the graph's first child, and the paragraph below the launch and open point 88 no
  longer wait on the spike. Reason: D455 records the spike's run: no event from the row while no
  client had read below the graph, and one Name change and one LiveRegionChanged per move, received
  by its FlaUI client at 200 %, once it had read the graph's first child, so launch 13 reads that
  child first (the lead at §9's merge). What waits on D246's runs is this launch's own run, with its
  events and their counts, and the row's bounds at 200 %, which the spike did not record.
  The walk-through's paragraph on the owner's short listen and open point 89 now give D455's timing,
  the first build the owner can hear in place of §9's merge (the lead, after the check of this
  report's edit); no step and no expected result changes by it.
- **U3, `u3a`'s expected result** (2026-11-21, the same ruling): the resolver spans the right panel's
  column, so no stage panel shows beside it; the sentence that put the stage panel with `notes.txt`
  and `u-untracked.txt` in the right panel is gone. Reason: phase 4's design 11.2, as phase 4's `c10e`
  shows; the report misread it. The check does not assert the right panel there.
- **U3, method 3, step 8 and its expected result** (2026-11-21, D456 (3)): the step also reads the two
  `alpha` rows' help texts through their own peers, `feature/alpha` and `origin/feature/alpha`, with no
  tooltip on either row's button. Reason: the `duplicate` rule's exemption of `RefItem` rested on the
  row's peer giving the ref's full name as its help text, and as built it gave none (the full name was
  the tooltip of the row's name text); D456 (3) binds the row's help text to `RefItemRow.ToolTip`, the
  one exception to ruling 34, and the assertion failed on the code before the binding. A new expected
  result; nothing drawn changes. U3's expected result also names that one exception, which step 8
  reads, and no longer calls the peer's fallback to the tooltip unverified. Reason: §9's build ran U3,
  and each control the table gives "by the peer's fallback" gave its tooltip through its peer (design
  9.9 item 7); the fallback reaches only the control's own tooltip, which is why the branch row gave
  none.
- **The Narrator walk-through, step 10** (2026-11-21, D456 (3) and the lead's ruling at §9's merge on
  the spike's S4): Narrator may also read the clicked branch row with its help text, and the owner
  listens, as the folder opens, for a row named `Avalonia.Controls.DockPanel` for a moment (open point
  93); what is heard is written down. Reason: the row gained its help text, and the spike's S4 met that
  name once.
- **A1, after step 9, and part A's conventions, "Where things are read"** (2026-11-22, the link frame's
  fix, merged at `fcf8c1e`): the check also reads the focused repository link in `a1b`, against `a1a`
  (`AssertFramedLink`, by `LinkFrame`): the text's pixels unchanged but for the underline's rows, the
  underline shown, a whole frame in the theme's frame colour on four sides outside the text, the
  background between frame and ink. Reason: in wave 3's whole run `a1b` showed the theme's frame over
  the link's text and its underline hidden, which the check, reading the underline in the tree alone,
  did not see; the inspection of the new pictures found it ("Wave 3's comparison with wave 2's
  references"). The check asserts more of an unchanged expected result: the expected state is
  unchanged.
- **Part A's conventions, "Where things are read": how the underline is read** (2026-11-22, `8f50a34`, merged
  at `70a8fc0`): "the underline shown across the text" now says what that asks of each column clear of the
  letters, half a pixel of the link's colour or more, and where a column may hold less: at the text's first
  and last columns and, alone, beside a letter that crosses the line. Reason: CI's macOS job (run 45019059991,
  on the link frame's merge) failed `LinkFocusFrameTests`' case for `SignInLegacyTokenLink` on one column of
  the 182 clear of the letters, which held about a quarter of a pixel. Avalonia 12.1.3 draws an underline in
  pieces that stop a line's thickness short of each letter that crosses it, between fractional positions
  (`TextDecoration.Draw`), so the column where a piece ends holds whatever part of a pixel the piece covers;
  in "Or create a legacy token, filled in" the piece before the y of "legacy" ends at 472.332, a column that
  lies under the y's ink on Windows and Linux, which draw it over columns 472 to 476 in the underline's rows,
  and clear of it on macOS, which draws it over 473 to 475. The rule was wrong, not the app. Two faint columns
  side by side, a faint column away from the letters and any colour that is not the link's over the background
  still fail (`LinkFrameTests`, seven cases on made pictures, five of which fail on the rule as it was). No
  expected result changes: A1's step 9 and the sign-in links' cases assert what they asserted, with the rule's
  one exception said; CI's next run, 45035307735, passed them in all six jobs.
- **U2 and U3, method 3, step 9** (2026-11-22, `996b9fc`, merged at `809b77f`): the step also waits until the
  graph has been read again for the solo. Reason: a hide's and a solo's reload run outside the operations
  queue (phase 5's design 8.2), so the wait for the row's `RefSoloToggle` could end before the reload had
  swapped the graph in, and step 10's sweep and its picture `u3b` could be of the graph before the solo. CI's
  Windows job failed `AccessibleNameSweepTests.State_05_the_ops_tab` on the same missing wait, after its hide
  of `feature/alpha`, which hides the branch's upstream with it (the same run: a click on `main`'s row whose
  release came after the swap was lost), which was the app's fault and is fixed in the app (`RowCollection`,
  `48f403c`, and the row list's fix that followed it, `bad98b1`: "CI's two failures after the link frame's
  merge, and the row list" below); the sweep's state 05 and this step wait for the reload beside that, so that
  each reads a panel that has come to rest. A step waits for more; no expected result changes.

- **The real-window texts of parts I, A, F and K, and the conventions' `CompareMasked`** (2026-11-23,
  after §12's first runs; D459, design 13.1's rulings 96 to 98). Changed: the notice's comparison (a
  height within 3 px for 1 px, 5 % for 3 %, the notice's words held by name, the guard before `i2a`);
  launch 3's guard before B1 (c)'s capture; F4's guarded dialog and its exact reading of the chosen
  path; K1's caret keys' waits and K2's three gutter spots; part F's resting point for `f5a` and `f10c`.
  The reasons are in "§12, the real-window part" above. No scripted expected result changed.
- **A4, after step 5, and U2 and U3, method 3, after step 3** (2026-11-24; the review before the gate,
  S19-15; design 13.1's ruling 99). Two expected results gain what their checks have asserted since they
  were built: A4's text lies 12 below the title (`TextBelowTitleAlone`, within 0.5), and the comparison
  of U's method 3 has the ends `From main` and `To feature/conflict` (`U.CompareFrom`, `U.CompareTo`).
  Reason: both values were left to the builders by open points 59 and 82, settled by the lead on
  2026-11-21 and fixed at §8's and §9's merges, but written only into those open points and this
  report's texts, so each check asserted something no expected result named, which could then have been
  changed with no reason recorded. No check and no picture changes.
- **U2 and U3, method 3, step 4** (2026-11-24; the review before the gate, S19-27; design 13.1's rulings
  99 and 100). The step also waits until the graph has been read again for the hide
  (`WaitForGraphReloadAsync`), as step 9 does for the solo since `996b9fc`. Reason: a hide's reload runs
  outside the operations queue (phase 5's design 8.2), the step waited for the branch's rows and the
  graph's subjects but not for that reload's end, and the steps after it press rows of panels that
  refresh with it; step 9 had the same gap before CI's failure of 2026-11-22 showed it. No expected
  result changes, and part U's six pictures are the same files as before.
- **The Narrator walk-through, step 10** (2026-11-24; the review before the gate, screenreaders-4;
  design 13.1's ruling 100, D462 (3)). The step no longer expects a row named
  `Avalonia.Controls.DockPanel` for a moment as the folder opens: hearing that name is a finding.
  Reason: a toggled folder now keeps its row (`IUpdatableRow`, `2466216`, merged at `c0bedc6`), so its
  button's data never goes null under it and its peer keeps the row's name, "feature".
  `KeyboardPassTests.Toggles.cs`'
  `Enter_on_a_folder_of_the_left_panel_and_a_click_on_another_open_them_and_their_buttons_keep_the_focus_their_rows_and_their_names`
  holds that cause, for Enter and for a click, and failed before the fix (`5f47436`); the name itself
  is not reproduced headless, and what Narrator says is the gate's listen (D460; open point 93). No
  check and no picture changes.
- **The Narrator walk-through, step 14** (2026-11-24; the review before the gate, screenreaders-1;
  design 13.1's ruling 100, D463 (1)). The step listens for the start, `Fetching from all remotes…`,
  and the result, `Fetched from all remotes`, and notes whether the start is heard; it no longer asks
  whether git's progress steps are read and how many. Reason: the status bar's polite live region was
  told of every new text, git's stages and percentages up to ten times a second, which buries the
  result; `Controls/StatusText` now raises its Name change only when `IStatusBarOperation.SpokenText`
  changes (the start, ssh's notice, the result), while the text shown and its name keep the percentage.
  `StatusBarTests.The_operation_texts_live_region_speaks_the_start_and_the_result_not_the_progress`
  holds the count: two Name changes for twenty progress values. No check and no picture changes.
- **The Narrator walk-through, step 21, and open point 86** (2026-11-24; the review before the gate,
  screenreaders-3; design 13.1's ruling 100, D463 (3)). No "Checking…" is expected while the search
  runs, where it was (the window, if Narrator names it as the focus leaves the button, is noted); once
  the search ends, "Check again, button" with the focus given back, described by the title of the
  state the search ended on, here "VisualCommit needs Git" again (built in step 19's second round,
  `ff510ad`, merged at `950ca7d`). `OutcomeAtFocusTests` holds that focus event after a search by Check
  again that ends on another state, described by `Git 2.29.0 is too old`, and since step 19's third
  round `FirstRunFocusTests` holds one described by `VisualCommit needs Git`, after a search that ends
  on Missing, started there by the screen's "Use the Git on the PATH" (merged at `c9c3279`). Reason:
  "Checking…" is the text of a button that is disabled and without the focus while the search runs,
  and that text is no live region (ruling 99's "nothing else"), so it was never spoken; and the title,
  the live region that names the outcome, reaches only a reader that has already read the screen (in
  D455's cold case it does not), and here its text does not change at all, so the outcome is said where
  the focus lands, as a form's field is described by its error. No check and no picture changes.
- **The Narrator walk-through, step 21a, new** (2026-11-24; the review before the gate, screenreaders-3
  and its reader's speech-r1; design 13.1's ruling 100, D463 (3)). Choose refused (a program that is no
  git, `whoami.exe`), the focus back on "Choose git.exe…" and the refusal as its description (built in
  step 19's second round, `ff510ad`). Reason: since step 19's first round Choose gets the focus back
  after a refused file (`a76b4ce`), and D463 (3) describes it by the error line there; what a reader
  then says is the gate's listen (D460), and no step reached a refused Choose before. The notice's Try
  again, described by its status in the same way, gets no step: an unanswered try needs a process that
  holds the data folder's `instance.lock` and answers nothing, as part I's launch 5 does in its test
  process, and the walk-through stages none (the note after the walk-through's steps). No check and no
  picture changes.
- **Part I's conventions, the notice** (2026-11-24; the review before the gate, screenreaders-3; design
  13.1's rulings 100 and 101, D463 (3); `ff510ad`, merged at `950ca7d`). "Try again" gets the focus back
  after an unanswered try, described by the status (its `AutomationProperties.HelpText`, the view
  model's `StatusLine`, empty before an unanswered try), where the conventions said that it keeps the
  focus and named no help text of a button. Reason: its disabling while a try runs can take the focus,
  which the window gives back (`InstanceNoticeWindow`), and step 19's second round describes each button
  that gets the focus back after an outcome by that outcome; `OutcomeAtFocusTests` and
  `InstanceNoticeLiveRegionTests` hold it (the note after the Narrator walk-through's steps). No check
  and no picture changes.
- **The conventions' ink in a capture, and L6 a to c in the real window (launch 2)** (2026-11-24; the
  review before the gate, realwindow-4; design 13.1's rulings 99 and 100; `c80689d` and `902288e` on
  `wip/p8a-realwindow`). Every text read has its rectangle, and for L6 a to c a missing rectangle for
  `main`'s name is a problem, noted and asserted after the picture's comparison, where the conventions
  said that the comparison carries the colour and run.txt says so. Reason: the comparison matches
  colours within 48 a channel (D58), and L6's two accents, `#7C8CFF` idle and `#8B9AFF` hovered or
  selected, lie 15 apart at most, so a missing rectangle would have let a wrong accent pass.
  `Phase8aOrderTests.L6_without_a_rectangle_for_main_is_a_problem` runs the rule (`HeadInk`) with no
  window. No scripted check and no picture changes.
- **B1 (a) in the real window (launch 3)** (2026-11-24; the review before the gate, realwindow-1;
  design 13.1's rulings 99 and 100; `3e32b9b` on `wip/p8a-realwindow`). The executable's icon is asked
  at 64 pixels, `Icon.ExtractIcon(ExecutablePath, 0, 64)`, a frame the `.ico` holds at any scaling, and
  run.txt has the size asked and the size got, where `Icon.ExtractAssociatedIcon` was taken at its own
  size. Reason: that call gives the icon at `SM_CXICON` for the test host's DPI, 56 at 175 %, a size
  the `.ico` lacks, so the step would have failed there with a correct icon; reasoned, not measured,
  the laptop running at 200 %, where it gave 64 (design 12.10). Open points 48 and 54 say so. No
  scripted check and no picture changes.
- **B2's taskbar step in the real window (launch 3), the row B2, the checks by hand and open point 51**
  (2026-11-24; the review before the gate, realwindow-2 and its reader's realwindow-r1; design 13.1's
  rulings 99 and 100; `e3c0884` and `82922f5` on `wip/p8a-realwindow`). The pass notes every taskbar
  button named for VisualCommit that `TaskbarButtons` finds, with its taskbar and whether it lies on
  the display that holds the app's window (`DisplayBounds`); only those there count. Exactly one is
  captured; none found, and found but none there, are two "Not run" lines, each checked by hand; more
  than one there captures nothing and fails the launch at its end, saying to close or unpin the other
  VisualCommit; until then the first button found was captured, wherever it lay. Reason: a button
  does not say whose process it is, so another running or pinned VisualCommit's button could have
  been captured as this launch's; and Windows shows a window's button on every display's taskbar by
  default, so a count over every taskbar would fail with no other VisualCommit running (reasoned, not
  measured: the laptop has one display). No scripted check and no picture changes.
- **Earlier tests whose assertions step 19's fixes changed, and one earlier picture** (2026-11-24; the
  review before the gate; design 13.1's rulings 100 to 103, D462 to D465). Each keeps its point.
  `GraphReviewFixTests.Opening_a_folder_inserts_its_rows_without_resetting_the_list` holds one Add of
  the folder's 40 rows and the same folder object, open, where it held one Remove and 41 Adds: a
  toggled folder keeps its row (D462 (3), focus-r4); the list is still never reset.
  `FetchHoldTests.A_held_fetch_that_gives_up_leaves_a_marker_on_which_the_hold_fails` holds that
  `Dispose` releases without throwing, where it held that `Dispose` threw; `Release` and
  `WaitForHeldAsync` still throw (concurrency-lifetime-3, tests-ci-2; open point 94).
  `AskPassBrokerHelperTests.The_line_about_ssh_comes_once_per_session_at_its_first_ask_or_deny_scope`
  expects the line of the running system, `AskPassRequireLineWindows` on Windows, where it expected
  ruling 7's line everywhere (security-privacy-1; ruling 100 amends ruling 7).
  `GitProgramViewModelTests.Use_the_git_on_the_path_drops_the_choice_and_shows_the_git_in_use` expects,
  as the note after the dropped choice that is in use, since step 19's second round the lead's words,
  `Chosen here. VisualCommit looks for Git again at its next start.`
  (`GitSetupTexts.NextStartLooksAgainSuffix`; ruling 100), where it expected `Chosen here. VisualCommit
  uses it from its next start.` (firstrun-3) and, in step 19's first round, the builder's, `Chosen here.
  VisualCommit uses the Git on the PATH from its next start.`
  `SingleInstanceGuardTests.A_closing_holder_is_waited_for_and_the_waiter_takes_the_folder_and_serves`
  (design 4.5's test 4) expects `WaitToTake` to give `HeldResolution.Taken`, where it gave true
  (D464 (1)). 8a's own `KeyboardPassTests` facts of Ctrl+Tab from a stage row's own button and from its
  Stage are rewritten and renamed, as ruling 99 ordered (part U's "Changes to expected results"; D462
  (1)). Phase 1's picture `10b-second-tab` is from now on the form without the new tab's `New tab`
  tooltip, the file of waves 1 and 2's references (`d3b041a4…`): check 10 moves the pointer to the
  neutral point before `10b` and `10c` and asserts that no tooltip is open (`9998f68`, tests-ci-3), and
  phase 1's report records it in check 10's notes. The comparison with wave 3's references will show
  `10b-second-tab` changed once, as their file holds the tooltip (`9f967c94…`); its written expected
  result does not change. Step 19's second round (ruling 101; merged at `950ca7d` and `db7fbce`)
  changed these, each keeping its point.
  `BlameViewTests.A_click_in_the_gutter_moves_no_text_however_far_its_runs_first_line_lies`, the first
  round's own test, expects the caret on the first line of the picked run that is in view, the line
  drawn at the view's top (24 there), where it expected the run's first line, line 1; it now also holds
  that the next Down moves the caret one line with the text where it was, and that one Up from line 46
  picks the run above (`75e1e1c`). `GitProgramViewModelTests`' two tests of the dropped choice expect
  the lead's words, and the first round's, `…_says_what_the_next_start_uses_also_on_reopening`, is
  renamed `A_dropped_choice_that_is_the_git_in_use_says_that_the_next_start_looks_again_also_on_reopening`
  (`a8710bf`). `LinkFocusFrameTests`' `FrameReach` is (4, 4), where it was (4, 3), in
  `The_frame_moves_nothing_and_a_link_draws_outside_its_bounds_only_while_focused`,
  `A_pointer_on_the_frame_reaches_what_lies_under_it_not_the_link` and the ring of the cases of a click;
  and `LinkFrameTests`' seven earlier cases draw their made frame 4 px out above and below, where 3,
  their outcomes and messages as before (`cae6838`, `b2b880d`).
  `RadioFocusFrameTests.A_settings_radios_frame_takes_no_pointer_and_moves_nothing` asserts that the
  Theme options draw exactly their frame's box, whole, as every other option, with the section at its
  top (offset 0), where it let them draw inside the box, the section's scroller cutting off the frame's
  4 px above them (`17b4884`; the fix, `9a04ebb`, lets the scroller's clip reach 4 px higher while the
  section is at its top). And `Phase8aExpectationTests.F`'s lists of Choose's texts and of the settings
  row's texts hold the two new texts, `ChooseNoAnswer` and `NextStartLooksAgainSuffix` (`a8710bf`).
  Step 19's third round (ruling 102; merged at `c9c3279`) renamed the second round's own
  `OutcomeAtFocusTests.The_rows_Browse_is_described_by_its_status_and_gets_the_focus_back_with_the_refusal`
  to `The_rows_Browse_is_described_by_its_status_or_else_by_the_rows_path_and_note_when_the_focus_comes_to_it`:
  before any Browse it expects the row's path and note as Browse's help text, where it expected none.
  It now also holds the focus event of Tab onto Browse, described by that path and note; a second
  Browse that passes, described by `Checking…` while its file is probed and by the chosen file and its
  note as the focus comes back; and the path and note again after "Use the Git on the PATH"
  (`c405259`, `213dc49`; D463 (3) as amended). The round added facts of its own to
  `FirstRunFocusTests` and changed none of the earlier ones. Step 19's fourth round (ruling 103;
  merged at `161a801`) changed
  `KeyboardPassTests.A_keyboard_Stage_held_while_the_user_goes_to_another_tab_leaves_that_tabs_lists_alone`:
  once the stage has ended it expects the other tab's graph, framed (`GraphFramedFact`), where it
  expected the focus where the switch of tabs had left it, which was on nothing, Stage being disabled
  by its held run; its other assertion, that no row of the other tab's lists has the focus, stays
  (`14b4216`; D462 (4)).
- **A1, after step 9, and G3, after step 3: the pictures `a1b-about-link-focus` and
  `g3a-about-guide-link`** (2026-11-24; the review before the gate, S19-18; design 13.1's rulings 100
  and 101; `c12749c`, merged at `db7fbce`). Neither expected result changes: each asks for a whole frame
  on four sides outside the text and names no pixel. The two pictures change in the frame's rows alone:
  since `c12749c` the frame lies 4 px outside the link on every side, where it lay 4 left and right and
  3 above and below, so its lines move a row outward above and below, in `a1b` the rows 371, 373,
  374, 391, 392 and 394 of the columns 477 to 713 and in `g3a` the rows 405, 407, 408, 425, 426 and 428
  of the columns 477 to 605 (the link frame's account under "Wave 3's comparison with wave 2's
  references"). Reason: at display scalings of 1.5 and 1.75 the frame 3 px above and below lay on the
  text, its inner line on the text's first and last rows at 1.5 and touching them at 1.75 (S19-18;
  open point 95). No check changes; the two pictures change, and no other scripted picture shows a
  link's frame.
- **Part F's conventions, "Where things are read"** (2026-11-24; the review before the gate; design
  13.1's rulings 101 and 102, D463 (3)). The conventions name the help texts of three buttons, Choose by
  the error line, Check again by the title and the settings row's Browse by the row, its status while it
  has one, else its path and its note, where they named the buttons' names alone, and say that no check
  of part F reads them. Reason: step 19's second round described each button that gets the focus back
  after an outcome by that outcome, its help text (`ff510ad`, merged at `950ca7d`), and its third round
  described Browse by the row at all times (`afa6a5e`, merged at `c9c3279`). No check and no picture
  changes.
- **B2's taskbar step in the real window (launch 3): how the taskbars are found** (2026-11-24,
  `14789f7`; design 13.1's ruling 105): part B's text on B2 now says that the taskbars are the visible
  windows of their two classes in Windows' list of windows, each asked of UI Automation by its handle,
  where it said the buttons were looked for from UI Automation's desktop root. No expected result
  changes: the same buttons are found, and the same ones count. Reason: a search of the desktop's
  children through UI Automation asks every program on the desktop, and one that answers slowly holds
  it; launch 6's wait for the main window ran out on such a search in the part's first run on merged
  code ("§12, the real-window part", above), and the harness no longer makes one anywhere. With the
  hardening of the same evening (`640f728`; ruling 106) the step's text gains one run.txt line, written
  when a read through UI Automation failed in any of its looks, and the guard's run.txt words for a look
  made while the app's window is not in front say that the focus was not read; neither is an expected
  result.
- **Phase 4's pictures `c10l-merged`, `c11g-second-stop` and `c11j-rebased`: the focus frame around the
  graph** (2026-11-25; found by the comparison of step 19's whole default run with wave 3's references;
  design 13.1's ruling 107; D462 (4), ruling 102). Each now shows the keyboard focus frame around the
  commit list, the frame F6 gives it in phase 6's `k12a-f6-graph`, and nothing else differs (5,952,
  5,454 and 5,952 pixels, all on the frame). Reason: when the resolver closes, the app has given the
  banner's Continue the focus with the frame since phase 4 (`c10k-resolved`, `c11f-first-resolved`); the
  walk-through clicks that Continue, and a click on a button that shows the frame counts as a press by
  the keys (ruling 102); Continue's run disables it, and the window's rule for a press by the keys then
  gives the focus to the graph with the frame, where it was left on nothing before step 19's fourth
  round; a click on a row of the graph that has the focus leaves the frame. Phase 4's expected results
  for these steps say nothing of the focus and stand as written. The real-window pass's launch for C10
  clicks the same Continue and compares `c10l-merged` with this twin. Ruling 103 had said that no
  earlier picture but Esc's in a diff would change: it was wrong.
- **Part F's real-window launches 8 and 9: how the stand-in's path is drawn** (2026-11-27, the lead,
  at the gate; D472, design 13.1's ruling 115). In the real window's `f5a-too-old` and
  `f6a-config-fault` the stand-in's path, which holds a space (`…\Visual Git\…`), is drawn as three
  lines that break only after a separator: `D:\Projects\Personal\Visual Git\tests\`,
  `VisualCommit.RealWindowTests\bin\Release\net10.0-windows\` and `visualcommit-git-stand-in.exe`.
  Part F's text of the two launches says only that the path shown may differ from the twin's and
  that the capture stays under 3 % (ruling 47); it now also means D472's rule, by which
  `GitSetupPath` holds one path (`PathTextBlock.IsOnePath`) and a line of it ends only after `\` or
  `/`. Reason: the first counted round's captures, on `e4b323c`, showed the path broken at its space
  and after the hyphen of `net10.0-windows`, the break D227 was made to prevent, and the inspection
  did not pass them ("Run", "Found by the gate"). The scripted twins' paths are short and on one
  line, so their pictures are unchanged: parts F and G of the walk-through, run in the fix's
  worktree, wrote 23 pictures that are the same files as that round's, and so did the default run of
  2026-11-27.
- **Part U's Narrator walk-through by hand: the start** (2026-11-27, the lead, at the gate; open
  point 85). The walk-through starts from two `.cmd` files of the lead's outside the repository, in
  `D:/Projects/Personal/phase8-work/gate/hand/narrator/`: `narrator-walk.cmd` for steps 1 to 20's
  close and `narrator-walk-no-git.cmd` for step 20's second start, in place of "the PowerShell line"
  that part U's text names. Beyond CLAUDE.md's isolating variables and `VISUALCOMMIT_TIME_ZONE=UTC`,
  both set `VISUALCOMMIT_AUTO_FETCH_MINUTES=0` and clear the six `VISUALCOMMIT_LIVE_*` variables;
  the first clears `VISUALCOMMIT_GIT_STAND_IN`, and the second sets it to `none`, as step 20 says.
  The stopped merge is a byte copy of `Scenarios.ConflictsStoppedAsync(ConflictsStop.Merge)` without
  the `u-untracked.txt` that launch 13 writes into its work tree. Reason: a `.cmd` file starts with
  a double-click and needs no shell, as design 4.6 has it for the second start by hand; every test
  process has the background fetch off (`GitIsolation`), so that step 14's own fetch never waits
  behind one; the live command's tokens must not reach the app or its git, as the harness removes
  them from every test process; and `u-untracked.txt` is launch 13's own addition, which no step of
  the walk-through names. No word expected at a step changes.
- **Part U's opening paragraph and its conventions "Code", "What stands for a screen reader", "What
  is read where" and "Time"** (2026-11-30, after the owner's first Narrator listen of 2026-11-29;
  D474, design 13.1's ruling 117, design 15). Part U now covers the focus route of the row and the
  announcements (U4), and its conventions say what stands for each headless: a recorder of the
  window's focus events (`RecordFocusEvents()`) for UI Automation's focus event, and a recorder put
  in as the window's backend (`RecordingSpeech`, method 4) for the notifications, with which the
  announced elements' live setting is Off. Ruling 35 as D474 and D481 change it: while the graph has
  rows and the focus is in it, the focus rests on the exposed row's list item, the selected row or,
  with none selected, the entry row, the row the first Down selects, not selected; UI Automation's
  focused element is then `GraphSelectedRow`, where these conventions had it never the row; and
  `GraphFocusNow()`'s `Graph` means a graph with no row at all. Reason: on 2026-11-29 the owner
  heard no row of the graph with Narrator; Avalonia 12.1.3's Windows bridge passes a peer's events
  on only through a node that a client made, Narrator made none below the focused list, so the row's
  live region raised nothing, and the scripted and real-window checks passed because they read the
  row first; and with no row selected the focused graph had no item, of which Narrator said "No item
  in view" (D481). No picture changes.
- **U1, method 1, steps 2 to 8, and method 2, steps 1 to 3** (2026-11-30; D474 (1), design 15.1.2,
  15.2.12). Each move with the focus in the graph is one focus event onto the row's list item, the
  two cursors by turns, with no Name change of either cursor, where each was one Name change of one
  row peer for the graph's life; `GraphFocusNow()` `Row` where `GraphRows` had the focus; step 8's
  click on `alpha` one Name change of the active cursor's list item, its old value `Working
  changes`, the words the cursor was keyed with (D480), where the first change's old
  value was open point 77; method 2 records the focus events before its click, which gives one
  focus event onto its row (D479). Neither method has a recorder of announcements: the
  live setting stays Polite, as on macOS and Linux, and U4 holds the announcement. Reason: the
  owner's listen (above); a focus change onto another element is what a screen reader speaks
  without having read the tree, and a list box moves its focus from item to item so. `u1a`, `u1b`
  and `u1c` are the same files: the frame of a focused cursor is drawn round the graph, and `u1a`'s
  two frames, before and after the recorders, are still the same bytes. The Checks table's results
  for U1 read "Before D474: Pass", of the check before this change, on `750eb33`, until the last
  round gave the check its own (2027-01-01).
- **U4, new, and method 4, new** (2026-11-30; D474 (2), D476, D482; design 15.1.3 to 15.1.5, 15.4).
  What takes no focus is announced on Windows: the palette's highlighted entry as it opens and as it
  moves, its typed word's entry and "No matches", the row moved by the search and by a branch's
  click, the status bar's start and result, each with its activity and processing, held with a
  recorder; in the real window by the cold listener; a disabled entry's reason, which no step of U4
  meets, by `PaletteSpeechTests`. The methods table gains method 4. Reason: these texts took no
  focus and were polite live regions, which a cold Narrator never hears (the cold listener's base
  run of 2026-11-29: the fetch's start and result and the search's row unheard); the palette's
  highlight had no route at all; a reader who opens the palette and presses Enter runs the
  highlighted entry and must have heard it, and silence after a letter cannot be told from a slow
  reader (D482). No picture.
- **The real window (part U), launch 13's row** (2026-11-30; D474 (1), D481, design 15.4). The click
  is one focus event onto the row, none with the entry row's words before it (nothing is selected
  before the click), and after each move one focus event onto `GraphSelectedRow` within
  5 s, by turns, UI Automation's focused element the row, `GraphRows` with one child, and no live
  region, where it waited for a LiveRegionChanged and asserted the focus on `GraphRows`, never the
  row (ruling 35); the click is made with the window in front; and after the resolver's close by its
  button, one focus event onto the row `Working changes, 1 conflict`, where the launch asserted only
  that the resolver closed. Reason: the owner's listen; the old launch read the graph's first child
  before it listened, which made the node Narrator never made; a click that activates the window
  gives two focus events by Windows' order; the walk-through's step 19 had no real-window check. No
  capture.
- **The real window (part U), the cold listener, new in every pass** (2026-11-30; D474 (3), D477;
  design 15.4). `Phase8aColdListener` runs in every real-window pass, its opt-in removed, with nine
  facts, each requiring one channel on Windows, a notification with no focus event of the app's
  after it, each but `Fallback_live_regions` ending with a control that finds the element's live
  setting Off, and `Cold_rows` with the walk-through's steps 1, 9 and 12 and the rows' hints,
  `Cold_palette` with the palette's opening and `No matches` (D482), and `Fallback_live_regions` by
  the one-channel rule's mode without the backend. `Cold_rows`' step 2 and `Cold_tab_switch`'s
  switches between the two tabs' entry rows and to a tab with no row selected each require one
  focus event onto the graph's entry row, `Working changes`, not selected, and none onto
  `GraphRows`, where the graph itself took the focus there (D481); `Cold_tab_switch` waits for its
  second tab's history before its first key, since a switch to a tab with no row yet gives two
  focus events by design (design 15.4.4). Reason: a gate check that skips unless a variable is set
  can pass a gate unrun, and only a client that reads nothing below what it is handed meets the app
  as the owner's Narrator did; a focus speech after a notification is what cuts it; the
  walk-through's steps that the route serves are repeated cold where a fact can stage them (design
  15.4.11 names the rest); a list focused with no item is what Narrator called "No item in view". No
  capture.
- **The Checks table: U1's row, and U4's new row** (2026-11-30; D474). U1's row names the focus
  route and kept its results of `750eb33` until the last round, with a note that they were of the
  check before D474; U4's row is new. Reason: as above.
- **The Narrator walk-through: its start, and how each step is heard** (2026-11-30; D474, design
  15.6). The speech recap is open and pasted after steps 8, 15 and 21a, the owner coming back to the
  app by Alt+Tab or its title bar, never by a click inside the window; the start clears
  `VISUALCOMMIT_SPEECH`; each step says by which mechanism its words come (the focus or a
  notification), which words of Narrator's own are allowed ("window", a control's type, "selected",
  a word for not selected, a list's, a group's or a dialog's name as context, a list's count of
  items, a key, "Scan off", a position), and, most steps, what must not be heard; a row or a text
  heard twice for one key is written down at any step. Steps 1, 13 and 17 change so: step 1 expects
  the focused control, "repo-ops, button", after the window's title and names what is not to be
  heard, where it expected the title alone; step 13's "Ctrl+J" is Narrator's own reading, allowed,
  where it was part of the words expected; step 17 hears each Down by the focus, lets Narrator+W
  read the graph's row, and closes the settings screen by Esc, the focus back on the search box,
  "Search, edit", where the step ended in the settings. Reason: the owner's first listen was
  recorded from memory, and its words beside the expected ones ("Repo ops button", "Scan off", "No
  item in view") showed which of Narrator's own words a step must allow for; a click inside the
  window on the return from the speech recap would place the focus or select a row before the next
  step; the start files set no `VISUALCOMMIT_SPEECH`, so the notifications would depend on the
  owner's environment (design 15.6); step 18 begins with the switch from the search box that step 17
  leaves open.
- **The Narrator walk-through, step 2** (2026-11-30; D474, D481, design 15.7.2 item 28). After the
  second F6 the entry row's words, "Working changes", are expected by the focus, not selected, with
  "Commit graph, list" and a count of items, "1 item", possibly before them as context and a word
  for not selected possibly after them, where the list's name, "Commit graph", and "list" were
  expected; not to be heard: "No item in view", and "selected" after the entry row. The step says
  that on 2026-11-29 Narrator said "No item in view" there, which recorded the step as failed.
  Reason: the owner's listen; with no row selected the graph had the focus and no item in UI
  Automation, and a reader told "No item in view" of a list of nine rows is told it is empty; since
  D481 the graph with rows and none selected exposes the row the first Down selects, not selected,
  and gives it the focus, as a native list focuses its first item.
- **The Narrator walk-through, steps 3 to 8** (2026-11-30; D474 (1), D481). Each row is heard by the
  focus, with "selected" allowed after it, where it was heard through the row's live region; the
  first Down, which selects the entry row step 2 stood on, gives "Working changes" again, now
  selected, where it gave the row for the first time; step 4 and step 6 add Narrator+0, which reads
  the row's help text (`Commit 88d6b91`; `Commit dff8fbf, 3 commits selected`). Reason: the owner's
  listen; the row's help text is reached only through the focused row; the first Down selects the
  entry row and moves the focus to the graph's other row cursor.
- **The Narrator walk-through, step 9** (2026-11-30; D474 (1)). After Esc the row, "Working
  changes", is heard as the focus comes back to it, where "back on the graph" was. Reason: the menu
  gives the focus back to the graph, which gives it to its row.
- **The Narrator walk-through, step 10** (2026-11-30; D474 (2)). The commit's row is heard by a
  notification after or beside the branch row's own words, where it came through the live region.
  Reason: the owner's listen; the left panel's row keeps the focus.
- **The Narrator walk-through, step 11** (2026-11-30; D474 (1)). The first F6 gives the row itself
  the focus, heard once with "Commit graph, list" possibly as context, where the graph took it and
  the row might come twice (9.9 item 2). Reason: the graph gives its focus to its row while one is
  exposed.
- **The Narrator walk-through, step 12** (2026-11-30; D474 (2)). "Working changes" is expected by a
  notification beside "Summary, edit". Reason: Ctrl+Shift+M selects the working-changes row while
  the focus is outside the graph, and such a change is announced.
- **The Narrator walk-through, step 14** (2026-11-30; D474 (2), D463 (1), D476). The
  result comes by a notification, once, and the start before it, once, unless the result replaced
  it before Narrator said it, where both came through the status text's live region; neither is
  heard twice. Reason: the cold listener's base run heard neither through the live region, and a
  newer text of the status bar takes the place of an unsaid one, the result naming what ran.
- **The Narrator walk-through, step 15** (2026-11-30; D474 (2)). The match's row comes by a
  notification and ", matches the search" is not expected, where the row's name and that hint were.
  Reason: a notification carries the row's words, and the hint is a help text, read only on the
  focused row.
- **The Narrator walk-through, step 16** (2026-11-30; D474 (2), D476, D482). The command highlighted
  as the palette opens is heard by a notification after the box's focus speech, before which
  Narrator may read the palette's name, "Command palette", as context; Down twice and Up on
  the empty list each give the highlighted entry by a notification, its label and its key; "fet"
  gives its highlighted entry once after the typing has paused, and "zz" "No matches" once after the
  pause; its Esc gives the focus back to the search box, "Search, edit"; where the step typed "fet"
  and expected "the entries whose words hold 'fet'". Reason: the palette's highlight takes no focus
  and had no route; a reader who opens the palette and presses Enter runs the highlighted entry and
  must have heard it, and silence after a letter cannot be told from a slow reader (D482); "fet"
  lists two entries, Fetch all remotes and Fetch origin, so the moves are made on the empty list,
  whose order is the commands' own; an entry asked for between the typed letters could be cut by the
  next letter's echo, so it waits for a pause (design 15.1.4, P2); step 14 ran Fetch all remotes by
  its key, which is no run of the palette's (`MainWindowViewModel.Commands.cs`, the palette's runs),
  so the list starts with it by the commands' own order; the palette is a dialog named by its title
  (`CommandPaletteView.axaml:8-9`), which Narrator may read as context; the search bar, open since
  step 15, has the focus before the palette and gets it back.
- **The Narrator walk-through, step 18** (2026-11-30; D474, D476, D481). The step names its
  switch, Ctrl+Tab from the search box that steps 15 to 17 leave open, and expects at it the merge's
  entry row by the focus, "Working changes, 1 conflict", not selected, as at step 2, with "Commit
  graph, list" and a count of items possibly before it, no status text and no notification; then
  Down, the same words, selected, and the stage panel from which the conflicted file is opened;
  where at the switch what step 2 heard was expected, and no row and no status text. Reason: the
  search bar is the ops tab's and hides with the focus at the switch, so the focus goes to the
  merge's graph area (design 15.2.5, `FocusAfterSwitch`), which gives it to its row since D474, the
  entry row while none is selected (D481); a start or a result that ended while its tab was not
  shown is said at the switch to it (design 15.3.3), and the merge's tab ran none; the stage panel
  shows once the working-changes row is selected.
- **The Narrator walk-through, step 19** (2026-11-30; D474 (1), D481; ruling 35 as D474 and D481
  change it). The step now closes the resolver by its button, `Close the resolver`, and the focus
  given back to the graph area lands on the row, heard by the focus, "Working changes, 1 conflict",
  where the step began with Narrator+Tab on the graph; Narrator+Tab reads the row, "Working
  changes, 1 conflict", where it read "Commit graph, list" because the focus was the graph and never
  the row. Reason: the focus is on a row while the graph has rows; the walk-through had no step for
  the return from the resolver, which launch 13 now holds (design 15.4.6).
- **The Narrator walk-through, step 20** (2026-11-30; D474 (2)). The title and the body are expected
  by notifications at start, once the window is in front and after the window's own words, each
  once for the two tabs, where they were expected without a route (the screen takes no focus, and
  its title's live region does not change at start). Reason: the first thing a new user meets must
  be heard (D450's reason), and nothing spoke it; a text held for the front is said after the window
  has given the focus back, so that the window's focus speech does not cut it (design 15.1.3).
- **The Narrator walk-through, step 21** (2026-11-30; D474 (2), D476). No title is
  expected after a search that ends on the same state; the focus back on "Check again" is heard by
  the focus, its help text the title on Narrator+0; the screen's name may come before "Check again,
  button" as Narrator's context. Reason: the title is announced when a search changes the state;
  here it does not; the screen is a group named by its title, which Narrator may read as context
  when Tab enters it.
- **The Narrator walk-through, step 21a** (2026-11-30; D474 (2)). The refusal is expected by a
  notification once the Open dialog has closed, after the focus back on "Choose git.exe…", with
  "Checking…" allowed before the button and "VisualCommit, window" allowed as the dialog closes,
  where it came only as Choose's help text. Reason: the error line takes no focus, and its live
  region was never reached; the focus comes back at the run's end and the refusal is said in its
  turn after it (design 15.3.3), so that the button's focus speech does not cut it.
- **The Narrator walk-through, its opening** (2026-11-30; D474, design 15.6). Two more of Narrator's
  own readings are allowed for: the list read as context with its selected item as the focus enters
  the list onto its row, noted and judged against the cold listener's one focus event there; and the
  window and its focused element read again on the return from the speech recap. Reason: neither
  comes from the app, and the owner would otherwise write either down as a deviation.
- **The Narrator walk-through: the note on the single-instance notice, and the note on silence**
  (2026-11-30; D474). The notice's status is announced on Windows, held by
  `InstanceNoticeSpeechTests` and the cold listener's `Cold_notice_status`, and a new paragraph says
  that a second unanswered try announces nothing and is heard by Try again's focus (a limit, D476);
  silence where a row or a notification is expected is the finding that would reopen D474, told
  apart by the cold listener's run.txt, the app's `speech:` log lines and the speech recap, where
  silence on a row meant that the live region did not reach Narrator (9.9 item 1); step 2 is among
  the steps whose row is heard by the focus, and "No item in view" there is a finding (D481), where
  no row after step 2's "Commit graph, list" was an expected silence; step 18, whose switch now
  lands the focus on the merge's entry row, is among them too. The paragraph on the short
  listen before the gate goes: it was held on 2026-11-29 and is recorded under "Checks by hand".
  Reason: D474 replaced the live region as the route; D481 gives the graph with rows an item at
  step 2.
- **Texts these checks rely on (part U)** (2026-11-30; D474 (2)). The announcements' activity ids
  and processing, the palette's spoken words (the label, then `, ` and its key, then `, ` and a
  disabled entry's reason), its `No matches` and the empty palette's first three entries. Reason:
  method 4, launch 13 and the cold listener read them (D474 (2), D482), where part U relied on no
  announced text; no word is new.
- **Checks by hand, the Narrator row** (2026-11-30; D474, D481). The row records the second listen
  on the fix, with the speech recap's text, beside the first listen's record, which stays as it was
  written, where the row held that record and a place for the owner's results after the fix; it says
  that step 2 of the first listen is mended by the build, which exposes there the row the first Down
  selects, not selected, and that the lead's Narrator pass checks five unknowns, the fifth what
  Narrator says of that row. Reason: the owner failed step 2 and asked for the issues to be fixed.
- **Part U's opening, and its conventions "Code" and "What stands for a screen reader"**
  (2026-12-01; D485 to D488). The opening names the two repairs of the route since D474 and the
  cold listener's twelve launches, where it named nine; "Code" names `ResolverFocusReturnTests`,
  `AutomationRouteTests`, `ClientModel.cs`, `RuledSpeechBackendTests`' 62 facts,
  `ColdListenerRuleTests` and `RealApp.Front.cs`; the recorder's paragraph names the Windows
  backend's rules it does not apply as they are now, where it named "no client", a rule D486
  removed. Reason: the code as built and merged (`594956e`, `47a9ed6`, `933d800`). No expected
  result changes.
- **U4, method 4: the typed letters, and the method's end** (2026-12-01; design 13.1's ruling 121).
  Step 2 types `fet` and `zz` one letter at a time, each in a dispatcher turn of its own, noting
  when each letter's send began, and "no request between the typed letters" is judged by a bound: a
  request sooner than the typing pause less 20 ms after the start of the send of the letter that
  left the text the box held at it fails; one no sooner is the step's one request, come early and
  rightly, and is written to the test's output; where the report gave no rule. After step 5 the
  method's requests are exactly the table's thirteen, in order. Reason: Avalonia's headless
  dispatcher runs a due timer after every job it runs, so a letter whose handling took the 300 ms
  pause let the pause run out between two sends and the palette rightly spoke there: the method and
  `PaletteSpeechTests` failed on a slow machine while the app was right (proof's review, ruling
  121). The words, activities and processings expected are unchanged, and nothing under `src/`
  changed.
- **The real window (part U): launch 13 and the cold listener** (2026-12-01; D485 to D488; design
  15.4.6, 15.8.6, 15.9.4, 15.10.6). Launch 13 listens to the resolver's close for the whole 5 s and
  requires one channel and UI Automation's focused element after it to be the row, where it waited
  for one focus event within 5 s; its runs since the counted round of 2026-11-27 are recorded. The
  cold listener has twelve facts, where it had nine: `Cold_first_run_unconsulted`,
  `Cold_first_run_behind` and `Cold_first_run_registering` are new; `Cold_first_run` brings the
  window in front as soon as it exists, reads from the app's speech lines how each start text ended,
  and no longer asks that the start's own focus events come before the texts (the records of
  2026-11-30 show none at a start, design 15.8.6); four facts have no control of their own; the
  table gains an Outcome column; and the runs since the base run are recorded under it, where a mark
  for the lead waited for the first run on the fix. Reason: the code as built
  (`Phase8aColdListener.cs`, `Phase8aRealWindowPass.U.cs`, `RealApp.Front.cs`); D486 and D488 change
  how the start texts are said and D487 when held texts are released, and the race and a start
  behind are met only where a fact stages them.
- **The Narrator walk-through: its start, steps 8, 15, 19, 20 and 21a, and the note on silence**
  (2026-12-01; D485 to D488; design 15.8.6, 15.10.7). Narrator is turned on before the app is
  started, where the order was not given; the speech recap is asked for where the owner can paste
  it and is not needed for the answer, and the lead reads the app's own speech lines of the listen
  afterwards; step 19 says that the return's focus event was lost until D485, its words unchanged;
  step 20 expects the title and the body once each also when Narrator's connection is still being
  made as the window shows, and, when the window opens behind another, after the owner's click on
  its title bar, where it expected them once the window was in front and named no start behind;
  step 21a gives the refusal's first line as whoami printed it on the laptop; the note on silence
  names the speech lines at step 20. Reason: before D486 and D488 the start texts were lost at a
  start that met the client's connection, and before D487 they were never released for a window
  started behind; a reader running before the app is the usual case and the one the rule was
  measured for (15.8.8, limit 1); and the answer the listen needs is a word per step, with the
  words heard where they differ (the lead, 2026-12-01). The words expected at every other step are
  unchanged.
- **Checks by hand: its opening, the Narrator row and the step table** (2026-12-01). The opening
  says that the first listen failed and that the owner's checks are made on the fix's build before
  the gate's next round; the Narrator row's result records the owner's answers of 2026-11-29 as
  given, DIFFERENT for steps 1 to 6 (the owner's message in the chat that evening was the summary
  the lead's page makes: steps 1 to 6 each "DIFFERENT" with the words heard, steps 7 to 21a "no
  answer"), where it read "Fail at steps 2 to 6" (step 1's words were Narrator's own round the
  title, which the step expects since 2026-11-30); its notes name the build listened to by a mark
  for the lead in place of the Gate commit, the speech recap as asked where the owner can, and the
  app's speech lines; and the table under "The Narrator walk-through, step by step" gives each
  step's words now, why, the first expectation with the owner's answer, and what the machine has
  shown. The first listen's record is unchanged. Reason: the owner asked to be told what to do and
  what to hear ("Fix the issues and get back to me and I will test and answer again"), and the
  listen comes before the gate's next round (status.md's "Next step").
- **"Run", "Checks", "What proves each Delivers item" and "Found by the gate"** (2026-12-01). "Run"
  says that the counted round of 2026-11-27 stands for `750eb33` alone and that the gate runs again
  on the final commit; U1's, U3's and U4's rows note what has run since, none of it the gate's
  result, and U4's check names the start texts' repairs; the R7 row names the route, U4, the cold
  listener, what is proven by what and what waits; "Found by the gate" records what the first check
  by hand and the work on its fix found, and, among what no commit fixes, two pictures with two
  states and an agent's leftover search. Reason: the fix changed the app after that round (D474 to
  D488).
- **The runs of 2026-12-03: part U's real window, U1, U3 and U4, the step table and the R7 row**
  (2026-12-03). The cold listener's class whole, its twelve facts, and phase 8a's real-window part
  whole, both on `99a6eb3`, whose code is `933d800`'s, are recorded beside the runs of 2026-12-01,
  where the report said that neither had run on the merged code; the list of what had not run keeps
  design 15.8.6's and 15.10.6's repeated runs of the first-run facts alone; the step table's
  machine column names its runs as those before 2026-12-03, and its opening says what ran that
  day; the R7 row gives CI's run of `99a6eb3`, 46691169781, success in all six jobs, where a mark
  for the lead stood. Reason: the lead ran both on 2026-12-03, the owner told, after this report's
  entries of 2026-12-01 were written (status.md's "Next step"; the records in
  `…/gate/narrator/start/merge/`, `cold-whole-01` and `phase8a-part-01`, each a `.log` and a
  `.run.txt`). No expected result changes.

- **The Narrator walk-through, step 21, and the cold listener's Check again** (2026-12-06; D489;
  design 15.12). After Enter on "Check again" the screen's title is expected by a notification, once
  for each Enter, where "Check again, button" was expected again by the focus with the title on
  Narrator+0; Narrator+0 is pressed before Enter, noted and not required. `Cold_first_run`'s "Enter
  on Check again" requires the title's notification (`VisualCommit.GitSetup`, MostRecent) after the
  focus event onto the button, where it required no notification of that activity, and
  `GitSetupSpeechTests`' fact 2 holds the title asked again where it held nothing. Reason: the
  owner's second listen (2026-12-06, on `c7a4509`): twelve presses of Enter, each a search by the
  app's log, and nothing heard. Narrator says nothing at a focus event onto the element it is on,
  and it gave no description on Narrator+0; a press must have an audible answer.
- **The single-instance notice: a second unanswered try** (2026-12-06; D489). Every unanswered try
  announces the status, where the second announced nothing: `Cold_notice_status`' control, its
  second Enter, requires the status's notification once more and no (L), where it required no event,
  and `InstanceNoticeSpeechTests`' fact 1 holds two requests where it held one. Reason: the second
  try rested on the focus event that step 21 showed Narrator does not speak; the owner has not heard
  the notice (the walk stages none).
- **The Narrator walk-through, step 21a** (2026-12-06). Narrator+0 on "Choose git.exe…" after the
  refusal is added, noted and not required. Reason: it tells whether Narrator gives a button's
  description at all, which step 21's second finding left open (design 15.12.5).
- **The Narrator walk-through, step 5** (2026-12-06; design 13.1's ruling 128). Nothing expected
  changes; the owner's page says "silence, nothing moves" for PageDown where it said "nothing new
  (the last row stays)". Reason: the owner marked the step DIFFERENT with the step's own words.
- **Checks by hand: the second listen recorded** (2026-12-06). The step table's last column holds
  the owner's answers of 2026-12-06 on `c7a4509`, with what the app's log of the listen shows at
  steps 20, 21 and 21a; the second start, phase 6's System step and the icon's look are answered as
  expected; the Narrator row names the build, the date and what was not given. Steps 17 and 20 keep
  a mark for the speech recaps the owner kept, and steps 21 and 21a one for the third listen.
  Reason: the owner's message of 2026-12-06.
- **The Narrator walk-through, steps 20, 21 and 21a; U4 and U2; the cold listener's first-run
  facts** (2026-12-06; D490; design 15.13, 13.1's ruling 130). Written before the code. Step 20
  expects the screen's words by the focus and no announcement: after "VisualCommit, window", the
  screen's message as a group's name, "VisualCommit needs Git. VisualCommit works through the Git
  installed on this computer, and it found none: not on the PATH, nor in Git for Windows' usual
  install folders." with "group", then the focused first button, "Install with winget…, button";
  where the focused control was expected to be the tab's button and the title and the body were
  expected by two notifications. The step is taken twice, in front by itself and started behind
  another window and brought to the front by the taskbar's button, the way Narrator was heard at in
  the third listen (a click on the title bar noted as such), and a control follows either start:
  Shift+Tab, then Tab, and the group's words again before the button. Noted and no finding: "Scan
  off"; the window's first element read before the group ("New tab, button"), as long as the group
  and the button follow; the words heard while the window is still behind. Not to be heard: the
  message twice, "custom", "New tab, button" as the last words, a notification of the title or the
  body. Step 21 starts on the first button: three Tabs to "Check again", none with the group's words
  again; "Check again"'s description, the title, no longer repeats the group's name and may now be
  spoken, noted either way; Enter as since D489. Step 21a may hear the window and the group's
  message again as Windows' Open dialog closes; its Narrator+0 on the button is written down this
  time. U4's real-window part loses "the first-run screen's title and body at start, each heard
  once, also when they meet a client still connecting and when the window started behind another"
  and holds that a start announces nothing of the screen while its focus carries it. The cold
  listener has eleven facts where it had twelve: `Cold_first_run` requires at a start no
  notification, at most one focus event of the app's, onto the screen's first button, UI
  Automation's focused element that button in a Group named by the screen's message, and the log's
  `Start focus:` line, where it required one notification of the title and one of the body; it
  requires three Tabs to "Check again" where it allowed twelve; and its row's "Check again: no
  `Checking…`, no title" was stale since D489 (the title's notification after the focus event is
  required). `Cold_first_run_behind` and `Cold_first_run_registering` hold the same focus for a
  start kept behind and for a client that registers during the start; `Cold_first_run_unconsulted`
  goes with its subject. U2's sweep and `GitSetupShellTests` hold the screen's name as its message
  and its help text empty, where the name was the title and the help text the body. Step 21's text
  said "the screen is a group named by its title" while the screen was a Custom container, which
  Narrator read as "custom"; it is a Group now. Part F's and part G's pictures and F6 loops are
  expected unchanged: the focus comes without the keyboard's frame, and the loops take two presses
  from the first button. The texts of steps 20 to 21a, the step table (with two new rows, 20a and
  20b), U4's and R7's rows, the cold table, part F's conventions, F1 and launch 7 were brought up to
  this entry on 2026-12-06 with the docs as built (design 15.13.7, item 6). Reason: the owner's
  second and third listens and the probe starts. Narrator spoke the start texts at no start, and it
  takes no notification of a window that has just come to the front for seconds that nothing the app
  sees can time (4.3 s and about 5.8 s measured); at a start nothing had the keyboard focus; when
  the focus entered the screen Narrator said the container's name. So the words go by the focus, the
  route design 15.8.10's 10.9 (b) kept as the fallback, and the rules that said a start text again
  until delivered (D486, D488) are retired.
- **The Narrator walk-through, step 20b; the cold listener's first-run facts** (2026-12-06; D492;
  design 15.14, 13.1's rulings 134 and 135). Written before the code. Step 20b, a start behind
  another window, expects nothing of VisualCommit while its window is behind, however long it stays
  there, and the step's words (the window, the group's message with "group", the first button) by
  the focus, once, as the window comes to the front; where since D490 it noted the same words heard
  while the window was still behind as no finding, and expected the reader to find the focus by its
  own reading at the front. A finding now: any word of the app's window, its message or its button
  while the other window is in front. Step 20, a start in front, is unchanged.
  `Cold_first_run_behind` clicks its title bar once the app's log holds the wait's line (`Start
  focus front: the window is not in front; the start focus waits for its front.`), where it waited
  for the start focus line; before the click it requires no focus event of the app's, where it noted
  one, no `Start focus:` line, where it required one, and exactly one wait's line; after the click
  it requires exactly one focus event of the app's, onto the screen's first button, where it allowed
  none or one, with the front line at or after the click and the look's line after it.
  `Cold_first_run` and `Cold_first_run_registering` also require the log's front lines before the
  look's line, in one of two forms: the window found in front at the look, or a wait ended before
  the look. Reason: the owner's fourth listen (2026-12-06, on the Release build of `140d794`).
  Narrator read out the window, the message and the button at once while the app's window was behind
  Explorer's, where the keyboard was, and the owner marked the step DIFFERENT; so Narrator speaks a
  focus event of a window that is not in front, which design 15.13.6 had left open as (5) and D490's
  S2 raised there. The probe start that gives the focus only once the window is the foreground
  window was marked as expected in the same sitting, and the cold listener had measured it (one
  focus event of the app's 104 ms after the click, none before). The words of the step do not
  change; when they may come does. As built (2026-12-07; design 13.1's rulings 135 and 136): the
  second form at a start in front may repeat, its count noted, when the window was behind again at
  an activation after its front (ruling 135 (1)); the check's click before the first key is noted
  against the front lines and not judged, the start's own click alone held against them (ruling 136
  (1)); and before the click of the start kept behind an event whose sender's process could not be
  read and that carries one of the screen's main buttons' ids, the screen's or the speech window's
  id or `VisualCommit.GitSetup`'s activity is a problem (ruling 136 (2)). Part U's opening and its
  conventions' counts, the walk-through's texts of steps 20 to 21a and its paragraph on the app's
  log, the cold listener's paragraph and the cold table's three first-run rows, the step table, the
  Narrator row, U4's, R7's and F1's rows, part F's conventions and launch 7 were brought up to this
  entry on 2026-12-07 with the docs as built (design 15.14.7, item 6).

- **The gate's last round** (2027-01-01; design 13.1's rulings 139 to 144). "Run" gives its account
  and says that it stands as the gate. "Checks" has its results where it had those of 2026-11-27:
  U1's, U2's and F1's without "Before D474" and "Before D490", U4's for the first time, and the
  figures of the real window in I2's, B2's and A1's notes. Launch 13's runs, the cold listener's
  table and its runs, the Narrator row, the step table's opening and the row on the accessible names
  hold the round's verdicts where marks for the lead stood; "Live command" has a fourth run; the
  guide's site's row, "Found by the gate", "Could not run" and "Other platforms" have the round's
  part. Reason: the gate ran again on the last change of the code (D492). No expected result
  changes. The three rounds have the names of the key in "Run" since the cold-read check (ruling
  145).

### Wave 1's comparison with phase 7b's references (2026-11-20)

The whole default run on wave 1's final code (`bba59c7`; 7,993 tests, none failed) against phase 7b's
gate (`D:/Projects/Personal/phase7b-work/gate/round-3dc0887/visual/`), with the scan's `expected.json`
as the expected regions (D419). `scripts/scan-contrast.py` on the references wrote the eight lists,
each equal to the committed one. Of the 1,150 earlier scripted pictures, 1,141 changed and 9 are the
same file; none changed size. 1,083 changed only inside their expected regions. The other 58 (54
changed also outside their regions, 4 changed that the scan lists under none) were looked at one by
one by six inspectors, each reading both pictures' pixels:

- **42 differ from run to run by nature**, and wave 1 changed nothing they show: a temporary folder's
  random name in a path, in git's output or in a tooltip (15: phase 1's `11a`, `13b`, `14a`, `14b`;
  phase 3's `16j`, `30g`; phase 5's `u21v`; phase 6's `k10e`, `l30c` dark and light, `l32a`, `l32b`
  dark and light, `w1e`, `w3a`); a caret that blinked (12: `21a`; `f10b`, `f10c`, `f10e`, `f10f`,
  `f11c`; `l27g`, `l31g`, `w6a`; 7a's `b01a`, `n06b`; 7b's `n01a`); a progress text or bar caught at
  another moment (5: `17d`, `18b`, `21b2`, `21b3`, 7b's `n04b`); two reads of the activity log in the
  other order, which start together (2: `a2d`, `a2g`, as phase 5's and 7b's reports already say);
  anti-aliasing pixels one or two levels apart with no shape (8: `03e`, `21b1`, `27d`, `32d`; `a3c`,
  `c11f`; `u23e`, `u23f`).
- **16 are the round's own colours where the scan's boxes do not reach**: the placeholder under a
  menu's shadow, cut by a dialog or in a disabled box (7: phase 3's `04c`, `09b2`, `26g`; phase 4's
  `c16a`; phase 6's `l31e` dark and light; 7a's `n07a`), and danger text or its icon just outside a
  box, mostly a line's first letter or a text under a backdrop (9: phase 5's `a2c`, `a2e`; phase 6's
  `w2b`, `w7a`, `w7b`, `w7c`; 7a's `n04a`, `n08b`; 7b's `n05d`). In each the pixels go from the old
  colour to the new one and nothing else moved.
- **None shows a change the design does not name** (ruling 3), and none is unexplained.

The 35 new pictures were each checked against this report's text by three inspectors, colours by
their pixels: 34 show what is expected; `l6h` did not (above). Two things they noted for the
real-window twins: in L4 a's launch the menu opens under a pointer that has not moved, where Windows
may hover an item the scripted picture does not show hovered; and `l2a`, `l2b`, `l5a` and `l5b` show
the unstaged list scrolled to bring `src/Calculator.cs` into view, which the real window must match.

After the two fixes above the run's scripted pictures are the references of the later merges until
wave 2's close (`D:/Projects/Personal/phase8-work/references/wave1/`, 1,185 pictures with their hashes
beside them). The 200 real-window captures were not taken again; the gate takes them.

### Wave 2's comparison with wave 1's references (2026-11-20)

The lead's runs at wave 2's close (status.md's step 12), each alone on the machine, on `c9835e9` (the
merged wave with the merge's fixes; the commit itself only adds words to one test's timeout).

**The whole default run**, through `scripts/heavy-run.sh`: 8,283 tests, 8,278 passed, 5 skipped, none
failed, 1 h 46 min 41 s (20:53 to 22:40).

**The pictures**, with `scripts/compare-pictures.py` against
`D:/Projects/Personal/phase8-work/references/wave1` and an `--expected` file of the regions design 0.7
names for wave 2 (the Git program row in nine of phase 6's settings pictures and 8a's own `l3f`, for §5;
nothing for §6; nothing scripted for §7): of the 1,185 earlier scripted pictures 1,126 are the same
files and 59 changed, none in size. The ten expected ones changed only inside their boxes (`s14c`,
`s14i`, `s18a`, `s18d`, `s19a`, `s19d`, `s20b`, `l31e-settings-git-dark`, `l31e-settings-git-light` and
`l3f-settings-name-placeholder`), and none of them stayed unchanged. The other 49 are named in no
expectation; each is a picture that varies from run to run by nature, and none shows a change of wave
2. 33 of them are pictures wave 1's inspection had already read, with the same regions now; the lead
read the other 16 by their changed pixels (three of them enlarged, reference beside new):

- A temporary folder's random name in a text (16): phase 1's `11a`, `13b`, `14a`, `14b`; phase 3's
  `16j`, `30g`; phase 5's `u21v`; phase 6's `k10e`, `l30c` dark and light, `l32a` dark and light, `l32b`
  dark and light, `w1e`, `w3a`.
- A text box's caret, one column of 16 pixels, drawn in one picture and not in the other (14): phase
  5's `f10b`, `f10c`, `f10d`, `f10e`, `f11b`, `f11c`, `f11d`; phase 6's `k10a`, `k10f`, `l27g`; phase
  7a's `n06b`; phase 7b's `n01a`, `b06b`; 8a's own `l3d`.
- A progress bar or a fetch's percentage caught at another moment (5, three of them with a caret too):
  phase 3's `17d`, `21a`, `21b2`, `21b3`; phase 6's `l31g`.
- Anti-aliased edges a few levels apart, 1 to 7 pixels (14): phase 2's `18c` and phase 5's `u16h` (3
  pixels of the working-changes ring and 1 of the status bar's icon, at most 11 levels: what phase 2's
  `17c-restored` showed at §5's and §6's builds, which did not change in this run); phase 3's `21b1`,
  `27d`, `32d`; phase 4's `c11f`; phase 5's `b6b`, `u16q`, `u23e`; phase 6's `g23i` (7 pixels of the
  toolbar, 5 levels); phase 7a's `a09b`, `n04a`; phase 7b's `n05b`, `n05d`.

**The 35 new pictures** of parts F (19), K (14) and B (2), which their builders and reviewers had
inspected at the build, were checked by the lead against this report on 2026-11-21 (the workflow
`phase8a-wave2-new-pictures`: eight inspectors, four to six pictures each, every text read word for
word and every colour from its pixels; then a second inspector for each picture not passed; 1.69M
tokens; the crops under `D:/Projects/Personal/phase8-work/wave2/inspect/`). **No fault.** 33 passed at
once. Two were held back as unsure, and the second look judged neither a fault:

- `f3a-chosen-gone`: the guidance `VisualCommit found another Git at C:\Program Files\Git\cmd\git.exe.`
  breaks after `C:\Program`. The text is the report's word for word; the line cannot hold it at
  1100×700 (392 px of content, about 400 needed), and the break at the path's space is the one the
  app's rule for paths in running text gives (D227). The chosen path above it stands whole on its own
  line.
- `f6a-config-fault`: git's line shows over two rows in the "Git said:" box, where F6 said "one line".
  The check reads one line of text (`Assert.Single` of its lines), the view wraps it on purpose (5.3:
  six lines, then a scroll bar), and launch 9's twin calls it "that line": the words meant one line of
  git's. F6's text now says so ("Changed in this report after its first commit").

What the inspectors noted beside the checks, none of it a fault of wave 2: `k5a-chosen` differs from
phase 7a's `b06a-chosen` only in the URL box, (381,349)-(502,362), the port that differs by run (the
lead's own pixel comparison); in `k8a-splitter` the graph's Date column is hidden at the left panel's
new width (430 px of graph area: the column rule of D49 lets Date give way before the message is
narrower than 120), which K8 does not name; in `k4b-row-staged` the row's focus frame is drawn over the
list's overlay scroll thumb at its right end, Fluent's layering, the frame whole; in `f9a` the three
buttons stand on two lines, in their order; in `f12a` the Git program row's path column is 195 px and
the path 193, so a longer chosen path is shortened at its start, as designed; the part B sheets show
each of the 23 files pixel for pixel (at most 1 level off on dark, none on light), so the mark's look is
the files' own. Launch 11's real-window capture must show the unstaged list scrolled as `k1a` to `k1d`
do (design 12.3.5).

**The references** of the later merges are this run's 1,220 scripted pictures,
`D:/Projects/Personal/phase8-work/references/wave2/` (their hashes in `wave2-pictures.sha256` beside
it); a picture the lead's check corrects is replaced there.

**The lagged list** (design 0.4, `VISUALCOMMIT_WATCHER_LAG_MS=1500`, on `1821089`'s code, 19:46 to
20:39): `Phase2Checks` 25 of 25; phase 6's five filters 21 of 21; phase 7a's walk-through 205 of 205;
phase 7b's 178 of 178; the twelve Hosting.Tests classes 126 of 126; the 8a project 103 of 103. The
fifteen App.Tests classes: 200 of 201 in the first round, 201 of 201 in a second. The one failure was
phase 3's `RepositoryOperationsFetchTests.Through_the_window_a_held_fetch_shows_its_progress_and_Cancel_and_the_toolbars_Fetch_brings_the_remote_work`,
`Timed out after 60 s waiting for the fetch's percentage.` Run alone it passed five times under the
lag and twice without. Its cause is not known: the wait did not say whether the test's server had held
the response or what the status bar read. Both of the test's waits now add that to a timeout
(`c9835e9`; no condition and no assertion changed), so that the next failure tells a hold that came at
another point of git's output from a fault of the app. It is not counted as R8's fault until then, and
it is not waved through: status.md keeps it open for the review before the gate.

**Two earlier real-window checks alone** (design 6.8 item 5; the owner told, 22:41): phase 2's
`Check_17` passed (46.7 s) and phase 5's `Check_A4_real_keys` passed (1 min 14 s), each started through
`scripts/heavy-run.sh` with its own `--filter-method`. So a stage row's buttons that stay in UI
Automation at `Opacity` 0 while the row has the keyboard focus (D425) do not disturb the two earlier
checks that find a row's button by its id.

### Wave 3's comparison with wave 2's references (2026-11-22)

The lead's runs at wave 3's close (status.md's step 16), each with no agent building or testing beside
it, on `85e2884`'s code (wave 3's last merges: §9, the fetch hold's fix and §8's fixes after its
merge); the docs' agents read and wrote beside the default run's first 25 minutes.

**The whole default run**, through `scripts/heavy-run.sh`: 8,436 tests, 8,431 passed, 5 skipped, none
failed, 2 h 9 min 24 s (22:18 to 00:31). A5's bound of 1 s held in it (open point 60).

**The pictures**, with `scripts/compare-pictures.py` against
`D:/Projects/Personal/phase8-work/references/wave2` and the `--expected` file
`D:/Projects/Personal/phase8-work/wave3/about/expected-about.json`, which names §8's regions (design
0.7, 8.6; part A's "Changes to expected results"): the About button in the settings screen's section
list, x 140–317, y 255–285 at 1100×700 (x 550–727, y 415–445 at 1920×1080), in 87 pictures, and the
palette's scroll thumb, x 837–838, in six. Of the 1,220 earlier scripted pictures 1,077 are the same
files and 143 changed, none in size. 90 changed only inside their expected regions, and none of the 93
expected stayed unchanged. The other 53 are 3 that changed outside their regions too
(`k10a-palette-commands`, `l31c-palette-light`, `l31e-settings-git-light`) and 50 named in no
expectation. Five inspectors read the 53 by their pixels, eight to twelve pictures each, reference
beside new (the workflow `phase8a-wave3-pictures`, run `wf_2349d4b8-a4a`, with the new pictures'
inspection below: 10 agents, 1.65M tokens; the crops under
`D:/Projects/Personal/phase8-work/wave3/inspect/`): each is a picture that varies from run to run by
nature, and none shows a change of wave 3. In the three that changed outside their regions, the
change inside them is the design's: the palette's thumb ends at y 266, not 269, in `k10a` and
`l31c`, for one more command, and `About` stands under `Accounts`, dimmed behind the merge tool
dialog's backdrop, in `l31e`.

- A text box's caret, one column of 16 pixels at the start of an empty box or after its last letter,
  drawn in one picture and not in the other (22): phase 3's `21a`, `21b3`; phase 5's `f10a`, `f10c`,
  `f10d`, `f10e`, `f11b`; phase 6's `k10a`, `l26b`, `l27f`, `l27g`, `l31c` light, `l31e` light, `l31g`
  dark and light; phase 7a's `b09a`; phase 7b's `b03a`, `b03b`, `b06a`, `b06b`, `n04c`; 8a's own `k7a`.
  In `l27g` also 3 pixels of the Push button's two right corners, and in `l31g` dark 2 of the
  rounded left end of the status bar's progress track, 1 or 2 levels apart.
- A temporary folder's random name in a text (16): the twelve characters, or their visible start,
  after `plain-`, `clones-`, `ops-`, `edges-`, `sync-` or `workspace-` in a path, in git's output or
  in a tooltip, and the text after them drawn a little aside: phase 1's `11a`, `13b`, `14a`, `14b`;
  phase 3's `16j`, `30g`; phase 5's `u21v`; phase 6's `k10e`, `l30c` dark and light, `l32a` dark and
  light, `l32b` dark and light, `w1e`, `w3a`, the same 16 as in wave 2's comparison. `16j` also has 4
  pixels of a tag icon's edge, 5 to 15 levels apart.
- A fake's port in a clone form's address (2): phase 7b's `b07b` and 8a's own `k5a`.
- A progress bar or a tooltip caught at another moment (2): phase 1's `10b-second-tab` and phase 7a's
  `n07a`.
- Anti-aliased edge pixels, 1 to 21 in a picture, 1 to 25 levels apart, no shape changed (11): phase
  2's `18c`; phase 3's `21b1`, `27d`; phase 5's `b6b`, `u16q`, `u20c`, `u20e`, `u23f`; phase 6's `g23i`,
  `l27e`; phase 7b's `n05d`. `u20c` and `u20e` reach 25 levels on the outermost pixels of the toolbar's
  Settings and Theme icons, a form of that region that 97 of phase 5's pictures of wave 2's own run
  show; wave 3 changed no toolbar file.

The two caught at another moment: in phase 7a's `n07a` the status bar's progress bar, which runs
without a percentage while the push gives none, shows its track empty in wave 2's picture and its
moving segment at the track's right end in wave 3's. In phase 1's `10b-second-tab` the new tab's
tooltip `New tab` is open over the toolbar's Fetch and Pull icons, (139,37)-(205,66): check 10 clicks
`+` (`AddRepoButton`) and takes the picture at once, the pointer left on the new tab, with no move to
the neutral point and no wait for a tooltip (`Phase1Checks.Shell.cs` lines 70 and 71), so whether the
tooltip shows depends on how long the click and the capture take against Avalonia's delay for a
tooltip. The lists of the gates of phases 1 to 5 hold one hash for `10b`. The later gates' pictures
of it and wave 1's and wave 2's references are other files, but none of those still on the machine
shows the tooltip: phase 7b's gate picture, the same file as 7a's, and wave 2's reference, the same
file as wave 1's (phase 6's gate picture is no longer on the machine). So this is the first run
known to catch it, most likely on a machine loaded by the whole run; it is on the list of the review
before the gate (status.md's step 19). The two ports: in phase 7b's `b07b` the fake of Azure DevOps
did not get its port 47397 in this run and fell back to a free one, 56841 (D363); in `k5a` the port of
GitHub's fake, chosen per run, changes the address in the URL box, (381,349)-(502,362), which K5's
notes set aside.

**The 15 new pictures** of parts A (9) and U (6) were checked by the lead against this report on
2026-11-22, in the same workflow: four inspectors, three to five pictures each, every text read word
for word and every colour from its pixels; then a second inspector for the one picture not passed, who
tried to refute its fault and found its cause. 14 passed. **One fault, `a1b-about-link-focus`.** A1's
step 9 expects `AboutRepositoryLink` "focused, framed, its text underlined". The picture showed
Fluent's focus frame on the link's own bounds, (481,375)-(710,391), which are its text's line box: its
2 px white outer line, on columns 481–482 and 708–709 and rows 375–376 and 389–390, turned the first
`g`'s left stroke and the last `t`'s right side white; its 1 px inner line, on columns 483 and 707 and
rows 377 and 388, darkened the tops of the capitals and ascenders and the descenders; and the
underline, which the text had in the tree, lay under the inner line and the white row 389, unseen.
The cause was the theme `VcLinkButton` (`Theme/Controls.axaml`): `Padding` 0, a template that was only
a `ContentPresenter`, and Fluent's default focus adorner, which is drawn on the control's bounds. The
sign-in dialog's two token links use the same theme; no picture of 7a or 7b shows one focused. The
check had passed because it asserted the underline in the tree (`TextDecorations` Underline) and read
a link's ink only while it was not underlined.

The fix (`8ef7e86`, `77c1936`, `5177cec`; merged at `fcf8c1e`, 2026-11-22 04:40): `VcLinkButton` takes
no focus adorner (`FocusAdorner` null) and does not clip (`ClipToBounds` False). Its template is a
`Panel` that holds the `ContentPresenter` and, laid over it, `Border#FocusFrame` (`Margin` -4,-3,
`BorderThickness` 2, `IsHitTestVisible` False) with `Border#FocusFrameInner` (`BorderThickness` 1)
inside it; their brushes, Fluent's `SystemControlFocusVisualPrimaryBrush` and
`SystemControlFocusVisualSecondaryBrush`, are set only under `:focus-visible`. So the frame's outer
line lies 4 px outside the link's bounds left and right and 3 above and below, the 1 px inner line just
inside it, with 1 px of the background between it and the text's ink left and right; above and below,
the line box keeps the letters 2 px and the underline 1 px clear of it. The panel takes the content's
size and the frame's negative margin gives back its borders, so nothing moves. The frame is only drawn,
never hit: a pointer on it reaches what lies under it, so a hover or a click just outside the text is
none on the link, focused or not. It is the keyboard focus's alone: a link focused by a click is
underlined without it, and a link not focused draws nothing outside its bounds. It was built by a fixer
with its tests first and checked by an independent verifier, in three rounds (run `wf_939ded6a-40e`: 6
agents, 1.35M tokens; the account in
`D:/Projects/Personal/phase8-work/wave3/linkframe/result-rounds.txt`, the last check's crops under
`wave3/linkframe/verify3/`). Round 1's verifier found that the frame, then built round the content,
took clicks: a click 3.5 px left of the link's bounds opened the repository's address. Round 2 laid it
over the content, never hit, and its verifier found that no test held the frame to the keyboard's
focus: with `:focus` for `:focus-visible` a click drew 870 pixels of the guide link's frame, and every
test passed. Round 3 added the cases of a link focused by a click, and its verifier found no fault.
`LinkFocusFrameTests` (App.Tests, 12 cases: the About links focused by Tab, in dark and light, three;
GitLab's two sign-in links focused by Shift+Tab, two; the frame moving nothing, one; the pointer on the
frame, one; the About links focused by a click, three; the sign-in links focused by a click, two), with
the helper `LinkFrame` in `VisualCommit.Testing`, and A1's step 9 (`AssertFramedLink`) hold it: each of
four mutations fails some of them, the old theme (seven cases and A1's step 9), no air beside the text
(seven cases), a frame that is hit (the pointer's case) and `:focus` for `:focus-visible` (the five
cases of a click).

The lead's checks on the merged tree, whose code is the verified `5177cec`'s (the diff outside `docs`
prints nothing): `LinkFocusFrameTests` 12 of 12, part A's three classes (`Phase8aChecksA`,
`AboutSectionTests`, `AboutEntryTests`) 13 of 13, `Phase7aChecksA` 8 of 8 and `Phase7bChecksA` 9 of 9
(`D:/Projects/Personal/phase8-work/wave3/linkframe/merge/summary.txt`). Of their pictures `a1b`
differs from wave 3's references in (477,372)-(714,394), the link's bounds grown by 4 and 3 (2,952
pixels): the whole text as in `a1a`, the underline across it in rows 388 and 389, the frame whole
round them. Beside it only 7a's `a09b-git-refused` differs, 2 pixels one level apart at (350,206), the
anti-aliasing wave 2's comparison already lists for it. The other eight pictures of part A, the other
23 of 7a's part A and the 29 of 7b's, the sign-in dialogs among them, are the same files.

**Changed by step 19's second round (2026-11-24; S19-18; design 13.1's rulings 100 and 101; `cae6838`,
`b2b880d`, `c12749c` and `e742475`, merged at `db7fbce`).** What the account above says of the frame's
reach held until then. At 150 % and 175 % the frame 3 px above and below lay on the text (at 100 %,
125 % and 200 % it was clear): there the 3 px rounded to 4 and 5 device pixels and the two lines to
3 + 2 and 4 + 2, which laid the inner line on the line box's first and last rows, the last holding the
descenders and the underline, on the text at 150 % and touching it at 175 % (open point 95).
`Border#FocusFrame`'s `Margin` is now -4: the frame's outer line lies 4 px outside the link's bounds on
every side, which leaves at least a device row of the background between the inner line and the line
box at every scaling from 100 % to 200 % (one at 100, 150 and 175 %, two at 125 and 200 %).
`LinkFocusFrameTests` renders every `VcLinkButton` of the app at the scalings 1 to 2 in steps of 0.25,
dark, in three theories of 10 cases (About's two links, GitLab's two, and GitHub's and Azure DevOps'
token link), and its facts of the frame that moves nothing and takes no pointer cover GitHub's and
Azure DevOps' token link too: 42 cases, with `FrameReach` (4, 4). On the old frame the scaled cases
failed at 150 % and 175 % for every link. `LinkFrame` reads pictures drawn at a scaling above 1, the
text's box given in their device pixels (`Problems`' `scale`), where the underline may take
`UnderlineRowsAt(scale)` rows, 2 at 1 and 3 from 1.25 to 2 (at 2 About's underline lies across three
rows); `LinkFrameTests` has 10 cases on made pictures, three of them new for the scaling. `a1b` and
`g3a` change in the frame's rows alone ("Changed in this report after its first commit"), and the frame
of GitLab's legacy token link now reaches the token link's line box (open point 96). At the merge the
scaled cases had run on Windows alone: CI's macOS and Linux jobs are their first run there.

What the inspectors noted beside the checks, none of it a fault: the settings form's left lies 1 px
right of this report's 336 and 480 (746 and 890 at 1920×1080), within its 2 px, as phase 7a's Accounts
picture `a05a-signed-in` shows too; `u3a` equals phase 4's `c10e-resolver-open` pixel for pixel; in
`u2a` the activity log is open and empty, as the check leaves it (no git write before the picture,
"Show reads" off); the notices' text shows the app's usual thin scroll thumb, `#858585` and 2 px wide,
Fluent's colour, as `k3a`'s palette and `k1a`'s diff do, which A5 does not name; in `u1c` the graph's
focus frame covers the top 3 px of the selected first row, the same `:focus-visible` adorner as in
phase 6's `k12a`.

**The references** of the later merges are this run's 1,235 scripted pictures,
`D:/Projects/Personal/phase8-work/references/wave3/` (their hashes in `wave3-pictures.sha256` beside
it), with `a1b-about-link-focus` there the fix's picture (SHA-256 `ad85f645…`; the list beside them
corrected). Since step 19's second round (`c12749c`) `a1b` differs from that picture in the frame's rows
alone, and `g3a`, which wave 3's references lack, from part G's earlier pictures in the same way; step
19's whole default run is compared with these references first, and once that comparison holds, its
scripted pictures are the references for the gate, as at each wave's close (ruling 102, D419).

**The lagged list** (design 0.4, `VISUALCOMMIT_WATCHER_LAG_MS=1500`, on `85e2884`'s code, 20:54 to
22:18, each command's time with the lock and its build): `Phase2Checks` 25 of 25 (227 s); the fifteen
App.Tests classes 207 of 207 (868 s); phase 6's five filters 21 of 21 (563 s); phase 7a's walk-through
205 of 205 (688 s); phase 7b's 178 of 178 (583 s); the twelve Hosting.Tests classes 126 of 126 (1,473
s); the 8a project 144 of 144 (665 s).

### CI's two failures after the link frame's merge, and the row list (2026-11-22 and 23)

**CI's run 45019059991**, on the link frame's merge (`fcf8c1e`), failed in two of its six jobs, with one test
each; each of the two tests passed in the five other jobs. Neither failure was waved through: each got a fixer
who had to find the cause and an independent verifier who defaults to fault (run `wf_0f64d026-e39`: 4 agents,
1.06M tokens, both sound at the first round; the failed log's lines in
`D:/Projects/Personal/phase8-work/wave3/ci-45019059991-failed.log`, the notes under
`wave3/ci-fixes/underline/` and `wave3/ci-fixes/sweep05/`).

**macOS: `LinkFocusFrameTests`' case for `SignInLegacyTokenLink`; the rule was wrong, not the app.** One
column of the 182 clear of the letters held about a quarter of a pixel of the underline, where the rule asked
half. Avalonia 12.1.3 draws an underline in pieces that stop a line's thickness short of each letter that
crosses it, between fractional positions, so the column where a piece ends holds whatever part of a pixel the
piece covers; macOS draws the `y` of "legacy" narrower in the underline's rows, over columns 473 to 475 where
Windows and Linux cover 472 to 476, so column 472, where the piece before it ends, lies clear of the letter
there. The rule now lets one such column pass beside a letter that crosses the line (`8f50a34`, merged at
`70a8fc0`; only test code changed; `LinkFrameTests`, 7 cases on made pictures, 5 of which fail on the rule as
it was). The entry "Part A's conventions" under "Changed in this report after its first commit" has the rule's
words and its reason.

**Windows: `AccessibleNameSweepTests.State_05_the_ops_tab`; a flaw of the app, which the test's wait let
show.** A click on `main`'s row in the left panel selected nothing. A hide reloads the graph outside the
operations queue; the graph without the branch, when swapped in, marks the hidden branch's two rows in the
left panel (the tooltip "is hidden in the graph"), and `RowCollection` then removed and inserted every row
between the two, so a row pressed before the swap and released after it had lost its control and its click;
the test did not wait for that reload. It was reproduced only by forcing the timing (30 plain runs, 15 lagged
and 20 under load all passed): with `State_05`'s own steps and a held `git log` the verifier got CI's message
exactly, and nothing more proves that this is what happened on CI's runner. `48f403c` made the list compare
row with row and replace only the rows that show something new, with two tests that failed first; `State_05`
and U2/U3's step 9 now also wait for the hide's and the solo's reload (`996b9fc`; the entry "U2 and U3, method
3, step 9" above); merged at `809b77f`. The lead's checks on the merged tree passed
(`D:/Projects/Personal/phase8-work/wave3/ci-fixes/merge/summary.txt`), and **CI's run 45035307735**, on
`cb31275`, was green in all six jobs, macOS's case and Windows' `State_05` among them.

**The review of that change.** Because `48f403c` changed code that the left panel and the stage lists of every
walk-through use, the lead had it reviewed, read only, from the code and Avalonia 12.1.3's source (run
`wf_0fce5560-752`: 6 agents, 1.24M tokens, three lenses and then a skeptic for each lens's chief finding;
`wave3/ci-fixes/rows-review/findings.txt`). The three chief findings stood. (A), new with `48f403c`: a replace
of the first row a virtualizing list has made leaves a slot whose height Avalonia's search for the top row
passes over, so a scrolled list whose top rows in view are replaced ends rows short, or goes to its top and
makes every control again, which loses the very click the change set out to keep. (C), older and small: a pull
request row compared what it shows, not its whole record, so a kept row could hold an old record. (D), older:
Enter or Space on a section header or a folder of the left panel, or on a tree folder of a file list, toggles
it and drops the keyboard focus; it is on the list of the review before the gate (status.md's step 19), where
a later find of the fix's rounds joined it: Space on the eye of a hidden row. Beside them the lenses noted,
with no skeptic, that the tests left the new path partly unpinned and `RowCollection` had no test of its own
((B), which `RowCollectionTests` answers), and that a row that itself shows something new still loses a press,
its focus and its tooltip at a rebuild (step 19's list). The whole default run that the lead had started on
`cb31275` for the pictures was stopped after 49 minutes when (A) came, and counts for nothing. Before that, 25
minutes into it, the hang watchdog had stopped `VisualCommit.App.Tests`:
`UndoRecordingTests.A_hard_reset_is_undone_with_its_files_and_index_from_the_snapshot_and_redone_with_a_new_one`
had run for 181 s counted, the test whose stop at phase 7a's gate led to D343
(`wave3/ci-fixes/default-run/default-run.log`). It passed in the whole default runs before and after it, on
`85e2884` and on `c1bc69b` (below), and in CI's runs; seen once, it is with the two other timeouts of older
tests on the list of the review before the gate.

**The row list's fix** was built on the branch `wip/p8a-rows-scroll`, in the worktree
`D:/Projects/Personal/vc-wt/p8a-rows-scroll`, by a fixer, tests first, and an independent verifier, over five
rounds in three runs (`wf_6702b8e4-d46`, rounds 1 to 3, 6 agents, 1.71M tokens; `wf_1c642ecd-da4`, round 4 in
two passes, 4 agents, 1.66M; `wf_d5a9ed01-a48`, the closing round in two passes, 4 agents, 1.04M; the accounts
in `wave3/ci-fixes/rows-scroll/three-rounds.txt`, `round4-two-rounds.txt` and `round5-two-rounds.txt`, each
round's notes, logs and copies of its temporary tests beside them). Every number below was measured headless
on Windows: in the real app, but for the pull request rows' numbers, which come from the left panel's view and
view model alone (a harness in phase 7a's test project). Where a case has a press, it is on a row before the
change, and its release comes after the refresh. "For" gives the value before the change, and "before phase
8a" is the code before `48f403c`.

- (A) shows. On `b6c9e7b`, in the unstaged list (15 files, 24 px a row) scrolled by 50 px, a status read that
  changes the top row in view leaves the offset at 26 and the extent at 336, for 50 and 360; scrolled by 12 px
  the list goes to its top, every row in view lies 12 px lower with a new control, and a press selects
  nothing. The code before phase 8a held all of these.

- Round 1 removed and inserted each changed row. In the stage lists that is exact in every case three
  verifiers tried (deep offsets, tree mode, two reads before one layout, presses), because Avalonia's estimate
  of the top row after a remove is the offset divided by the mean height of the rows it has made, which is
  exact for rows of one height. In the left panel, whose 30 px headers sit among 26 px rows, the estimate
  misses by rows deep in the list.

- Round 2 kept the replace in the left panel, and its verifier measured what a replace costs there: the offset
  and the extent end short by the heights of the consecutive replaced rows from the top row in view down, so a
  solo, which dims every branch row but the soloed one and HEAD's, sent a list scrolled by 40 or 100 px to its
  top and lost the click.

- Round 3 let the left panel's ref rows and section headers change themselves (`IUpdatableRow`: the marks, the
  commit, HEAD, the counts, the selection, the pull request's number and tooltip; a header's count), so a
  hide, a solo, its end and a refresh that changes only those tell the view nothing of the list: exact in
  every such case, each row its own object with its own control. Its verifier found the rows that only shift,
  which have another key than their rebuilt rows and were still replaced: with 20 branches scrolled by 100 px
  and the top row in view, `b03`, renamed `c99`, which sorts after `b20` and shifts 18 rows, the list went to
  its top and lost the click, where the code before phase 8a left the offset at 105 and kept it.

- Round 4 took the rows the view is told of by runs of consecutive rows: a run of same-key rows is replaced
  row by row, any other run removed and inserted. A rename of the top row in view near the top of the list,
  made outside the app or through the app's rename, the undo of one there, and a rename of the top row in view
  at the bottom of 60 branches, outside the app or through the app's rename, then give the numbers of the code
  before phase 8a, 105 for 100 near the top and 1335 for 1356 at the bottom, no row moved in the window and
  the click kept. Its first verifier (47 cases, each on three versions) found that two runs with kept rows
  between them leave the offset further off than before phase 8a; its second pass joined such runs, and its
  second verifier (48 cases) showed what the join costs, the controls and the click of the rows between the
  runs, also where both runs lie below the top row in view, and a reset of the whole list past 64 rows, and
  that a row that changes itself in place anywhere between the first and the last row that shows something
  new, also below the last shifted row, leaves the offset further off in any case.

- **The lead's rule, 2026-11-22**, which the closing round applied, for a rebuild whose changed part keeps its
  number of rows: (1) the stage lists remove and insert each row the view is told of; (2) a row that shows the
  same stays, and a row that can change itself does; (3) in the left panel the other rows go by runs, a run of
  same-key rows replaced row by row and any other removed and inserted, and runs are never joined; (4) the
  list is reset above 64 rows told of. A rebuild that changes the number of rows removes and inserts its
  changed part whole, as before phase 8a. Two limits are known, and `RowCollection`'s comment states both.
  First, a same-key row that cannot change itself is replaced: a pull request row that shows something new or
  whose request changed, a message row of that section whose text changes, or a ref row whose name, tooltip,
  level or opening changes under its key (a stash with a new message). When such a row is the top row in view,
  the offset and the extent end short by the heights of the consecutive replaced rows from it down, and under
  a smaller offset the list goes to its top and makes every control again (on the panel alone: one retitled
  request at the top, 26 px; seven of them, 182 px, under an offset of 172 px, the list at its top and the
  press lost, the one case on record where the fix loses a click that the code before phase 8a kept); and a
  press on the replaced row itself is lost, as before phase 8a. Second, a row left in place between the first
  and the last row that shows something new stays in the panel's mean, so deep in a long list the offset and
  the extent can end further off than before phase 8a: two renames at the bottom of 60 branches leave 1248 for
  1356, where it was 1295; a fetch that drops two remote branches and brings two, 1544 for 1716, where it was
  1550; a rename whose refresh also moves HEAD's branch, 1241 for 1356, where it was 1368. In the cases on
  record no row moves in the window there and no press loses a click that the code before phase 8a kept; deep
  in the list kept rows in view may get new controls, as they did before. The reason for not joining:
  `48f403c` exists so that a press on a row a rebuild need not tell the view of stays a click; near the top of
  the list two renames a few rows apart now keep the rows between them, their controls and the click (98 for
  100), where the code before phase 8a lost it (99 for 100), and where a join brought the offset nearer, it
  was by 1 to 47 px (47 for two renames at the bottom of 60 branches, 6 for the fetch), in a list where it is
  off already; it gained nothing where both runs lie below the top row in view, and in a list of 100 branches
  it reset the whole list and ended 7 px further off.

- The closing round's two verifiers judged by a closed list of fault kinds (the rule not done as worded; a
  behaviour no test pins; an untrue comment; a row moved or a click lost where the code before phase 8a kept
  both, outside the first limit; hygiene). They found the code doing the rule; in the 105 pairs of cases on
  record no row moved and no click was lost against the code before phase 8a but in the first limit's own
  case; and of 20 wrong forms of `RowCollection` (the join and two narrower joins, wrong reset counts, runs
  taken over rows that change themselves, a run's kind decided wrongly, wrong orders and indexes, the
  one-height form by runs), each run against `RowCollectionTests`, `LeftPanelViewModelTests` and
  `LeftPanelScrollTests`, 18 failed a test. The lead added a fact for each of the other two (`a9a7847`; each
  passes on the code and fails on its wrong form), so all 20 fail.

- (C): `PullRequestRow.ShowsSameAs` also compares the record (`e40c9ae`, one fact in
  `PullRequestSectionTests`).

The tests that hold it, all in App.Tests but the last: `RowCollectionTests` (30 cases: what the view is told
of, in order, and which rows keep their objects, for both forms), `StageListScrollTests` (7),
`LeftPanelScrollTests` (16: hides, solos and their ends, renames, an undo and a fetch in a scrolled panel,
each with the offset, the extent, the rows' places in the window and their objects, their controls where the
fact says so and, in all but the hide of the top row near the top, a press), `LeftPanelViewModelTests` (the
rows marked in place; a stash's new message replaces that row alone) and `PullRequestSectionTests`. Older than
the phase, equal on the fix and on the code before phase 8a, and on the list of the review before the gate:
Avalonia's estimate after a remove at or above the first row it has made, or an insert above it (a rename of
the top row in view near the top: 105 for 100; a rename far above the view at the bottom of 60 branches: 1226
for 1356, five rows in view with new controls and a press on one lost, where a replace would have touched
nothing; a fetch that drops the top remote branch in view: the rows drawn 87 px lower; the app's undo of a
rename at the bottom of 60 branches: rows moved by up to 131 px and the click on `main` lost), and a rebuild
that changes the list's length.

**The merge and the lead's checks.** The fix is merged at `bad98b1` (the branch's 18 commits). On the merged
tree, whose code is the verified branch's with the lead's two facts and the lead's correction of one example's
branch counts in `RowCollection`'s comment: the root build and the real-window project's Release build without
a warning; fifteen App.Tests classes (`RowCollectionTests`, `LeftPanelScrollTests`, `StageListScrollTests`,
`LeftPanelViewModelTests`, `HideAndSoloTests`, `StageListRefreshTests`, `WorkingChangesTests`,
`WorkingChangesInProgressTests`, `PanelViewTests`, `BranchDragTests`, `GraphReviewFixTests`,
`RegionKeysTests`, `RepositoryViewModelFilterTests`, `AutomationSweepTests`,
`RepositoryOperationsBranchesTests`) 208 of 208; phase 7a's `PullRequestSectionTests` with
`LeftPanelPullRequestsViewTests` 30 of 30; `AccessibleNameSweepTests` with `Phase8aChecksU` 17 of 17
(`D:/Projects/Personal/phase8-work/wave3/ci-fixes/rows-merge/summary.txt`, the commands in `checks.sh` beside
it). **CI's run 45133434382**, on `c1bc69b` (the merge with architecture.md's and the design's passages on
it), is green in all six jobs: 8,514 tests on Windows and 8,511 in each other job, 57 more than the run
before.

**The whole default run** on `c1bc69b`, through `scripts/heavy-run.sh` with no agent building or testing
beside it: 8,514 tests, 8,509 passed, 5 skipped, none failed, 1 h 44 min 41 s (00:46 to 02:32 on 2026-11-23).

**The pictures**, compared because `RowCollection` serves the left panel and the stage lists of every
walk-through: of the run's 1,235 scripted pictures 1,181 are the files of wave 3's references and 54 are not,
none of another size (`scripts/compare-pictures.py`, no `--expected` file, since the merge is meant to change
no picture; `D:/Projects/Personal/phase8-work/wave3/ci-fixes/default-run-rows/compare/summary.md`). No changed
pixel lies in a row of the left panel's list or of a stage list. Six readers read the 54 by their pixels, nine
each, reference beside new; a seventh read again, without the first reading, the eleven names that wave 3's
comparison does not list; a refuter took the one picture that is none of the five kinds below (run
`wf_40a7d6a4-956`: 8 agents, 0.81M tokens; the readings in `default-run-rows/inspection.txt`, the crops under
`default-run-rows/inspect/`). Each is a picture that varies from run to run by nature, the two readings of the
eleven agree, and none shows a change of the merge. 25 of the 54 are byte for byte the files of wave 1's or
wave 2's references.

- A text box's caret, one column of 15 or 16 pixels at the start of an empty box or after its last letter,
  drawn in one picture and not in the other (23): phase 3's `21a`, `21b3`; phase 5's `f10a`, `f10c`, `f11c`;
  phase 6's `k10a`, `l26b`, `l27f`, `l27g`, `l31c` light, `l31e` light, `l31g` dark and light, `w6a`; phase
  7a's `b01a`, `b09a`, `n06b`; phase 7b's `b03a`, `b03b`, `b06a`; 8a's own `k6a`, `k7b`, `l3d`. In `k6a` and
  `k7b` it is the caret of the commit box's summary; the stage lists beside it have no changed pixel. In
  `l27g` also 3 pixels of the Push button's two right corners, and in `l31g` light one of the dialog's
  bottom-left corner, 1 or 2 levels apart.

- A temporary folder's random name in a text, and the text after it drawn a little aside (16): phase 1's
  `11a`, `13b`, `14a`, `14b`; phase 3's `16j`, `30g`; phase 5's `u21v`; phase 6's `k10e`, `l30c` dark and
  light, `l32a` dark and light, `l32b` dark and light, `w1e`, `w3a`, the same 16 as in wave 2's and wave 3's
  comparisons. In `14a` this run's name is drawn wider, and the word `git` of git's message goes to its next
  line; the message keeps its three lines and nothing below it moves.

- A fake's port in a clone form's address (2): phase 7b's `b07b`, where the fake of Azure DevOps has its own
  port 47397 again (wave 3's reference shows the fallback 56841), and 8a's own `k5a`.

- The status bar's progress bar caught at another moment of a running operation (3): phase 3's `21b1` and
  phase 7a's `n07a`, the moving segment at the track's right end in one picture and not in the other, and
  phase 6's `w8e`, the bar filled from its left to x 274 where the reference shows the empty track, the text
  `Fetching from all remotes...` the same in both.

- Anti-aliased edge pixels, 2 to 21 in a picture, 1 to 25 levels apart, no shape changed (9): phase 5's
  `u20c`, `u20e`, `u23f`; phase 6's `g23h`, `g23i`, `l27e`; phase 7a's `a09b`; phase 7b's `n05b`, `n05d`.
  `u20c` and `u20e` are wave 1's and wave 2's files again: wave 3's reference run had caught the other form of
  the toolbar's Settings and Theme icons, which its comparison names. `g23h` and `g23i` differ in the same 7
  pixels of the toolbar's Branch icon, at most 6 levels apart.

- `10b-second-tab` (1), the reverse of what wave 3's comparison found: wave 3's reference holds the tooltip
  `New tab` over the toolbar's Fetch and Pull icons, and this run's picture, the file of wave 1's and wave 2's
  references, does not. It is none of the five kinds; its cause is check 10's timing (the picture is taken at
  once after the click on `+`, the pointer left on the new tab), which is on the list of the review before the
  gate (status.md's step 19). On 2026-11-24 step 19 changed check 10 (`9998f68`, merged at
  `876c197`): the pointer moves to the neutral point before `10b` and `10c` and the check asserts
  that no tooltip is open, so the picture is now always the form without the tooltip.

The eleven names new to this comparison are seven carets (`f11c`, `w6a`, `b01a`, `n06b`, `k6a`, `k7b`, `l3d`),
one progress bar (`w8e`) and three of edge pixels (`g23h`, `a09b`, `n05b`). The references of the later merges
stay wave 3's; this run's pictures are kept under `default-run-rows/visual/`.

**Step 19's change to the row list (2026-11-24; D462 (3), ruling 100; the focus package's rows, merged
at `c0bedc6`).** What this section says above held on 2026-11-22 and 23; the review before the gate
(keyboard-3, screenreaders-4, performance-restore-rows-3) changed three things. A row's opening is now
something the row updates in itself (`IUpdatableRow`): a folder's or a section's opening and a header's
count, so a toggled folder or section keeps its row, its control and the keyboard focus a key gave it,
where the lead's rule above still listed "level or opening" among what a ref row cannot change itself;
and `RowCollection` counts a row that can update itself as kept at either end of a rebuild. The review's
(D) above is answered with it: Enter or Space on a section header, a folder or a tree folder keeps the
focus with its frame, and an eye or solo button that hides itself gives the focus to its branch's row
(`KeyboardPassTests.Toggles.cs`). A rebuild that only inserts rows or only removes them tells the
view of them in one Add or one Remove, however many, and never resets the list: a branch created or
deleted keeps its section's header, which shows its new count itself, and the view is told of that
branch's row alone. The reset above 64 rows told of stays for a rebuild that keeps the number of rows
and for one that both removes and inserts, so "a rebuild that changes the number of rows removes and
inserts its changed part whole" now holds only for one that does both. Measured, and accepted as a
limit (ruling 100), in
`LeftPanelScrollTests.Creating_a_branch_above_the_view_of_a_scrolled_left_panel_keeps_every_row_and_tells_the_list_of_the_new_row_alone`,
which asserts the rows and the one Add and states the rest: 60 branches scrolled by 400 px, `a00`
created outside the app, far above the view; every row stays the object it was, the list is told of
`a00`'s row alone (one Add at index 1) and the offset stays 400; Avalonia's estimate after an insert
above the first row it has made draws the rows in view 22 px lower, 4 px above their true places, each
with a new control, the extent 1742 for 1720, and a press on one of them, `b19`, loses its click: the
same numbers as on the rows before the change (`57ebeff`), and the row under the pointer has moved a row
down in any case. Below the view
(`Creating_a_branch_below_the_view_of_a_scrolled_left_panel_keeps_the_header_the_rows_in_view_and_the_click_under_a_press`)
the rows in view keep their places and controls and the press its click, where before 61 rows removed
and 62 inserted reset the list. With it `RowCollectionTests`
(`Sixty_five_rows_inserted_together_or_removed_together_are_told_of_in_one_change_that_resets_nothing`
among them) and `LeftPanelViewModelTests`' three facts of a branch created or deleted, a folder and a
section toggled. One earlier test's assertions change, `GraphReviewFixTests`' ("Changed in this report
after its first commit").

### Step 19's two whole runs: the comparison with wave 3's references (2026-11-24 and 25)

**The runs** (design 13.1's rulings 107 to 109; D468). The first, on `26b6634` on 2026-11-24, 21:58 to
23:40: 8,882 tests, 8,873 passed, 7 skipped, 2 failed, phase 1's checks 13 and 14, whose shared
100,000-commit repository Windows' Storage Sense had stripped of its empty folders that afternoon (the
C: drive was nearly full). The second, on `c1bfaf7` on 2026-11-25, 02:27 to 04:11, after the test
support code was made independent of that cleaner: 8,903 tests, 8,893 passed, 7 skipped, 3 failed, three
checks of phase 7b's walk-through that were copying their template at 03:21:43, the instant of the
cleaner's next strike, which a probe logged; the three passed alone at 04:12, and their 11 pictures
complete the second run's set. Neither failure is the app's.

**The comparison** (`scripts/compare-pictures.py` against
`D:/Projects/Personal/phase8-work/references/wave3/`, 1,235 scripted pictures; the outputs in
`D:/Projects/Personal/phase8-work/wave4/default-step19/compare/` and `default-step19b/compare/`). First
run: 1,173 the same files, 57 changed, 4 new, 5 missing (checks 13 and 14's). Second run, 1,239
pictures: 1,169 the same files, 66 changed, 4 new, none missing. Every changed and every new picture was
read with its reference and its difference picture, the first run's 61 by six inspectors and three
verifiers, the second run's 27 that had not changed in the first run, or had changed in other places, by
two inspectors and a verifier; a verifier tried to refute each verdict that was no plain variation.

**What varies from run to run** (44 pictures in the first run, 26 of the second run's 27): a text caret
caught in the other half of its blink; a temporary folder's random name in a text (the welcome page's
"is not a git repository", git's output in a dialog, a tooltip, the clone form's fields, the scan's
checklist, the workspace's rows); a fake's port in an address, where the walk-through's own port was
taken; an indeterminate progress bar's state; and anti-aliased edge pixels a few levels apart. They are
the kinds the whole run of 2026-11-23 showed against the same references.

**What a merged change explains** (17 pictures, the same files in both runs but for a caret in one):
`phase-1/10b-second-tab` without the new tab's tooltip (the entry on step 19's tests in "Changed in this
report"); the palette's scroll thumb three pixels shorter in `phase-6/k10a-palette-commands`,
`k10f-palette-names-repository`, `l31c-palette-dark` and `l31c-palette-light` and in
`phase-8a/k3a-palette-cancel` and `l3a-palette-placeholder`, and the shortcuts list with its Help group
in `phase-6/s14e-shortcuts-top` and `s14f-shortcuts-end` (part G's entry);
`phase-8a/a1b-about-link-focus`, the focused link's frame (the entry on A1 and G3); part G's four new
pictures, each read against its check's expected result; and `phase-4/c10l-merged`, `c11g-second-stop`
and `c11j-rebased` with the focus frame around the graph (their entry in "Changed in this report", found
by this comparison).

**Checks 13 and 14** were taken in the second run only: `13a-clone-form` and `13c-cloned` are the
references' files, and `13b-clone-in-progress`, `14a-clone-failed` and `14b-clone-cancelled` differ by
the clone folder's random name alone; `13b` holds the clone at `Counting objects 45%` with the bar at
45, as D150 has it. The shared repository they clone had been made again by the test support code, from
the same history, and nothing of that shows.

**The second run's set is the gate's reference**: `D:/Projects/Personal/phase8-work/references/step19/`
(1,239 pictures; its list `references/step19-pictures.sha256`). No fault and no unexplained difference
in either run.

## The performance series (design 10.3.6; D457)

Phase 8a's performance pass (§10; D436 to D438) measures M2 to M7 (design 10.3.4) with the opt-in
class `Phase8aPerformance`, on the laptop, in the Release build, outside the gate; M1, Q1, stays in
phase 1's real-window pass (below). Times here are the laptop's, indications for any other machine.

**How a series is taken.** The lead, the owner told, runs
`VISUALCOMMIT_PERF_RUNS=5 bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aPerformance"`
(CLAUDE.md's row): five counted runs of each measure, M2 and M3 each after one uncounted warm-up
launch, M4 in M5's launches (D437). It writes `artifacts/perf/phase-8a/series-<date>-<commit>.txt`.
From now on (D457 (2)) the real-window project is built in Release on the very commit at least ten
minutes before, nothing is committed in between, and Windows' Task Scheduler is read for what is due
in the next ten minutes and, afterwards, for what ran (CLAUDE.md's note). The reason: a start straight
after a build is slow; a commit made after the build makes the command build again, since the build
is stamped with the commit; and a scheduled task with an idle trigger, which a rested and untouched
laptop invites, ran beside one series (D457 (1); plan.md's risk 10).

**The three series** (D457 (1)), on 2026-11-22, five runs each, git 2.56.0.windows.4; each file with
its `summary.txt` copied to `D:/Projects/Personal/phase8-work/wave3/perf-before/`, `perf-before-2/`
and `perf-before-3/`. Between them only docs, the link button's theme and its tests changed. None was
quiet throughout:
1. 00:47 on `86ef5b0`, 7 min 8 s (549 s with the lock and the build), the laptop rested from 00:33.
   The command built first, since the merges after §10's first run had changed the projects, so M2 ran
   within two minutes of a Release build, which its windows show (opened after 9.2, 5.3, 4.9, 5.1 and
   4.1 s).
2. 04:59 on `fcf8c1e`, 7 min 4 s (433 s with the lock and the build's check; the Release build made
   at 04:41). Office's updater (`\Microsoft\Office\Office Automatic Updates 2.0`, a task with an idle
   trigger) started at 05:00:45, as M2 ended and M3 began; two small `SoftLanding` tasks ran at
   05:06:01, during M7.
3. 05:53 on `1afb980`, 7 min 20 s (520 s with the lock, of which 82 s a Release build: the status
   commit `1afb980`, made after the build of 04:41, changed the commit the build is stamped with), so
   M2 again ran straight after a build. The scheduler ran Windows Error Reporting's `QueueReporting`
   at 05:52:08 and the Customer Experience Program's `Consolidator` at 06:00:01.

One row per measure (design 10.3.6's step 5): before, the median and the range of the five runs of
each series, a disturbed take marked; after; the bound; the trigger with its numbers; the decision
(D457 (3), (4)).

| Measure | Before: series 1, 2 and 3 | After | Bound | Trigger | Decision (D457) |
|---|---|---|---|---|---|
| M2: the start with one restored 100,000-commit tab, from the process's start to its first rows | 1: 7,825 ms (6,753 to 13,898), after a build; 2: 4,621 ms (4,570 to 4,872); 3: 8,184 ms (6,630 to 10,368), after a build | no change: the order is not made for one restored tab. In the alternated series of 2026-11-23, one counted run per command: 4,942 ms (4,753 to 6,143) on the build before the order and 5,736 ms (4,609 to 7,563) on the one with it, five kept pairs | 9,500 ms since 2026-11-23 (ruling 93, D458): the slowest of that series' fourteen runs that met no scheduled task (7,563). Before: 6,100 ms, from the second series alone (4,872) | none but the bound | The bound was raised by a ruling with the numbers, as D457 (3) provides: the unchanged build's M2 passed 6,100 ms in a series taken as D457 (2) says ("The restore order's proof", below) |
| M3: the start with ten such tabs, the active one's first rows | 1: 6,759 ms (6,622 to 9,556); 2: 9,367 ms (7,822 to 10,988), with Office's updater; 3: 8,284 ms (6,523 to 12,776) | with ruling 76's restore order, in the alternated series of 2026-11-23: 6,876 ms (5,223 to 7,077), against 10,078 ms (7,054 to 10,428) on the build before it in the same series; counted from the window's opening 2,511 ms against 5,730 ms | 8,900 ms (7,077), from the five counted runs with the order | the median above 1.25 times M2's median. Before: the series' own lines compare within one series: not fired in the first (against 9,781.3 ms) and the third (against 10,230 ms), whose M2 was disturbed; fired in the second (against 5,776.3 ms). 1.25 times the quiet M2 (4,621 ms) is 5,776 ms, and the fastest of M3's fifteen runs, 6,523 ms, lies above it: **fired** (D457 (4)). With the order: 6,876 ms against 7,170 ms, not fired, where the build before it fired in the same series (10,078 ms against 6,177.5 ms) | Ruling 76, the restore order: built in wave 4, proven on 2026-11-23 and merged at `aedb12f` (below; D458; the series taken again by D461) |
| M4 after the load: the working set 2 s after the `loaded` line, in M5's launches | 1: 286.3 MB (285.8 to 286.8); 2: 286.5 MB (286.2 to 289.7); 3: 287.4 MB (286.2 to 288.9) | no change | 370 MB (289.7) | read in the peak's row | None |
| M4's peak after the reload: the peak working set 2 s after the reload line | 1: 346 MB (344.9 to 348.2); 2: 346.9 MB (346.3 to 348.3); 3: 351.1 MB (345.2 to 352) | no change | 440 MB (352) | the peak's median above twice the median after the load: 346 against 572.6, 346.9 against 573, 351.1 against 574.9 MB, not fired | None: not fired |
| M5: the reload after an outside commit, from git's return to the reload line; and the reload line's own time (refs read to swap) | 1: 3,232.7 ms (3,066.6 to 3,668.9), the line's median 2,927 ms; 2: 3,227.5 ms (3,057.6 to 3,573.9), the line's 2,928 ms; 3: 2,839.1 ms (2,623.6 to 3,157.7), the line's 2,547 ms | no change | 4,600 ms (3,668.9) | the reload line's median above 2,000 ms: **fired** in every series | To plan.md's Backlog: no stall was seen, about nine tenths of the reload is the one `git log --date-order` of D47, and every change that would cut it amends D47 or D52 |
| M6: the reload after a fetch, from the click on Fetch to the reload line; and the reload line's own time | 1: 6,018.2 ms (5,447.9 to 6,321.2), the line's median 3,418 ms; 2: 5,932.8 ms (4,855.6 to 6,578.1), the line's 3,004 ms; 3: 6,643.2 ms (5,996.6 to 7,024.9), the line's 4,013 ms | no change | 8,800 ms (7,024.9) | as M5's: **fired** in every series | To the Backlog, with M5 |
| M7: Pull's settings reads, the median of 20 calls of `ReadPullConfigurationAsync("main")`, no window | 1: 326.7 ms (295.7 to 338); 2: 464.6 ms (439.6 to 499.7), two small `SoftLanding` tasks beside it; 3: 316.2 ms (279.3 to 355.3) | no change | 630 ms (499.7) | the median at 250 ms or more: **fired** in every series | To the Backlog: S8's batch would save 2 of a Pull's 23 git calls, about 0.2 s of a plain Pull on Windows and nothing of Pull (rebase), and would rewrite the reader that decides how Pull integrates and about 19 earlier tests in 11 files |

Each bound is the slowest counted run, in brackets, times 1.25, rounded up (times to 100 ms, M7's to 10
ms, memory to 10 MB; design 10.3.6's step 2): M2's from the second series alone, the others from all
fifteen runs, which no build touched (D457 (3)). The bounds D457 gives are in `Phase8aPerformance` since
`0bfbe92`, a commit of their own (2026-11-22; M3's field stays unset); each counted run of a later
series is held to them. M3's bound and M2's raised one are in it since `23bea54` (2026-11-23; ruling 93,
D458): M3's from the five counted runs with the restore order, M2's from the fourteen runs of that day's
alternated series that met no scheduled task ("The restore order's proof", below).

**The reload's stall probe** (the lead's, by hand, outside any test, 00:59;
`D:/Projects/Personal/phase8-work/wave3/reload-probe/reload_stall_probe.ps1`, its result
`wave3/reload-probe-run1.txt`): the Release build on a clone of the tests' 100,000-commit repository,
with a data folder, a git configuration and a keychain of its own; three times an empty commit made
outside the app, and meanwhile the window's thread asked an empty message every 15 ms until 1.5 s
after the reload line, the time of each answer kept. During the three reloads (3,433, 2,997 and 3,444
ms by their lines) the longest answer took 36.1 ms, the 95th percentile at most 2.4 ms, and none 50 ms
or more; idle, the longest took 24.7 ms. No stall was seen, which is what design 10.3.6's step 3 asks
before the reload goes to the backlog.

**The probes of the start with several tabs** (the lead's, by hand, outside any test, 06:01 to 06:08;
`D:/Projects/Personal/phase8-work/wave3/startup10-probe/`: the script `startup_tabs_probe.ps1`,
`run1.txt`, `run2-small.txt` and the data folders with the app's logs): the Release build started on a
data folder of its own whose session restores the case's tabs, the active one listed first (tab 0):
clones of the tests' 100,000-commit repository, or, in the small case, one such clone and nine
repositories of 2,000 commits; with a git configuration and a keychain of its own and the providers off;
no input; from the moment the window existed until every tab's `loaded` line, the window's thread asked
an empty message every 15 ms. `run1.txt` set one large tab against ten large tabs, `run2-small.txt` one
large tab against one large tab beside nine tabs of 2,000 commits, the cases alternately, three times
each. Their numbers are indications: alternated, but few. By the active tab's own clock (its line `first
graph rows drawn after`, D50's and Q1's quantity), a 100,000-commit tab restored alone showed its first
rows after 2,105 ms (the warm-up), 2,557, 2,686 and 2,310 ms in the first probe and 1,771, 2,189 and
2,813 ms in the second; beside nine more such tabs after 6,644, 5,044 and 5,219 ms; beside nine tabs of
2,000 commits after 4,287, 6,145 and 7,763 ms. The delay lies before the active tab's refs are read (its
`refs read after` 3.2 to 6.2 s, against 0.7 to 1.4 s alone): in the about eighty git processes that ten
openings start at once, not in the nine large walks (D457). The window's thread answered after up to
435, 1,148 and 483 ms with ten large tabs (13, 19 and 16 answers of 50 ms or more), up to 304, 420 and
581 ms with nine small ones (7, 10 and 11), and up to 164 to 349 ms with one tab. All loads had ended
after 22 to 28 s with ten large tabs and after 10 to 15 s with nine small ones. So the cost falls on
every Windows session with many restored tabs, on the quantity Q1 names, for the tab the user looks at
(D457). The probes' app found `C:\Program Files\Git\cmd\git.exe`, Git for Windows' launcher, as a user's
desktop does; the series and the real-window pass start the app from Git Bash, whose PATH finds git
itself (`ucrt64\bin\git.exe`).

**The two panels**, read only, each of four analysts and then three judges with different lenses (the
user's, the phase's and the rules'): run `wf_eb13d24d-e57` on M5, M6 and M7 (7 agents, 1.88M tokens)
and run `wf_23f00a94-3d2` on M3 (7 agents, 1.99M tokens), their accounts in
`D:/Projects/Personal/phase8-work/wave3/perf-triggers-result.json` and `perf-m3-result.json`. The lead
took their advice before each ruling (D457). The reload (M5, M6): all three judges for a backlog row.
Pull's reads (M7): the user's and the phase's judges for a backlog row, the rules' judge for the batch
in wave 4, because the 250 ms had been set before the series as the line between the batch and the
backlog, and every reason given for a row (the gain's size, the tests it rewrites, the alternation's
time) had been weighed when the line was set, so a row would undo by taste after the measure what the
trigger was set to decide. The restore (M3), on the series alone: the user's and the phase's judges
for a backlog row, the rules' judge for a change, the active tab first. Each of the two for the backlog
named what would change the answer: a stall of the window during a ten-tab start (an answer of 100 ms
or more, by the user's judge; one of 250 ms or more, or several of 50 ms or more, by the phase's), or
the same delay with ordinary background tabs (the shown tab about 0.5 s or more slower beside nine of
1,000 to 10,000 commits, by the user's; of about 10,000, by the phase's). The probes showed both.

**Ruling 76, the restore order** (D457 (5)), which wave 4 built and proved, the series of the proof
being taken again by D461 ("The restore order's proof", below; the paragraph stands as it was written
before the build). When the session's active restored tab is a repository's, it opens first and alone.
The other restored tabs open at the earliest of: its graph has its first page; its opening or its first
load fails or ends without a page; its tab is closed; 5 s have passed on the session's clock. They then
open at most four at once, as "Add repositories" opens and a dashboard reads (D207); the package
measures the window's answers and may lower the four with its numbers. A waiting tab that the user shows
opens at once; a waiting tab that is closed never opens. When the active tab is a dashboard or holds no
repository, every restored tab opens at once, as today. `InitializeAsync` keeps its contract (it
completes when every restored tab has loaded its history, `MainWindowViewModel.cs:171-176`), so no
harness wait changes; the start-up line still counts every restored tab; the merge tools' lookup still
starts when the first restored load ends (D202). The package `restore` (`wip/p8a-restore`): a design
section first; its tests written first and failing on today's code; `SettingsEntryTests`' test of the
merge-tool lookup rewritten (it asks for both openings at once); a review; and the proof D436 asks, M2
and M3 with the two builds run alternately, five times each, taken as D457 (2) says, with the lead's
probe (the tab's own clock and the window's answers, beside nine large and beside nine small tabs). It
is proven when the fix's M3 median is at or under 1.25 times its M2 median while the base's is above,
and the fix's M2 lies within the base's range; if the alternation does not show it, the change is
reverted and the row goes to the Backlog with the numbers. Its cost belongs to the week's share the
owner is asked for before wave 4 (D241). Not chosen: design 10.3.6's own candidate, background tabs in
summary mode promoted when shown, which breaks that contract and the checks that wait on it, puts a
whole load on the first switch to such a tab and moves D289's reads; it goes to plan.md's Backlog with
the memory it would save (about 800 MB of working set with ten 100,000-commit tabs, against 286 MB with
one).

**The restore order's proof** (the lead, 2026-11-23; design 14.8 steps 3 to 7; rulings 88, 89, 92 and
93; D458). The package was built and reviewed on `wip/p8a-restore`: five commits from `3f67850`, the
last `aa83146`; its tests fail first on `b0780f4`, the stubs, and those of two later findings on
`3a6654c`. The two builds: the base, `3f67850`, detached in a worktree of its own, and the fix,
`aa83146`. The real-window project was built in Release in each at 12:10 and 12:11, nothing was
committed in either worktree afterwards, no agent was at work from 13:25, and the owner was told in the
chat at 13:26.

*The probe* (13:36:20 to 13:44:16; `D:/Projects/Personal/phase8-work/wave4/restore/probe/`: wave 3's
script with the build's program named and the app's `Restore order:` lines kept,
`run_probe_session.ps1`, `summarize_probe.py`, the session's output `session-1.txt` and each launch's
data folder with the app's log; wave 3's clones). One uncounted warm-up launch per build (the active
tab's clock 3,707 ms on the base and 3,331 ms on the fix), then three rounds of the three cases, the
builds' order alternating by round; no input; the window's thread asked an empty message every 15 ms.
The session waited out the one task the scheduler had due (`\EasyDuplicateFinder`, 13:42:00, between two
rounds), and nothing else ran. Each cell holds the three rounds' values in their order.

| Case | Build | The active tab's own clock (ms) | Its refs read after (ms) | The window's longest answer (ms) | Answers of 50 ms or more | Every tab loaded after (s) |
|---|---|---|---|---|---|---|
| One 100,000-commit tab | base | 2,434, 1,809, 1,761 | 1,172, 852, 877 | 335, 237, 244 | 5, 5, 5 | 8.5, 6.6, 6.5 |
| | fix | 2,215, 2,113, 1,850 | 1,076, 996, 912 | 294, 247, 237 | 5, 5, 5 | 8.1, 7.1, 6.7 |
| Ten such tabs | base | 5,182, 7,627, 6,172 | 2,800, 7,028, 4,371 | 420, 623, 354 | 8, 11, 9 | 21.8, 26.3, 17.1 |
| | fix | 1,769, 2,025, 1,840 | 851, 969, 840 | 230, 279, 219 | 5, 9, 15 | 19.7, 24.9, 19.4 |
| One such tab and nine of 2,000 commits | base | 5,079, 7,811, 5,734 | 2,832, 6,037, 4,149 | 407, 586, 422 | 6, 13, 7 | 10.4, 16.9, 11.4 |
| | fix | 1,913, 2,858, 1,907 | 920, 1,253, 880 | 266, 346, 235 | 5, 13, 7 | 10.3, 15.8, 10.9 |

With the order the active tab's first rows came as soon beside nine other tabs as alone (medians 1,840
and 1,913 ms, against the fix's 2,113 ms and the base's 1,809 ms alone), where the base took 6,172 and
5,734 ms; its refs were read after 0.8 to 1.3 s instead of 2.8 to 7.0 s. The fix's log holds the order's
two lines in each of its six launches with ten tabs, the release always for the first page: 1,589, 1,824
and 1,649 ms after the tab began opening beside nine large tabs, 1,722, 2,602 and 1,719 ms beside nine
small ones; the 5 s never came. All ten loads ended about as soon as on the base (19.4 to 24.9 s against
17.1 to 26.3 s; 10.3 to 15.8 s against 10.4 to 16.9 s). **Four at once stays** (ruling 88): the middle
value of the longest answers of the fix's three launches with ten large tabs, 230 ms, lies under the
highest of the base's three one-tab launches, 335 ms; no trial of two was made. The count of answers of
50 ms or more with ten large tabs was 5, 9 and 15 on the fix against 8, 11 and 9 on the base: the order
moves the nine openings behind the first page, it does not take their work off the window's thread.

*The alternated series* (13:44:41 to 14:51:51; `D:/Projects/Personal/phase8-work/wave4/restore/series/`:
`run_series.sh`, `series.log`, each run's series file and output, and `dropped/`;
`…/wave4/restore/series_summary.py`). The command, in each build's worktree, makes one counted run of M2
and one of M3, each after a warm-up launch of its own (four starts of the app):

`VISUALCOMMIT_PERF_RUNS=1 bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-method "*Phase8aPerformance.M2_*" --filter-method "*Phase8aPerformance.M3_*"`

Its file holds M2's and M3's lines alone; a run took 62 to 112 s. Before each run the script read what
the scheduler had due in the next ten minutes and, for what was due within five, waited until its time
had passed (ruling 92: `ActionCenterDeferralTask` at 13:50, 14:05, 14:20, 14:35 and 14:50, `Office
Actions Server` at 14:00, Zoom's updater at 14:17, `Office Serviceability Manager` at 14:33:56,
`\EasyDuplicateFinder` at 14:42), and after each run what had run since it began. A run then began 7 to
29 s after such a task's time; the script did not check that the task had ended, as the probe's session
did, and the reading after a run cannot show a task that started before it: the fix's run of pair 9,
whose M2 and M3 are the slowest the two bounds below are drawn from, began 7 s after
`ActionCenterDeferralTask` was due. Nine pairs were taken, the base first in each. Four were dropped and
taken again, because a task that the scheduler had not shown as due ran during one of their two runs:
pair 1 (`\Microsoft\Windows\Flighting\OneSettings\RefreshCache`, 13:50:58, in the fix's run), pair 4
(`\Microsoft\Office\Office Feature Updates`, 14:11:00, in the last second of the fix's run), pair 6
(`\Microsoft\Windows\ConsentUX\UnifiedConsent\UnifiedConsentSyncTask`, 14:23:32, in the base's run) and
pair 8 (the same task, 14:42:16, in the fix's run). `\Microsoft\Windows\Location\Notifications`, which
ruling 92 leaves out, ran during no run.

| Pair | Base: M2 (ms) | Base: M3 (ms) | Fix: M2 (ms) | Fix: M3 (ms) | |
|---|---|---|---|---|---|
| 2 | 5,179 | 7,054 | 5,580 | 7,068 | kept |
| 3 | 4,753 | 8,428 | 5,736 | 6,876 | kept |
| 5 | 6,143 | 10,428 | 4,609 | 5,223 | kept |
| 7 | 4,877 | 10,165 | 6,555 | 6,196 | kept |
| 9 | 4,942 | 10,078 | 7,563 | 7,077 | kept |
| 1 | 7,374 | 10,252 | 6,683 | 5,450 | dropped |
| 4 | 5,508 | 7,604 | 4,603 | 5,067 | dropped |
| 6 | 7,605 | 10,821 | 5,058 | 4,532 | dropped |
| 8 | 4,833 | 9,249 | 6,167 | 4,605 | dropped |
| The five kept: median (range) | 4,942 (4,753 to 6,143) | 10,078 (7,054 to 10,428) | 5,736 (4,609 to 7,563) | 6,876 (5,223 to 7,077) | |

**The rule** (D457 (5), ruling 89), on the five kept pairs: the fix's M3 median, 6,876 ms, is at or
under 1.25 times its M2 median (5,736 ms: 7,170 ms); the base's M3 median, 10,078 ms, is above 1.25
times its M2 median (4,942 ms: 6,177.5 ms); and the fix's M2 median lies within the base's range (4,753
to 6,143 ms). **Proven, as it was recorded on 2026-11-23; the third condition is not shown by this
series ("The proof is taken again", below; D461).** The first condition holds by 294 ms, and by about as
much counted from the window's opening (309 ms: 2,511 ms against 1.25 times 2,256 ms, 2,820 ms): the
margin is narrow, the effect is not. The window's own opening, which comes before git is looked for and
which the order does not touch, took 2.7 to 4.7 s in the kept runs. Counted from it, the active tab's
first rows came after 1,939 to 2,699 ms with the order (median 2,511) and after 4,155 to 6,789 ms
without (median 5,730); M2's after 1,801 to 3,061 ms (2,256) and 1,811 to 2,340 ms (1,963). The four
dropped pairs read the same way: the base's M3 from 7,604 to 10,821 ms, the fix's from 4,532 to 5,450
ms. The working set after the ten loads was 779 to 793 MB with the order and 804 to 823 MB without.

**What the proof leaves open.** The fix's M2 median lies 794 ms above the base's, and its one-tab clock
in the probe about 0.3 s above (medians 2,113 and 1,809 ms). A start with one restored tab makes no
order: `InitializeAsync`'s other branch asks for the openings with the statement of before, word for
word. On that path the fix adds `FirstPage` (one more task per view model, completed at the first page
or the first load's end, with a reference check in the page action of every load), the null checks of
the window's order in `Activate`, `CloseTab` and `CloseAll`, and a `try` and `finally` round the start's
await; none of them waits or starts a process. About half of the gap comes before the window opened: it
opened 416 ms later in the fix's kept one-tab runs than in the base's (medians 3,543 and 3,127 ms),
where the fix runs nothing new but one assignment. Counted from the window's opening, the fix's one-tab
first rows came sooner than the base's in four of the nine pairs and later in five (medians of all nine
2,193 and 1,999 ms), and the base's own M2 read from 4,753 to 7,374 ms that hour in its runs that met no
task. So the lead reads it as the laptop's spread; the review before the gate looks at the one-tab path
once more (status.md's step 19). It did: the next paragraph.

**The proof is taken again** (D461, 2026-11-24; the review before the gate, performance-restore-rows-1
and -2). The review found what the table above does not say. Pair 5's base run began at 14:11:15, 15 s
after `\Microsoft\Office\Office Feature Updates` started at 14:11:00, the task for which pair 4 was
dropped; the reading after a run listed only tasks that started at or after the run's begin, so it read
"nothing"; and the series' script waited for no task's end, as the paragraph on the series says above
(the check it gained afterwards, for a task whose time it had waited for, would not have covered this
one either). That run has the base's highest kept M2 and M3 (6,143 and 10,428 ms), and its window opened
after 3,803 ms where the other four kept base runs of M2 read 2,765 to 3,216 ms. Without it the base's
M2 range is 4,753 to 5,179 ms, and the fix's M2 median, 5,736 ms (6,145.5 ms with the pair dropped
whole), lies above it: the third condition is not shown. The first two hold without the pair: the fix's
M3 median 6,972 ms against 1.25 times its M2 median, 7,682 ms, and the base's 9,253 ms against 6,137 ms.
So the series is taken again before the gate: the same two builds, ten pairs, the builds' order
alternating by pair, with a script that before every run waits out what is due within five minutes, any
task that started in the last five minutes and still runs, and 90 s after any task's start, and that
reads the scheduler after a run from 60 s before its begin
(`D:/Projects/Personal/phase8-work/wave4/restore/series2/run_series2.sh`). D457 (5)'s rule and its
consequence apply to the ten kept pairs; the outcome is recorded here. The two bounds below stay until
then: their values come from the fix's run of pair 9, which began 7 s after a task's due time whose end
was not checked, and the "fourteen runs that met no scheduled task" count that run and pair 5's base
run, so D461 (4) has a bound raised when a kept run of the retake passes it and none lowered.

**The series taken again: proven** (the lead, 2026-11-24, 17:10 to 18:45, the owner told; D467). The
same two builds, ten pairs, the builds' order alternating by pair, each run after the script's waits
(what is due within five minutes, a task started in the last five minutes that still runs, 90 s after
any task's start), the scheduler read after each run from 60 s before its begin. Pairs 3 and 5 were
void: OneDrive's update task (17:23:01) and Windows' `Location\Notifications` (17:23:27) started during
pair 3's base run, and `Location\Notifications` (17:53:31) during pair 5's run of the order; they were
taken again as pairs 13 and 15. Every kept run's reading shows no task. Milliseconds, one counted run of
each measure per command, each after its own warm-up launch:

| Pair | Base began | Base M2 | Base M3 | Order began | Order M2 | Order M3 |
|---|---|---|---|---|---|---|
| 1 | 17:10 | 3,016 | 4,917 | 17:11 | 4,520 | 3,688 |
| 2 | 17:21 | 5,535 | 8,427 | 17:20 | 3,004 | 3,243 |
| 4 | 17:50 | 3,179 | 5,731 | 17:36 | 5,328 | 3,998 |
| 6 | 18:06 | 5,150 | 7,356 | 18:05 | 2,978 | 3,345 |
| 7 | 18:08 | 3,813 | 6,820 | 18:09 | 3,874 | 3,681 |
| 8 | 18:11 | 3,807 | 7,131 | 18:10 | 3,681 | 3,755 |
| 9 | 18:22 | 3,741 | 7,073 | 18:23 | 3,631 | 3,933 |
| 10 | 18:25 | 4,571 | 9,026 | 18:24 | 3,811 | 3,953 |
| 13 | 18:27 | 3,621 | 7,293 | 18:35 | 3,026 | 3,207 |
| 15 | 18:36 | 5,156 | 9,032 | 18:43 | 2,953 | 3,173 |
| 3, void | 17:22 | 3,503 | 6,284 | 17:35 | 3,014 | 3,503 |
| 5, void | 17:51 | 5,814 | 8,005 | 17:52 | 3,496 | 3,568 |

On the ten kept pairs the base's M2 has the median 3,810 ms (3,016 to 5,535) and its M3 7,212 ms (4,917
to 9,032); the order's M2 3,656 ms (2,953 to 5,328) and its M3 3,684.5 ms (3,173 to 3,998). **The rule's
three conditions hold:** the order's M3 median lies under 1.25 times its M2 median, 4,570 ms; the base's
M3 median lies above 1.25 times its M2 median, 4,762.5 ms; and the order's M2 median lies within the
base's range. Less the window's opening, the ten tabs take a median of 1,382.5 ms with the order against
4,755.5 ms without it, and one tab 1,446.5 against 1,456 ms: the order makes no difference with one tab,
which is what the review doubted. So the order stays merged and these numbers replace the first series'.
The two bounds stay (D461 (4)): no kept run passed one (M2's 9,500 ms against 5,535 at most; M3's 8,900
ms against 3,998 at most with the order), and none is lowered on one evening's series. The times are
lower than the first series' because the laptop was quieter, not because the builds differ: on
2026-11-24 Adobe's Desktop Service was found to have used a full processor core without pause since
2026-11-11, through the first series and every earlier measure of this phase; by the retake it had
ended, and Snagit's editor, which used a full core at 17:04, did so for about nine minutes more, which
covers pair 1's two runs. The conditions hold without pair 1 as well (3,681 under 4,539; 7,293 above
4,766; 3,631 within 3,179 to 5,535). The series' files:
`D:/Projects/Personal/phase8-work/wave4/restore/series2/`.

**The bounds after it** (ruling 93; D458; the commit `23bea54`). M3's: 8,900 ms, the slowest of the five
counted runs with the order (7,077 ms) times 1.25, rounded up. M2's: raised from 6,100 to 9,500 ms, as
D457 (3) provides: the unchanged build's M2 passed 6,100 ms in a series taken as D457 (2) says (6,143 ms
in a kept pair, 7,374 ms in pair 1), and so did the fix's on the same path (6,555 and 7,563 ms). The new
bound is the slowest of the fourteen runs that themselves met no scheduled task, on either build, 7,563
ms, the fix's, times 1.25, rounded up; both builds count because a one-tab start makes no order, a
reading the review before the gate checks with the fix's higher M2 (from the base's runs alone, 7,374
ms, the bound would be 9,300 ms). A bound of that width catches only a gross slow-down of the start; a
suspected one is settled as D436 asks, by the old and the new build run alternately.

**Tasks the scheduler does not announce.** Four of nine pairs met a task that showed no next time within
the reading, or ran before the time it showed: a laptop left untouched for a series invites them (D457
(1); CLAUDE.md's note). The reading after each run found them; the readings before cannot. The takeover
lasted from 13:36 to 14:52, the probe 8 minutes and the series 67 with its waits and its four pairs
taken again, where 14.7 had estimated about 50 minutes in all.

**What reopens the backlog rows** (plan.md's Backlog). Pull's batch: a rested median of about 600 ms,
or the owner (D457). The reload: D457 and the row name no measure; a change to it amends D47 or D52,
and design 10.3.6's step 3 sent it to the backlog because no stall was seen. Background tabs in
summary mode: the row names none; ruling 76 orders the openings instead.

**The one cost D457 records for the reload**, in the backlog's row: an operation that moves a ref
keeps its running text until the reload ends, because the queue awaits the refresh
(`OperationQueue.cs:603-617`), so in a 100,000-commit history a fetch shows as running for about 6 s.

**M1 (Q1)** is not in the series: phase 1's real-window pass asserts it at every gate
(`Phase1RealWindowPass.Checks_8_and_9_the_100k_commit_repo_and_Q1`: the first rows within 2,000 ms,
the frames' 95th percentile within 8 ms and the longest within 33 ms, D50), and the gate's pass keeps
it there alone (D436). That pass, like the series, starts the app from Git Bash, whose PATH finds git
itself (`ucrt64\bin\git.exe`), where a user who starts the app from the desktop finds `cmd\git.exe`,
Git for Windows' launcher, which starts git as a child. By the tab's clock Q1 was 1,771 to 2,813 ms in
the probes (1,970 ms in the stall probe of 00:59), against 1,400 to 1,827 ms in the last gates' passes,
so the pass does not measure what an installed user gets (D457): the review before the gate has it
(status.md's step 19; open point 98).

## Found by the gate

Faults the gate found, and the commit that fixed each.

- **The first-run screen's path broke inside a folder name in the real window** (the first counted
  round's inspection of `f5a-too-old` and `f6a-config-fault`; D472, design 13.1's ruling 115).
  `GitSetupPath` is a `PathTextBlock`, which ends a path at white space, D227's rule for a path
  inside running text; the stand-in's path holds a space (`…\Visual Git\…`), so the rest of it broke
  like running text, after the hyphen of `net10.0-windows`. A user meets it with a long git path
  that holds a space. Fixed at `fe3f35d`, `f337fbf` and `6fa567f`: `PathTextBlock.IsOnePath`, off by
  default, marks the whole text as one path, and `GitSetupPath` sets it; merged at `ee3cdc4`.
  `PathTextBlockTests` has 17 tests, 8 of them new
  (`As_one_path_the_stand_ins_path_breaks_only_after_a_separator_at_the_first_run_screens_width`
  among them), and
  `GitSetupViewModelTests.The_screens_path_breaks_only_after_a_separator_also_across_a_space_and_a_hyphen`
  holds the view at the screen's width. The round ran again, and in the two captures of 2026-11-27
  the path breaks only after its separators.
- **The real-window harness's wait let a failed look of UI Automation end a check** (the first pass
  of the counted round of 2026-11-27, on `0f9099a`, phase 3's `Check_22_remotes_dialog`; D473,
  design 13.1's ruling 116): a fault of the harness, not of the app. Fixed at `664a973`, `7e6d851`,
  `14592aa`, `c8d6aa1` and `df263aa`: `RealApp.WaitFor`'s looks follow `RealApp.Poll`, which takes a
  look that fails as `RealApp.IsFailedLook` says as "not yet"; merged at `750eb33`.
  `WaitForRuleTests` holds the rule with no window. The pass ran again alone, as D246 allows, and
  passed.
- **The guide's pictures showed at twice the app's size on a display at 100 %, and one alt text
  named a path the site's picture does not show** (the lead's check of the guide's site; D471,
  design 13.1's ruling 114). Each of the 92 image tags now carries `width`, half its picture's pixel
  width, and the settings page's Git picture's alt text names no path: corrected in docs at
  `6035e71`.

Found after the counted round of 2026-11-27, by the owner's first check by hand and by the work on
its fix (2026-11-29 to 2026-12-01), and fixed:

- **Narrator spoke no row of the graph** (the owner's first Narrator listen, 2026-11-29: steps 1 to
  6 answered DIFFERENT, "No item in view" at step 2 and nothing on any key at steps 3 to 6; "Checks
  by hand"; design 13.1's ruling 117). The selected row was a live region below the graph's list,
  and Avalonia 12.1.3's Windows bridge passes a peer's events on only through a node that a client
  made by reaching the element; Narrator never reads below the focused list, so nothing was raised
  that it heard (launch 13 had passed because it read the row before it listened). With no row
  selected the focused graph had no item, of which Narrator said "No item in view". The cold
  listener, written for it, reproduced the silence on `750eb33`'s code. Mended by D474 (1) and D481:
  the row takes the keyboard focus through two invisible cursors of the graph, the entry row while
  none is selected; built in the package rows, merged at `bcea692`, its proof merged at `9d469b0`.
- **What takes no focus was never heard either** (the investigation of 2026-11-29 after the listen:
  the status bar's start and result, the row moved with the focus elsewhere, the command palette's
  highlighted entry, the first-run screen's title and error line, the notice's status; the cold
  listener's base run). Mended by D474 (2) and D475 to D483: on Windows 10 1709 and later these are
  announced by a UI Automation notification from a hidden child window's provider of the app's own,
  their live regions kept where there is no such backend; built in the package speech, D483 (the
  `Ready` that ends an announced wait) among it, merged at `36af018`. D484 (nothing held while no
  client listens), built with them, was taken back by D486.
- **No focus event reached a client at the resolver's close** (launch 13's first real run after
  proof's merge, 2026-11-30, on `bab03e2`; design 13.1's ruling 122). The focus was placed on the
  working-changes row as designed; Avalonia 12.1.3 drops an automation peer's link to its parent
  when the parent's children are read again while the peer's control is hidden, and never looks
  for it again, so the row's route ended below the window and its focus event found no root. The
  fault is older than the rows, and a screen reader's user meets it at the first close of the
  resolver (D485). Mended by D485: before each focus event the app mends the
  route of the control that takes the focus (`AutomationRoute`), merged at `594956e`; launch 13
  passed alone on 2026-12-01 ("The real window (part U)").
- **The first-run screen's texts were lost at a start** (`Cold_first_run` in the cold listener's
  first whole run on the fix, `ccd0c36`, 2026-11-30, and in one of three repeats; design 13.1's
  ruling 123). The title and body were raised before the client's connection to the app was made:
  in the spike of 2026-11-30, with a listener registered before the start, the first raises after
  the window showed reached nobody and the later ones were heard, and no raise during which UI
  Automation did not consult the sender's provider was heard (338 of 338). Mended by D486: the
  start texts are raised again every 150 ms, in front, until a raise of each is consulted, for at
  most 10 s in front; merged with `start`'s product at `47a9ed6`. On 2026-12-06 D490 retired that
  rule: Narrator spoke no start text in the second and third listens, delivered as each was, and a
  start whose focus is given to the screen's first button asks none (design 15.13).
- **Texts held for the front were never released when a window that started behind another was
  clicked to the front** (the first real runs of `start`, on a scratch merge, 2026-12-01: four
  starts behind, the held texts released 75 s later at another activation; ruling 124). Such
  a window is told it is active at its start, and at the click Windows sends it `WM_NCACTIVATE` 1
  alone, so Avalonia's `Activated`, on which the release hung, never came. A user meets it when the
  app starts while another window keeps the front. Mended by D487: that message is a second signal
  for the release; merged at `47a9ed6`, with `Cold_first_run_behind` in the proof at `933d800`.
- **A consult of four calls was taken for a delivery** (`Cold_rows` then `Cold_first_run` on a
  scratch merge, 2026-12-01: one start of three raised both texts into a connection half made, four
  calls, `OOHO`, ended them and lost them; design 13.1's ruling 125). Mended by D488: a start text
  ends at a raise with a delivery's calls, or when a contact with the sender follows a partial
  consult, else it is said again, with a bound of twenty such looks (ruling 126); merged at
  `47a9ed6`, with `Cold_first_run_registering` in the proof at `933d800`. D490 retired it with D486
  on 2026-12-06; `Cold_first_run_registering` holds the start focus since.
- **Phase 7b's `Check_A14_each_switch_saved_alone` read the session's account before the session had
  set it** (CI's run 46553082461 of proof's merge, attempt 1, the floor's job). The check's fault,
  not the app's: the hosting session writes the account's record and only then sets the account in
  memory, and the check waited for the file alone. Mended at `cd6d96a`: the step waits for the
  session's account, then reads the file once; tests only. CI's run 46563744808 is green.
- **Tests of the package's own that failed while the app was right**: a fact of speech's asserted
  that a thread-pool task ran on another thread than its own (CI's run 46487247403, four jobs),
  rewritten to call from a thread of its own; and `PaletteSpeechTests`' facts 3, 4, 7 and 9 and part
  U's method 4 failed on a slow machine, Avalonia's headless dispatcher running a due timer between
  two sends, now judged by a bound (design 13.1's ruling 121; part U's U4). Tests only.

Found by the owner's second and third listens (2026-12-06), and mended:

- **An Enter on "Check again" was answered by silence** (the owner's second listen, 2026-12-06, on
  `c7a4509`, step 21; design 13.1's ruling 128, 15.12.1). Twelve searches, each ended on the state
  it began on, and Narrator said nothing at any: D476 asked for nothing there, because the focus
  event onto the button would speak, and that event, onto the element Narrator was already on, was
  raised and not spoken (that Narrator says nothing at such an event is inferred from this listen).
  A user meets it at every press of "Check again" that finds no git again; the single-instance
  notice's second unanswered try rested on the same premise. Mended by D489: the title is announced
  after a search that ends on the state it began on, and the notice's status after every unanswered
  try; at `d7b7c0c`. Heard in the third listen (2026-12-06, on `8a14f52`'s build): each press
  answered once, "VisualCommit needs Git". The step's other finding, "No advanced information
  available" on Narrator+0 where the title was expected as the button's description, has no cause
  established (15.12.5); the fourth listen did not write Narrator+0 down at that button (ruling
  134).
- **Narrator spoke the first-run screen's start texts at no start** (the owner's second listen,
  2026-12-06, on `c7a4509`, step 20: four starts, and the speech recap "VisualCommit window, New
  tab, button," and nothing after it; the third listen's start at 12:05 and the probe starts of the
  same sitting; design 13.1's rulings 129 and 130, 15.13.1). At each start the title and the body
  were raised and taken by a client, as D486 to D488 required, and Narrator spoke neither. The probe
  starts showed that Narrator speaks no notification of a window that has just come to the front for
  some seconds (4.3 s in one start, about 5.8 s in the other) and that nothing the app sees marks
  that moment, so no rule on the notification's route can say a start text when Narrator will speak
  it; and nothing had the keyboard focus at a start. A screen reader's user met it at every start on
  the first-run screen. Mended by D490 (design 15.13): the screen's first button takes the keyboard
  focus at a start, the screen a group named by its message, so that the focus carries the showing,
  and D486's and D488's rules retired; `focus` and `retire` merged at `bcc4a40`, `cold` at
  `1e13baf`, ruling 131's fix at `140d794`. Heard in the owner's fourth listen (2026-12-06, on the
  Release build of `140d794`): at a start in front Narrator says the window, the group's whole
  message and "group", then "Install with winget…, button", once (design 13.1's ruling 134).

Found by the owner's fourth listen (2026-12-06), its mend designed before its code:

- **A start behind another window was narrated while the window was behind** (the owner's fourth
  listen, 2026-12-06, on the Release build of `140d794`, step 20b; design 13.1's ruling 134). D490
  gave the first-run screen's start focus at the same moment whether or not the window was in front
  (its S2), since Avalonia holds a window that started behind another active; Narrator spoke that
  focus event at once, the window, the group's message and the button, while another program's
  window was in front and had the keyboard. A user meets it when a start is followed at once by a
  click into another window; a key pressed on the button Narrator named would act on that other
  window. The probe build's start that gives the focus only once the window is in front was heard in
  the same sitting: nothing while behind, the words as the window came to the front. Its mend is
  D492, designed before its code (design 15.14): the start focus waits for the front. It was merged
  on 2026-12-07 as `109ce4c` and `3d318ee` (design 13.1's rulings 136 and 137), and the cold
  listener's start kept behind met nothing of the app's while behind on it. Heard mended in the
  owner's fifth listen (2026-12-30, on the Release build of `f8a8605`): the sitting's one start
  without git waited 17.9 s behind another window by the app's log, and the owner heard nothing of
  VisualCommit meanwhile, and the window, the group's message and the first button as the window
  came to the front (design 13.1's ruling 138).

Found by the gate and fixed by no commit:

- **The first counted round's default run, first attempt, lost two projects to the hang watchdog**,
  with no assertion failed, while other work of the lead's ran beside it on the laptop; the cause is
  not established (ruling 115). The lead's rule from it: nothing runs beside a counted run on the
  laptop. The second attempt, alone, and the default run of 2026-11-27 passed with no watchdog stop.
  What would reopen it: a watchdog stop in a counted run that ran alone (ruling 115), which came in
  the last round (below).
- **The laptop**: Snagit Editor, the owner's program, held one processor core for about 23 hours on
  2026-11-26 and stopped by itself minutes before the first counted round's pass (ruling 115); the
  counted round of 2026-11-27 ran without it. Q1 read 1,912, 1,938 and 1,626 ms in the three passes
  of 2026-11-26 and 2026-11-27, on code that is the same for it (ruling 116; plan.md's risk 10).
- **Two faults of the lead's own agents**, told to the owner (ruling 115): the builder of the
  session for the checks by hand started the app on the owner's desktop by mistake, two windows on
  throwaway data folders for about 35 s (2026-11-27, 00:06), then closed them and removed what they
  wrote; and the fix's two readers ran their experiments in one worktree at the same time, so the
  final check ran alone afterwards and repeated every mutation. A reader that changes files to prove
  a test gets a worktree of its own, or the readers run one after the other.
- **Two pictures with two states on the same code** (design 13.1's rulings 116 and 122, found while
  the fix's classes ran alone, 2026-11-30): part U's `u3b-stage-row-names` differs from the gate's
  file by 8 pixels one level apart at the Flat toggle's corners, and phase 4's `b6a-commit-menu`,
  when its check or its class runs alone, by 4 pixels of 770,000, each one level in a channel, at
  the commit menu's corner and right edge; no merged change made `b6a`'s (the same file comes at
  `6120f86`, the commit of the gate's list; the gate's whole runs of 2026-11-26 and 2026-11-27 gave
  the other state, and the last round's default run, one project at a time, gave this one). Ruling
  116's kind: a comparison does not take either for a change of the look.
- **A leftover file search of one of the lead's agents held a processor core** from 19:34:13 on
  2026-11-30 until the lead stopped it at 21:43 (design 13.1's ruling 123). The real-window runs of
  that evening after 19:34 (phase 8a's and phase 6's parts, the first-run fact's three repeats, the
  end of the lagged list) were made under it. Every agent is told since never to search a whole
  disk.
- **Left for plan.md's Backlog**: for phase 8b, the other places of a path that D472 names (a path
  inside running text in a plain text block, a tooltip whose text is a path alone, a UNC path
  written with forward slashes) and a test that holds the guide's image widths (D471); with no
  phase, the harness's leftovers that D473 names (about 70 wait conditions that reach `Find` or a
  LINQ `Single`, the loops that act and read between their actions, the reads after a time-out in
  some catch blocks, and FlaUI's `CheckBox.IsChecked` and `TextBox.Text` on an element that has
  gone).

Found by the last round (2026-12-30 to 2027-01-01), none of it a fault of the app, and fixed by no
commit:

- **The hang watchdog stopped two of the round's three default runs**, with no assertion failed and
  nothing of the lead's beside them (design 13.1's rulings 139 and 140): with four projects at once
  `VisualCommit.Git.Tests`, where `git mergetool --tool-help` ran past its own limit of ten minutes,
  and with two at once `VisualCommit.App.Tests`, in one of `UndoStepTests`' long undo chains, 181 s
  counted. The laptop was slow, not the code: alone, minutes after each run, the call took 55 s and
  the test 40.6 s, and in the first attempt the other twelve projects took 1.1 to 3 times their
  times of 2026-11-27. The third attempt, one project at a time, passed on the same code; no test
  and no limit was changed for it. That the laptop's dock was the cause, as it was of Q1's (the next
  item), is likely and not tested. Ruling 140's three proposals to the owner are withdrawn: the
  script keeps its four projects at once and every limit stays, and a gate's default run is made off
  the dock (D493). What it takes so with today's 9,192 tests is not measured.
- **Q1 took more than its two seconds while the laptop stood on its dock** (the round's first
  real-window pass, on `68e13d1a`, 2026-12-31: 3,023 ms in phase 1's
  `Checks_8_and_9_the_100k_commit_repo_and_Q1`; rulings 141, 143 and 144). Settled with no change to
  the code, the check or its limit. The build of `750eb33`, which had read 1,626 ms on 2026-11-27,
  and the round's, run by turns, both read between 2,817 and 3,809 ms, so the code was not the
  cause; a restart of the laptop did not mend it (3,138 and 2,542 ms); off the dock, on its own
  charger and its own screen, Q1 alone read 1,400 and 1,098 ms, and the whole pass, taken again
  there, passed with Q1 at 1,862 ms. On the dock this laptop's processor does not go above its base
  speed. Two readings do not tell the two states apart: Windows' event 37 ("limited by system
  firmware"), which its log has every day since 2026-11-11, and the counter `% Performance Limit`,
  89 in both. The counter `% Processor Performance` with one busy thread does, in 15 seconds: about
  100 % on the dock and about 190 % off it. The rule for the runs from now on is D493 ("Run", "The
  laptop").
- **GitLab's merge requests have a member that its fake does not send**, `lock_version` (the live
  command's run of 2027-01-01, `Check_2b_probes`; "Live command"). The app ignores the members it
  does not know, and every test passed. The fake is code and is not changed after the gate's passes:
  phase 8b brings the member into it with its first run of the live command (D335).

Beyond these the last two rounds found nothing: in each the runs that stand passed, the default run,
the real-window pass and the live command, and the inspection passed every picture ("Run"). What the
owner's fourth listen found is above, and the fifth, on 2026-12-30, found nothing more.

## Could not run

Checks or parts of the gate that could not run on the Windows machine either, why, and what that
leaves unproven. A real-window check that was not run only because the session was not on Windows
does not belong here: it stays "Not run: needs Windows" in the table, and the gate is unfinished
until a Windows session has run it.

Nothing of the gate's automated part: in the last round the default run on `68e13d1a` and the
real-window pass on `d89af2ee`, the Gate commit, ran in full on the Windows machine (D246), and so
did the live command on `d89af2ee`, as it had on 2026-11-27. What the plan allows to be missing,
what lies outside the gate, and what the owner's listens leave unproven:

- **The 1920×1080 real window**: phase 0's check D and A1's capture at that size (`a3a-about-1920`
  in the real window). A 1920×1080 window does not fit the work area of 1500×952 logical pixels at
  200 % (run.txt of phases 0 and 8a, in the last two rounds), so that size is proven by the scripted
  pass alone (phase 0's check D, phase 8a's A3), as the plan allows. No other step of any phase's
  run.txt is marked "not run".
- **The performance series** (`Phase8aPerformance`, its five facts): opt-in and no part of the gate
  (D457), so each pass skips them by design; its measures are in "The performance series".
- **The real window on macOS and Linux**: the pass is Windows' alone. CI runs the scripted pass on
  both ("Other platforms"); what only a person on a Mac sees is in "macOS checklist for the owner",
  for phase 8b's gate.
- **The owner's Narrator walk-through by hand**: taken in five listens ("Checks by hand"). The
  fifth, on 2026-12-30 on the Release build of D492's merged code (About: 0.1.0 (f8a8605)), which is
  the Gate commit's code, heard mended the start behind that the fourth had found (2026-12-06;
  design 13.1's rulings 134 and 138), and the control after it (the page's step 20c) and step 17 as
  expected. Not heard on that build: a start in front, which stands on the fourth listen, on D490's
  build, and on the cold listener's starts in front on `f8a8605` and in the last round. Without an
  answer: what Narrator+0 says after a refusal (step 21a), a question that is dropped, since nothing
  rests on it. The owner's other two, the second start and phase 6's System step, passed on
  2026-12-06 ("Checks by hand").

## Other platforms

The CI run of the gate's commit and its result in each job (the three platforms and the two bare
Ubuntu containers), and which of the screenshots CI took on macOS and Linux were opened.

CI run [47778230618](https://github.com/RahimPasha/VisualCommit/actions/runs/47778230618), on
`f8a8605`, whose code is the Gate commit's: nothing outside docs differs between it and `d89af2ee`,
and a push that changes docs alone starts no run. All six jobs succeeded at their first attempt
(2026-12-07). `windows-latest` ran 9,192 tests with 7 skipped, as the default run on `68e13d1a` did;
the other five ran 9,189, with 3 skipped on macOS, 4 on `ubuntu-latest` and 7 in each of the three
containers; none failed, and the keychain steps passed. The Test steps took 44 min 43 s on Windows,
46 min 14 s on macOS, 5 min 39 s on `ubuntu-latest`, 8 min 35 s in the floor's job, and 5 min 45 s
(Microsoft's installer) and 7 min 4 s (Ubuntu's packages) in the two bare containers, each under
four fifths of its limit (D377; status.md's CI section). Its pictures had expired, kept for 14 days,
so the lead started the run again on 2027-01-01 for macOS's and Linux's:
its second attempt, from 22:37 that day, is green in all six jobs with the same counts of tests. Its
Test steps took 44 min 54 s on Windows, 44 min 8 s on macOS, 6 min 29 s on `ubuntu-latest`, 7 min 3
s in the floor's job, and 8 min 5 s (Microsoft's installer, .NET SDK 10.0.405) and 5 min 56 s
(Ubuntu's packages, 10.0.116) in the two bare containers; Windows ran on git 2.56.1.windows.2, the
others on the gits of the table below. The macOS and `ubuntu-latest` jobs' 1,239 pictures each were
downloaded (`D:/Projects/Personal/phase8-work/gate/ci-47778230618-2/`, with the verdicts) and
compared with the same job's of 2026-11-27: 1,165 of macOS's and 1,158 of Ubuntu's are the same
files, the 19 of part F among them in both, so the start focus given since shows nothing there. Of
the 74 and 81 that differ, 55 and 48 differ by more than 32 levels of 255 somewhere. Two Opus
inspectors, one for each job, looked at each of these 103 and at 29 and 26 of phase 8a's pictures
beside their Windows twins, and a second reader, told to refute, opened 41 whole (run
`wf_9f816996-efe`, 0.79M tokens, 9 minutes): all pass, none in doubt. They differ by temporary
folders' names, carets, the progress bar's segment and held percentages, a fake's port and the two
first-frame captures. The other 52 differ by at most 25 levels in at most 21 pixels, but for phase
3's `18b-pull-progress` on macOS (242 pixels of the progress bar, at most 3 levels); they were
judged by these numbers, and only two of them were looked at. One difference from Windows is not in
the list below, and phase 3's report has it: on macOS a Markdown heading in a diff is drawn at the
regular weight (`k6a`, `u2a`, `u3b`; the app ships JetBrains Mono's Regular face alone).

The CI run of the counted round of 2026-11-27,
[46007767846](https://github.com/RahimPasha/VisualCommit/actions/runs/46007767846), on `750eb33`,
its real-window pass's commit: all six jobs succeeded at their first attempt. Windows ran 8,936
tests with 7 skipped, the other five 8,933 (three tests are Windows' own), with 3 skipped on macOS,
4 on `ubuntu-latest` and 7 in each of the three containers; none failed. Its tests are those of run
45965143178, on `e632e72`, whose code the default run on `0f9099a` ran: the default run holds none
of the real-window project's.

| Job | Git | Job time | Test step | Keychain step |
|---|---|---|---|---|
| `windows-latest` (its "Build the opt-in projects" succeeded, 41 s, the real-window project among them) | 2.56.1.windows.1 | 48 min 53 s | 45 min 28 s | Credential Manager: the real store's class ran and passed |
| `macos-latest` | 2.56.1 | 28 min 7 s | 26 min 53 s | macOS keychain: passed, in a throw-away keychain |
| `ubuntu-latest` | 2.56.1 | 8 min 47 s | 6 min 47 s | none (the containers run the Secret Service's) |
| ubuntu 22.04 container, git 2.34 (the floor) | 2.34.1 | 9 min 44 s | 7 min 14 s | none |
| bare ubuntu container, SDK from ubuntu packages (10.0.115) | 2.43.0 | 14 min 18 s | 7 min 45 s | Secret Service: passed, under a private bus |
| bare ubuntu container, SDK from microsoft installer (10.0.404) | 2.43.0 | 9 min 49 s | 7 min 3 s | Secret Service: passed, under a private bus |

Each Test step is under four fifths of its limit (D377). The Windows Test step took 45 min 28 s,
where it had taken 34 min 2 s in run 45917903492 (nine tests fewer) and 40 min 34 s in run
45965143178 (the same tests): the runners' spread (status.md's CI section). Each job uploaded its
1,239 scripted pictures (89 of phase 8a), the same names as on this machine; all six were
downloaded with `gh run download` (`D:/Projects/Personal/phase8-work/gate/ci-46007767846/`). An Opus
inspector opened 45 of phase 8a's beside their Windows twins of 2026-11-27: 15 from each of three
jobs, spread over all eight parts.
- macOS: `a1a`, `a5a`, `f5a`, `f9b`, `f10a`, `f14a`, `i2b`, `k1d`, `k5a`, `l1b`, `l3d`, `l4d`,
  `l6b`, `l6h` and `u1a`.
- `ubuntu-latest`: `a1b`, `a5c`, `f1b`, `f6a`, `f10c`, `g1b`, `i3a`, `k2b`, `k7a`, `l2b`, `l3f`,
  `l4f`, `l6d`, `l6j` and `u1c`.
- The container with the SDK from Microsoft's installer: `a3a`, `b1-icon-sizes-dark`, `f3a`, `f8a`,
  `f12a`, `g3a`, `k1b`, `k4a`, `k8a`, `l3b`, `l4b`, `l5b`, `l6f`, `l6l` and `u3a`.

Each shows its check's state as its Windows twin does: the same layout, texts and wrapping, the same
dialogs, menus, focus and selection. They differ in the following, and nowhere else; no defect on
any platform:
- text rendering: macOS's grayscale glyph smoothing against ClearType's colour fringes, the reason
  for macOS's highest shares (`i2b` 11.6 %, `a5a` 7.0 %), where every line still breaks at the same
  word; glyph edges on Linux;
- the git version the status bar names: 2.56.1 on macOS and `ubuntu-latest`, 2.43.0 in the
  container, 2.56.0 on this machine;
- paths in each platform's form: the Git program's path (`l3f`, `f12a`, which the settings row cuts
  at its start on Linux, as built), the temporary remote's address (`l4f`) and the chosen path
  (`f3a`);
- the fake's port in `k5a`, and a caret's blink in `ubuntu-latest`'s `k7a`.

`k1d`'s menu reads Ctrl+Shift+H on macOS too: the headless command key is Control on every platform
(the conventions). Ubuntu's `f6a-config-fault`, one of the two screens D472 touched, matches its
twin: the path shown alone stays on one line.

Read before the gate:

- **macOS, phase 5's `a2d-show-reads`** (the lead, 2026-11-24; CI's run 45306019513 on `f0b4f8a`, the
  macOS job's artifact `visual-macos-latest`, kept in
  `D:/Projects/Personal/phase8-work/wave4/review/ci-45306019513-macos/`; design 3.6 and 3.8). The status
  bar reads Git 2.56.1. The activity log, "Show reads" checked, stands at its end: the last lines of the
  refused checkout's output, that operation's own last calls at its depth (`git rev-parse HEAD
  --symbolic-full-name …`, `git for-each-ref`), and then the reads that "Show reads" adds: `git status`,
  `git diff-tree`, `git for-each-ref`, `git config --null --get-regexp ^remote\.` (exit 1), `git stash
  list`, `git symbolic-ref -q HEAD`, `git rev-parse -q --verify HEAD` and `git status`. The laptop's
  picture has the same rows without the first `git status`; why the macOS log holds that one read more
  was not looked into. Neither shows the tab's opening, whose reads lie far above, so the picture does
  not show `git rev-parse --path-format=absolute --git-common-dir`, which design 3.6 expected to see
  there. The call itself is held on macOS by
  `ActivityLogViewTests.A_repository_opened_through_a_link_shows_its_openings_reads_under_Show_reads`,
  which is in App.Tests, whose run passed in that job (the job's log gives results by project: 8,563
  tests in all, none failed, three skipped, the keychain's).

## macOS checklist for the owner

A short list of things to try by hand on a Mac for this phase.

To try by hand on a Mac at phase 8b's gate, on 8b's installed app, and line 5 also on the app
started from the repository (phase 8a ships no package). CI runs all eight parts headless on macOS
with fakes; these are what only a person on a Mac sees. Design 0.5, 4.6, 4.9, 5.9, 7.9 item 6 and
8.9 item 2 and ruling 85 send them to phase 8b's Mac checklist, and the close names them in
plan.md's phase 8b (its item "From phase 8a, by hand"):

1. **A second start** (D421; design 0.5, 4.6, 4.9). Start VisualCommit, then start it again on the
   same data folder, once with `open -n` and once from Terminal, with another window in front of the
   first. Expected: the second start shows no window of its own and ends by itself; macOS brings the
   first window forward; the first's log has `A second VisualCommit (process …) started on this data
   folder: answered activated.` and the second's `VisualCommit already runs on the data folder …
   (process …); it was asked to come to the front, and this start ends.` That proves the
   single-instance socket under a real `TMPDIR` (`VisualCommit-<16 hex>` there, or under `/tmp` when
   that path would pass 100 bytes).
2. **About in the application menu** (D409; design 8.3.3, 8.9 item 2). Open the application menu.
   Expected: one item `About VisualCommit`, and no `About Avalonia`; it opens the settings screen on
   About; Hide, Show All and Quit are still there.
3. **F1** (ruling 85; open point 109). On a Mac keyboard press Fn+F1, or F1 where "Use F1, F2, etc.
   keys as standard function keys" is on. Expected: the default browser opens the guide's start
   page, `https://rahimpasha.github.io/VisualCommit/`, once. Then Cmd+, , `Keyboard shortcuts`: the
   last group, `Help`, has its one row `Open the user guide` · `F1`, and under it the note `On a Mac
   keyboard F1 needs Fn unless "Use F1, F2, etc. keys as standard function keys" is on.`
4. **The first-run screen's Command Line Tools** (F9; design 5.9). On a Mac without the Command Line
   Tools (`xcode-select -p` fails, and `/usr/bin/git` is Apple's shim), start the app. Expected: the
   first-run screen `VisualCommit needs Git` with F9's macOS body and guidance; `Install the Command
   Line Tools` starts `/usr/bin/xcode-select --install` with no question of the app's, and macOS's
   own installer asks to confirm; `Copy` puts `brew install git` on the clipboard. Once the tools
   are installed, `Check again` finds `/usr/bin/git` and the screen goes.
5. **The icon in the Dock** (design 7.9 item 6). Start the app unbundled (`dotnet run --project
   src/VisualCommit.App`) and look at the Dock, then the installed app. Expected: the owner's mark,
   Lens, not .NET's default icon. On macOS 26, note whether the Dock draws
   `assets/brand/icon-macos.svg`'s squircle inside its grey plate: design 7.3 does not promise that
   it escapes it, and phase 8b's layered `.icon` is the remedy (D447).

The same plan.md item adds one line for Linux, not for a Mac: X11's window icon, by hand or through
WSL.

## Open points

What the lead settled, then where the design is silent or leaves a value to its builder about parts L
and I, with the reading this report takes; then parts F, K, B, A, U and G, each under its own heading,
their points numbered on. The builder of the part, or the lead, settles each open point before the
part's merge.

Settled by the lead on 2026-11-20. Where this report's first draft found the design at odds with
itself, the lead ruled and corrected the design; the report follows each ruling:
- **L6's pictures.** One picture per state, `l6a` to `l6m`, `l6a` to `l6c` being 2.5's a) to c), as
  the real window names them; `l6h` is the file history's row, not the light sub-step (design 2.5).
- **A box in the real window.** The real window reads the text typed into the focused `FilterBox`,
  less the caret's column, and every other box unfocused (design 12.3.3). Text is typed into
  `FilterBox` in launch 1 alone, so the reads are L1's `sea` (`#E4E7EC`) and L2's (`#1B1F27`), both
  in launch 1 (12.3.4 launch 1).
- **I2's real captures.** Three, `i2a`, `i2b` and `i2c`, each compared with its folder line masked
  (design 4.7, 12.3.4, 12.5).
- **I2's input.** In launches 5 and 6 the real window presses Try again with a real Enter, as the twin
  does (4.6), so the focus frame in `i2b` and `i2c` matches. Because a real key goes to the foreground
  window and the test host is not the foreground process (4.3.3), each launch first asserts that the
  notice is the foreground window and that Try again has the focus, clicks the notice's title bar if
  not, and fails before any key if it still does not hold (design 12.3.4 launches 5 and 6).
- **The notice's help text.** The window's `AutomationProperties.HelpText` is the body followed by the
  platform's sentence, one space between (design 4.3.4); its automation name is the heading. D448's
  "its heading and its body" is read so.
- **The fake try.** `InstanceNoticeHost.Show` takes the platform, the folder and the theme, and §4's
  builder may add optional parameters after them, such as the try that I2 holds and answers (design
  1.11). Part I needs only that a try can be held, then answered `NoAnswer`, and that a check can see
  it was never asked.
- **8a's own pictures that later packages change** (design 0.7, corrected the same day):
  `l3a-palette-placeholder` in the palette's scroll thumb, which §8's and §11's commands move (ruling
  54), and `l3f-settings-name-placeholder` in the settings screen, where §5's Git program row and §8's
  About nav button land (rulings 40, 3). The lead's `--expected` file for each of those merges names
  them.

Still open:
1. **L1's and L2's focused empty box** has no picture in 2.5; its ink is read on an unsaved frame
   (`app.Capture()`).
2. **L4 b's entry.** 2.5 says "a destructive entry highlighted". This report types `delete main` and
   takes its first row, `Delete main on origin…` · `origin/main`, as phase 6's K10 lists it on "ops"; the
   builder confirms the rows on "graph".
3. **L6 e's and f's routes.** "`main` compared with `origin/main`" is taken as From `origin/main`, To
   `main` (the drop's `Compare main with origin/main`), the direction in which "Add settings page"'s
   rename lies; `origin/main`'s own menu item compares the other way. That the comparison lists the
   rename is the builder's to confirm (2.5), and so is the file history's "R" on the rename's row.
4. **L3's Pick dialog** is reached by `Set upstream…` on `feature/login` (phase 3's check 28), not by the
   settings screen's `Choose…` (phase 6's L31), so that it lies in no region a later package changes.
5. **I2's real-window Warning.** The Warning `… did not answer (no instance.json).` in launch 5 is this
   report's addition from 4.3.5 and 4.5's test 3; 12.3.4 does not name it.
6. **Values the design leaves open.** No position or height of the notice's parts is fixed beyond
   width 480 and padding 20, so the checks assert order, one line for the folder and the heights'
   relations, not pixels. The light backgrounds of L6 h (`#F5F6F8`, `#DEE2E9`, `#DDE1FA`) are
   `Tokens.axaml`'s, which the round keeps; 1.5 gives only the hover ratio, 4.66. The comparison's
   growth and join (2.9 item 4, 13.4 item 3) and full-coverage ink at 200 % (2.9 item 6) are unverified
   until wave 1's comparison and D246's runs.

### Part F: first run: git's detection, guidance and setting

Settled before this part was written: winget is offered for a missing and for a too-old git, not for
one that does not work (D453, the owner's answer of 2026-11-20; 13.4 item 22); the ssh line comes once
per session (D424; 13.4 item 6); the laptop has `winget.exe` on its `PATH`, and the real window's F1, F2
and F5 fail without it, never "Not run" (D449; 13.4 item 7 in part).

Where the design's sections differ about this part, with the reading this report takes (the lead
confirms):
- **F4's route.** 5.5 reaches F4 by "Check again" with the probe's next answer; 12.3.4 launch 7 (and 0.5)
  by Choose through the native Open dialog. The twins end in the same `f4a`, but the status bar's
  tooltip (`… found on the PATH` against `… chosen in Settings`) and `settings.json` (no `gitExecutable`
  against `git`) differ. This report follows each section in its own harness; F8 covers Choose in the
  scripted run.
- **"Every new screen has a real-window picture: the first-run screen (F1, F4, F5, F6)"** (0.5): F4's
  capture, `f4a-found-again`, shows the screen gone (5.5, 12.3.4); the first-run screen's real
  captures are F1's, F5's and F6's, and its confirm F2's. **Settled by the lead on 2026-11-20:** 0.5 now
  reads "the first-run screen (F1, F5, F6)".
- **`GitStatus`'s tooltip** (5.3) against its help text (12.3.4 launches 7 and 8): open point 14.
  **Settled by the lead on 2026-11-20:** 5.3 gives `GitStatus` a help text equal to its tooltip's text
  (open point 14).
- **The earlier pictures §5 changes.** 5.6 says "none else" and its builder's runs show only phase 6's
  nine; 0.7 also names part L's own `l3f-settings-name-placeholder` at §5's merge, which 5.6's runs do
  not take. Both hold: `l3f` is 8a's own picture, named in the lead's `--expected` file.
- **The download for a git that does not work.** D405 and D453 (the owner's) give a git that does not
  work the download; 5.3's table shows it only "without a fault", a narrowing that no decision or
  ruling records (it has been there since the draft, `85169db`). F6 follows D405 and D453: `Download
  Git for Windows` shows with a configuration fault. The lead corrects 5.3's row before §5's builder
  starts, or, to keep the narrowing, asks the owner, since only the owner amends D405 and D453; the
  report's F6 then follows that decision. **Settled by the lead on 2026-11-20:** the design now says
  what the report says (FD3): 5.3's row of `GitSetupDownloadButton` reads "W Missing, TooOld,
  NotWorking, ChosenMissing without a candidate", and 12.3.4 launch 9 names both buttons as shown and
  never pressed; with a fault the guidance names the file's line as the cure, and the download stays as
  D405 offers it. No open point remains on it.

Still open, each with the reading this report takes and who settles it before §5's merge; a point the
lead settled on 2026-11-20 says so:

7. **The buttons' order on the screen, and F13's.** 5.3 lists the buttons in a table and lays out
   "buttons" as one block, but says nowhere that the table's order is their order on the screen; 5.5
   leaves "F13's focus order with winget found" to `Phase8aExpectations.F`. This report reads 5.3's
   table's order: winget, download, tools, `Show the file`, Choose, `Use the Git…`, `Check again`,
   `Continue without it`, and for F13 `GitSetupWingetButton`, `GitSetupDownloadButton`,
   `GitSetupChooseButton`, `GitSetupCheckAgainButton`; and the links the same way, 5.3's table order:
   `GitSetupMoreLink` before `GitSetupGuideLink` (F9 a, F10). §5's builder confirms; the lead rules if
   the screen lays them out otherwise, and the report's F13 and every "in order" follow. **Settled by §5's
   build (merged at `53fc353`):** as this report reads it. The buttons sit in 5.3's table order in the panel
   `GitSetupButtons`, the links in `GitSetupLinks`, `GitSetupMoreLink` first; F13's order with winget found is
   `GitSetupWingetButton`, `GitSetupDownloadButton`, `GitSetupChooseButton`, `GitSetupCheckAgainButton`
   (`Phase8aExpectations.F.FocusOrderWithWinget`).
8. **The fake's values.** 5.3 gives `C:\Program Files\Git\cmd\git.exe`, `C:/Users/demo/.gitconfig`,
   Ubuntu's three values and "Alpine". This report adds the conventions' table: winget's path, `/usr/bin/git`
   for the macOS and Linux states, `2.29.0` for every too-old git (F5's, 1.14's default), Alpine's `ID`
   `alpine` with no `ID_LIKE`, the source `Path` unless named, and the helper's path in F11. It leaves to
   §5's builder the fake's start failure (F7's `{message}`) and its text starting `xcrun: error` (F9 b),
   which `Phase8aExpectations.F` records and the checks quote. §5's builder fixes them in
   `FakeGitSetupProbe` and `Phase8aExpectations.F`; the lead quotes them here before the merge. §5's
   builder also gives `FakeGitSetupProbe` the conventions' rule for its lookups, which 1.15 does not
   state and F8's and F12's counts rest on: an `AnswerFor` entry answers every lookup whose
   `ChosenPath` is its path, probe or search alike (the two reach it as the same call), and every
   lookup it receives is recorded in `Lookups`, in order. **Settled by the lead on 2026-11-20** for the
   lookups' rule: 1.15's `FakeGitSetupProbe` row now states it (FD2): `AnswerFor` answers every lookup
   whose `ChosenPath` is the path, and `Lookups` holds every lookup received, probes among them, in order.
   **Settled by §5's build (merged at `53fc353`)** for the rest: F7's `{message}` is `The system cannot find
   the file specified.`; F9 b's words are `xcrun: error: invalid active developer path
   (/Library/Developer/CommandLineTools), missing xcrun at:
   /Library/Developer/CommandLineTools/usr/bin/xcrun`, with exit code 1; Alpine's `PRETTY_NAME` is `Alpine
   Linux v3.20`, which no check shows (`alpine` names no command, so the guidance is the unknown one).
   `FakeGitSetupProbe` holds them, and `Phase8aExpectations.F` as `NotStartedMessage` and `ToolsBrokenWords`.
9. **A chosen path on macOS and Linux.** `GitSetupTexts` applies the lookup's rule to a chosen path
   (5.3: a full path, on Windows ending in `.exe`, D449), and `Path.IsPathFullyQualified` is the running
   platform's: on CI's macOS and Linux jobs 5.5's `D:\Tools\PortableGit\cmd\git.exe` is no full path, so
   F3 would show the "runs Git only from a full path" body there, and the settings row could too. This
   report gives F3, F8 and F12 a chosen path per platform (the conventions' table), keeping `.exe` off
   Windows too so that Choose's check passes whether "on Windows" (5.3) means the guidance's platform or
   the machine's. The lead rules (a path per platform, or a rule read from the guidance's platform).
   **Settled by the lead on 2026-11-20:** a chosen path per platform, by the machine's rule. In 5.3's
   lookup rule (D449) "on Windows" means the machine the app runs on (`OperatingSystem.IsWindows()`),
   and "a full path" is `Path.IsPathFullyQualified` on that machine; the guidance's platform chooses
   texts only. So a test gives a chosen path that is a full path on the machine it runs on: the
   conventions' table of paths per platform.
10. **The winget start's folder off Windows.** `Path.GetDirectoryName` of a Windows path is empty on
    macOS and Linux, where F2's method 2 also runs; the check expects `Path.GetDirectoryName(WingetPath)`
    as the running platform computes it, `C:\Users\demo\AppData\Local\Microsoft\WindowsApps` on Windows.
    The lead, if the folder should be asserted as a literal on Windows alone.
    **Settled by the lead on 2026-11-20:** the working folder is `Path.GetDirectoryName(wingetPath)`
    (1.3, 5.3); a test asserts the literal folder on Windows and that expression's value elsewhere, as
    F2's method 2 now does.
11. **Who writes `Started in a terminal:` and `Started: /usr/bin/xcode-select --install`.** 5.3 gives
    the lines but not whether the screen's view model or `FileLauncher.StartAsync` writes them; written
    by the launcher, the fake (which records and starts nothing) never shows them. The scripted checks
    assert them only if the view model writes them, and always the fake's `Starts`; the real window
    asserts the first's absence after Cancel either way. §5's builder. **Settled by §5's build (merged at
    `53fc353`):** the screen's view model writes both lines, once the launcher's `StartAsync` has returned;
    `FileLauncher.StartAsync` logs nothing. So the scripted checks see each line once, beside the fake's
    `Starts` (F2 method 2, F9 step 2).
12. **Transient states.** `Checking…` on `GitSetupCheckAgainButton`, `Looking for Git...` in
    `GitStatus` (F4, F13) and `Checking…` in `GitSetupError` (F8) last while the probe answers; 1.15's
    fake has no hold, so a check cannot wait inside the search. §5's builder adds an optional held answer
    to `FakeGitSetupProbe` (as part I's `HeldNoticeTry`), or the check reads them in the dispatcher turn
    of the click; without either, those three expectations are read by `CheckGitAgainTests` and
    `GitSetupViewModelTests` alone, and the report says so. **Settled by §5's build (merged at `53fc353`):** a
    held answer. `FakeGitSetupProbe.HoldNext()` holds the next lookup, once recorded, until its
    `ProbeHold.Release()`. F4 and F13 assert `Checking…` as the automation name of the disabled
    `GitSetupCheckAgainButton` and `Looking for Git...` in `GitStatus` while the search is held; F8 asserts
    `Checking…` in `GitSetupError` while Choose's probe is held.
13. **"Git said:" for a git that could not be started** (F7). 5.3 puts the start's message in the body
    (`… could not be started: {message}`) and `ErrorText` holds the same message (1.2); it does not say
    whether "Git said:" and `GitSetupGitSaid` show it too. §5's builder; the lead, before F7's expected
    result is completed. **Settled by §5's build (merged at `53fc353`):** the start's message is in the body
    alone; "Git said:" and `GitSetupGitSaid` are not shown (F7 asserts it). A search that throws, which has no
    path, shows its message under "Git said:".
14. **`GitStatus`'s help text.** 5.3 gives `GitStatus` a `ToolTip.Tip`; 12.3.4 (launches 7 and 8)
    reads its help text through UI Automation. This report expects both, equal, as the app's other
    tooltipped controls set both. §5's builder.
    **Settled by the lead on 2026-11-20:** 5.3 gives `GitStatus` `AutomationProperties.HelpText` equal to
    its tooltip's text (`GitStatusToolTip`), since 12.3.4's launches 7 and 8 read it through UI
    Automation; no picture changes.
15. **The status bar's tooltip in ChosenMissing.** "Null without a path" (5.3): whether the detection of
    a gone choice carries the chosen path as its `ExecutablePath` is not said; F3 does not assert the
    tooltip. §5's builder. **Settled by §5's build (merged at `53fc353`):** it does not: a gone choice's
    detection has no `ExecutablePath`, so in ChosenMissing `GitStatus` (`Chosen Git not found`) has no tooltip
    and no help text.
16. **The row's note after Save** (F12 step 5). This report reads 5.3's "while the choice differs from
    the git in use" as covering a choice saved but not yet used (ruling 42): `Chosen here. VisualCommit
    uses it from its next start.` on reopening. §5's builder; the lead if otherwise. **Settled by §5's build
    (merged at `53fc353`):** as this report reads it; F12 asserts that note after steps 3 and 5.
17. **The picker's title and the `.exe` check in the settings row.** The row has no guidance, so its
    W and M L forms (`Choose git.exe`, `Choose the git program`) follow the running platform in this
    report; the screen's follow the guidance's. §5's builder. **Settled by §5's build (merged at `53fc353`):**
    as this report reads it; every `.exe` refusal, the screen's Choose's too, follows the running machine
    (`OperatingSystem.IsWindows()`).
18. **What F14 waits on before asserting no note.** `HomeHasNetrc` runs off the UI thread (1.10, 5.3);
    an absence can be asserted only after a known end: this report asks that the question be one of the
    screen's reads that `WaitForSettingsReadsAsync` waits for, or a condition of its own. §5's builder.
    **Settled by §5's build (merged at `53fc353`):** one of the screen's reads:
    `SettingsDialogViewModel.Loaded` awaits `AccountsSettingsViewModel.ReadNetrcAsync`, which asks the
    question off the UI thread, so F14 waits for the reads as for any other.
19. **The neutral point and the status bar.** The neutral point (760, 687) lies in the status bar; with
    `GitSetupButton` beside `GitStatus` and a long text (`Git 2.29.0 is too old (needs 2.34.1 or newer)`),
    it may fall on either, so that a picture shows a hover or `GitStatus`'s new tooltip. Every part F
    picture asserts neither; if one fails, the lead moves part F's resting point (5.3 does not place
    `GitSetupButton`). **Settled by §5's build (merged at `53fc353`)** for the scripted run: `GitSetupButton`
    sits left of `GitStatus`, and every part F picture passes both assertions. In `f5a` and `f10c` the neutral
    point lies on `GitStatus`'s text `Git 2.29.0 is too old (needs 2.34.1 or newer)`, which now has a tooltip;
    the scripted run opened none. A real pointer resting there in launch 8 can open it after the hover delay,
    so §12 gives part F a resting point of its own, on no control with a tooltip, for the scripted `f5a` and
    `f10c` and for launch 8, the scripted pictures staying the same files (the lead's ruling, design 12.3.5).
20. **Phase 6's `AssertFits`, and F12.** The global scope with the row must still fit at 1100×700 and
    1920×1080 (phase 6's S14 at `s14c` and `s14i`); if it does not, ruling 3: §5's builder stops and
    asks the lead. F12 asserts no fit of its own (the design fixes none): on "graph" the global scope
    also holds the two notes `graph sets its own: …` under Name and Email (as part L's
    `l3f-settings-name-placeholder` shows), so less room lies free there than in `s14c`, and the row's
    height is §5's builder's to set. If the row does not fit there, `f12a` and `f12b` show a scroll bar,
    and §5's builder tells the lead. **Settled by §5's build (merged at `53fc353`):** it fits. Phase 6's S14
    passed at `s14c` and `s14i` in the builder's run of `*Phase6ChecksS`, and `f12a` and `f12b` show no scroll
    bar; F12 still asserts no fit of its own.
21. **The scenario of F1, F4 and F12.** 5.5 names none; this report takes "graph" (`Scenarios.GraphAsync()`),
    which `Phase8aExpectations.F` names for §12's launch 7. §5's builder may take another before the
    merge, with the report's text changed to match. **Settled by §5's build (merged at `53fc353`):** "graph",
    for methods 1, 2 and 14.
22. **The helper's path in F11.** `askPassHelper` is "a path without a file" (1.10); this report gives
    a made-up path per platform so that `f11a` is the same on every run. If the session turns it into a
    full path of its own (a path relative to the current folder off Windows), §5's builder uses a path
    under the data folder instead and the picture's Notes say it varies by nature. **Settled by §5's build
    (merged at `53fc353`):** the made-up path is kept as given (`Phase8aExpectations.F.MissingHelper`); it is
    a full path on its platform, so the session keeps it.
23. **F14's sign-in.** This report signs in through `SignInAsync` (phase 7a's A11), not the dialog, with
    GitHub's fake in process (no port, ruling 20); §5's builder may take another route that leaves
    `useForGit` saved on. **Settled by §5's build (merged at `53fc353`):** `SignInAsync`, as this report has
    it; step 1 waits until `accounts.json` holds exactly one record, with `useForGit` true, and asserts it is
    GitHub's `octo`.
24. **Launch 7's stand-in Warning.** 12.3.4 asserts the stand-in's Warning in launch 8 alone; this
    report adds launch 7's (`… this computer is treated as having no Git.`, 1.14). §12's builder; the
    lead.
25. **Still open from the design** (13.4 item 7; 5.9; D453): whether `cmd.exe /S /K ""<the path
    found>" --version"`, started with `UseShellExecute`, shows a window that stays open where Windows
    Terminal is the default console, tried by hand by the lead, the owner told, before §5's merge; and
    that winget upgrades a Git for Windows its own installer put there, unverified, which no check can
    show (no check runs winget). 13.4 item 6 is settled (the ssh line once per session, D424).
26. **States no check shows.** 5.5's list has no check of ChosenMissing without a candidate (its
    winget and download buttons, its "none" guidance), of a chosen git that is too old or not working
    (`Use the Git on the PATH` on the screen), of a git that "said nothing and exited with code {n}", or
    of a failed winget or `xcode-select` start in `GitSetupError`. `GitSetupViewModelTests` and
    `GitSetupTextsTests` prove them (5.4), and §9's sweep passes through ChosenMissing (9.3.8, state 10).
    The lead, if a check is wanted.
27. **The netrc note's class** (F14). 5.3 gives the note the classes `settingsNote notice` and
    `VcWarningBrush`; in today's settings view `notice` alone draws in the secondary colour and only
    `TextBlock.notice.warning` sets `VcWarningBrush` (`SettingsDialogView.axaml:646`). F14 therefore
    asserts that the note's classes include `settingsNote` and `notice` and that its brush resolves to
    `VcWarningBrush`, not the exact list of classes. §5's builder chooses between the class `warning`
    and the token set on the note. **Settled by §5's build (merged at `53fc353`):** the class `warning`. The
    note's classes are `settingsNote notice warning`, and the existing `TextBlock.notice.warning` style gives
    `VcWarningBrush`; F14 asserts as written.
28. **The focus after F2's Cancel** (F13, launch 7). Whether F2's Cancel gives `GitSetupWingetButton`
    the focus back depends on how §5 builds the winget command, which the design leaves open (5.3:
    "confirm, then 1.3's start"): a command that is disabled while it awaits its confirm is not given
    the focus back by D104 (the case 6.3.5 handles for other openers). F13 does not depend on which
    way it is built (its step 4 always sends at least one F6), and F2 asserts nothing about the focus
    after Cancel. §5's builder. **Settled by §5's build (merged at `53fc353`):** the winget command allows
    concurrent executions (`GitSetupViewModel.WingetCommand`), so its button stays enabled while its confirm
    is open, and D104 can give it the focus back after Cancel, without the outline. F2 still asserts nothing
    about that focus, and F13 always sends the first F6.
29. **The screen before its guidance.** 5.3 reads the guidance off the UI thread while the screen
    shows, and does not say what the screen shows before it arrives: another platform's texts, no
    winget button, no command. Every check waits for it (the conventions' "Waiting for the screen";
    launches 7 to 10 likewise), and the waits hold either way. The lead's correction of 5.3 (the
    screen shows only once its guidance is read, so `Initialization` and Check again end with the
    screen and its guidance) would settle it; until then §5's builder; the lead.
    **Settled by the lead on 2026-11-20:** the design now says the screen shows only once the guidance is
    read (5.3: it is read once per session, off the UI thread, the first time a state shows the screen;
    12.3.4's launches 7 to 10 wait on `GitSetupGuidance`, launches 7 and 8 also on
    `GitSetupWingetButton`, before they read or capture). The checks keep their waits.

### Part K: the keyboard pass and the focus fixes

Where the design is silent, leaves a value to its builder, or does not match the app it builds on,
with the reading this part takes. The lead settles each before §6's build starts unless it names
another; §12's builder follows the report's steps.

30. **K1's route to `src/Calculator.cs`'s row.** 6.5 ("F6 to the stage row, Enter opens
    `src/Calculator.cs`'s unstaged diff") and 12.3.4 launch 11 ("real F6 until `StageFileRow` of
    `src/Calculator.cs` has the focus") have F6 reach that row; F6 gives the unstaged list's first row,
    `README.md` (6.3.4; `KeyRegionNavigator`; phase 6's `k12b`), and `src/Calculator.cs` is the seventh. This
    part takes F6 and then 18 Tabs along 6.3.4's order (each row's own button, its `Stage`, its
    `Discard`), so that only the keyboard reaches the diff, as the outline means. The count is derived
    from the scenario's seven unstaged rows; §6's builder confirms it, and that the walk reaches the rows
    below the list's visible part (the list virtualizes; `l2a`'s list had to be scrolled for
    `src/Calculator.cs`). The other way, a click on the row, would leave K1's start to the mouse. The lead.
    **Settled by the lead on 2026-11-20:** K1's route as this part has it: F6 gives the unstaged list's
    first row, and `src/Calculator.cs` is the seventh; the walk is F6 and then 18 Tabs along 6.3.4's order
    (each row's own button, its Stage, its Discard). The design's 6.5 and 12.3.4 launch 11 follow; §6's
    builder confirms the counts, and `Phase8aExpectations.K` holds them. **Confirmed by §6's build**
    (merged in `e463392`): 18 Tabs (`Phase8aExpectations.K.TabsToCalculator`; the row and id each Tab
    reaches in `CalculatorWalk`). The walk reaches the rows below the list's view because
    `WorkingChangesView` walks the lists in their rows' order (design 6.3.4; `55b8d3a`); Avalonia's own
    order stopped at the rows the list had made. Since step 19's second round (`7c8ecde`, merged at
    `39c632f`; D466) that walk is `RowOrderStackPanel`'s, the items panel the two stage lists share
    with the left panel's list and the commit details' and the comparison's file lists, which answers
    Avalonia's Tab navigation itself, in place of `WorkingChangesView`'s tunnel `KeyDown`; the 18 Tabs
    are as they were.
31. **K1's chosen lines.** 6.5 and 12.3.4 write "F6, Down, Shift+Down twice, Shift+F10" after the
    Shift+Tab to `Discard file`. F6 from the toolbar goes to the next region, the right panel, and the
    graph area gives back its last focused element, the toolbar's button (D213; `KeyRegionNavigator`), so
    F6 cannot put the focus back in the text; and from where the caret is after the re-read, one Down and
    two Shift+Downs would select context rows of the remaining hunk, which stage nothing. This part takes
    Tab back into the text (6.3.1's order), Ctrl+Home, four Downs and two Shift+Downs, which select rows 4
    and 5 of the remaining hunk (its header row 0, then git's three context lines): the added empty line
    and `Negate`, so that "two lines" are staged and the `--numstat` lines are fixed (`3 1` staged, `2 0`
    unstaged). The rows are derived from the scenario and git's default context; §6's builder confirms
    them, and `Phase8aExpectations.K` holds the counts and lines (6.5). The lead.
    **Settled by the lead on 2026-11-20:** K1's lines as this part has them: chosen by Tab back into the
    text, Ctrl+Home, four Downs and two Shift+Downs (rows 4 and 5 of the remaining hunk), not by "F6,
    Down, Shift+Down twice". The design's 6.5 and 12.3.4 launch 11 follow; §6's builder confirms the
    counts, and `Phase8aExpectations.K` holds them. **Confirmed by §6's build:** `DownsToLines` 4 and
    `ShiftDownsForLines` 2 select the added empty line and `    public int Negate(int a) => -a;`; git
    then prints `3 1` staged and `2 0` unstaged (`StagedAfterLines`, `UnstagedAfterLines`), and the
    index's file is `IndexAfterLines`.
32. **K2's run 2 and its count of Down.** 6.3.2 numbers the runs from 0 ("run 0's menu"), so run 2 is the
    third run, line 4, `0575c7f`; keyboard.md's test (a), which the design draws on, says "run 2:
    `SelectedRun.Index == 1`". This part takes index 2: 6.5's "its commit in the right panel" holds only for
    it, run 1 (line 3) being not committed yet. The count, three Downs, takes the caret on line 1 when the
    page opens: 6.3.2 says opening picks nothing, not where the caret is. §6's builder confirms both, and
    `Phase8aExpectations.K` holds them (6.5). The real window waits for each Down by the right panel, not
    by the caret (open point 41). **Settled by §6's build** as this part reads it: run 2 is index 2
    (`0575c7f`, line 4); the page opens with the caret on line 1 and no run picked; three Downs
    (`DownsToRun2`), the run, line and subject of each in `BlameDowns` (no subject for run 1, where
    the stage panel shows).
33. **K5's keys.** 6.5 writes "From GitHub…" by Tab and Enter, and "a row, Enter". The button lies before
    `CloneUrlBox` in the Tab order (`WelcomeView.axaml`'s `DockPanel`), and the form opens with the focus in
    the box (phase 7a's B1), so this part takes one Shift+Tab. For the row it takes Tab into the list and
    Home, which selects the first row, `octo/hello`, whatever row the Tab left focused, so that the form's
    values are `b06a`'s; 6.3.9's inventory writes "arrows". How `k5a` is held against `b06a` ("`b06a`'s form
    outside the URL's text", 6.5) the design does not say: this part leaves it to the gate's inspection,
    the URL's port differing by run; a masked comparison would need a box the lead names.
    **Settled by §6's build:** steps 3 and 5 as this part has them: one Shift+Tab from `CloneUrlBox`
    gives `From GitHub…` the focus with `:focus-visible`; Tab from the filter enters the list, and Home
    selects `octo/hello` and enables `Choose`. `k5a` against `b06a` stays the gate's inspection. At
    the gate: the lead compared the two pictures of 2026-11-27 by pixels: 950 differ, all inside the URL
    box (x 389 to 502, y 349 to 361), the fake's port.
34. **K7's "type Next".** The summary holds `First` while the commit is held; typed onto it, `Next` would
    give `FirstNext`. This part selects the summary's text first (Ctrl+A), so that the summary reads `Next`
    as 6.5 expects. **Settled by §6's build** as this part has it: Ctrl+A, then `Next`; the summary
    reads `Next` (`SummaryCounter` `68`) and HEAD's message is `First`.
35. **K8.** "With K3's held fetch" is read as a second fetch held the same way: K3's own fetch ends at K3's
    Enter. 6.5 puts the numbers of Tabs "in the report" but gives no bound for the walk to `LeftSplitter`:
    this part bounds both walks by 6.4's 200 (G7's bound) and records both numbers. After Enter on Cancel
    the button hides as the fetch ends, and the design does not say where the focus goes, so the walk to
    `LeftSplitter` starts from F6 to the right panel again. The 10 per press is keyboard.md's, unverified
    until G8's test (6.9 item 3); whether D427's code is needed is that test's to say (6.1), and the
    expected result, the session's `LeftPanelWidth` 270, holds either way. **Settled by §6's build** as
    this part reads it: a second fetch held by `Arm()`, both walks bounded by 200 (`WalkLimit`), both
    numbers written to the test's output. On the build's runs 8 Tabs reached `OperationCancelButton`
    from where F6 put the focus in the right panel, and, after F6 to the right panel again, 1 Tab
    reached `LeftSplitter`: the splitters come after the panels in `MainWindow.axaml`, before the status
    bar. `GridSplitter`'s Right moves 10 and raises no drag's end, so D427's code was needed (the test
    failed first on the base, the session's width unset): `MainWindow` keeps a keyboard move of
    `LeftSplitter` and `RightSplitter` as a drag's end, and the session's `LeftPanelWidth` is 270.
    **At step 19's fourth round (2026-11-24; D462 (4), ruling 103):**
    `KeyboardPassTests.The_status_bars_Cancel_pressed_by_the_keys_gives_the_focus_to_the_graph_with_the_frame`
    holds that Cancel, pressed by the keys and hidden as the fetch ends, gives the focus to the graph
    area's target with the frame, where it was on nothing before; step 9 still sends F6 until the focus
    is in the right panel, and part K's checks passed on the round's final code.
36. **K3's held fetch.** 6.4's `StatusBarTests` hold a "Fetch origin" queued straight on the tab; a scripted
    check starts the real one from the remote's menu and holds it at the remote (`FetchHold`, phase 6's).
    On "graph" the remote holds nothing new, so a fetch that was not cancelled would move no ref either:
    K3's proof of the cancel is the operation's outcome and the status text, and "no remote ref moved"
    (6.5) is asserted as the design asks. A commit added to `origin.git` before the start would make it a
    proof of its own; the lead may ask the builder for it. **Settled by §6's build** as this part has
    it, no commit added to `origin.git`: the proof is the fetch's `Cancelled` outcome, `Fetch origin
    cancelled` and `git for-each-ref` unchanged. On Windows the hold needed the copy's `origin` URL
    written with forward slashes (the note under K3).
37. **Unverified points of 6.9 that the checks meet.** Tab from a focusable `TextArea` set to `Continue`
    entering the bars, then leaving, and Enter reaching a button inside it (item 1; K1); `:focus-within`
    with `:not()` in Avalonia 12.1.3 (item 2; K1, K4); `GridSplitter`'s arrows and `DragCompleted` (item 3;
    K8); a tab's git calls using the detection's runner (item 5; K6, K7, whose pictures drop if not, 6.4).
    §6's fail-first tests settle them before the checks run; a check that meets one unsettled is reported
    to the lead. **Settled by §6's build:** Tab from the text, set to `Continue`, enters the bars'
    buttons in hunk order and then leaves the diff, and Enter runs a framed button inside the text area
    (`DiffTextViewTests`, `ConflictPanesTests`, K1); `:focus-within` with `:not()` works in Avalonia
    12.1.3 (`WorkingChangesTests`, K1, K4); `GridSplitter`'s arrows move 10 per press and raise no
    `DragCompleted`, so D427's code was built (`KeyboardPassTests`, K8); a tab's git calls take the
    detection's runner, so `HeldGitRunner` holds them and K6 and K7 keep their pictures.
38. **The focus frame's look.** The design names no colour for Fluent's frame (6.3.1); the checks assert
    `:focus-visible` and the gate inspects the frame in `k1a`, `k1c`, `k4a`, `k4b` and `k8a`.
    **At the gate (the inspection of 2026-11-27):** each of the five shows Fluent's white focus
    frame on its focused element (the first `Stage hunk`, `Discard file`, README.md's Stage button,
    `logo.png`'s row, `LeftSplitter`), and the real window's `k1a` and `k1c` show the same frames as
    their twins.
39. **The inventory** (6.3.9) enters the report from §6's merge report, with 6.3.10's lines for the guide
    (to §11): the lead, at §6's merge. **Settled at §6's merge (`e463392`):** 6.3.9's inventory holds as
    the design lists it, the rows it calls unchanged included. The rows changed or proven by 8a, as
    built, with their proofs: a hunk's Stage, Unstage and Discard, Tab to its buttons, in hunk order
    (K1; `DiffTextViewTests`, `ConflictPanesTests` for the resolver's bars, `KeyboardPassTests`); Inline
    or side by side, Shift+Tab from the text (K1's step 11); chosen lines, F6 back to the text or Tab
    from the toolbar, Ctrl+Home, the arrows and Shift with the arrows, then Shift+F10 or the palette
    (K1; `KeyboardPassTests`' G1); a file row's buttons, Tab from the row, in the rows' order, rows
    below the list's view included (K4, K1's walk; `WorkingChangesTests`,
    `Tab_walks_every_row_of_a_list_longer_than_its_view_and_Shift_Tab_walks_back` among them); Amend,
    Tab, disabled while committing, the focus given back (K7; `KeyboardPassTests`); a blame run, the
    arrows, PageUp, PageDown, Home and End with any modifier, and its menu by Shift+F10, run 0's while
    none is picked (K2; `BlameViewTests`, `KeyboardPassTests`); the running operation's Cancel, "Cancel
    {title}" in the palette, or a walk of Tabs from the right panel, 8 in K8 (K3, K8; `StatusBarTests`);
    the clone browser's Choose as 6.3.9's row has it, the focus back on `From GitHub…` without a frame
    (K5; `KeyboardPassTests`); a panel's size, Tab to its splitter, 10 per arrow, a side panel's width
    kept as after a drag (K8; `KeyboardPassTests`); commits not next to each other, the mouse only
    (ruling 50; the guide). 6.3.10's lines for the guide hold, with the blame's PageUp, PageDown, Home
    and End, Tab from a stage row on to the next row, and the palette's entry listed only while the
    running operation can be cancelled.
40. **The inventory's proofs of two rows.** 6.3.9 cites K1 for "Inline or side by side" by Shift+Tab and
    K7 for "Amend" by Tab. As written, K1's Shift+Tab ends on `Discard file`, and K7 reaches Amend by no
    key. This part takes `KeyboardPassTests`' "Amend focused by Tab gets the focus back" (6.4) as the proof
    for Amend. For the mode buttons the lead either adds a scripted-only step to method 1 after step 10
    (Tab until `DiffText` has the focus, Shift+Tab until `SideBySideDiffButton` has the focus, at most
    four presses each followed by a wait for the focused id, then Enter: `SideBySideDiffButton` selected,
    no git change), or names another proof in the inventory. The first Delivers row carries the proofs
    of those two rows as the lead settles them.
    **Settled by the lead on 2026-11-20:** "Inline or side by side" is proven by K1, with a scripted-only
    step added to its method 1 after step 10 (K1's step 11: Tab until `DiffText` has the focus,
    Shift+Tab until `SideBySideDiffButton` has the focus, at most four presses each followed by a wait
    for the focused id, Enter: `SideBySideDiffButton` selected, no git change); "Amend" by K7 (disabled
    while committing) and `KeyboardPassTests` (focused by Tab, the focus given back). The design's 6.3.9
    and part K's first Delivers row name them so.
    **At step 19 (2026-11-24; D462 (2), ruling 100):** Amend's return is armed whenever Amend has the
    focus as a commit starts, with the frame only if it had one, and
    `KeyboardPassTests.Amend_focused_when_a_commit_starts_from_the_palette_gets_the_focus_back` proves
    the path a user has: Amend focused by Tab, the palette's Commit run by the keys, whose close gives
    Amend the focus without the frame (D104), and the focus given back without it once the commit has
    ended. The two earlier facts start the commit from the code.
41. **K2's Downs in the real window.** 12.3.4 launch 12's "real Down until the caret is in run 2" cannot
    be read in the real window: neither `BlameText`'s peer (its value alone, `BlameTextEditor.cs:204-217`)
    nor `BlameGutter`'s (a `Custom` element, there for its bounds) exposes the caret or the picked run.
    This part counts three Downs (`Phase8aExpectations.K`, open point 32) and waits after each on the
    right panel (`DetailsSubject`, or the stage panel for run 1, the run not committed yet), and its
    scripted twin waits the same way (K2's step 5). The design's 12.3.4 item 12 is to read so: the lead.
    **Settled by the lead on 2026-11-20:** 12.3.4 item 12 reads so: the blame's arrows in the real window
    wait on the right panel, not on the caret.
42. **Method 3's hold.** 6.4 and 6.5 do not say how long the hold must last. On Linux and macOS a cancel
    kills git alone (`GitRunner.Kill`, D36), so K3's cancelled fetch's shell would go on waiting and,
    `HeldFor` after it started, leave a `gave-up-` marker that fails `WaitForHeldAsync` in K8's step 7 or
    the final `Dispose`; and K8's walk of up to 200 Tabs must end before its own fetch's hold gives up.
    This part installs the hold with `rounds: 300` (`HeldFor` 150 s, under the hang watchdog's 3 minutes)
    and releases it after each cancel (K3's step 6, K8's step 9). The lead may set other rounds.
    **Settled by §6's build:** `rounds: 300` (`Phase8aExpectations.K.FetchHoldRounds`), released after
    each cancel; no held fetch gave up (`FetchHold.GaveUp()` empty at the method's end).
    **At wave 3 (`f019688`, merged at `eba3717`):** this point named only the route where the rounds
    run out. CI's run 44969394972 found a second, in its container with the SDK from Ubuntu's packages:
    K3's cancelled fetch's shell left its loop at step 6's release, looked at `release` a second time
    after step 7's `Arm()` had deleted it, and wrote its marker, and the method failed after 4.9 s with
    "The hold gave up". Once it has made its marker, the script now looks at `release` only in its
    loop's test, and gives up only when that look finds none once its rounds are over (the
    conventions' "What a fake stands for"); `FetchHoldTests`'
    `A_fetch_that_saw_the_release_does_not_give_up_when_the_hold_is_armed_again_before_it_goes_on`
    holds a shell that saw the release inside its `rm` until after `Arm()`, and failed on the old
    script. A shell that misses a short release still counts its rounds from its own start (`Arm()`'s
    comment says so); no test comes near that. No expected result changed. The exception that hid the
    first failure is open point 94.
    **At step 19 (2026-11-24):** the final `Dispose` no longer fails on a marker (open point 94's note).
43. **K5's start.** 8a's `StartEmptyAsync` takes a theme and a probe and no fake of GitHub (1.17; every
    provider stays off, `Phase8aChecks.Support.cs`). This part starts K5 as 7a's `StartEmptyAsync(data,
    served)` does, on a copy of 7a's "hosting" served on a free port; the lead may instead give 8a's
    helper a `FakeGitHub? gitHub` parameter (WP0's file).
    **Settled by the lead on 2026-11-20:** K5 starts as phase 7a's `StartEmptyAsync(data, served)` does,
    through a private helper in part K's own file; `Phase8aChecks.Support.cs` is not changed for it, and
    1.17 gains nothing.

### Part B: the icon

Settled before this part was written (the owner, 2026-11-20; design 1.17, 7.8; round 2's README):
- **The mark.** Lens: round 2's `icon.svg`, `icon-small.svg` and `icon-macos.svg` as they stand, the
  outlined eye at the small sizes, the blue `#4C5BE0`. Wherever section 7 says "the placeholder" this
  part reads the owner's mark. 13.4 item 10 is settled so: no placeholder stands at the counted round, and
  13.3's row "Before the counted round", 0.8 and 12.9's risks say that nothing waits there (the lead,
  2026-11-21). 7.3's placeholder drawing and its
  contrast figures (`#6170F0`, 3.9:1 and 3.7:1) do not describe the mark; round 2's README gives the
  owner's blue 3.0:1 on a dark taskbar `#202020`. No check asserts either.
- **The look-alike check** (13.4 item 11): made by eye, against Git's logo and the well-known Git
  clients' icons, with no image search; recorded with the report's checks by hand.

Still open, each with who settles it; a point the lead settled on 2026-11-20 says so:

44. **The sheet's texts.** 7.5 gives row 1's heading `VisualCommit.ico` and "the size below" each frame,
    in `VcTextSecondaryBrush` at 11, but not the size's form: this report reads the bare number (`16` to
    `256`). 7.5 gives row 1's heading no token or size, and row 2 no heading and no labels. The checks
    assert the heading's text `VisualCommit.ico` (7.5's, word for word), the sizes' colour and font
    size, and that no text is cut. The sizes' form and the heading's token and font size stay open until
    §7's builder fixes them in `Phase8aExpectations.B`; `IconSheet` writes its heading itself, not from
    `Phase8aExpectations.B`, so that the assertion compares two copies. Row 1's lefts (B1), and open
    point 45's, hold while each size's text is no wider than its image, as the bare number at 11 is;
    another form changes them, and §7's builder then writes them in `Phase8aExpectations.B`. §7's builder,
    with the lead quoting them under part B's texts before §7's merge.
    **Settled at §7's merge on 2026-11-20 (`6fe69bd`):** a size is the bare number, `16` to `256`, at 11
    in `FontWeight` SemiBold, in `VcTextSecondaryBrush`, centred under its image on a whole pixel
    (`IconSheet.ArrangeOverride`). At the regular weight `TextInk` could not read the token on white:
    `48` centred in a box as wide as its image read `#6B6572`, 15 off `#5C6572`, and on whole pixels `20`
    and `32` read `#666572`, 10 off, past its tolerance of 8; in SemiBold every size reads its token
    exactly in both themes. The heading is `VisualCommit.ico` at 13 in `VcTextPrimaryBrush` (`#E4E7EC`
    dark, `#1B1F27` light); row 2 has no heading and no labels. Each size is no wider than its image, so
    row 1's lefts and open point 45's hold. `Phase8aExpectations.B` holds them (`HeadingFontSize`,
    `SizeFontSize`, `SizeFontWeight`); the checks also assert the heading's font size and colour and
    each size's weight, and part B's texts quote them.
45. **Row 2's layout.** 7.5 gives row 1's layout (left 24, gap 12, bottoms aligned) and row 2's contents
    and order only. This report reads row 2 as laid out as row 1, below row 1's sizes: lefts 24, 52, 88,
    132, 192, 268, 408, 436 and 480, ending at x 608. Neither row's top nor the heading's height is fixed:
    the checks assert bottoms aligned, whole pixels and both rows inside 1100×700. §7's builder confirms.
    **Settled at §7's merge on 2026-11-20 (`6fe69bd`):** as this report reads it, row 2's lefts 24, 52,
    88, 132, 192, 268, 408, 436 and 480, ending at x 608 (`Phase8aExpectations.B.Row2Lefts`, `Row2End`).
    §7's builder fixed the lines too: the heading's top at y 24, row 1's bottoms on y 312, the sizes'
    tops at y 316 and row 2's bottoms on y 488 (`HeadingTop`, `Row1Bottom`, `SizesTop`, `Row2Bottom`);
    the checks assert both bottom lines and both rows' ends, x 1054 and 608, exactly.
46. **The sheet's ids.** 7.5 names none. No step clicks or focuses anything in the sheet, so the checks
    read `IconSheet`'s images and texts from the control itself, row by row in order. §7's builder.
    **Settled at §7's merge on 2026-11-20 (`6fe69bd`):** no ids. The checks read `IconSheet`'s `Heading`,
    `Row1`, `Row1Sizes` and `Row2` in order, and compare its `Row2Files` with
    `Phase8aExpectations.B.Row2`.
47. **The centre pixel and the gaps.** 7.5 gives no index for "its centre pixel": this report reads the
    pixel (N/2, N/2), zero-based. With the owner's mark it lies inside the opaque white pupil in every
    file, so its composite is white over either background: it proves only that the image is drawn with
    its pupil at the centre, not its place to the pixel and not the composition: a shift of a pixel, or
    at the larger sizes of several, leaves the centre inside the pupil. The size and place are proven by
    `Bounds` exactly N×N on whole pixels, and the background by the gaps' colour. "The gaps" are read as
    every pixel between neighbouring images, across the gap, from the taller image's top to the row's
    bottom line. A pixel the masters leave transparent in every file (the top-left, outside the small
    drawing's corner at radius 3.75 and inside the large drawings' margins) would test the composition
    too; it is no expectation of the design's. The lead, before §7's build: add it or leave it.
    **Settled by the lead on 2026-11-20:** added. The sheets also assert one pixel that every master
    leaves transparent, the top-left pixel of each drawn image, which equals the row's background, so
    that the composition over the background is proven and not only the pupil at the centre (7.5; B1,
    B2).
48. **The real window's comparisons.** 7.5's (a) compares "its opaque pixels" within 2 per channel; (b)
    says "equals that frame within 2", which this report reads as (a): the pixels at alpha 255, per
    channel. Neither says what follows when the extracted icon's size is none of the `.ico`'s ((a) then
    fails, since it asserts a frame of that size) or when neither `WM_GETICON` size is ((b) then compares
    nothing and only run.txt shows it); both sizes are unverified under per-monitor DPI (12.9). A failure
    is a finding for the lead, never met by a wider tolerance. §12's builder, in its first runs; the lead
    rules on a miss. For 7.9 item 2, run.txt's `ICON_SMALL` size is read against `SM_CXSMICON` at the
    window's DPI (B1 (c)). `ICON_BIG` is recorded beside `SM_CXICON` but not paired with it: Avalonia
    12.1.3 loads the big icon at its own taskbar size (`LoadBigIcon`, `s_taskbarIconSize` in
    Avalonia.Win32's metadata; the value not read), so a difference there is no miss by itself. Whether
    to assert the small pair is the lead's (the design only writes the numbers into run.txt).
    **Settled by the lead on 2026-11-20** for the small pair: `ICON_SMALL` and `SM_CXSMICON` are written
    to run.txt and inspected, not asserted. The rest of this point stands.
    **Changed by step 19's fix (2026-11-24; `3e32b9b` on `wip/p8a-realwindow`; ruling 100)** for (a):
    the executable's icon is asked at 64 pixels (`Icon.ExtractIcon`), a frame the `.ico` holds, so its
    size no longer follows the scaling, and an extracted size that is none of the `.ico`'s can no longer
    come of a scaling such as 175 %, where `ExtractAssociatedIcon` would give 56 (reasoned, not
    measured; B1 (a)). (b) stands.
49. **The crop.** "The title bar's left 64 × caption height" (7.5, 12.3.4) gives neither the scale of the
    64 nor the caption height's source. This report reads 64 pixels of the framed capture from its left
    edge (the invisible resize border that `GetWindowRect` includes among them) and the caption's height
    in the capture's own pixels, from its top; in phase 7b's references at 200 % the default icon lies
    inside such a crop. §12's builder settles the height's source in its first run (12.8 item 3) and
    names it in run.txt.
50. **B2's wait.** 0.5 and 7.5 ask for "the light title bar" after the real click on `ThemeSwitch` and
    name no condition for the title bar's redraw. §12's builder names one (a named condition with a limit,
    12.3.1) and run.txt says which.
51. **The taskbar button's outcome.** 7.5 and 12.3.4 say "asserted to exist" and also that no button
    found makes the step "Not run", checked by hand at the gate. This report reads: found within 10 s,
    its existence and bounds are asserted and it is captured; none found, the method does not fail on
    it, run.txt has the line, and the report's B2 says "Not run" for that step with its reason. 7.5's
    "starts with VisualCommit" is read for 12.3.4's "named VisualCommit". The lead, before §12's build.
    **Settled by the lead on 2026-11-20:** as this report reads it: found within 10 s, its existence and
    bounds are asserted and it is captured; none found, the method does not fail on it, run.txt has the
    line, and the report's B2 says "Not run" for that step, which is then looked at by hand at the gate
    ("Checks by hand").
    **Changed by step 19's fix (2026-11-24; `e3c0884` and `82922f5` on `wip/p8a-realwindow`; ruling
    100):** every button named so is noted, and only those on the display that holds the app's window
    count. Exactly one there is captured as before; none found, and found but none there, are two "Not
    run" lines, each looked at by hand; more than one there captures nothing and fails the launch at its
    end, saying to close or unpin the other VisualCommit. A button does not say whose process it is,
    and Windows shows a window's button on every display's taskbar by default, so a count over every
    taskbar would fail with no other VisualCommit running. B2's taskbar step above has the words.
    **At the gate (D246's two runs, 2026-11-26, and the pass of 2026-11-27):** exactly one button,
    `VisualCommit - 1 running window`, on the taskbar of the window's display, found within 0.1 s each
    time and captured; the inspection read the owner's mark on it, so nothing was left to look at by
    hand ("Checks by hand"). So it was in the pass of 2027-01-01 too.
52. **The title in the three framed captures.** 7.6's "the title moved right", against phase 7b's
    references, where an icon already stands before the title. The expected regions stay 0.7's "the
    title bar" and §2's `FilterBox` box (open point 55); the lead reads it at the gate.
    **At the gate:** the first counted round's inspection read the three (phase 0's `A` and `B`,
    phase 6's `s15`) against phase 7b's references with those regions: the owner's mark where the
    default icon stood, and in `A` the title and the caption buttons where they were; what else
    changed was the desktop's, around the window and in the title bar's tint. Those of 2026-11-27
    are the same but for that tint over a new wallpaper.
53. **The pictures' names.** 7.5 and 12.3.4 name part B's pictures without a step letter
    (`b1-icon-sizes-dark`, `b2-taskbar-button-enlarged`), which 0.3's pattern allows; parts L's and I's
    carry one. This report keeps the design's names, which §12 reads from `Phase8aExpectations.B`. The
    lead, if the convention's step letter is to hold for every part.
    **Settled by the lead on 2026-11-20:** part B's pictures keep the design's names, without a step
    letter ("Conventions of every part").
54. **What is unverified until the builds run** (7.8, 7.9 items 2, 3 and 5; 12.9). Round 2's pictures
    were rendered by Edge: §7's builder compares the tool's renders of `icon-small.svg` at 16, 20, 24, 30
    and 32 with round 2's `small-zoom.png` before the files are frozen and reports each pixel that
    differs by more than a tenth (7.8); the inspection's "crisp" and "soft" are round 2's, read again on
    the tool's files. Round 2's README calls 24 crisp; its own `small-zoom.png` shows the line at 24
    with a half-covered row above and below (the grid's ×1.5), and this part expects that at 24 (the
    conventions, B1's inspection, B1 (c)). 7.5's "its parts distinct at 16 and 20" is read for the frames from
    `icon-small.svg`: the `.iconset`'s `icon_16x16` is the macOS drawing at 16, which round 2's README
    calls soft in every set drawn, and is judged only as the same mark. `HeadlessIconLoaderStub` taking
    the `.ico` is shown by `WindowIconTests` and `ShellTests`; Avalonia's Win32 icon picking a frame per
    DPI, `WM_GETICON`'s and `ExtractAssociatedIcon`'s sizes under per-monitor DPI, the taskbar button's
    name and its reach from the desktop root, and a capture outside the window by §12's first runs and
    D246's. §7's builder and §12's builder; the lead at each merge.
    **Settled at §7's merge on 2026-11-20 (`6fe69bd`)** for §7's part: the tool's `.ico` frames from
    `icon-small.svg` at 16, 20, 24, 30 and 32, over `#202020` and `#F3F3F3`, against Edge's pixels read
    from `small-zoom.png`: at 16 and 24 no pixel differs by more than a tenth (25.5 of 255 in a
    channel); at 20 six on each desk do, at 30 two and at 32 five (up to 42), all on antialiased curves
    (the tile's rounded corners, the eye's outline, the pupil), none on a straight edge of the grid, and
    nothing shifted (a mean difference of 1.4 to 2.5 per channel), so no master is at fault. The
    inspection of `b1-icon-sizes-dark` and `b2-icon-sizes-light` read 16 and 32 crisp, 20 the softest,
    24's line two solid rows with a half-covered row above and below, and the `.iconset`'s
    `icon_16x16` soft. `WindowIconTests` and `ShellTests` pass, so `HeadlessIconLoaderStub` takes the
    `.ico`. The rest of this point, §12's, stands.
    **Changed by step 19's fix (2026-11-24; ruling 100):** B1 (a) no longer takes
    `ExtractAssociatedIcon`; the executable's icon is asked at 64 (`Icon.ExtractIcon`), a size the
    `.ico` holds at any scaling (open point 48), so of this point's sizes only `WM_GETICON`'s stays
    unverified under per-monitor DPI.
55. **The framed captures' second region.** 0.7's row "The window's icon", its sentence "Every one but
    the framed captures is in the 1,333", 7.6 ("at the title bar's left only") and 12.6 name only the
    title bar for the three framed captures. §2's placeholder (1.5) also changes them, in the
    `FilterBox` ("Changes to expected results", part B). The report's §2 section (its "Changes to
    expected results" for part L, the scan's lists) leaves them out too: its 1,350 are phase 7b's
    scripted pictures and captures, without the three framed ones. The lead, before the gate: corrects
    the design and that section, and writes both regions into the gate's `--expected` file, the
    `FilterBox` box at the client area's place read on the gate's captures.
    **Settled by the lead on 2026-11-20:** the design's 0.7 (the row of the window's icon and the
    sentence after the table), 7.6 and 12.6 now say that the three framed captures also change in the
    `FilterBox` placeholder, by §2, and part L's "Changes to expected results" says so. The gate's
    `--expected` file gives each the title bar (§7) and its twin's placeholder box moved by the frame,
    its place read on the gate's captures.

### Part A: About and the third-party notices

Settled before this part was written: the owner's mark, Lens, stands in `AboutIcon` from the start
(1.17, 7.8; 13.4 item 10); `VcLinkButton` is §8's and §5's first-run links stay `VcFlatButton`s (13.2);
About's guide link reads `Open the user guide` beside the label `User guide` (13.2, 1.13); A4 is repeated
in the real window (13.2).

Where the design's sections differ about this part, with the reading this report takes (the lead
confirms):
- **8a's own pictures that §8 changes.** 0.7 names three (`k3a`, `l3a`, `l3f`) and 8.6 none; 5.5 gives
  `f12a-row-next-start`, `f12b-row-too-old` and `f14a-netrc-note`, pictures of the settings screen, which
  gain the About button too: open point 67. **Settled (the lead, 2026-11-21):** six, not three: `k3a`,
  `l3a`, `l3f`, and part F's `f12a-row-next-start`, `f12b-row-too-old` and `f14a-netrc-note`, in the
  About button's region; the design's 0.7 is corrected to name the six (open point 67).
- **The placeholder.** 8.9 item 8 says part A shows §7's placeholder and changes when the chosen mark is
  regenerated; 1.17 and 7.8 say the owner chose before §7 was built and §7 wrote no placeholder: open
  point 69. **Settled (the lead, 2026-11-21):** 8.9 item 8 is corrected: part A shows the mark from its
  first run (open point 69).
- **Launch 3's first key.** 12.3.3's rule (a launch whose first input is a key asserts `ForegroundIsThis`
  first) names launches 5 and 6; launch 3's first input is also a key: open point 72. **Settled (the
  lead, 2026-11-21):** launch 3 asserts `ForegroundIsThis` before its first key, as launches 5 and 6 do
  (12.3.3 reads "launches 3, 5 and 6"), with one real click on the title bar as its fallback (open point
  72).

Still open, each with the reading this report takes and who settles it; a point the lead settled on
2026-11-21 says so:

56. **About's place.** 8.5 puts `SettingsNavAbout` at (141, 255) at 1100×700 and (551, 415) at 1920×1080,
    and 0.7's region starts at x 141; phase 7a's and 7b's expectations put `SettingsNavAccounts` at (140,
    223) and (550, 383), asserted within 2. The checks assert the design's places within 2, as 7a does,
    and, exactly, that About lies 32 below Accounts with the same left. `Phase8aExpectations.A` holds the
    place §8's builder reads; the lead confirms before §8's merge. **Settled (the lead, 2026-11-21):** as
    this report has it: the design's places asserted within 2, and About exactly 32 below Accounts with
    the same left; `Phase8aExpectations.A` holds the place §8's builder reads. The lead's `--expected`
    file for §8's merge takes the region from x 140, and the design's 0.7 and 8.6 give it as x 140–317,
    y 255–285 at 1100×700 (x 550–727, y 415–445 at 1920×1080): phase 7a's and 7b's expectations put the
    section list's buttons at x 140 and 550, asserted within 2. 8.5's places for About stay as written.
    **Settled by §8's build (merged at `f014b2b`):** `Phase8aExpectations.A.AboutAt` (141, 255) and
    `AboutAtFull` (551, 415), asserted within 2.
57. **Method 1's order.** 8.5 lists A1's three Tabs before A4; 12.3.4 has the real window go from A1's
    picture to A4 by "Tab to `AboutShowLicenseButton`". Method 1 takes A4 after A1's first Tab, which
    lands on `Show license…`, and A1's walk goes on from there after Esc gives the focus back: the three
    Tabs still stop at `Show license…`, `Show third-party notices…` and the repository link, and the twin
    takes its steps in the launch's order. 8.5's "For §12: A1 up to the Tab walk" is read as "up to it,
    not including it" (12.3.4 names no Tab walk). The lead. **Settled (the lead, 2026-11-21):** as this
    report reads it.
58. **The text dialog's card.** 8.2 gives `Border.dialogCard.document` MaxWidth 760, MaxHeight 600, Margin
    40, stretched, and no place. This report derives 760 × 600 at (170, 50) at 1100×700 by the rule the
    settings card follows (`Theme/Dialogs.axaml`: stretched both ways and centred by its maximum). §8's
    builder confirms and `Phase8aExpectations.A` holds it; the checks assert its size and place within 2.
    **Settled (the lead, 2026-11-21):** as this report reads it; §8's builder fixes the values in
    `Phase8aExpectations.A`. **Settled by §8's build (merged at `f014b2b`):** 760 × 600 at (170, 50)
    (`Phase8aExpectations.A.DialogCard`), asserted within 2.
59. **The gaps with one part.** 8.3.2 gives 12 below the title for the switch and 8 below the switch for
    the text; with one part (the license) it does not say whether the text lies 8, 12 or 20 below the
    title. A4 asserts the order (title, text, buttons) and the buttons 20 below the text, not that gap; A5
    asserts 12 and 8. §8's builder fixes it in `Phase8aExpectations.A`. **Settled (the lead,
    2026-11-21):** as this report reads it; §8's builder fixes the values in `Phase8aExpectations.A`.
    **Settled by §8's build (merged at `f014b2b`):** with one text and no switch the text lies 12 below
    the title (`TextBelowTitleAlone`); with the switch, the switch 12 below the title and the text 8
    below the switch (`SwitchBelowTitle`, `TextBelowSwitch`). Method 1 asserts the 12 in A4 as well,
    within 0.5.
60. **A5's 1 s and End with word wrap** (8.9 item 3, 13.4 item 12): unverified until part A runs; if either
    fails, the lead rules during §8 (no wrap, or a later bound). The bound is also read in CI's six jobs,
    whose runners are slower than the laptop (macOS's above all): the lead's ruling says whether it holds
    there or is asserted on the laptop alone. **Settled (the lead, 2026-11-21):** the bound stays 8.5's
    and is asserted by the scripted check wherever it runs; the check also writes the time it measured to
    its output. If the whole default run or one of CI's jobs fails it, the lead rules then, with the
    measured times, and no bound is loosened ahead of that. **At §8's merge (the lead, 2026-11-21):**
    the bound stays. §8's build asserts it at the method's end, not right after step 3, so that a slow
    opening still lets steps 4 to 7 run and save their pictures; the time is still the one from the
    click to step 3's wait, written to the output. It held in the lead's runs and in all six jobs of
    CI's run 44969394972, the merge's; it failed in the builder's and a fixer's runs on the laptop
    while other agents built and tested beside them (1,001 to 2,119 ms; 1,164 to 1,759 ms). No ruling
    until the whole default run or a CI job fails it. End with word wrap shows the true last line in
    §8's runs, and the view lets go of the end when the reader moves up
    (`DocumentTextViewTests.A_wheel_up_after_End_leaves_the_end_though_the_lines_it_brings_in_wrap`).
61. **The texts' last line.** `THIRD-PARTY-NOTICES.md` is expected to end with a line end, after which
    AvaloniaEdit counts an empty last line. A5 reads 8.5's "its last line at the bottom" as: the scroll
    offset at its end; the document's last line, that empty line, as the view's last visual line; and the
    file's last line that is not empty shown whole in the view with only empty lines below it. The same
    holds for `LICENSE` in A4, which ends with a line end: the file has 21 lines, the document 22
    (`Document.LineCount` 22, its last line empty); if `Phase8aExpectations.A` holds a count, it keeps the
    file's 21 and asserts `LineCount` as that count + 1. §8's builder confirms. **Settled (the lead,
    2026-11-21):** as this report reads it; §8's builder fixes the values in `Phase8aExpectations.A`.
    **Settled by §8's build (merged at `f014b2b`):** `LICENSE` has 21 lines
    (`Phase8aExpectations.A.LicenseLines`), the document 22 (`LineCount` asserted as 21 + 1), and A4
    asserts lines 1 to 22 in view.
62. **The icon's pixels.** 8.3.1 gives `AboutIcon` 48 × 48, decorative, drawn in high quality from the 96
    PNG. This report adds part B's two readings (the centre pixel white, the top-left pixel the card's
    background, each within 2), from 1.17's description of `VisualCommit-96.png`. The lead keeps or
    drops them before §8's build. **Settled (the lead, 2026-11-21):** kept. **Settled by §8's build
    (merged at `f014b2b`):** A1, A2 and A3 also assert the conventions' source, the 96 × 96 bitmap, and
    `BitmapInterpolationMode.HighQuality`.
63. **A link's hover.** 8.3.1: the links underline while hovered or focused. A1 shows the focus's underline;
    no check hovers a link (G3 is part G's, by Tab). The lead, if a hover step is wanted (a picture with
    the pointer kept on `AboutRepositoryLink`, its tooltip then open). **Settled (the lead,
    2026-11-21):** no hover step and no hover picture.
64. **The real window at 1920×1080.** 12.3.4 says, within A1, "at 1920×1080 too when `app.Fits(1920,
    1080)`" and not how the window gets there or back. This report reads it as A1's second capture: About
    still open, the window sized 1920×1080, captured as `a3a-about-1920` and compared with A3's picture,
    then sized 1100×700 again before A4, whose twin is at 1100×700; each resize is followed by a wait on
    `SettingsNavAbout`'s place, because the card, a plain `Border`, is no UI Automation element; and
    run.txt's line in phase 0's form, naming A1. A3 itself stays scripted only: 0.5, 8.5's table and 12.5
    count A1 and A4 as the repeated checks, and 8.5's last paragraph and 12.3.4 put the capture at
    1920×1080 inside A1's steps. On the laptop at 200 % 1920×1080 does not fit, so D246's runs and the gate
    show only the line. §12's builder; the lead. **Settled (the lead, 2026-11-21):** as this report reads
    it; §12's builder. **At the gate:** so it was: launch 3's run.txt says `A1 (1920x1080): not
    run. A 1920x1080 window does not fit the 1500x952 work area at 200% scaling.` in D246's two runs
    and in the passes of the last two rounds.
65. **The version in the real window.** 12.3.4 asserts `AboutVersion`'s name equal to
    `BuiltVersionDisplay()`. A build whose `ProductVersion` holds no `+<commit>` shows `0.1.0`, and the
    equality still holds, though ruling 59 asks for the short commit. Whether the launch also asserts that
    the name ends with ` (` and seven hexadecimal digits and `)` is the lead's, before §12's build;
    `ProductVersion`'s form is unverified until then (8.9 item 7, 12.9). **Settled (the lead,
    2026-11-21):** launch 3 asserts the equality with `BuiltVersionDisplay()` and also that the name ends
    with ` (`, seven hexadecimal digits and `)`. If the pass's Release build carries no commit, the
    launch fails saying so, and the lead rules then (unverified until §12's first run).
66. **What the text dialog leaves to its builder.** How `TextDocumentText` draws no caret (8.3.2: "no caret
    drawn"): A4 and A5 assert it by inspection and through whatever the builder names in
    `Phase8aExpectations.A` (the caret hidden or its brush transparent). And the frame on the opening
    button after Esc (A4): 8.3.2 gives the focus back; the frame follows from today's `MainWindow`, which
    gives the focus back to an element under a stacked dialog by Tab. A4 asserts the frame after a
    keyboard opening; A5, opened by a click, asserts the focus only. §8's builder confirms. Whether UI
    Automation reports the editor or its `TextArea` as the focused element is confirmed by §12's first
    run, through run.txt's note of which condition of the text's wait held (as part K's launches 11 and
    12). **Settled (the lead, 2026-11-21):** as this report reads it; §8's builder and §12's first run, as
    it says. **Settled by §8's build (merged at `f014b2b`):** the text area's caret brush is
    `Brushes.Transparent` (`DocumentTextView`), and A4 and A5 assert a solid brush whose alpha is 0, so
    that a missing brush fails; the text takes the focus at opening without the keyboard's frame
    (`NavigationMethod.Unspecified`, as the diff's text does). What UI Automation reports stays §12's.
67. **8a's own pictures with the settings screen.** 0.7 and 8.6 omit `f12a-row-next-start`,
    `f12b-row-too-old` and `f14a-netrc-note` (part F, 5.5), which show the section list at 1100×700 and so
    change in x 140–317, y 255–285 at §8's merge. The lead names them in the `--expected` file for §8's
    merge and corrects 0.7. **Settled (the lead, 2026-11-21):** six, not three: `k3a`, `l3a`, `l3f`, and
    part F's `f12a-row-next-start`, `f12b-row-too-old` and `f14a-netrc-note`, in the About button's
    region. The design's 0.7 is corrected: it reads "Six" for "Three" and adds part F's three, which show
    the settings screen's section list, in x 140–317, y 255–285 at §8's merge.
68. **The references for §8's comparison.** 8.6 compares against `references/wave1/` "with these regions
    and wave 2's"; since wave 2's close the later merges' references are
    `D:/Projects/Personal/phase8-work/references/wave2/` (the report's "Wave 2's comparison"), which hold
    wave 2's changes already. This report reads 8.6 as a comparison against `references/wave2/` with
    8.6's regions and open point 67's. The lead confirms. **Settled (the lead, 2026-11-21):** from wave
    2's close the references of every later merge are `D:/Projects/Personal/phase8-work/references/wave2/`,
    and after wave 3's close wave 3's. The design's 0.7, 8.6, 9.6 and 10.6 say "the references of the
    last closed wave (wave 2's from its close)".
69. **The placeholder in part A's pictures** (8.9 item 8). Settled by 1.17 and 7.8: the owner's mark was
    chosen before §7 was built, §7 wrote no placeholder, and `AboutIcon` shows the mark from part A's
    first run. Should the masters change again, part A's pictures change with part B's and are inspected
    again; no assertion of part A names a shape. The lead corrects 8.9 item 8. **Settled (the lead,
    2026-11-21):** 8.9 item 8 now reads "Settled (1.17, 7.8): the owner chose the mark before §7 was
    built, so part A shows it from its first run; should the masters change again, part A's pictures
    change with part B's and are inspected again."
70. **The notices in pictures.** `a5a` to `a5c` show the notices word for word (D431, D432): third parties'
    names and copyright lines, and whatever addresses the vendors' files hold. No text of this report
    quotes them, and the `@` rule is About's own texts'. The lead, if any line should be kept out of a
    picture (a scroll position, or another vendor file than Avalonia's for `a5c`). **Settled (the lead,
    2026-11-21):** as this report reads it; the lead at §8's merge, if a line should be kept out of a
    picture. **At §8's merge (the lead, 2026-11-21):** `THIRD-PARTY-NOTICES.md` quotes the copyright
    lines word for word, their holders' e-mail addresses included (8.3.4 as written): "no e-mail
    address" meant the owner's and About's own texts, not third parties' notices. Six addresses, each
    inside a fenced block, which
    `ThirdPartyNoticesTests.The_notices_files_only_addresses_are_its_copyright_lines` admits and no
    other; About's own texts hold no `@`, as before. They lie on the file's lines 72 to 376 of 945,
    out of `a5a`'s and `a5b`'s view, and Avalonia's file holds none. The vendors' files are kept byte
    for byte (`notices/** -text`). No line is kept out of a picture.
71. **The neutral point at 1920×1080.** (760, 687) lies inside the settings card, which ends at y 880, in
    the section's column; About's form, "about 356 high" (8.3.1), ends above it, so nothing is hovered
    there. If the form reaches it (a link would then show its hover underline in `a3a`, and a real pointer
    could open a tooltip), §8's builder tells the lead, who moves part A's resting point at that size in
    both harnesses. **Settled (the lead, 2026-11-21):** as this report reads it; §8's builder, as it says.
    **Settled by §8's build (merged at `f014b2b`):** About's form ends at about y 591 at 1920×1080, by
    the builder's reading, so nothing lies under the neutral point and the resting point stays.
72. **Launch 3's first key.** By 12.3.3's rule the launch asserts `ForegroundIsThis` before A1's
    `Ctrl+Shift+P`; 12.3.4 names the rule for launches 5 and 6 only and gives launch 3 no fallback. This
    report gives it one: if `ForegroundIsThis` fails, a real click at the neutral point (on nothing on the
    welcome page, after B1's captures), as phase 7a's real-window B7 makes before its `Ctrl+Shift+P` on one
    empty tab, then `ForegroundIsThis` asserted again within 5 s, else the method fails before any key.
    The lead makes the final choice before §12's build: this click, a click on the title bar away from its
    left end (12.3.5's ruling 2), or no fallback. **Settled (the lead, 2026-11-21):** launch 3 asserts
    `ForegroundIsThis` before its first key, as launches 5 and 6 do (12.3.3 reads "launches 3, 5 and
    6"). Its fallback, if the assertion fails, is one real click on the window's title bar, away from its
    left end (where the icon opens the system menu) and from the caption buttons, then
    `ForegroundIsThis` asserted again within 5 s, else the method fails before any key (12.3.5's second
    ruling, for the main window too). No click at the neutral point. The launch's steps above and the
    design's 12.3.4 launch 3 say so.
73. **What the design leaves unnamed.** The colours of `AboutName`, `AboutVersion`, `AboutCopyright` and
    `AboutLicense` (8.3.1 says "tokens only", and names none): the checks assert none of them by value. The
    switch buttons' widths: 8.5 expects the five in one row of the card's content (718 wide at 1100×700);
    if `SkiaSharp and HarfBuzzSharp` wraps to a second row, §8's builder tells the lead. §8's builder.
    **Settled (the lead, 2026-11-21):** as this report reads it; §8's builder, as it says. **Settled by
    §8's build (merged at `f014b2b`):** `SkiaSharp and HarfBuzzSharp` stays on the switch's one row (A5
    asserts the five buttons' tops equal); the four colours are asserted by no value.
74. **Unverified in the build** (8.9 items 1, 2, 4 to 6): `NativeMenuItem.Command` in Avalonia 12.1.3 and a
    `NativeMenu` under the headless platform (`AboutEntryTests`; without `Command`, `App.ShowAbout`); the
    macOS menu itself (8b's Mac checklist); Wuffs, SPIRV-Cross and any other component Microsoft's file
    omits, whose licenses are read at the source; the macOS and Linux natives, proven only in CI's macOS
    and Linux jobs; `ci.yml`'s `paths` order rule, until a push changes only the notices. No check of
    part A depends on them. §8's builder; the lead at §8's merge. **Settled (the lead, 2026-11-21):** as
    this report reads it; §8's builder and the lead at §8's merge, as it says. **Settled by §8's build
    (merged at `f014b2b`) and CI's run on the merge:** `NativeMenuItem.Command` exists in Avalonia
    12.1.3, so the item's `Command` is `App.AboutCommand`, and `NativeMenu.GetMenu(Application.Current)`
    reads the menu under the headless platform (`AboutEntryTests`); Wuffs (MIT and Apache-2.0) and
    SPIRV-Cross (Apache-2.0 or MIT) have their licenses as read at their sources;
    `ThirdPartyNoticesTests` passed in all six of CI's jobs in run 44969394972, the macOS and Linux
    natives among what it checks (8.9 item 5). Still open: the macOS menu itself (8b's Mac checklist)
    and `ci.yml`'s `paths` order rule, until a push changes only the notices (8.9 item 6).

### Part U: screen readers: the graph's row, the names and the sweep

Numbered on from part A's: U 75 to 92. §9's builder, or the lead, settles each before §9's merge
unless it names another; §12's builder follows the report's steps for launch 13.

Where the design's sections differ about this part, with the reading this report takes (the lead
confirms):
- **The branch toggles' names** (open point 75). 1.12 and 9.3.6 bind `ShowRefFormat` and
  `StopSoloingRefFormat` over `RefItemRow.Text`; 9.5 expects `Show feature/alpha in the graph` and
  `Stop soloing feature/ff`. The left panel's row text of a branch in a folder is the folder's leaf
  (`LeftPanelViewModel.AddFolder`: `alpha`, `ff`), its full name being `RefItemRow.ToolTip`; so over
  `Text` the names would read `Show alpha in the graph` and `Stop soloing ff`, and the hidden
  `feature/alpha` and its hidden upstream `origin/feature/alpha` would both read `Show alpha in the
  graph` under `RefList`, which 9.3.8's `duplicate` rule reports, while 9.4 counts `RefHiddenToggle`'s
  duplicates among the findings §9 must clear. This report reads 9.5: the branch's full name, as the
  menus' own items word it (`Hide feature/alpha`, `Stop soloing feature/ff`, over `GitRef.Name`), so
  `Show origin/feature/alpha in the graph` for the upstream. The lead corrects 1.12 and 9.3.6 (over
  `RefItemRow.ToolTip`, or a property of its own), or 9.5 and this part's U3. **Settled (the lead,
  2026-11-21):** the ref's full name, as 9.5 and this part have it and as the menus word it: `Show
  feature/alpha in the graph`, `Show origin/feature/alpha in the graph`, `Stop soloing feature/ff`. The
  design's 1.12 and 9.3.6 are corrected: `ShowRefFormat` and `StopSoloingRefFormat` are bound over the
  ref's full name (the string the row's tooltip shows for a branch or a tag, `RefItemRow.ToolTip`, or a
  property of its own that holds the same), not over `RefItemRow.Text`. This part's U3 stands as
  written.
- **The walk-through's step 2** (open point 86). 9.3.9's step 2 expects "the selected row" after
  "Commit graph, list" on F6; 9.3.2 and 9.3.4 expose and speak no row while none is selected, and a tab
  opens with none selected (its right panel's placeholder, phase 6's K12). This part's text says so at
  step 2 and lets step 3's first Down select the working-changes row. The lead, before the gate.
  **Settled (the lead, 2026-11-21):** the design's 9.3.9 follows this part, which follows the code: F6
  to the graph is heard as "Commit graph, list" alone while no row is selected (9.3.2, 9.3.4); step 3's
  first Down selects the working-changes row, and each later step that assumed a selection is worded
  from the row the keys really reach, as this part has them.
  **Changed by D481 (2026-11-30):** step 2 now expects the entry row, "Working changes", by the
  focus.
- **The walk-through's step 11** (open point 86). 9.3.9's step 11 ("F6, Tab to a file: its path,
  'button'") against the details panel as built: F6 into the right panel already puts the focus on
  `FileList`'s first row (`KeyRegionNavigator`'s mark `FileList`, phase 6's design 6.6; phase 6's K12
  after its step 13, where the row is named `core.txt`), and a `ChangedFile` row is named by
  `ChangedFileRow.Name`, the file's own name (`RightPanelView.axaml`), its path being its tooltip; 1.12
  and 9.3.6 rename no file row. This report reads the code: F6, no Tab, "alpha.txt, button". The lead
  corrects 9.3.9's step 11 before the gate (to "F6 to the right panel: the first changed file's row,
  its name, 'button'"). **Settled (the lead, 2026-11-21):** step 11 reads "F6 to the right panel: the
  first changed file's row, its name, 'button'"; the design's 9.3.9 follows this part.
- **9.4's "No other"** (open point 92). 9.4 was written before wave 2's `KeyboardPassTests` fact
  `ReadmesStageFact` (`1355a20`). This report lists its change under "Changes to expected results"; the
  lead adds it to 9.4's "Earlier tests that change" before §9's build. **Settled (the lead,
  2026-11-21):** the design's 9.4 gains `KeyboardPassTests.ReadmesStageFact`, as the part's
  `forTheDesign` words it. (The pre-gate round's Ctrl+Tab ruling rewrites that test later; that is
  status.md's step 19.)

Still open, each with the reading this report takes and who settles it; a point the lead settled on
2026-11-21 says so:

75. **The branch toggles' names**, above. The lead, before §9's build. **Settled (the lead,
    2026-11-21):** the ref's full name, as above; U3 stands as written.
76. **U1's order.** 9.5 lists "Down; Up to the stash row and the working row; Shift+Down twice (`u1b`);
    the working row (`u1c`)". From the working-changes row or a stash, Shift with an arrow has no anchor
    and moves as without (phase 4's 4h; `CommitGraphControl.ExtendWithKey`), so three rows cannot be
    selected right after the Ups as listed. This report takes: Down, Up, Shift+Down twice (`u1b`), then
    six Ups through the stash to the working-changes row (`u1c`), then a branch clicked. It also reaches
    "F6, 'Main work' selected" (9.5) by a click on `Local branches › main` and F6, as the spike's S4 shows
    a ref's click selecting the row; a click on the graph row would leave the focus on the graph, from
    which F6 moves away. §9's builder confirms; the lead if otherwise. **Settled (the lead,
    2026-11-21):** as this part has it (a click on `Local branches › main`, F6, Down, Up, Shift+Down
    twice, six Ups through the stash to the working-changes row, a branch clicked). The design's 9.5
    outline is corrected to that order.
77. **The first Name change's old value.** The peer is made after F6 (step 3), so no name has been
    raised when step 4's Down moves the row; 9.3.4's table gives "old: the last name raised" for another
    row and "old null" for none to a row, and does not say which holds here. U1 asserts the old value
    from the second change on. §9's builder. **Settled (the lead, 2026-11-21):** as this part reads it;
    §9's builder fixes the value in `Phase8aExpectations.U`, and the lead quotes it in the report at §9's
    merge. **Settled by §9's build (merged at `769f459`):** null (`Phase8aExpectations.U.FirstOldName`),
    which methods 1 and 2 assert for their first change.
78. **The stash row's hint.** 9.3.5 gives `Commit {short SHA}` as the hint and names no other for a
    stash's row; this report expects `Commit 0e95aca`. §9's builder; the lead if another is wanted.
    **Settled (the lead, 2026-11-21):** `Commit {short SHA}`, as this part reads 9.3.5.
79. **The scenarios' extra state.** 9.5 says "README.md changed" and names `u-untracked.txt` for launch
    13, without contents. Method 3's staged `src/core.txt` and its untracked `u-untracked.txt` are this
    report's, so that "Unstage …" has a row and two unstaged rows can be selected and hovered (9.3.8's
    state 5: two unstaged and one staged file). `Phase8aExpectations.U` holds the contents. **Settled (the
    lead, 2026-11-21):** as this part reads it; §9's builder fixes the contents in
    `Phase8aExpectations.U`, and the lead quotes them in the report at §9's merge. **Settled by §9's
    build (merged at `769f459`):** README.md is written as
    `# Operations\n\nA change for the screen readers' checks.\n` (methods 1 and 3; `U.ReadmeChanged`);
    `src/core.txt` as `core\nmain work\nstaged for the names\n`, then staged (method 3;
    `U.CoreChanged`); `u-untracked.txt` holds `An untracked file whose row's buttons are named.\n`
    (methods 2 and 3 and launch 13; `U.UntrackedContent`).
80. **"Two branches hidden"** (9.5's U2, 9.3.8's state 5) is read as `Hide feature/alpha`, which hides
    `origin/feature/alpha` with it (phase 5's FL1), both rows shown once both `feature` folders are open.
    §9's builder. **Settled (the lead, 2026-11-21):** as this part reads it; §9's builder fixes the
    contents and the values in `Phase8aExpectations.U`, and the lead quotes them in the report at §9's
    merge. **Settled by §9's build (merged at `769f459`):** `Hide feature/alpha` (`U.HideFeatureAlpha`)
    hides `origin/feature/alpha` with it; method 3's step 4 waits for both rows' eyes, named
    `Show feature/alpha in the graph` and `Show origin/feature/alpha in the graph` (U3's table), and
    the two rows' help texts are `feature/alpha` and `origin/feature/alpha` (D456 (3); step 8).
81. **The left panel's rows themselves.** `RefItem` and `Section` are Buttons named by their row's text
    (`LeftPanelView.axaml`), so on the ops tab `RefList` holds two `RefItem`s named `main` (Local branches'
    and `origin`'s) and two named `feature` (the two folders), and two named `alpha` once both folders are
    open: each pair one automation id and one name under one items container, which 9.3.8's `duplicate`
    rule reports. 1.12's table names none of them, 9.4's first-run list ("at least") does not either, and
    9.3.6 names a control outside the table only at the lead's word. U2 and U3 expect `AssertNamed` to
    report nothing on the ops tab (and so does the sweep's state 5), which holds only once the lead rules:
    the rows named by their full names (`RefItemRow.ToolTip`), the rule's container narrowed, or an
    exemption for `RefItem`. The lead, before §9's build; this part's expectations follow the ruling.
    **Settled (the lead, 2026-11-21):** an exemption, not new names. A `RefItem` row keeps its
    automation name, the row's text (the leaf: `main`, `feature`, `alpha`), as every earlier test and
    every real-window helper finds it (`RealApp.RefRow`, `Phase1Checks.Graph`): no earlier test, helper
    or picture changes. 9.3.8's `duplicate` rule does not apply to `RefItem` under `RefList`:
    `AutomationSweep` holds that one exemption by the automation id, with its reason in a comment (a row
    of the branch list is told apart by its place under its section and its folders, and by its help
    text; the left panel as a tree with levels is the Backlog's, ruling 36). So `AssertNamed` reports
    nothing on the ops tab, U2's sweep state 5 passes, and U1's step 8 reads the focus on the `RefItem`
    named `alpha` (the row's text), not `feature/alpha`. The toggles inside the rows are unique by open
    point 75's ruling. **Settled at §9's merge (D456 (2), (3); 2026-11-21):** the exemption's reason, as
    first written, was that the row's full name is its tooltip, which its peer gives as its help text;
    as built the peer gave none, since the full name was the tooltip of the row's name text (`RefName`)
    and Avalonia's peer falls back only to its own control's tooltip. The `RefItem` button's
    `AutomationProperties.HelpText` is now bound to `RefItemRow.ToolTip`, the one exception to ruling
    34, with no tooltip on the button and nothing drawn: a branch's or a tag's row gives the ref's full
    name (`feature/alpha`, `origin/feature/alpha`; never `NameToolTip`, which reads "… is hidden in the
    graph" for a hidden branch), a folder's row its path (`feature`, `origin/feature`), a remote's row
    its name (`origin`), a stash's row its message; only a section's row (`Section`, a template of its
    own) gives none. Method 3's step 8 asserts the two `alpha` rows'. So the exemption's reason holds,
    and the sweep's comment says so. The first run's other duplicates (open point 90) are gone: the
    stage rows' buttons and the eyes by 1.12's names (open point 75), and the stacked dialogs' Cancel by
    D456 (2), a dialog being its own container.
82. **The comparison's route.** 9.5 names "the comparison's two" and no route; this report opens
    `Compare feature/conflict with main` from the left panel's menu (phase 5's 6.2), a branch comparison,
    so that `CompareClose` shows (`IsBranches`). §9's builder. **Settled (the lead, 2026-11-21):** as
    this part reads it; §9's builder fixes the contents and the values in `Phase8aExpectations.U`, and
    the lead quotes them in the report at §9's merge. **Settled by §9's build (merged at `769f459`):**
    `Compare feature/conflict with main` from the menu of the folder's `conflict` row; the comparison's
    ends read `From main` and `To feature/conflict` (`U.CompareFrom`, `U.CompareTo`), and it is one of
    branches (`IsBranches`); method 3's step 3 asserts both.
83. **The restore offer.** "Dismiss the restore offer" shows only after a discard (D62), so method 3
    confirms a discard of README.md and its end state carries README.md as committed and one backup ref
    (D67), as the sweep's state 5 does. The lead, if another route is wanted. **Settled (the lead,
    2026-11-21):** as this part reads it; §9's builder fixes the contents and the values in
    `Phase8aExpectations.U`, and the lead quotes them in the report at §9's merge. **Settled by §9's
    build (merged at `769f459`):** method 3's end state is the start's with README.md as committed
    (`# Operations\n`, `U.ReadmeCommitted`), README.md's status line gone, and one ref under
    `refs/visualcommit/backup/` whose commit holds README.md as it was (`U.ReadmeChanged`, read by
    `git show`); `src/core.txt` still staged, `u-untracked.txt` still untracked.
84. **"Close the diff"** (1.12's `CloseDiffButton`) is read in method 3, where README.md's diff is open,
    though 9.5's U3 list does not name it; launch 13 does not read it. **Settled (the lead,
    2026-11-21):** as this part reads it; §9's builder fixes the contents and the values in
    `Phase8aExpectations.U`, and the lead quotes them in the report at §9's merge. **Settled by §9's
    build (merged at `769f459`):** read in method 3's step 8, README.md's diff open: `Close the diff`,
    its tooltip `Close`, its help text the tooltip by the peer's fallback, no key (U3's table).
85. **The walk-through's start.** 9.3.9 starts "copies of the ops scenario with README.md changed and of
    a stopped merge" by the lead's line with CLAUDE.md's isolating variables, which do not set
    `VISUALCOMMIT_TIME_ZONE`: the heard dates are then the machine's zone, not 9.3.5's UTC. This report
    reads one session of two tabs (ops active), the stopped merge being
    `Scenarios.ConflictsStoppedAsync(ConflictsStop.Merge)`, as launch 13's, and a second start for steps
    20 and 21, made once the first app has closed (step 20). On the walk-through's data folder, a start
    while its window is open hands over (D421). If the lead prefers to leave the first app open, the
    second start needs an empty data folder of its own; it then opens one empty tab on the first-run
    screen. The lead may add `VISUALCOMMIT_TIME_ZONE=UTC` to the start line, so that the dates heard
    are the ones quoted. The lead, before the gate. **Settled (the lead, 2026-11-21):** the design's
    9.3.9 follows this part, which follows the code. The start: one session of two tabs, the ops copy
    active and the stopped merge second, by the lead's start line with CLAUDE.md's isolating variables
    and `VISUALCOMMIT_TIME_ZONE=UTC`, so that the dates heard are 9.3.5's; steps 20 and 21 by a second
    start with `VISUALCOMMIT_GIT_STAND_IN=none` after the first app has been closed, since one instance
    runs per data folder (D421). The owner hears the steps at the gate; a step whose words differ is
    written down as heard.
86. **The walk-through's steps that do not hold as 9.3.9 writes them, or that it leaves open.** Step 2
    (above); step 5, where End and PageDown both land on the last row, so one of them speaks nothing;
    step 6, which from the last row would select nothing more (this report starts it from HEAD's row,
    "Up until 'Main work' is heard"); step 11, where F6 already lands on the only file and the row
    speaks its name, not its path (above); step 15's word, which 9.3.9 leaves open (this report takes
    `alpha`); step 21, whose spoken result the design does not word (`GitStatus` is no live region; the
    screen and its focus stay): this report expects "Checking…" while the search runs and "Check again,
    button" with the focus given back. The lead, with the owner, before the gate. **Settled (the lead,
    2026-11-21):** the design's 9.3.9 follows this part, which follows the code. Step 2: F6 to the graph
    is heard as "Commit graph, list" alone while no row is selected (9.3.2, 9.3.4); step 3's first Down
    selects the working-changes row, and each later step that assumed a selection is worded from the
    row the keys really reach, as this part has them. Step 11: "F6 to the right panel: the first
    changed file's row, its name, 'button'". The owner hears the steps at the gate; a step whose words
    differ is written down as heard.
    **Changed by step 19 (2026-11-24; ruling 100, D463):** step 21 expects no "Checking…": the button
    is disabled and without the focus while the search runs and its text is no live region, so it was
    never spoken; once the search ends, "Check again, button" with the focus given back, described by
    the title of the state the search ended on (built in step 19's second round, `ff510ad`;
    `OutcomeAtFocusTests`). Step 14 listens for the start and the result only, and step 21a, Choose
    refused, is added ("Changed in this report after its first commit").
    **Changed by D481 (2026-11-30):** step 2 now expects the entry row, "Working changes", by the
    focus.
87. **Launch 13's details 12.3.4 leaves.** The click on the working-changes row before the double-click
    on `notes.txt` (the stage panel shows only then); `WindowLayout.RowHeight` ± 1 read in
    `GraphRowsBounds()`'s units (the window's, not the capture's pixels at 200 %); the run.txt line and
    the failure's message for a Name change without a LiveRegionChanged (D450 fixes the rule, not the
    words); each row button found by its id among the shown elements within the hovered row's vertical
    extent, its name then asserted (12.3.5; the buttons are siblings of the row's `StageFileRow` in UI
    Automation). §12's builder; the lead quotes the message here before §12's merge. **Settled (the
    lead, 2026-11-21):** §12's builder settles them, as this part says.
88. **The spike** (9.3.1; 13.4 item 14). If S1 (cold) finds no LiveRegionChanged from
    `GraphSelectedRow` and S2 (warm) does, the lead decides whether the public route stands; if neither
    does, the build stops until a decision names the `[PrivateApi]` route, and then U1 and launch 13 also
    assert its focus event (D445). The lead, at the spike, before §9's build goes on. **Settled (the
    lead, 2026-11-21; D455):** with a cold client (S1) no event came from `GraphSelectedRow`; once
    the client had read the graph's first child (S2), each move raised one Name change and one
    LiveRegionChanged. The public route stands with the risk recorded: nothing uses `[PrivateApi]`,
    so neither U1 nor launch 13 asserts a focus event (D445), and launch 13 reads the graph's first
    child before its moves. The cold case stays as D455 has it (the lead at §9's merge): the owner's
    Narrator listen decides whether the route stands, and if Narrator is silent a new decision names
    the route before the review.
89. **The short listen** (13.3, 13.4 item 13; D455): steps 2 to 6 and 14, by the owner, which D455
    brought forward from §9's merge to the first build the owner can hear. Asked for after the spike
    and again at §9's merge, and not held before the gate. **Settled:** the owner's listens took
    these steps, 2 to 6 on 2026-11-29 and all six on the fix on 2026-12-06 ("Checks by hand"; design
    13.1's rulings 117, 128 and 138).
90. **The first run's findings** (9.4, 9.5: "the report lists the states and the first run's
    findings"): `AccessibleNameSweepTests` on the code before §9's change, state by state, recorded
    under U2 at §9's merge; the list given in U2 is 9.4's "at least". **Settled at §9's merge
    (2026-11-21):** listed under U2. On the code before 1.12's names, 12 of the 13 facts then written
    failed and state 14's alone passed; every finding of 9.4's list came, and beside them the unnamed
    scroll bars of the palette, Keyboard shortcuts and the blame, and each sign-in dialog's Cancel over
    the settings screen's, which D456 (1) and (2) settle.
91. **The references of 9.6's comparison.** 9.6, 0.7 and 1.17 name wave 1's
    (`D:/Projects/Personal/phase8-work/references/wave1/`); the report's "Wave 2's comparison" makes wave
    2's the references of the later merges. This part reads wave 2's, with the lead's `--expected` file
    for §8's regions. The lead, at §9's merge. **Settled (the lead, 2026-11-21):** by part A's ruling
    3, which names this point: from wave 2's close the references of every later merge are
    `D:/Projects/Personal/phase8-work/references/wave2/`, and after wave 3's close wave 3's. The design's
    0.7, 8.6, 9.6 and 10.6 say "the references of the last closed wave (wave 2's from its close)".
92. **9.4's "No other"**, above: `KeyboardPassTests.ReadmesStageFact` changes with 1.12's
    `StageFileFormat` ("Changes to expected results"). The lead adds it to 9.4 before §9's build.
    **Settled (the lead, 2026-11-21):** the design's 9.4 gains `KeyboardPassTests.ReadmesStageFact`, as
    the part's `forTheDesign` words it. (The pre-gate round's Ctrl+Tab ruling rewrites that test later;
    that is status.md's step 19.)

Found at wave 3's merges, numbered on; neither is this wave's (the lead, 2026-11-21): each goes to the
review before the gate (status.md's step 19).

93. **A branch row's name while its folder opens** (the spike's S4). When `Local branches › feature` was
    clicked, UI Automation's FocusChanged named the focused `RefItem` `Avalonia.Controls.DockPanel` for
    a moment: by §9's builder's reading, the row's name binding is null while the folder's rows are
    rebuilt, and the peer falls back to its content's `ToString()`. The sweep, which looks once the
    panel has settled, does not see it; it is older than 8a and outside 1.12's table. The review before
    the gate reproduces it in a test, and the Narrator walk-through listens for it when a folder opens
    (step 10).
    **Settled by step 19's fix (`2466216`, merged at `c0bedc6`; screenreaders-4; rulings 99 and 100,
    D462 (3)):** a toggled folder or section keeps its row, so its button's data never goes null under
    it and its peer keeps the row's name. The Windows name itself is not reproduced headless (there the
    name read at that instant still falls back to the row's text), so the test asserts the cause:
    `KeyboardPassTests.Toggles.cs`'
    `Enter_on_a_folder_of_the_left_panel_and_a_click_on_another_open_them_and_their_buttons_keep_the_focus_their_rows_and_their_names`
    holds no change of the button's data and the name "feature", for Enter and for a click, and failed
    before the fix (`5f47436`). Whether Narrator still says it is the gate's listen (step 10, D460).
94. **A check whose `using var hold` throws in its `Dispose` hides the first exception.** In CI's run
    44969394972 part K's method 3 failed with the fetch hold's `Dispose` throwing "The hold gave up",
    which replaced the exception of the step that failed first (most likely `WaitForHeldAsync` at K8's
    step 7; open point 42). It is older than this wave, and the hold's fix (`f019688`) does not change
    it.
    **Settled by step 19's fix (`84fb824`, merged at `876c197`; concurrency-lifetime-3, tests-ci-2;
    ruling 99):** `FetchHold.Dispose` releases the hold and never throws, so the exception of the step
    that failed first is the one reported, and each check that holds a fetch ends with its own look at
    the hold (`Assert.Empty(hold.GaveUp())`), so a hold that gave up still fails its check.
    `FetchHoldTests.A_step_that_fails_under_a_hold_that_gave_up_is_reported_with_its_own_exception`
    holds it; `FetchHoldTests`' earlier test changes with it ("Changed in this report after its first
    commit").

Found at wave 3's close (the lead, 2026-11-22), numbered on: 95 to 97 by the link frame's fixer and
verifiers, 98 by the performance pass.

95. **A link's frame at a display scaling that is no whole number** (125 %, 150 %). No check renders
    one: the headless pictures are at 100 %, and the real window runs at the owner's 200 %, where the
    frame's 4, 3, 2 and 1 px are whole pixels. At 150 % the 1 px inner line could round into the line
    box, as Fluent's own frame would.
    **Settled by step 19's second round (`c12749c`, merged at `db7fbce`; S19-18; rulings 100 and
    101):** it did: at 150 % the inner line lay on the text's first and last rows, the descenders'
    lowest among them, and at 175 % it touched them, the 3 px above and below rounding to 4 and 5
    device pixels and the two lines to 3 + 2 and 4 + 2. The frame now lies 4 px outside the link
    on every side, which leaves one device row of the background between the inner line and the line
    box at 100, 150 and 175 % and two at 125 and 200 %. `LinkFocusFrameTests` renders every
    `VcLinkButton` of the app (About's two links, GitLab's two, and GitHub's and Azure DevOps' token
    link) at the scalings 1 to 2 in steps of 0.25, read by `LinkFrame` in the pictures' device pixels:
    30 cases, which failed on the old frame at 150 % and 175 % for every link and pass on the new one.
    In the real window at the owner's 200 % the frame lies 8 device pixels out (reasoned, not measured:
    no real-window pass has run on `c12749c`).
96. **The frame under GitLab's legacy token link.** With the legacy link focused, the frame's top lies
    1 px from the token link's line box, the two links lying 4 apart; it is clear of the ink. No check
    takes a picture of it.
    **As built since step 19's second round (`c12749c`, merged at `db7fbce`), and accepted by ruling
    101:** with the frame 4 px out on every side, the legacy link's frame reaches the token link's line
    box, the frames of the two links each meeting the other's line box edge to edge. Its top outer line
    lies one device row of the background from the token link's descenders at 100, 125, 175 and 200 %
    and touches them at 150 %, where the frame 3 px out had left two or three rows. The legacy link's
    own text is clear of its frame at every scaling from 1 to 2, and the frame meets no other
    control's bounds, the token link's line box only edge to edge (`LinkFocusFrameTests`). Clearing
    the token link's descenders would take the two links 6 apart, which moves the lower half of phase
    7b's sign-in dialog and its pictures; a Backlog row at the close (ruling 101).
97. **`VcRadioButton`'s frame** (`Theme/Dialogs.axaml`) is built round its content, so it probably
    takes clicks just outside the radio button while it has the keyboard's focus, as `VcLinkButton`'s
    did in the link frame's first round. Not checked; for the review before the gate (status.md's step
    19).
    **Settled by step 19's fix (`763a1c5`, merged at `ce144f4`; ruling 99):** it did take them. The
    frame is now only drawn, never hit (`IsHitTestVisible` False on `FocusFrame`), as `VcLinkButton`'s:
    a pointer on it reaches what lies under it, focused or not, and its drawn pixels are as before.
    `RadioFocusFrameTests` (App.Tests) holds it: the Reset dialog's and the settings screen's options'
    frames take no pointer and move nothing, the Reset dialog's cover no other control, and a click on
    the frame of the focused hard option leaves Mixed checked.
    **As built since step 19's second round (`9a04ebb`, merged at `db7fbce`), and accepted by ruling
    101:** while a settings section is at its top (its offset 0) its scroller's clip reaches 4 px
    higher, so the Theme options, General's first row, draw their frame whole; scrolled, the section is
    clipped as before (`SettingsDialogView`; `RadioFocusFrameTests` holds the whole frame at the offset
    0, `SettingsDialogViewTests.A_scrolled_section_shows_none_of_its_rows_above_its_top` the scrolled
    case). Two limits stand, each a Backlog row at the close. At a scaling of 1 Dark's frame lies under
    two faint ink pixels of the Theme note's "follows", and at other scalings Dark's and System's
    frames touch the note's ink or keep one row from it; clearing it takes the note 2 px lower, which
    moves the rest of General in every picture of it. And a radio button's frame is cut by the scroller
    when Tab brings the button to the edge of a scrolled section: 6 px of the frame's bottom at the
    minimum window in the repository scope with "Other" shown; with the default content no framed
    control reaches an edge, and the fix changes where a section scrolls.
98. **Q1 and the launcher.** The real-window pass measures Q1 with git itself on the PATH (Git Bash's
    `ucrt64\bin\git.exe`), not through `cmd\git.exe`, the launcher an installed user's PATH finds
    (D457; "The performance series"): for the review before the gate (status.md's step 19).

### Part G: the user guide's links: F1, the palette row, the first-run links and About's link

Numbered on from the report's last, 98: G 99 to 113. The lead settled them on 2026-11-23, before §11's
build, as rulings 77 to 85 of the design's 13.1; each point says how. What a ruling leaves to §11's
builder or to the merge is named with it.

Settled before this part was written: F1, the palette's `Open the user guide` at the list's end and
the shortcuts list's last group `Help` (D417, ruling 62); K10's fourth PageDown from §11's merge
(D452); §5's links stay `VcFlatButton`s, so `VcLinkButton` stays §8's, and About's guide link reads
`Open the user guide` beside the label `User guide` (13.2); `VcLinkButton`'s keyboard frame outside
the text, and `LinkFrame` to read it (1.17, "At wave 3's close"); mdBook 0.5.4's archives hashed and
pinned on 2026-11-23 (13.4 item 20, settled); no real window opens a browser (0.5, 11.5).

Where the design's sections differ about this part, with the reading this report takes (the lead
confirms):
- **8a's own pictures at §11's merge.** 0.7 says `k3a-palette-cancel` and `l3a-palette-placeholder`
  change in the palette's scroll thumb at §8's and §11's merges; 11.6 names only the earlier pictures,
  and its proof runs no class of 8a's project: open point 106. **Settled (the lead, 2026-11-23; design
  13.1, ruling 84):** 11.6 names them now, and the lead runs 8a's project whole at §11's merge.
- **G2's tab.** 11.5 puts part G on "the ops scenario", but 5.3 shows the first-run screen only on a tab
  with no repository (`ShowsGitSetup`: `Repository is null`), and G2's second start has a working git
  (`RealAt`), with which a restored "ops" would open; its first start could restore "ops", whose restore
  fails while git is missing: open point 101. **Settled (the lead, 2026-11-23; design 13.1, ruling
  78):** one empty tab for each start, as this part has it; 11.5 says so now.
- **G2's one start.** 11.5 reaches ChosenMissing by "Check again" from Missing, but `FakeGitAnswer.ChosenMissing` throws for a lookup without a `ChosenPath` (1.17, "First run: the harness"), so the
  start writes `gitExecutable` first, which 11.5 does not say: open point 102. **Settled (the lead,
  2026-11-23; design 13.1, ruling 78):** as this part has it; 11.5 says so now.
- **"No git call" in G1 and G3.** 11.5 expects no git call, but the palette's opening reads the
  worktrees (phase 6's K10), the settings screen's opening reads git's settings (phase 6's part S), and
  on the "ops" tab a refresh the live watcher starts for a write the system reports late can land in any
  step (D280): open point 103. **Settled (the lead, 2026-11-23; design 13.1, ruling 77):** read with the
  quiet marks, as this part has it.

The points, each with the reading this report takes and how it was settled:

99. **The first-run link's frame.** The first-run screen's links are `VcFlatButton`s (13.2, 5.3; 1.17,
    "First run: the screen"), not `VcLinkButton`s, so the link frame of wave 3's close (1.17) is not
    theirs: a focused `GitSetupGuideLink` shows Fluent's own frame for a focused button, which lies on
    the button's bounds (wave 3's comparison measured that frame on the bounds of the link that `a1b`
    showed: a 2 px outer line and a 1 px inner one). As built (`GitSetupView.axaml` on `810913e`) the
    links have a padding of 6 left and right and 2 above and below, so the frame's inner line lies on
    the text's line box's first and last rows; whether it touches the ink is unverified until `g2a`
    exists. G2 asserts `:focus-visible` only, since `LinkFrame` asks for an underline these links do not
    have; whether G2 also reads the frame in its picture, with a reading of `LinkFrame` without the
    underline, is the lead's. If `g2a` shows `a1b`'s fault, the lead rules; a change of the first-run
    links' theme would change part F's pictures of the screen (ruling 3). The brief of this part said
    that G2 meets `VcLinkButton`'s frame; the design says otherwise, and this report follows the design.
    **Settled (the lead, 2026-11-23; design 13.1, ruling 80):** G2 reads the frame in its picture, and
    in an unsaved capture for the helper's link, by a helper of part G's own: against a capture taken
    before the focus moved, no pixel differs inside the tight box of the link text's ink, and some pixel
    differs in the button's bounds outside it. `LinkFrame` stays `VcLinkButton`'s. If the frame touches
    the ink in either text, §11's builder stops and reports it, and the lead rules before the merge (a
    change of the links' theme changes part F's pictures).
100. **The focus after Enter on a first-run link.** 5.3 does not say where the focus is after a link is
     pressed. As built (`GitSetupViewModel.cs` on `810913e`) `GuideLinkCommand` is a `[RelayCommand]`
     that does not allow concurrent runs, so its button is disabled while it runs, which can drop the
     keyboard focus, as 8.3.1 avoided for About's links by allowing concurrent runs. G2 asserts nothing
     about the focus after the Enter and reaches the next state by a click on "Check again". Whether the
     first-run links keep the focus, with a test, is the lead's (no picture would change). **Settled
     (the lead, 2026-11-23; design 13.1, ruling 81):** not part G's. G2 asserts nothing about the focus
     after the Enter. The first-run screen's launching buttons and links (`Download Git for Windows`,
     the two links, `Show the file`, `Install the Command Line Tools`), whose commands allow no
     concurrent runs, go on the list of the review before the gate (status.md's step 19): measured with
     a launcher that answers late, and fixed with a test where the focus is lost.
101. **G2's starts.** 11.5's "the ops scenario" is read as G1's and G3's. Method 3 cannot restore "ops":
     with git working (`RealAt`) the tab would open its repository and no screen would show. Method 2
     could restore "ops" as 11.5 says, since its restore fails while git is missing (5.3, as part F's
     F1). This report gives it one empty tab, as the sweep's state 10 does, which changes no address.
     The lead confirms, or has method 2 restore "ops" through `StartWithTabs`; then the tab reads `New
     tab`, `session.json` keeps the path, and the scenario's `ExactStateAsync()` is asserted unchanged
     at the method's end. **Settled (the lead, 2026-11-23; design 13.1, ruling 78):** one empty tab, as
     written.
102. **G2's answers.** `gitExecutable` `{chosen}` is written before method 2's start, as the sweep's
     state 10 and part F's F3 write it (1.17). The not-working state is part F's broken configuration
     (method 5's answer), since 11.3.2's `#git-not-working` names the broken `~/.gitconfig` and the
     report already holds its words; any not-working answer opens the same page. States 1, 3 and 4 of
     method 2 are answers of the fake to lookups whose `ChosenPath` is `{chosen}`. The app's own lookup
     never gives them while the setting names a path (5.3, ruling 41). They are chosen so that the
     screens equal part F's F1, F5 and F6; the link's address depends on the state alone
     (`GitSetupContent.Page`), so the check proves what it is for. **Settled (the lead, 2026-11-23;
     design 13.1, ruling 78):** confirmed.
103. **"No git call" in G1 and G3** is read as none made by the palette's row, F1 or a link. On the
     "ops" tab the watcher is live, so each such key is marked with `QuietStepMarkAsync()` and asserted
     with `AssertNoStepCallsAsync` (D280; phase 7a's design 5.3). Only whole refreshes the watchers
     asked for are set aside. The palette's opening is held as phase 6's K10 holds it: its worktree read
     once, and besides it only whole refreshes. The settings screen's reads come before the step's mark.
     On G2's empty tabs, which have no watcher, the plain count of `GitCalls()` stands. **Settled (the
     lead, 2026-11-23; design 13.1, ruling 77):** confirmed. What the note of this part's review left
     unverified until the build stays §11's builder's to report: a read of the settings screen that
     lands after step 7's mark, a git call from typing `guide`, and whether `ExactStateAsync()`'s own
     git shows in the session's call log.
104. **This report's additions from 11.3.1**, beyond 11.5's outline: F1 with the palette open (G1 step
     3, the palette being a dialog), Shift+F1 and Ctrl+F1 on the graph (G1 step 6), and the palette's
     row on the first-run screen (method 2's step 11). Each is a rule 11.3.1 states. **Settled (the
     lead, 2026-11-23; design 13.1, ruling 79):** all three stay.
105. **What no check and no named test shows.** 11.3.1's Info `Open the user guide: there is no
     launcher.` and Error `Open the user guide failed.`: 11.4 names no test for either, and every
     session of both harnesses has a launcher. §11's builder adds a test (an App.Tests class beside
     `AppShortcutsTests`), or the lead rules. F1 with a menu open or during a drag (11.3.1): no check of
     part G shows them; the lead, if G1 should add a step (Shift+F10 on the graph, F1, Esc). F1 on a
     dashboard tab and on an empty tab with the welcome page (11.3.1, D417): no check of part G and no
     test 11.4 names runs it there (11.4's `AppShortcutsTests` fact routes F1 on Ctrl and Cmd); §11's
     builder adds a fact that runs the command by F1's route on a dashboard and on a welcome tab and
     finds the start page in `FakeFileLauncher.Requests`, or the lead rules. **Settled (the lead,
     2026-11-23; design 13.1, ruling 82):** §11's builder adds the facts in App.Tests: the Info line and
     no request without a launcher; the Error line when the launcher throws; F1's route on a dashboard
     tab and on a welcome tab, each opening the start page. F1 with a menu open or during a drag gets no
     step of G1: it is the router's rule for every binding, which the router's table in
     `AppShortcutsTests` holds, and the builder says in its report whether that table runs F1 under a
     menu and during a drag, adding the fact if it does not.
106. **8a's own `k3a` and `l3a` at §11's merge** (0.7; 11.6 silent). The lead's `--expected` file for
     §11's merge names them in the thumb's region, x 837–838, and the lead runs at the merge the methods
     that take them (part K's method 3, `*Check_K3_K8*`, and part L's method 3 in 8a's project), or the
     project whole, since 11.6's proof runs none of 8a's project. **Settled (the lead, 2026-11-23;
     design 13.1, ruling 84):** the project whole, at §11's merge.
107. **The regions of `s14f` and `s14e`** for the lead's `--expected` file: 0.7 gives "the list's end"
     and "the scroll bar", 11.6 "the section's column", and neither gives a box; 13.4 item 19 has §11's
     builder measure `s14e`'s scroll bar and the lead add it to 0.7. **Settled (the lead, 2026-11-23;
     design 13.1, ruling 84):** the lead writes both boxes at §11's merge, `s14e`'s from the builder's
     measure.
108. **The anchors in the built site.** `AppLinksTests` reads the Markdown (`{ #anchor }` once), and
     `check-guide-links.py` checks the fragments of the site's own links, not the app's addresses; that
     mdBook turns `{ #id }` into the ids the five first-run addresses need is unverified until §11's
     first local build (11.9). This report adds to the hand check that each of the five addresses
     reaches its section in the artifact's site. **Settled (the lead, 2026-11-23; design 13.1, ruling
     79):** kept; and §11's builder says in its report what the first local build made of the five ids,
     and stops if one is missing. **At the gate (the lead's check of the site, 2026-11-26 and 27):**
     each of the five ids is once in the built `troubleshooting/git.html` of the `guide-site` of
     runs 45917903593, 45953481558, 45965143205 and 46024262689, the last being the site of the check
     of 2026-11-27 (ruling 116; "Checks by hand"), and in the site of run 53253913684, the last round's
     (2027-01-01).
109. **F1 on a Mac.** No check shows the `Help` note or F1 with Fn on a real Mac (the headless command
     key is Ctrl); `AppShortcutsTests`' `MacShortcutTable` and `GuideShortcutsPageTests` hold the note's
     text. Whether 8b's Mac checklist gains F1 (0.5 lists About's menu, the Command Line Tools and a
     second start) is the lead's, at the close. **Settled (the lead, 2026-11-23; design 13.1, ruling
     85):** it does; the lead adds it to the report's "macOS checklist for the owner" and to plan.md at
     the close. **At the close (2026-11-27):** it is line 3 of "macOS checklist for the owner".
110. **Who takes the site's hand check, and on which run.** 0.5 and 11.5 do not say who; 13.3 lists it
     under no step of the owner's, so this report gives it to the lead. The run is `guide.yml`'s on the
     gate commit or a `workflow_dispatch` run on it (D451), its artifact kept 14 days (11.3.4); "every
     picture" is the catalogue's as §11 leaves it (13.4 item 21: the lead may drop a shot and keep its
     page's text). Whether the hand check also reads each page against 11.3.2's table, or the lead's
     reading at §11's merge (11.8 item 1) stands, is the lead's; `reference/about.md`'s fonts' licences
     "as the first build shows them" (11.3.2) are unverified until §11's first build. **Settled (the
     lead, 2026-11-23; design 13.1, ruling 79):** the lead takes the hand check, on the gate
     commit's `guide-site`; the pages are read against 11.3.2's table once, at §11's merge (11.8
     item 1), and at the gate only those changed since; the builder's report says what the first
     build shows of the fonts' licences. **At the gate (2026-11-26 and 27; rulings 114 and 116):**
     the lead took it, on run 45917903593's `guide-site` (on `53e07c4`), and read the site again on
     runs 45953481558 (on `6035e71`, D471's corrections) and 45965143205 (on `e632e72`). `750eb33`, the
     last commit of the counted round of 2026-11-27, changes nothing the guide's workflow watches and
     its push started no run, so the lead started one by hand (D451): run 46024262689 on `6120f86`,
     docs alone after it, whose site ruling 116 takes as that round's check ("Checks by hand"). **For
     the last round (2027-01-01):** run 53253913684, started by hand on `d89af2ee`, the Gate commit
     ("Checks by hand").
111. **Earlier texts 11.4 does not name.** Besides 11.4's three comments, these texts (lines on
     `810913e`) state what §11 changes, each listed with its reason under "Changes to expected results",
     earlier tests 2 to 6 (ruling 62 for the shortcuts list, ruling 54 and D452 for the palette): the
     summary of `Phase6RealWindowPass.K.cs:23` ("PageDown three times"); the comment
     `CommandPaletteViewTests.cs:101` ("PageDown three times: rows 11, 22 and 33");
     `PaletteEntriesTests.cs:147` and `:211` ("34 commands", 35 from §11's merge) and `:148` ("About
     VisualCommit… last"); `Phase6Expectations.K.cs:271-272` (34, 23 and 35 commands, About the last of
     each), `:283` and `:286` (rows 22 to 33 showing); part S's `Phase6Checks.S.cs:341-342`,
     `Phase6Expectations.S.cs:805` and `Phase6ExpectationTests.S.cs:359` (eleven groups and 50 rows:
     twelve and 51) and `Phase6Checks.S.cs:409` (the last group `Dialogs and menus` with its three rows:
     `Help` with its one); `SettingsDialogViewTests.cs:308` ("the last group's three rows", whose code
     holds the list's last three rows); and the name of the fact `Phase6ExpectationTests.S.cs:361`,
     `The_shortcut_list_has_eleven_groups_and_fifty_rows`, which this report reads as renamed
     `The_shortcut_list_has_twelve_groups_and_fifty_one_rows`, as part U's changes rename theirs. Phase
     6's report's S14 text changes with part S (this report's reading, under "Changes to expected
     results"). §11's builder corrects the comments with the constants, renames the fact, and names any
     other here; the lead confirms the rename, or keeps the name and corrects only its summary.
     **Settled (the lead, 2026-11-23; design 13.1, ruling 83):** renamed; 11.4 names the rename and
     these texts now.
112. **The focus frame's colour by value.** Part A names Fluent's `SystemControlFocusVisualPrimaryBrush`
     by its key, and so does this part; `LinkFrame` takes the colour the key resolves to in the active
     theme. No value is written here. **Settled (the lead, 2026-11-23; design 13.1, ruling 85):** by its
     key; `Phase8aExpectations.G` holds no value of it.
113. **13.4 items 19 to 21** stay as the design has them: `s14e`'s scroll-bar region (§11's builder
     measures it, the lead adds it to 0.7 at §11's merge; open point 107); item 20 is settled (the
     Delivers row's hash); the shots the lead may drop during §11 (item 21; open point 110).
