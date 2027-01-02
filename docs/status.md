# Status

Remote: `origin` is https://github.com/RahimPasha/VisualCommit.git, a public repository. The local
folder on the development machine is still named "Visual Git"; that has no effect on the build.

## Phases

| Phase | State | Branch | Handoff | Test report |
|---|---|---|---|---|
| 0. Foundation | Done | `phase/0-foundation` | [phase-0](handoffs/phase-0.md) | [phase-0](test-reports/phase-0.md) |
| 1. Repos and commit graph | Done | `phase/1-graph` | [phase-1](handoffs/phase-1.md) | [phase-1](test-reports/phase-1.md) |
| 2. Diff and commit workflow | Done | `phase/2-diff-commit` | [phase-2](handoffs/phase-2.md) | [phase-2](test-reports/phase-2.md) |
| 3. Branch, remote, stash and tag operations | Done | `phase/3-operations` | [phase-3](handoffs/phase-3.md) | [phase-3](test-reports/phase-3.md) |
| 4. Rebase and conflict resolution | Done | `phase/4-rebase-conflicts` | [phase-4](handoffs/phase-4.md) | [phase-4](test-reports/phase-4.md) |
| 5. History, traceability and undo | Done | `phase/5-history` | [phase-5](handoffs/phase-5.md) | [phase-5](test-reports/phase-5.md) |
| 6. Multi-repo and productivity | Done | `phase/6-multi-repo` | [phase-6](handoffs/phase-6.md) | [phase-6](test-reports/phase-6.md) |
| 7a. Hosting foundation and GitHub | Done | `phase/7a-hosting-github` | [phase-7a](handoffs/phase-7a.md) | [phase-7a](test-reports/phase-7a.md) |
| 7b. Azure DevOps and GitLab | Done | `phase/7b-hosting-azure-gitlab` | [phase-7b](handoffs/phase-7b.md) | [phase-7b](test-reports/phase-7b.md) |
| 8a. Release readiness in the app | Done | `phase/8a-release-readiness` | [phase-8a](handoffs/phase-8a.md) | [phase-8a](test-reports/phase-8a.md) |
| 8b. Packaging and public beta | Not started | `phase/8b-packaging-beta` | | |

States: Not started, In progress, Blocked (cannot continue or close without the owner, or without
a session on the Windows machine; the reason is under "Waiting on the owner"), Awaiting
acceptance (whole gate passed, not yet merged), Done (merged).

## Current phase

None in progress. Phase 8a was accepted by the owner on 2027-01-02 and merged into `master` (merge
commit `e4c36bb`); its gate ran on `d89af2ee`. Phase 7b was accepted on 2026-11-08 (merge commit
`3dc7f79`), phase 7a on 2026-10-31 (merge commit `019e68a`), phase 6 on 2026-10-24 (merge commit
`3f34c87`), phase 5 on 2026-10-17 (merge commit `c299939`), phase 4 on 2026-10-12 (merge commit
`ce5f337`), phase 3 on 2026-10-11 (merge commit `8b33745`), phase 2 on 2026-10-10 (merge commit
`e039070`), phase 1 on 2026-10-10 (merge commit `b5eb1ed`) and phase 0 on 2026-10-06 (merge commit
`b5f4723`). The next phase to start is phase 8b, packaging and the public beta, if and when the
owner wants it: on 2027-01-02 the owner decided to use the app privately for a few weeks first and
to decide about publishing after that (D494).

Gate commit: none yet. When a phase is set to "Awaiting acceptance", this line names the commit that
both passes of the gate ran on (or, by D246, the real-window pass's commit when it changes only
`tests/VisualCommit.RealWindowTests` after the commit the default run ran on); "Phase N accepted"
checks that nothing but docs changed after it.

### Progress

Empty until a phase starts. At the start of a phase this becomes a checklist: the phase's "Delivers"
items from `plan.md` split into small steps, then its visual checks, then the closing steps from
`CLAUDE.md` and a step for reading the CI run of the gate's commit. Each item is ticked in the
commit that completes it, and each tick, like the start of each stage, records the share of the
plan's weekly allowance used at that point, as `/usage` or the status line's seven-day percentage
shows it (D241): a phase or a stage starts only when the share left covers it (`plan.md`,
"Workflow"). The allowance resets on Thursdays at 2:00; a session cannot read `/usage` itself, so it
asks the owner for the share. Number the steps plainly; do not label them C1, C2 and so on, which
are requirement numbers. Phase 8a's checklist, with a note on each step, is in this file as of
`e4c36bb`'s second parent (`git show 1807f9c:docs/status.md`).

### CI

Recorded here at the end of each phase, after each merge and after each change made on `master`
outside a phase that starts a run: the last CI run, its commit and its result in each job.

The run for phase 8a's merge on `master` is
[53267371161](https://github.com/RahimPasha/VisualCommit/actions/runs/53267371161), for `55a85fc`
(the merge commit `e4c36bb` and the commit that set phase 8a to "Done"), 2027-01-02: all six jobs
succeeded, none failed a test: `windows-latest` 9,192 tests with 7 skipped, 28 min 21 s (Test step
26 min 11 s of 70); `macos-latest` 9,189 with 3 skipped, 44 min 15 s (41 min 33 s); `ubuntu-latest`
9,189 with 4 skipped, 9 min 59 s (7 min 44 s); the floor's job (git 2.34.1) 9,189 with 7 skipped, 10
min 18 s (7 min 34 s of 25); the two containers 9,189 with 7 skipped each, 8 min 56 s with
Microsoft's installer (6 min 36 s) and 10 min 31 s with Ubuntu's packages (7 min 45 s). The guide's
workflow for the same push,
[53267371109](https://github.com/RahimPasha/VisualCommit/actions/runs/53267371109): its `build`
succeeded (2 min 14 s) and its `deploy` failed at `actions/configure-pages` with "Get Pages site
failed … Not Found", as expected while GitHub Pages is off ("Waiting on the owner"); no site was
published.

The last run on `phase/8a-release-readiness` was
[47778230618](https://github.com/RahimPasha/VisualCommit/actions/runs/47778230618), for `f8a86058`,
whose code is the Gate commit's (only docs changed up to `d89af2ee` and the branch's head,
`1807f9c0`): all six jobs succeeded at the first attempt (2026-12-07) and again at the second
(2027-01-01, for its expired pictures), none failed a test. At the second: `windows-latest` 9,192
tests with 7 skipped, Test step 44 min 54 s of 70; `macos-latest` 9,189 with 3 skipped, 44 min 8 s;
`ubuntu-latest` 9,189 with 4 skipped, 6 min 29 s; the floor's job (git 2.34.1) 9,189 with 7 skipped,
7 min 3 s of 25; the two containers 9,189 with 7 skipped each, 8 min 5 s with Microsoft's installer
and 5 min 56 s with Ubuntu's packages; the keychain steps green.

The guide workflow's last run on the branch was
[53259966348](https://github.com/RahimPasha/VisualCommit/actions/runs/53259966348), for `854262a4`,
2027-01-01: success in 2 min 4 s, its `deploy` job skipped off `master`; the run on the Gate commit
itself is 53253913684, success.

Phase 8a's 44 entries, each run with its jobs, are in the branch's copy of this file (`git show
1807f9c:docs/status.md`). CI has six jobs since `e04762b`; the sixth, "ubuntu 22.04 container, git
2.34 (the floor)", is required since `bba59c7`. The limits and when the lead raises one are in
CLAUDE.md's "What to know" (D377, D420).

### Next step

Wait for the owner, who uses the app privately first and decides about publishing afterwards (D494;
the owner's reminder is set for 2027-03-02): "Start phase 8b", a smaller phase 8b, or no release.
Nothing of phase 8b starts unasked. What the owner reports from using the app meanwhile, a fault or
a wish, is a change outside a phase, made only when the owner asks for it.

When it comes, the [phase 8a handoff](handoffs/phase-8a.md), "For the next phase", says what to
reuse, what to do first and which risks to watch; [phase-8b-questions.md](phase-8b-questions.md) has
the questions for the owner before the design; and the share of the week's allowance is asked first
(D241). The phase's branch is `phase/8b-packaging-beta` (Phases above).

Once a phase is running, this always names the single next thing to do and is kept accurate in every
commit.

### Notes for whoever resumes

These notes stay from phase to phase; a phase's own notes go above them and leave at its acceptance,
when what these say of the machine, the gits and the run times is brought up to date. As of
2027-01-02. The account of phase 8a, day by day, is in the branch's copy of this file (`git show
1807f9c:docs/status.md`), and where another document says status.md's "Next step", "Notes" or
"Waiting on the owner" for a day of that phase, it means that copy.

- **What is left behind** is in the 8a handoff's Known issues, with why each stays: nine local
  `wip/...` and `backup/...` branches, which are never pushed (D396), and the working folders
  outside the repository. None of it is work in flight. On 2027-01-02, at the owner's word, the lead
  removed the last worktree, the empty `D:/Projects/Personal/vc-wt` and `.claude/worktrees`, and the
  50 merged `wip/` branches (their names and tips:
  `D:/Projects/Personal/phase8-work/gate/local-branches-2027-01-02.txt`); `C:/vc-wt` is empty and
  the owner deletes it. The same day, at the owner's word, the old phases' working folders were
  deleted for good (the 8a handoff's Known issues name them and what is left): a path in
  `phase7a-work/`, `phase7b-work/` or `phase8-work/`'s `wave1/` to `wave4/`, `references/`,
  `baseline/`, `ci/`, `wp0/` and `icon/` that a document still names is history.
- **The Windows development machine** (the 8a handoff's "Environment" has the detail and how to tell
  that it changed): Windows 11 Pro, build 26300.10251, on an Intel Core i7-8650U laptop; .NET SDK
  10.0.405 since 2026-12-12 (`global.json` stays at 10.0.100); git 2.56.0.windows.4, first on `PATH`
  (D248); `gh` signed in as RahimPasha. Its screen is 3000×2000 at 200 % scaling: 1500×1000 logical
  pixels, of which 1500×952 is the work area, so a 1920×1080 window does not fit and the real-window
  pass uses sizes up to 1400×900 there. On its dock the processor does not go above its base speed,
  so a gate's default run, its real-window pass and the performance series run off it, on the
  laptop's own charger, after the one-thread reading (D493; CLAUDE.md's "What to know"). The laptop
  is also slower when hot: it rests before the gate's default run and again before the real-window
  pass, which times Q1 (limit 2,000 ms; 1,626 ms in the pass of 2026-11-27 and 1,862 ms in that of
  2027-01-01; plan risk 10). On 2027-01-02, after the clean-up, C: had 81 GB free and D:, which
  holds the repository, 13 GB. The owner excluded the repository's folder and
  `%TEMP%\VisualCommit.Tests` from the virus scanner on 2026-10-12; whether that is in effect cannot
  be read without administrator rights.
- **Run times** (CLAUDE.md's "What to know" has each project's). The default run took 1 h 53 min 8 s
  for 8,936 tests on 2026-11-27, at most four projects at once (D343), and 3 h 45 min 1 s for 9,192
  in the gate's last round, one project at a time on the laptop slowed, most likely by its dock;
  what today's 9,192 take off the dock with four at once is not measured. The real-window pass took
  44 min 26 s for 294 tests on 2027-01-01. In CI's last run (47778230618, its first attempt) the
  Test steps took 44 min 43 s on Windows, 46 min 14 s on macOS and between 5 min 39 s and 8 min 35 s
  in the four Linux jobs.
- **Heavy runs on the laptop** go through `scripts/heavy-run.sh`, one at a time (D245), and a
  session's start makes one only when the machine changed or the tree holds code that is not pushed.
  No agent that runs processes works beside one, not even "light" git experiments (phase 7a's first
  baseline lost three walk-throughs that way), and nothing at all runs beside a gate's counted run
  (ruling 115). `dotnet test` exits with 127 when the hang watchdog stopped a test process, so a 127
  from the script is that, not the script.
- **The gits.** CI's last run had 2.56.1.windows.1 on Windows, 2.56.1 on macOS (Homebrew) and on
  `ubuntu-latest`, 2.43.0 in the two containers and 2.34.1 in the floor's job; the runners' images
  change them. No machine runs 2.36 any more, and 2.55 is only on the laptop, inside Visual Studio
  (2.55.0.windows.5):
  `C:/Program Files/Microsoft Visual Studio/2022/Community/Common7/IDE/CommonExtensions/Microsoft/TeamFoundation/Team Explorer/Git/mingw64/bin/git.exe`.
  Put that `mingw64/bin` first on `PATH`, or its child processes fall back to the 2.56 there; it
  lacks `git http-backend` and `sleep`, so the tests against the credential test server fail with it
  and phase 6's fetch hold does not hold (plan risk 28). The gits kept for other trials are in the
  7b handoff's "Environment". What differs between versions, and how the checks allow for it, is in
  plan risk 26, in phase 4's handoff ("Rules worth keeping"), phase 5's (exit codes and side
  effects) and phase 6's ("Things that cost time").
- **Worktrees.** Sub-agents build in git worktrees outside the main folder: under
  `D:/Projects/Personal/vc-wt/` in phases 7b and 8a, and under `C:/vc-wt/` since 2026-11-29, because
  D: was nearly full (`.claude/worktrees/`, which git ignores, before that). Look at both drives
  first. A merged worktree is removed at once (plan risk 27), its `git fsmonitor--daemon` stopped
  before it, through git alone, as CLAUDE.md's "What to know" says. The handoffs' "Things that cost
  time" have the rest.
- **The live command's `run.txt`** are copied outside the repository after each run, since
  `artifacts/` is never committed and the next run overwrites them: the last one's are in
  `D:/Projects/Personal/phase8-work/gate/round-68e13d1/live/`.
- **Packages**: `Directory.Packages.props` has them all, and plan risk 9 says why some are pinned.
- **Cloud sessions.** The next phase can be started on the Windows machine or in a cloud session;
  see [cloud-sessions.md](cloud-sessions.md). No cloud session has worked on the repo yet, and that
  page lists what the first one should check. When one has worked on a phase, say so here; if it had
  to use a branch of its own, that name stands in the Branch column of the Phases table in place of
  the phase's.
- **Editing docs.** Use the file tools, not PowerShell text replacement: PowerShell 5.1 garbled the
  dashes and backticks in this file once. In the Bash tool, a long heredoc that holds apostrophes
  fails and turns `\n` in a string into a line break, and `sed -i` drops a CRLF file's carriage
  returns; write such a script to a file first.

## Waiting on the owner

- **Whether and when the app is published**: the owner uses it privately for a few weeks first and
  decides after that (D494, 2027-01-02); the owner's reminder is set for 2027-03-02. The repository
  is public already, with the MIT licence and no release; what is open is phase 8b: installers, a
  public beta and the guide's site. Phase 8b waits for the owner's word, and so does a change of its
  scope.
- **GitHub Pages** (D408, D451), which puts the user guide on the web at
  `https://rahimpasha.github.io/VisualCommit/`: asked at the acceptance on 2027-01-02 and not
  decided, so its source is not set and no site exists. Until it is, the `deploy` job of the guide's
  workflow fails on `master`, by design of D451, and the app's links to the guide (F1, the palette's
  row, the first-run links, About) open "not found". Once the owner says yes: the source set to
  "GitHub Actions", by the owner or the session, then `gh workflow run guide.yml --ref master` (the
  8a handoff's "Waiting on the owner" has the commands and what to bring up to date).
- **Phase 8a's acceptance**: given on 2027-01-02; merged into `master` (`e4c36bb`); its gate ran on
  `d89af2ee`.
- **To look over, no answer needed** (each can be overturned): the decisions phase 8a made without
  the owner, D416 to D452, D454 to D459, D461 to D468 and D470 to D493 (D453, D460 and D469 are the
  owner's answers), and the lead's 145 rulings (design 13.1); the handoff's "Waiting on the owner"
  says more of them. Above all D474 (the graph's selected row takes the keyboard focus), D490 and
  D492 (at a start the first-run screen's first button takes the focus, once its window is in
  front), D489 (an outcome that leaves the words as they were is said again) and D493 (a gate's runs
  are made with the laptop off its dock, and the cold listener runs before its counted real-window
  pass). What ruling 140 put to the owner on how the default run is made is withdrawn by D493: the
  script keeps four projects at once and every limit stays, and no answer is owed. Accepted as
  limits: with Narrator, a start in front was not heard on D492's build, and Narrator+0 after a
  refused choice was never written down (plan.md's risk 53).
- **Asked and not answered, nothing waits for it:** whether the owner was at the machine during
  D246's two runs on 2026-11-26 at 18:17 and 18:31 (the report's "Run" leaves it open); whether a
  click may carry the focus frame along (ruling 107; the handoff has the question); whether the
  faults met in Avalonia and SkiaSharp (D474, D485, D491) are reported to those projects, which only
  the owner decides.
- **The live tokens** were made again on 2027-01-01 with
  `D:/Projects/Personal/phase8-work/gate/set-live-tokens.ps1` (outside the repository; the owner
  runs it: it opens the pages, says what to choose, checks each token and prints none of it) and
  last 30 days: GitHub's until 2027-01-31, by GitHub's own header, the other two until about then.
  Phase 8b's live runs need them, or new ones made the same way.
- **Two rules of CLAUDE.md, the owner's to change** (the cold-read checks of 2026-11-27 and
  2027-01-01); until the owner answers, both stay as they are:
  - Step 4 of "Start of every session" has a session read `docs/architecture.md` and
    `docs/decisions.md`, which hold about 1.1 MB and 0.54 MB, more than a session reads whole.
    Should it say "the sections and decisions the previous handoff names, and any other where it is
    cited"? The 8a handoff's "Do first", step 1, names what phase 8b needs, and a session follows
    that list and reads further by heading and by number. The review before phase 7 had this as its
    proposal P6, to be looked at again "if the start reading keeps growing".
  - The Models rule names Opus 5.5, Sonnet 5.5 and, for phase 8, Fable 5.2. From 2027-01-01 the lead
    ran on Opus 5.6, at the owner's own `/model`. Should the rule say "the current Opus" and "the
    current Sonnet", or that Opus 5.6 counts as Opus 5.5 does?
- **Phase 8b, to ask before its design**: plan.md's "Phase 8b" lists the questions, and
  [phase-8b-questions.md](phase-8b-questions.md) gives each with its options and what the research
  recommends, where it does, the Windows signing route (D402) and the share of the week's allowance
  (D241) among them. The versions of Avalonia and SkiaSharp (D491; its section 15) the lead decides
  unless the owner wants to. The handoff's "Open questions" adds what a cloud session does of a
  phase whose gate needs installers, signing and a Mac, and how it hands over.
- **The laptop**: whether the unmerged `wip/p7b-palette-growth` and the two `backup/*` branches go
  (the handoff's Known issues); and Storage Sense's cleaning of temporary files, which is still on
  and which only the owner switches off (D468).
- **Git Credential Manager since git 2.56** (2026-10-28): the install's system configuration sets
  `credential.helper=manager`, and a plain `git push` from Claude Code waits on its sign-in window,
  so the sessions push in the form of CLAUDE.md's Commands row, with `gh`'s login. Signing in to it
  once, or choosing another helper, is the owner's.
- **D240's connectors switch**: `ENABLE_CLAUDEAI_MCP_SERVERS=false` in `.claude/settings.local.json`
  does not keep the claude.ai connectors out of this project's sessions (they were still listed on
  2027-01-01). Turning them off another way (the variable set in Windows' user environment before VS
  Code starts, or the connectors switched off on claude.ai) is the owner's.
- **Still open from the review before phase 7**
  ([review-before-phase-7.md](review-before-phase-7.md)): its questions 1 (how the plan's limits
  count tokens), 10 (CI split into shards, S5, which reopens D134 and D377) and 12 (the page file,
  and how long to keep transcripts, D8), and the proposals that no decision names: D5, T10/P7,
  R1/R6, R10, S6, S7, R7, D3, D4, S11 and T8/P12's trial of a lower effort level. Overtaken since:
  S10 by D343, R4 and R9 by the laptop's and CI's move to git 2.56, N4 by the restarts.
- **The name** (D412): a look by hand at the trademark registers, the domain registrations and the
  app stores, which the search of 2026-11-19 could not see, if the owner wants one.
- **When you have a Mac at hand**: the "macOS checklist for the owner" in the report of each of
  phases 0 to 7b (78 steps in all) and of phase 8a. The owner will do them at the end of the project
  (2026-10-11, again on 2026-10-12).
- **When the project is over**: whether a CI run of 30 minutes or more is reasonable or needs
  another solution (D134).
- **Decisions that phases 5 to 7b made without the owner**, which the owner may want to look at:
  D182 to D186 (phase 5), D203 to D238 (phase 6), D265 to D342 (phase 7a) and, for phase 7b, the
  lead's refinements of D345, D346 and D350 and D357 to D396. Those among them that are the owner's
  answers say so, and each handoff's "Waiting on the owner" from phase 6 on names them.
- **Phase 7b's acceptance**: given on 2026-11-08; merged into `master` (`3dc7f79`); its gate ran on
  `cb9af6d`.
- **Phase 7a's acceptance**: given on 2026-10-31; merged into `master` (`019e68a`); its gate ran on
  `a2c312a`.
- **Phase 6's acceptance**: given on 2026-10-24; merged into `master` (`3f34c87`); its gate ran on
  `b561b7c`.
- **Phase 5's acceptance**: given on 2026-10-17; merged into `master` (`c299939`); its gate ran on
  `1b2e734`.

An answer that changes the plan, the scope or the architecture becomes a decision; on 2027-01-02 the
next free number is D495. What stood here and has been answered or done (the owner's answers before
phases 4, 5, 7a, 7b and 8, the licence, the sandboxes, the risks left by D413, phase 8a's own
questions) is in decisions.md or in the 8a handoff's "Answered during 8a"; where the Progress and
the Notes above or another document cites a bullet of this section that is gone, it means this file
as of `3933a350` (`git show 3933a350:docs/status.md`).
