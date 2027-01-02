# VisualCommit

A cross-platform desktop Git client in the spirit of GitKraken. Avalonia UI, .NET 10, all C#,
driving the real `git` executable. Open source (MIT).

The project is built in phases, normally one phase per session. A session starts with no memory
of the earlier ones, so the repo is the only source of context. Keep it that way: anything the
next session needs goes into the files below, not just into the conversation.

A session runs either on the owner's Windows machine or in a Linux cloud session. Everything
below holds for both; what differs away from Windows is in "Sessions away from the Windows
machine".

## Start of every session

1. Find the right branch.
   - Run `git remote set-branches origin '*'`: a clone made for a single branch cannot otherwise
     see or check out the others, and on a normal clone it changes nothing. Then fetch:
     `git fetch --unshallow origin` if `git rev-parse --is-shallow-repository` prints `true` (a
     shallow clone shows merged branches as unmerged), `git fetch origin` otherwise. Then run
     `git status` and `git branch -r --no-merged origin/master`.
   - If `git status` shows uncommitted changes, do step 7 before switching branches.
   - Every branch the last command lists holds work that is not in `master` yet: a phase branch
     (`origin/phase/...`) or a branch that a cloud session made. If it lists one, check out the
     local branch of that name, without `origin/` in front (`git checkout phase/1-graph`), and
     if it is behind `origin`, fast-forward it (`git merge --ff-only origin/<branch>`). Its
     `docs/status.md` is the current one; the copy on `master` is out of date.
   - If it lists nothing, run `git branch --no-merged origin/master` too, and leave out of what
     it lists every branch named `wip/...` or `backup/...`: this step never checks one out or
     pushes it. `wip/` branches hold a phase's work packages and fixes from their worktrees,
     `backup/` ones local copies of history from before a rewrite, and the latest handoff's Known
     issues says which are left and why (D396). Any local branch other than `master` that is
     left holds commits that were never pushed, such as a phase branch whose first push did not
     happen: check it out, push it (`git push -u origin <branch>`) and treat it as a listed
     branch. If none is left, no phase is under way and
     the current `docs/status.md` is the one on `origin/master`: check out `master` and
     fast-forward it (`git merge --ff-only origin/master`), also when `git status` showed
     another branch.
   - If the branch you end up on has commits that `origin` lacks, push them before anything
     else. If each side has commits the other lacks, stop and ask the owner: do not merge,
     rebase or force-push.
   - A listed branch named `docs/...` is no phase and is never the branch to work on: it holds
     a change made outside a phase that a cloud session could not push to `master`. On the
     Windows machine, bring it into `master` first (`git checkout master`,
     `git merge --ff-only origin/master`, `git merge --ff-only origin/docs/<short-name>`,
     `git push origin master`); any other session leaves it alone. Either way, go on as if it
     were not listed.
   - A listed branch that is contained in another listed one
     (`git merge-base --is-ancestor origin/<older> origin/<newer>` succeeds) is an earlier
     stage of the same phase, left behind when a cloud session had to continue on a branch of
     its own: go by the newer one. If more than one branch is still left after that, or the
     one left is named in no `docs/status.md`, and the `docs/status.md` files do not make clear
     which is current, ask the owner.
2. Read `docs/status.md`: which phase is current and where work stopped.
3. Read `docs/plan.md`: the Workflow, Visual test gate and "Risks and open decisions" sections, and the section for the current phase.
4. Read `docs/architecture.md`, `docs/decisions.md`, and the parts of `docs/requirements.md` the phase covers.
5. Read the previous phase's handoff, `docs/handoffs/phase-<N-1>.md`. None exists until Phase 0 is closed.
   Phases 7 and 8 are each split in two (D241, D399): the phases run 6, 7a, 7b, 8a, 8b. Wherever
   this file counts phases (the previous phase, N-1, N+1), the phase before 7a is 6, the one
   before 7b is 7a, the one before 8a is 7b and the one before 8b is 8a, and the docs write `7a`,
   `7b`, `8a` and `8b` for N (`docs/handoffs/phase-8a.md`, `docs/test-reports/phase-8a.md`, "Start
   phase 8a", "Phase 8a accepted"); "Start phase 8" means "Start phase 8a" while 8a is not
   started. How the code and the test harness name them was settled for 7a by its design's 0.3
   (`docs/phase-7a-design.md`), the 7a handoff's "For the next phase", "Naming", gives 7b's
   names, the 7b handoff's gives phase 8's, to be read with `8a` for `8`, 8a's design's 0.3
   (`docs/phase-8a-design.md`) settles 8a's, and the 8a handoff's "For the next phase", "Naming",
   gives 8b's.
6. If code exists, see the state you inherited before changing anything: build it, run the test
   classes of the areas the latest commits changed, and read the result of CI's last run on the
   branch (a push that changes only docs starts none, so it is the run of the last commit that
   changed anything else, which `docs/status.md`'s CI section names; Commands). Right after a
   phase's merge into `master`, whose merge commit touches every area, the gate's runs on the
   phase's branch and CI's run on the merge stand for those test classes (if `master` had code
   commits of its own since the branch was made, still run the test classes those touched). Run the whole
   default run (on the Windows machine `bash scripts/heavy-run.sh`) only when the machine has
   changed (git, the .NET SDK, a Windows update) or the tree holds code that is not pushed (D245). If anything fails, fix or report that first. On a Linux machine where
   `dotnet --version` does not print 10.x, run `bash scripts/setup-linux.sh` first.
7. If the working tree has uncommitted changes, read the Notes in `docs/status.md` and the diff,
   then finish or commit them before starting anything new. Do not discard work you do not understand.

Then, to **start a phase**:

1. Check that the previous phase is merged into `master`. If it is still "Awaiting acceptance",
   stop and ask the owner. Never start from a `master` that lacks the previous phase.
2. Create the phase branch from the `master` you just fetched, under the name listed for the
   phase in `docs/status.md`: `git switch -c <branch> --no-track origin/master`. Push it with
   `git push -u origin <branch>` after the first commit, on the Windows machine in the form the
   Commands row "Push on the Windows machine" gives. Without `--no-track`, git would compare
   the new branch with `origin/master` from then on.
3. In `docs/status.md`, set the phase to "In progress" and build the Progress checklist: the
   phase's "Delivers" items split into steps small enough to finish in one sitting, then its
   visual checks, then the closing steps below, with a step for reading the CI run of the gate's
   commit. Commit.
4. Write the phase's visual checks into `docs/test-reports/phase-N.md` from the template, each
   with concrete steps and a concrete expected result, and each marked with whether it is
   repeated in the real window. Commit this before building the UI the checks test. Since D244
   each part's checks are written and committed just before its package is built, still before
   its UI (`docs/plan.md`'s Visual test gate, step 1).

To **resume a phase**: continue from "Next step" in `docs/status.md`.

## What the owner says and what it means

| Owner says | Do |
|---|---|
| "Start phase N" | The start steps above, then build phase N through to its closing steps |
| "Continue" | Resume the phase whose Progress checklist in `docs/status.md` still has unticked items (state "In progress" or "Blocked") |
| "Phase N accepted" | First `git fetch origin`, check out the branch that `docs/status.md` names for the phase and fast-forward it (`git merge --ff-only origin/<branch>`), so that what is checked is what `origin` holds now. Only when `docs/status.md` on that branch says the phase is "Awaiting acceptance", and nothing but docs changed after the "Gate commit" it names, apart from the live command's project, whose fixes re-run only that command (D335; run at the repo root, `git diff --stat <gate commit> <branch> -- . ':(exclude)docs' ':(exclude)*.md' ':(exclude)tests/VisualCommit.LiveHostingTests'` prints nothing, and so does `git diff --stat <gate commit> <branch> -- LICENSE THIRD-PARTY-NOTICES.md notices`: the app embeds those files, so they are code since phase 8a's About, and the first command's `*.md` leaves two of them out, D433): check out `master`, fast-forward it to `origin/master`, `git merge --no-ff` that branch, set the phase to "Done" in `docs/status.md` and say in its handoff's "State of the repo" and "Waiting on the owner" that it is merged (with the merge commit), commit, push `master` (at phase 8a's acceptance GitHub Pages' source is set to "GitHub Actions" before this push, by the owner or at the owner's word, asked once if the owner has not said; D408, D451). Setting it to "Done" also resets the file for the next phase, as phase 1's acceptance (`eb626ba`) did: "Current phase" says none is in progress and names the merge commit; Progress goes back to its paragraph on how the checklist is built (a phase's `docs/status.md` does not hold it: take it from `docs/status.md` on `master` before the merge, as phase 4's acceptance wrote it: `git show 50cf35c:docs/status.md`; phase 5's acceptance added a sentence that points at the phase's own checklist in the merge's second parent, `git show acdac12:docs/status.md`, and D241 added the weekly share of the plan's allowance on 2026-10-28; the current form is always the one on `master` before the merge, `git show HEAD^1:docs/status.md` once the merge is made); the CI section names the branch's last run; "Next step" says to wait for "Start phase N+1" and points to the handoff's "For the next phase"; the phase's working notes leave "Notes for whoever resumes". Then read the CI run that the push of `master` started and record it in the CI section (a docs-only commit); at phase 8a's acceptance the guide workflow's run on `master`, the site's first deploy, is read and recorded beside it (D451). In any other case, change nothing more, say what is still open and ask |

## Rules

- Work only on the phase the owner asked for. Do not start the next phase unasked.
- Build each phase on its own branch (names are in `docs/status.md`). Merge into `master` only
  after the owner accepts the phase. Phase work reaches `master` in no other way: do not open a
  pull request into `master` unless the owner asks for one, and never merge one yourself.
- Changes to planning docs made outside a phase are committed directly on `master`. So is a
  change to the project's tooling that the owner asks for outside a phase (the CI workflow,
  set-up scripts, test isolation); it starts a CI run, which is read and recorded in
  `docs/status.md` like any other.
- Push to `origin` (github.com/RahimPasha/VisualCommit) after committing: the phase branch during
  a phase, `master` after a merge or a change made outside a phase. The owner has authorised
  this. On the Windows machine push in the form the Commands row "Push on the Windows machine"
  gives. A newer push cancels the CI run of the one before it, so push small code commits that
  follow each other within minutes together. Never force-push or rewrite pushed history. Ask
  before changing anything else on GitHub, such as settings, visibility or releases.
- Every commit has `Rahim <rpkhajei@gmail.com>` as author and as committer (D40); no other
  address of the owner may enter the repo. Before the first commit on any machine or in any new
  clone, run `git var GIT_AUTHOR_IDENT` and `git var GIT_COMMITTER_IDENT`. If either shows
  something else, set both values for this repo only (`git config user.name Rahim`,
  `git config user.email rpkhajei@gmail.com`) and look again. If they still differ, something
  outside the repo sets the identity: tell the owner and do not commit until it is sorted. A
  pushed commit cannot be corrected without rewriting history.
- Commit at every working state. In each commit keep "Next step" in `docs/status.md` accurate and
  tick the items that are complete. Before stopping for any reason, fill in the Notes section,
  then commit and push, so that a new session on any machine can resume from that commit.
- Every item in a phase's "Delivers" list must be proven by at least one automated test or one
  visual check. Items that are only files or docs (README, CI workflow, the Commands section) are
  proven by the file existing; the handoff names it.
- The default test run (`dotnet test` at the repo root) must never touch the real desktop or the
  user's real settings. The real-window pass is a separate, Windows-only, opt-in command. It takes
  over the mouse, so run it only as part of the gate and tell the owner before starting it.
- A phase is not done until the visual test gate in `docs/plan.md` has passed: screenshots taken
  and every one inspected. Passing unit tests is not enough. If part of the gate could not run, say so.
- A phase that is "Awaiting acceptance" has passed the gate on its "Gate commit". A session that
  then changes anything other than docs on it (`LICENSE`, `THIRD-PARTY-NOTICES.md` and the files
  in `notices/` are no docs in this file's rules since phase 8a's About: the app embeds them,
  D433) sets the state back in the same commit: to "In
  progress" on the Windows machine, where the gate is then run again, and to "Blocked" anywhere
  else. The same commit unticks the gate and the closing steps in the Progress checklist and
  rewrites "Next step" (both passes of the gate again on one commit on the Windows machine, or
  the real-window pass alone when the change is only to `tests/VisualCommit.RealWindowTests`, as
  `docs/plan.md`'s Visual test gate allows (D246); then closing step 6 with the new "Gate
  commit") and, when "Blocked", "Waiting on the owner". A change only to
  `tests/VisualCommit.LiveHostingTests` re-runs only the live command, on its commit, and leaves
  the "Gate commit" where it was (D335).
- Expected results for visual checks are written before the UI exists. Changing one afterwards
  needs a reason recorded in the test report.
- CI runs on GitHub when a branch is pushed. After pushing, read the result with `gh run list`
  and `gh run view`, or without `gh` as shown under Commands, and report what it actually says.
  If the result cannot be read, report CI as unverified, never as green.
- Record every decision that changes the plan, scope or architecture in `docs/decisions.md`, with
  its reason. Do not reopen a recorded decision without the owner.
- Add each command to the Commands section below the first time it works.
- Feature and requirement numbers (C4, O1, T2, Q1, R3 ...) are defined in `docs/requirements.md`.
- Models (the owner, 2026-10-10): Sonnet 5.5 wherever it does the job as well as Opus 5.5, for
  the main session and for sub-agents alike; Opus 5.5 where the work needs judgment. Opus 5.5:
  building a phase (designing, writing or changing code or docs), reviews and verification,
  inspecting the gate's pictures, and the cold-read check. Sonnet 5.5: tasks that are simple,
  mechanical or fully specified, such as cropping, resizing or comparing images, listing or
  searching files, running commands and reporting their output, or a small edit described
  exactly. Name the model on every sub-agent you start (`opus` or `sonnet`) instead of relying
  on the default, because a built-in agent type can default to another one. A session cannot
  change its own model; the owner does that with `/model`. If your session runs on a model that
  does not fit the work ahead (Sonnet 5.5 for building a phase, say), say so in your first reply
  and ask the owner once whether to switch or carry on; when a long stretch of work that Sonnet
  5.5 does as well lies ahead, you may suggest switching. Fable 5.1 is no longer used. For phase 8
  (8a and 8b) the owner let the main session, the lead, run on Fable 5.2 (2026-11-18, asked once
  as this rule says): such a session does not ask again, and it still names `opus` or `sonnet` on
  every sub-agent.

## Closing a phase

1. Run the visual test gate and complete `docs/test-reports/phase-N.md`. Before its first
   counted round (a round whose passes stand as the gate if they pass), once the phase's scripted
   walk-through has saved its pictures on that machine (the real-window checks compare their
   captures with them and fail without them), run the new phase's real-window checks twice on
   their own, with the owner told and present (D246; `docs/plan.md`'s Visual test gate, step 4).
   The two runs are made once, not again before the rounds that follow a fix. Since phase 7a the
   gate also runs the live command against the real services (GitHub since phase 7a, Azure DevOps
   and GitLab since 7b), the owner told: once before the gate's pictures and once on the counted
   round (D335; the same step 4). Since phase 8a the gate also takes the report's "Checks by hand"
   on the Windows machine, with the owner where a check says so (D411, D451, D460).
2. Update `docs/architecture.md` so it describes what is actually built.
3. Update `docs/plan.md`: move anything this phase did not deliver into the phase that now owns it, and update the risks.
4. Write `docs/handoffs/phase-N.md` from `docs/handoffs/TEMPLATE.md`.
5. Cold-read check: first bring `docs/status.md`'s checklist and "Next step" up to date, because
   the cold reader reads it as it stands. Then start a fresh agent with no conversation context
   and give it only the repo. Tell it to assume this phase has been accepted and merged, and ask
   it how to build, run and test the app and how it would begin the next phase. Fix every gap it
   hits in the docs. Commit.
6. Update `docs/status.md`: links to the handoff and report, the last CI run of the branch with
   its result in each job and, when `docs/guide/` or what its workflow watches changed, the guide
   workflow's last run (D451), the "Gate commit" (the commit both passes of the gate ran on, or, by
   D246, the real-window pass's commit when it changes only `tests/VisualCommit.RealWindowTests`
   after the commit the default run ran on), and anything waiting on the owner.
   Set the phase to "Awaiting acceptance" only if the whole gate passed: a session on the
   Windows machine has run `dotnet test` and the real-window pass on the last commit that
   changed anything other than docs and `tests/VisualCommit.LiveHostingTests` (a fix to that
   project alone re-runs only the live command, on its commit, D335) (or, by D246, the real-window pass on it and `dotnet test`
   on the last commit the default run ran on, when both conditions of `docs/plan.md`'s Visual
   test gate, step 6, hold: the `git diff --stat` between the two that leaves out
   `tests/VisualCommit.RealWindowTests` and the docs prints nothing, and the phase's list of
   pictures shows the scripted pictures unchanged), and has inspected the pictures of both. The only part that
   may be missing is one the plan itself makes conditional, such as the 1920×1080 real window on
   a screen too small for it. If a check failed or any other part of the gate could not run, set
   the phase to "Blocked" and say why and who can unblock it. Commit.
7. Tell the owner what passed, what did not, and what needs their decision.

## Sessions away from the Windows machine

A Claude Code cloud session is a fresh Ubuntu machine with a clone of the repo: no desktop, no
Windows, and none of the files outside the repo that the owner's machine has. Such a session can
build a phase but cannot finish one, because the real-window pass needs Windows. If the owner
says "Continue" there while the phase is "Blocked" because it needs the Windows machine, change
nothing and say that the next step needs a session there, unless the owner asks for more work on
the phase. Otherwise:

- **Set-up.** Run `bash scripts/setup-linux.sh` when `dotnet --version` does not print 10.x, then
  `dotnet build` and `dotnet test`.
- **A replaced machine.** The machine can be replaced while a session sits idle, and nothing
  says so: the conversation goes on, but the new machine holds a fresh clone, possibly on
  another branch, without the identity that was set in the old clone, and whatever was not
  pushed is lost. A missing `dotnet` is a sign of it, but not a sure one, because the owner's
  environment script may have installed it already. So before the first change of every turn,
  run `git status -sb`, `git log -1 --oneline` and `git var GIT_AUTHOR_IDENT`. If the branch or
  the last commit is not the one you left, or the identity is not the owner's, the machine was
  replaced: run the script again if `dotnet` is missing, repeat step 1 of "Start of every
  session", and apply the identity rule above before the next commit.
- **Failures that show only here** are sorted first. If the machine lacks something (a tool, a
  library, a locale, access to a server), fix `scripts/setup-linux.sh` or report it. If the code
  or a test depends on something machines are free to differ in (git's configuration or
  environment variables, folders that may not exist, running as root), remove that dependence
  properly, as `TempRepo` and `HeadlessTestApp` do. Never make a test pass here by skipping it,
  loosening what it asserts or adding a branch for this machine.
- **Branches.** A cloud session may start on a branch made for it (`git status` shows it). Do
  not work there: check out or create the phase's branch as on Windows and push it as on
  Windows. Only if that push is refused because the session may push its own branch alone, work
  on its own branch instead, continued from the phase branch's latest commit if that branch
  exists. Put its name in the Branch column of the Phases table in `docs/status.md` in place of
  the phase's, and tell the owner; from then on it is the phase's branch for every session and
  for "Phase N accepted". A push refused for any other reason is reported, not worked around.
- **Never end a turn with work that is not committed and pushed**, also when the turn ends on a
  question to the owner: the machine can be replaced while the session waits. If the work is
  not in a working state, commit it anyway with a message that starts "WIP:" and say in the
  Notes what is unfinished.
- **`master`.** "Phase N accepted" and changes made outside a phase go on `master` here as on
  Windows. They count as done only when `git push origin master` has succeeded. If that push is
  refused, say so and open no pull request. A "Phase N accepted" merge is then left to a session
  on the Windows machine; nothing is lost, because the phase's branch is on `origin`. Any other
  commit would be lost with the machine, so push it to a branch of its own
  (`git push origin master:docs/<short-name>`) and name that branch in your reply; step 1 of
  "Start of every session" tells a session on the Windows machine how to bring it into
  `master`. If that push is refused too, because the session may push its own branch alone,
  push the commit to that branch instead (`git push origin master:<the session's own branch>`)
  and say in your reply that this branch holds a change for `master` and no phase.
- **What cannot run.** The app itself (`dotnet run` needs a desktop), the real-window pass
  (its project does not even build on Linux) and the live command against real GitHub, Azure
  DevOps and GitLab (Windows only: the owner's tokens are Windows user variables on the owner's
  machine, D250, D260, D346). Look at the app through the scripted walk-through's
  screenshots. CI's Windows job is the only check of this work on Windows, and it also compiles
  the real-window project: read it after every push of code, and when a newer push cancelled a
  run, read the newer one.
- **The gate.** Write every check before the UI, as always. Run the scripted walk-through and
  inspect every picture. Write the real-window test code for the checks marked for it, and leave
  their results as "Not run: needs Windows". Nothing on Linux stands in for the real-window pass,
  and times measured here (such as Q1's two seconds) are indications only.
- **Closing.** Do what does not depend on Windows: closing steps 2, 3 and 4, and in the report
  your scripted run under "Run", marked as a cloud session, the Scripted column, screenshots and
  notes of every check, "Found by the gate" and "Other platforms". If `gh run download` is
  refused (CI's pictures come from a storage server outside the default network list), write
  that under "Other platforms" and leave CI's macOS and Linux pictures to the Windows session.
  In the Progress checklist leave every item that still needs Windows unticked and write "needs
  Windows" after it; mark harness code that was written but could not run "written, not run"
  there. Then
  set the phase to "Blocked" and write under "Waiting on the owner": the real-window pass needs
  the Windows machine; start a session there and say "Continue". Under "Next step" write what
  that session has to do:
  1. set the phase to "In progress";
  2. run the live command once, the owner told, and commit its corrections to the fakes of
     GitHub, Azure DevOps and GitLab before any picture is taken (D335); run the phase's scripted walk-through, so that its
     pictures exist on that machine, and then
     the new phase's real-window checks twice on their own, with the owner told and present
     (closing step 1); then run `dotnet test` and the real-window pass on one commit, fix what
     fails and run both again (the real-window pass alone when a fix changes only
     `tests/VisualCommit.RealWindowTests`, as `docs/plan.md`'s Visual test gate, step 6, allows,
     D246), run the live command again on the counted round, after the real-window pass and the
     list of pictures, the owner told (D335), and inspect every picture of both passes. The
     real-window code, with the harness
     items that `docs/status.md` marks "written, not run", has only been compiled until then;
  3. judge the phase's "Done when" items that are judged on the Windows machine, named one by
     one; if that changes anything other than docs, do step 2 again on the new commit, without
     the two runs of the real-window checks on their own and the live command's run before the
     pictures, which are made once;
  4. finish the report with its own results, and bring the handoff, `docs/architecture.md` and
     `docs/plan.md` up to date with what the Windows run changed and measured;
  5. closing steps 5 to 7. The cold-read check is left to that session on purpose: it reads the
     finished docs.

What the owner sets up for cloud sessions, and what has not been tried in one yet, is in
`docs/cloud-sessions.md`. The first cloud session checks that list and corrects the page, and the
script if needed, on the phase's branch. If the script needs a correction before that branch
exists (step 6 runs on `master`), keep the change uncommitted until the branch is created in
step 2 of "start a phase" and commit it there; `master` gets it with the phase.

## Commands

Run them from the repo root. On the Windows machine the `bash scripts/…` rows are typed in Git Bash;
from PowerShell, Git's own bash is called by its path (`& 'C:\Program Files\Git\bin\bash.exe'
scripts/…`), since a bare `bash` there may be WSL's. Each one was run on Windows when it was added
here, except the Linux set-up script; CI runs the build and the default tests on Windows, macOS and
Linux, twice more in a bare Ubuntu 24.04 container and once in a bare Ubuntu 22.04 container on git
2.34.1, the floor (D406, D420), and it sets up each container with that script.

| Purpose | Command |
|---|---|
| Build | `dotnet build` |
| Run the app (needs a desktop) | `dotnet run --project src/VisualCommit.App` |
| Default tests: unit, integration, headless UI and the scripted visual walk-through | `dotnet test`; on the laptop the whole run goes through `bash scripts/heavy-run.sh` instead (the heavy-run row below), under its lock and with at most four projects at once (D245, D343) |
| One test project | `dotnet test --project tests/VisualCommit.Git.Tests` |
| A heavy run under the lock, one at a time on the laptop (D245): a whole project or the whole default run | `bash scripts/heavy-run.sh` followed by `dotnet test`'s own arguments, which it runs at the repo root from any folder of the repo, for example `bash scripts/heavy-run.sh --project tests/VisualCommit.Git.Tests --filter-class "*HangClockTests"` or `bash scripts/heavy-run.sh --project tests/VisualCommit.Git.Tests`; with no arguments it is the whole default run, which the script runs with at most four projects side by side (`--max-parallel-test-modules 4`, added when no project, solution or such limit is named; D343). `VISUALCOMMIT_HEAVY_RUN_WAIT_SECONDS=12 bash scripts/heavy-run.sh …` gives up after 12 seconds of waiting with exit code 75 (`0`: at once) |
| Each test's time in a project run alone (xUnit's report; a heavy run, D245) | `bash scripts/heavy-run.sh --project tests/VisualCommit.Git.Tests --report-xunit --report-xunit-filename timing.xml --results-directory <folder>`: `<folder>/timing.xml` gives every test's `time` in seconds, a shared template's wait included (first run at phase 7a's gate, 2026-10-30: 2,495 tests in 22 min 30 s) |
| Who holds the heavy-run lock, and stopping that run (Git Bash) | `cat "$(cygpath -u "$TMP")/VisualCommit.Tests/heavy-run.lock/holder"`; then `kill -TERM <pid>` (or `-INT`, `-HUP`), with the file's `pid=` (not its `windows_pid=`), stops that run's `dotnet test` and frees the lock |
| Tests chosen by name | `dotnet test --project tests/VisualCommit.Git.Tests --filter-method "*Linear*"` |
| One phase's scripted checks | `dotnet test --project tests/VisualCommit.VisualTests --filter-class "*Phase1Checks"` for phase 1 (`"*Phase2Checks"` for phase 2); phases 3 and 4 have a project each: `dotnet test --project tests/VisualCommit.VisualTests.Phase3` (one part of it: `--filter-class "*Phase3ChecksD"`), `dotnet test --project tests/VisualCommit.VisualTests.Phase4`; phase 5 has two: `dotnet test --project tests/VisualCommit.VisualTests.Phase5` (parts A, B, F and P) and `dotnet test --project tests/VisualCommit.VisualTests.Phase5Undo` (part U, the undo checks); phase 6 has two: `dotnet test --project tests/VisualCommit.VisualTests.Phase6` (parts W, K, S and G; one part of it: `--filter-class "*Phase6ChecksW"`) and `dotnet test --project tests/VisualCommit.VisualTests.Phase6Look` (part L, the look: one check `--filter-method "*Check_L27*"`); phase 7a has one: `dotnet test --project tests/VisualCommit.VisualTests.Phase7a` (one part of it: `--filter-class "*Phase7aChecksA"`); phase 7b has one: `dotnet test --project tests/VisualCommit.VisualTests.Phase7b` (one part of it: `--filter-class "*Phase7bChecksA"`); phase 8a has one: `dotnet test --project tests/VisualCommit.VisualTests.Phase8a` (parts A, B, F, G, I, K, L and U, with its support tests and 8a's other tests that start the app through `ShellDriver`, D416; one part of it: `--filter-class "*Phase8aChecksL"`). To run one of phase 1's checks alone, name its class: `--filter-method "*Phase1Checks.Check_13*"` (phase 2 has a `Check_13` too) |
| Scripted visual walk-through only | `dotnet test --project tests/VisualCommit.VisualTests` (phases 0 to 2), then `dotnet test --project tests/VisualCommit.VisualTests.Phase3` (phase 3), `dotnet test --project tests/VisualCommit.VisualTests.Phase4` (phase 4), `dotnet test --project tests/VisualCommit.VisualTests.Phase5` and `dotnet test --project tests/VisualCommit.VisualTests.Phase5Undo` (phase 5), `dotnet test --project tests/VisualCommit.VisualTests.Phase6` and `dotnet test --project tests/VisualCommit.VisualTests.Phase6Look` (phase 6; both save into phase 6's one folder, so run them one after the other: one `dotnet test` at the root empties the folder once for all its projects, but each separate command is a run of its own and empties it at its first picture, so after the two commands the folder holds the second one's pictures alone unless the first one's were kept aside and put back, as the lead did on 2026-11-30; "What to know"), `dotnet test --project tests/VisualCommit.VisualTests.Phase7a` (phase 7a), `dotnet test --project tests/VisualCommit.VisualTests.Phase7b` (phase 7b), `dotnet test --project tests/VisualCommit.VisualTests.Phase8a` (phase 8a) |
| Time scripted checks alone (step times from `artifacts/visual/phase-N/timings/`) | `bash scripts/time-scripted-check.sh "<method filter>" [phase]`, for example `bash scripts/time-scripted-check.sh "*Check_01_commit_menu" 3` (the phase is 8a when left out, which runs `VisualCommit.VisualTests.Phase8a`, so a check of phase 7b needs `7b` named; `7b` runs `VisualCommit.VisualTests.Phase7b` and `7a` runs `VisualCommit.VisualTests.Phase7a`; a phase it does not know, `7` and `8` among them, exits 2 before anything is built; for phase 6, given as `6`, it runs `VisualCommit.VisualTests.Phase6`, or `VisualCommit.VisualTests.Phase6Look` when the filter names part L, such as `"*Check_L27*"`; for phase 5, given as `5`, it runs `VisualCommit.VisualTests.Phase5Undo` when the filter names part U, such as `"*Check_U16*"`, and `VisualCommit.VisualTests.Phase5` otherwise) |
| Tests with the watcher's events held back (R8, D262; the lead's lagged runs at a wave's merges) | `VISUALCOMMIT_WATCHER_LAG_MS=1500` in front of a test command: every repository watcher then holds each file-system event for 1.5 s (0 to 10,000 ms; the app logs it at Info). Each phase's design keeps the list of tests the lead runs so: phase 7a's is `docs/phase-7a-design.md` 0.4 (first run at WP1's merge, `a4a388e`, with plain `dotnet test`), phase 7b's `docs/phase-7b-design.md` 0.4 (run through `scripts/heavy-run.sh`, one command at a time), phase 8a's `docs/phase-8a-design.md` 0.4 (run the same way, at each wave's last merge and at the merges of §5, §6, §9 and §10), and a later phase's design names its own, with the walk-through and the classes that start the app which that phase adds. For example `VISUALCOMMIT_WATCHER_LAG_MS=1500 bash scripts/heavy-run.sh --project tests/VisualCommit.VisualTests --filter-class "*Phase2Checks"` |
| The real keychains' own tests (D270): on Windows and macOS only CI's steps "Keychain (…)" run them, because they write in the machine's real store, so never on the owner's laptop; on Linux the Secret Service's under a private bus with a throwaway keyring, safe on any machine (run so far only in CI's two containers, first on `8b02805`) | The Secret Service's command is under "What to know" below: a table cell cannot hold its pipe (it needs `dbus` and `gnome-keyring`, which `scripts/setup-linux.sh` installs; a container needs `--cap-add=IPC_LOCK`). CI's Windows and macOS steps run `--filter-class "*WindowsTokenStoreRealTests"` with `VISUALCOMMIT_KEYCHAIN_TESTS=windows` and `"*MacKeychainTokenStoreRealTests"` with `macos` |
| Real-window pass (Windows only) | `bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release`: the pass is a whole-project run, so on the laptop it runs under the heavy-run lock (D245) and no other heavy run starts beside it; without the lock it is `dotnet test --project tests/VisualCommit.RealWindowTests -c Release` (run through the script at phase 8a's gate, on `d89af2ee`, 2027-01-01, the laptop off its dock: 294 tests in 44 min 26 s, 2,671 s with the lock, the build made beforehand; `Phase8aColdListener`'s eleven facts (D477; the cold listener's row below) and the 169 tests of the four classes with no window (their row below) are among them, and the performance series' five are skipped without `VISUALCOMMIT_PERF_RUNS`. Before the cold listener joined it: 145 in 40 min 56 s, 2,484 s with the lock and the build, on `750eb33`, 2026-11-27; 77 in 33 min 35 s at phase 7b's gate) |
| One real-window check alone (Windows only) | `dotnet test --project tests/VisualCommit.RealWindowTests -c Release --filter-method "*<test name>*"`, for example `--filter-method "*Check_S14*"` (run so at phase 6's gate for S14) |
| A phase's own real-window checks alone (Windows only; D246's two runs) | `bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase7aRealWindowPass"`: it takes the mouse like the pass and empties `artifacts/visual/phase-7a/real-window/` (first run for D246's two runs at phase 7a's gate, 2026-10-30: 2 min 55 s, 3 min 17 s with the build); phase 7b's: `--filter-class "*Phase7bRealWindowPass"`, which empties `artifacts/visual/phase-7b/real-window/` (five launches, design 14; first run for D246's two runs at phase 7b's gate, 2026-11-08: 3 min 50 s and 3 min 26 s, 250 s and 214 s with the build and the lock); phase 8a's: `--filter-class "*Phase8aRealWindowPass"`, which empties `artifacts/visual/phase-8a/real-window/` (13 launches, design 12; run whole on the merged tree on 2026-11-24: 13 tests in 4 min 44 s, 294 s with the lock and the build up to date; D246's two runs at phase 8a's gate, 2026-11-26: 13 of 13 each, 5 min 41 s and 5 min 5 s; after proof's merge, on `bab03e2`, 2026-11-30: 12 of 13 in 6 min 38 s, 486 s with the lock, made while an agent's leftover file search held a processor core, launch 13 failing at the resolver's close, which D485 repaired; launch 13 alone, `--filter-method "*Check_U_graph_row_and_names"`, on the repair's merge, 2026-12-01: passed in 1 min 8 s; whole on `start`'s merged code, on `99a6eb3`, 2026-12-03: 13 of 13 in 6 min 30 s, 398 s with the lock; on D490's merged code, on `140d794`, 2026-12-06: 13 of 13 in 6 min 30 s, 411 s with the lock; on D492's merged code, on `f8a8605`, 2026-12-07: 13 of 13 in 6 min 24 s, 393 s with the lock) |
| The cold listener alone (Windows only; D474 (3), D477, D486 to D488, D490, D492; the lead's, the owner told: it takes the keyboard and the mouse and starts the app eleven times) | `bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aColdListener"`: its eleven facts (twelve until D490 removed `Cold_first_run_unconsulted` on 2026-12-06) in their own order (`Phase8aColdOrder`), each a fresh process of the app, and `run.txt` in `artifacts/visual/phase-8a-cold/real-window/`, which it empties alone, with no picture ("What to know" says what a fact meets; D477: before a gate's counted round it and launch 13 run twice on their own). At phase 8a's gate, on `68e13d1a`, 2026-12-31: the eleven facts whole, 11 of 11 in 6 min 55 s, 571 s with the lock and the build, and `Cold_rows` and `Cold_first_run` in one command three times, 2 of 2 each in 2 min 4 s to 2 min 11 s. On D492's merged code, on `f8a8605`, 2026-12-07: its three first-run facts and `Cold_notice_status` in one command, 4 of 4 in 2 min 14 s, 276 s with the lock and the build, and `Cold_rows` and `Cold_first_run` in one command, 2 of 2 in 1 min 58 s, 134 s with the lock. On D490's merged code, on `140d794`, 2026-12-06: its three first-run facts and `Cold_notice_status` in one command, 4 of 4 in 1 min 54 s, 158 s with the lock and the build. With the twelve facts it had then, on `start`'s merged code, on `99a6eb3`, 2026-12-03: 12 of 12 in 6 min 33 s, 448 s with the lock and the build; with the nine facts it had then, on `ccd0c36`, 2026-11-30: 6 min 10 s, 380 s with the lock, eight of nine held. One fact alone: `--filter-method "*Phase8aColdListener.Cold_first_run"`. A start in front by itself, as at a user's start: `--filter-method "*Phase8aColdListener.Cold_rows" --filter-method "*Phase8aColdListener.Cold_first_run"` in one command, so that `Cold_first_run` runs after `Cold_rows` in the same test process and the app takes the front by itself, while `Cold_first_run` run alone from a test process without the right to the foreground has its window clicked to the front at its first sight; either way it holds the start focus since D490, and since D492 the app's front lines say whether the window was in front at the look or waited for its front (until D490 this order met the start texts' race on purpose; first run so on 2026-12-01; 1 min 57 s on `start`'s merged code) |
| The real-window project's classes with no window (Windows only, where the project builds; they open no window and take neither the mouse nor the keyboard, so they are safe on any Windows machine) | `dotnet test --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*ColdListenerRuleTests" --filter-class "*Phase8aOrderTests" --filter-class "*WaitForRuleTests" --filter-class "*GraphFocusShapeTests"`: the cold listener's rules (`ColdHearing`), the order of phase 8a's part, the rule of the pass's waits (`RealApp.Poll`, D473) and the rule of the graph focus's shape (`RealApp.ShapeOf`), on made-up inputs; each class also runs in the whole pass (first run of the four on 2026-11-30: 135 tests; on `start`'s merged code, `933d800`, 2026-12-01: 162 tests, `ColdListenerRuleTests` 96, `Phase8aOrderTests` 10, `WaitForRuleTests` 21 and `GraphFocusShapeTests` 35, in 2.7 s once built; on D490's merged code, `140d794`, 2026-12-06: 158 tests, `ColdListenerRuleTests` 92, `Phase8aOrderTests` 10, `WaitForRuleTests` 21 and `GraphFocusShapeTests` 35, in about 2 s once built; on D492's merged code, `3d318ee`, 2026-12-07: 169 tests, `ColdListenerRuleTests` 103, `Phase8aOrderTests` 10, `WaitForRuleTests` 21 and `GraphFocusShapeTests` 35, in 2.3 s once built) |
| The performance series (Windows only; phase 8a's measures M2 to M7, its design 10.3.4 to 10.3.6, D457; the lead's, the owner told: it takes the desktop for about 8 minutes and clicks Fetch) | `VISUALCOMMIT_PERF_RUNS=5 bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aPerformance"` (five runs of each measure; `1` for one). Before it: `dotnet build tests/VisualCommit.RealWindowTests -c Release` on the very commit, at least ten minutes earlier, and nothing committed in between (after a new commit the command builds again, and a start straight after a build is slow); no agent at work; the laptop off its dock, with the one-thread reading taken first, and Windows' Task Scheduler read for what is due ("What to know" has both). It writes `artifacts/perf/phase-8a/series-<date>-<commit>.txt` and holds each counted run to the bounds in `Phase8aPerformance` (first taken on 2026-11-22, three times: 7 min 4 s, 433 s with the lock, with the build made beforehand; 549 s and 520 s when the command built first) |
| The start-up measures alone, for two builds run alternately (Windows only; D436, D458, D461; the lead's, the owner told: each run of the command takes the desktop for about a minute and a half) | `VISUALCOMMIT_PERF_RUNS=1 bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-method "*Phase8aPerformance.M2_*" --filter-method "*Phase8aPerformance.M3_*"`, in each build's worktree by turns, the builds' order alternating by pair (odd pairs the base first, even pairs the other; D461): one counted run of M2 and one of M3 per command, each after a warm-up launch of its own (four starts of the app), written to that worktree's `artifacts/perf/phase-8a/series-<date>-<commit>.txt`. Both worktrees' Release builds are made at least ten minutes before and nothing is committed in either; the laptop is off its dock, as for the series above; before each run wait out what the scheduler has due within five minutes, any task that started in the last five minutes and still runs, and 90 s after any task's start, and after it read what ran from 60 s before its begin: a run that met a task is taken again with its pair. The lead's script for it is outside the repository (`D:/Projects/Personal/phase8-work/wave4/restore/series2/run_series2.sh <first pair> <last pair>`; it expects the two builds' worktrees at `D:/Projects/Personal/vc-wt/p8a-restore-base` and `p8a-restore`, which are removed: make them again or change its `BASE` and `FIX`, as the 8a handoff's Known issues say); the first series' script waited for less, and one of its kept runs could not be vouched for (D461) (first taken for the restore order on 2026-11-23: nine pairs in 67 minutes with the waits, four of them taken again, a run 62 to 112 s; taken again on 2026-11-24 with the second script, `run_series2.sh 1 10` and then one call for each void pair under its number plus ten: ten pairs and two taken again in 94 minutes, a run 43 to 83 s, D467) |
| The opt-in live command against real GitHub, Azure DevOps and GitLab (Windows only; the owner's sandbox tokens, D250, D260, D346) | `bash scripts/heavy-run.sh --project tests/VisualCommit.LiveHostingTests -c Release`, the whole project (a gate's runs, D335); one provider's classes with `--filter-class "*GitHubLiveTests"`, `"*AzureDevOpsLiveTests"` or `"*GitLabLiveTests"` (phase 7b's stage 1 is the last two, `docs/phase-7b-design.md` 15.9). Always run the offline row below first, on the same commit: its failure stops the run with the tokens. GitHub's alone took about a minute with its build (63 s on 2026-10-30, 33 s with the build up to date), and Azure DevOps' and GitLab's classes with stage 2's `Check_3` 91 s together with the build up to date (11 tests in 1 min 26 s, 2026-11-08); the whole project, the gate's run, 596 tests in 2 min 30 s at phase 8a's gate (157 s with the lock, 2027-01-01, on `d89af2ee`; 3 min 4 s on 2026-11-27, on `750eb33`; 2 min 20 s at phase 7b's gate, 146 s with the lock and the build up to date, 2026-11-08); its findings in `artifacts/live/github/run.txt`, `artifacts/live/azure-devops/run.txt` and `artifacts/live/gitlab/run.txt`; without the variables every live test fails at once by design (a session started before the owner set them: "What to know") |
| The live command's offline safety tests (Windows; no variables, no network) | `dotnet test --project tests/VisualCommit.LiveHostingTests -c Release --filter-class "*LiveSafetyTests" --filter-class "*LiveScreenTests"`: the token search, the request log and D352's guard, the clean-up's selection, and the screen of the Azure DevOps organization's name, GitLab's namespace and addresses (D372, D384), with made-up values, in process (582 tests at phase 8a's gate, as at phase 7b's; 404 at 7b's stage 1) |
| Compare pictures with reference pictures (a gate's inspection; needs Python with Pillow and NumPy) | `python scripts/compare-pictures.py <reference folder> artifacts/visual <output folder>`: a difference picture per changed picture and `summary.md`, grouped by the window regions the changes lie in. With `--expected <file>`, given once or more (D419), the changes a merge is meant to make are told apart from the rest: the file maps `phase-N/<folder>/<name>.png`, or a pattern of such paths, to boxes `[left, top, right, bottom]`, and the summary's four headings are "Changed outside the expected regions", "Changed, not expected", "Expected, not changed" and "Changed size" (first run by the contrast round's builder on 2026-11-20: 326 changed pictures, 22 outside their regions, each explained) |
| The contrast round's pixel scan of a gate's pictures (D419; needs Python with Pillow and NumPy) | `python -I scripts/scan-contrast.py <pictures folder> <output folder> --jobs 4`: on phase 7b's references (`D:/Projects/Personal/phase7b-work/gate/round-3dc0887/visual`) it writes the eight lists `colours-<list>.txt`, which equal `docs/test-reports/phase-8a-contrast/`'s line for line, `report.txt`, `scan.json` and `expected.json`, the boxes in which the round may change each picture, for `compare-pictures.py --expected` (about 12 minutes on the laptop with four jobs, first run on 2026-11-20) |
| Make the icon's files, after a master in `assets/brand/` changes (D428, D447) | `dotnet run --project tools/VisualCommit.IconBuilder` from any folder of the repository: it checks the three masters (`icon.svg`, `icon-small.svg`, `icon-macos.svg`) against the masters' rules, renders them with Svg.Skia and writes the `.ico`, the app's two PNGs (`src/VisualCommit.App/Assets/Icon/`), Linux's PNGs, the `.iconset`, the `.icns` and `assets/brand/generated/manifest.json`, which holds the masters' hashes; a second run with nothing changed leaves `git status` clean, and a failure leaves the committed files as they were. `IconFilesTests` fails when a master changed and the files were not made again. No test and no CI job runs the tool (first run by the icon's builder on 2026-11-20) |
| The user guide's pictures (D439, D440; headless, no desktop: 42 shots in both themes at scale 2 from demo data, `LeakGuard` on each) | `VISUALCOMMIT_GUIDE_ROOT='C:\demo' bash scripts/heavy-run.sh --project tests/VisualCommit.GuideShots -c Release`: the project is outside the solution and its whole run goes under the lock (D245). The root is where the demo's repositories and the app's data folder live while the pictures are taken, and its path shows in them: `C:\demo` on the laptop, `/home/demo` in the workflow; a run refuses a root that is neither empty nor marked as its own and deletes only its own folders there. The pictures go to `artifacts/guide/pictures/`; with `VISUALCOMMIT_GUIDE_PICTURES="<repo>/docs/guide/src/pictures"` as well they go where the book takes them from (ignored by git, never committed). One class: `--filter-class "*EverydayWorkShots"`; the catalogue's, the guard's and the settings' own tests need no root: `--filter-class "*GuideCatalogueTests" --filter-class "*LeakGuardTests" --filter-class "*GuideSettingsTests"` (run by the lead at §11's merge on 2026-11-23: 119 tests, the 84 shots among them, in 6 min 13 s, 441 s with the lock) |
| The user guide's site, built locally (mdBook 0.5.4, D439) | `"D:/Projects/Personal/phase8-work/tools/mdbook-0.5.4/mdbook.exe" build docs/guide` writes `docs/guide/book/` (ignored by git), once the pictures are in `docs/guide/src/pictures/` (the row above); then `python -I scripts/check-guide-links.py --self-test` and `python -I scripts/check-guide-links.py docs/guide/book`: exit 0 when every link of the site resolves and nothing it loads comes from another host, 1 with findings, 2 for a wrong call. To look at it: `python -m http.server` in `docs/guide/book` (first run at §11's merge on 2026-11-23) |
| The guide workflow's runs (`.github/workflows/guide.yml`) | `gh run list --workflow guide.yml --branch <branch> --limit 3`, then `gh run view <run id>`; the built site of a branch other than `master`: `gh run download <run id> -n guide-site -D <folder>` |
| The guide's workflow started by hand (D451: a Gate commit whose push started none of its runs, as when it changes only `tests/VisualCommit.RealWindowTests`) | `gh workflow run guide.yml --ref <branch>`: it builds the branch's head; then read the run and download its `guide-site` as the row above says (first run on 2026-11-27: 46024262689 on `6120f86`, 2 min 9 s; at phase 8a's gate, 2027-01-01: 53253913684 on `d89af2ee`, 2 min) |
| Prepare a Linux machine: .NET SDK and system libraries | `bash scripts/setup-linux.sh` |
| Push on the Windows machine (while Git Credential Manager's sign-in there is not sorted, which is the owner's) | `git -c credential.helper= -c 'credential.helper=!gh auth git-credential' push origin <branch>` (`push -u origin <branch>` for a branch's first push, `push origin master` after a merge): since git 2.56 the install's system configuration sets `credential.helper=manager`, and a plain `git push` from Claude Code waits on Git Credential Manager's sign-in window. The first `-c` empties the list of helpers, the second uses `gh`'s login (`gh` signed in) for that one command; no git configuration changes (first used on 2026-10-28; `docs/status.md`'s "Waiting on the owner") |
| CI result of a branch | `gh run list --branch <branch> --limit 3`, then `gh run view <run id>` |
| CI result without `gh`: the runs | `curl -s "https://api.github.com/repos/RahimPasha/VisualCommit/actions/runs?branch=<branch>&per_page=3"` shows each run's `id`, `head_sha`, `status` and `conclusion` |
| CI result without `gh`: the jobs of a run | `curl -s "https://api.github.com/repos/RahimPasha/VisualCommit/actions/runs/<run id>/jobs"` shows each job's `name` and `conclusion` |
| Screenshots a CI run took in each job | `gh run download <run id> -D <folder>` (needs `gh`, signed in) |

What to know about them:

- Tests run on Microsoft Testing Platform (set in `global.json`). Pass a project with
  `--project`, as every command here does; `dotnet test <path>` is not relied on.
- `global.json` accepts any 10.0 SDK, and its `version` has to stay in the first feature band
  (10.0.1xx): Ubuntu's packages, which a cloud session builds with, never leave that band,
  while the Windows machine and most CI jobs use newer ones.
- The default tests take about 1 h 55 min on the Windows machine with nothing else running and the
  laptop off its dock (1 h 53 min 8 s at phase 8a's first gate on 2026-11-27, 8,936 tests at four
  projects at once through the script, D343; 1 h 31 min 48 s at phase 7b's gate on 2026-11-08, 7,892
  tests; 1 h 12 min 18 s at phase 7a's gate on 2026-10-31, rested, 5,952 tests; 56 min 25 s at phase
  6's gate on 2026-10-24, 5,037 tests; 43 min 22 s at phase 5's, 3,233 tests).
  On the dock (its bullet below) the run that stands for phase 8a's gate, 9,192 tests on `68e13d1a`
  from 2026-12-30 to 31, took 3 h 45 min 1 s, one project at a time
  (`bash scripts/heavy-run.sh --max-parallel-test-modules 1`), after the hang watchdog had stopped
  it at four and at two at once with no assertion failed (design 13.1's rulings 139 to 141):
  `VisualCommit.App.Tests` 1 h 2 min 3 s, `VisualCommit.Git.Tests` 43 min 59 s,
  `VisualCommit.Hosting.Tests` 22 min 50 s, phase 8a's walk-through 17 min 46 s, phase 5's undo
  walk-through 15 min 56 s, phase 3's 14 min 12 s, phase 6's 13 min 39 s, phase 5's 7 min 52 s,
  phase 4's 6 min 33 s, phase 7b's 6 min 27 s, phase 7a's 5 min 26 s, phases 0 to 2's 4 min 15 s and
  part L's 3 min 51 s.
  Since D343 (phase 7a's gate) the whole run through `scripts/heavy-run.sh` runs at most four of
  the test projects side by side (thirteen since phase 8a's walk-through, twelve since phase 7b's, eleven before); plain `dotnet test` and CI run as many as the machine has
  processors (eight on the laptop). Before that,
  nine test projects ran side by side since phase 6 added two walk-throughs (`VisualCommit.VisualTests.Phase6`
  and `.Phase6Look`), and the run is bound by the processors,
  which git's processes and the virus scanner keep busy: more tests side by side do not shorten
  it, and other load or a hot laptop lengthens it (a git call took 10 to 15 times as long as alone
  at phase 6's gate, D237). In the default run of phase 8a's first gate (on `0f9099a`, whose code is
  `e632e72`'s, 2026-11-27 02:36 to 04:33, four projects at once, with nothing else running on the
  laptop) each project took about this long from its start to its end, with the others beside it:
  `VisualCommit.App.Tests` 1 h 35 min 25 s, `VisualCommit.Git.Tests` 1 h 10 min 35 s,
  `VisualCommit.Hosting.Tests` 1 h 9 min 54 s, phase 5's undo walk-through
  (`VisualCommit.VisualTests.Phase5Undo`) 52 min 29 s, phase 8a's walk-through 33 min 53 s, phase
  3's 24 min 1 s, phase 5's (`VisualCommit.VisualTests.Phase5`) 20 min 45 s, phase 7b's 16 min
  24 s, phase 7a's 16 min 23 s, phase 6's (`VisualCommit.VisualTests.Phase6`) 16 min 17 s, phase
  4's 13 min 9 s, phases 0 to 2's 7 min 3 s and part L's walk-through
  (`VisualCommit.VisualTests.Phase6Look`) 4 min 59 s. With four at once a project after the first
  four starts only when another ends.
  `dotnet build` at the root takes about 2 minutes on the laptop. At phase 8a's first gate (run
  46007767846, on `750eb33`, its Gate commit) CI's jobs took 48 min 53 s on Windows (its Test step
  45 min 28 s), 28 min 7 s on macOS (Test step 26 min 53 s), 8 min 47 s on Linux (Test step 6 min
  47 s), 9 min 44 s in the floor's job on git 2.34.1 (Test step 7 min 14 s), and 9 min 49 s and
  14 min 18 s in the bare containers (Test steps 7 min 3 s with Microsoft's installer and 7 min 45 s
  with Ubuntu's packages); in the two runs before it, on 2026-11-26 and 2026-11-27, the Windows Test
  step took 34 min 2 s with nine tests fewer (45917903492) and 40 min 34 s with the same tests
  (45965143178). At phase 7b's gate (run 42522049151, on `9b044af`, the gate's code `cb9af6d`)
  CI's jobs took 25 min 42 s on Windows (its Test step
  23 min 41 s), 35 min 9 s on macOS (Test step 33 min 9 s), 8 min 28 s on Linux (Test step
  6 min 23 s) and 7 min 41 s and 8 min 19 s in the containers (Test steps 5 min 28 s and 5 min 51 s);
  at phase 7a's gate (run 41190572421) 24 min 6 s, 34 min 11 s, 6 min 26 s, 6 min 28 s and 6 min 6 s;
  during phase 7b the Windows Test step took up to 41 min 6 s and macOS's up to 46 min 21 s, and
  during phase 8a up to 46 min 31 s on Windows (46553082461), 51 min 5 s on macOS (46599052016,
  in an hour that GitHub's note on the run says was short of macOS runners), 8 min 51 s in a bare
  container and 8 min 53 s in the floor's job (47101614964); the run of the Gate commit's code,
  47778230618 on `f8a8605`, passes none of them (44 min 43 s on Windows, 46 min 14 s on macOS)
  (`docs/plan.md`'s risk 8). The Test steps of Windows, macOS and Linux have a limit of 70 minutes
  and their jobs 80 (D377, amending D232); the bare containers' limits stay (14 and 25), and the
  floor's job has 25 and 35 (D420). The lead raises a limit when a Test step passes four fifths of
  it, 56 minutes, or 11 min 12 s in a bare container and 20 minutes in the floor's job, and records
  it, but only at a merge before the counted round: no CI limit changes after the counted round's
  commit (D377, amending D186's rule). Phase 1's checks load and clone a 100k-commit repo,
  built once into `%TEMP%/VisualCommit.Tests/shared/` and reused. They use real git and a temporary folder for
  every repo and data folder; they never open a window or touch the user's settings.
- During a phase, builders and fixers run only the test classes they touch, with plain
  `dotnet test`. Whole-project runs and the run at the root are the lead's, one at a time on the
  laptop through `scripts/heavy-run.sh` (D245); the full default run runs at the gate, and when the
  lead merges a wave. Beside a gate's counted run nothing else runs on the laptop: no agent, not
  even a read-only one, no browser and no download (design 13.1's ruling 115). On 2026-11-26 the
  first attempt of the default run in phase 8a's first counted round (on `e4b323c`, a round that
  does not stand) lost two projects to the hang watchdog, with no assertion failed, while eight
  read-only agents, two picture inspectors, a download of CI's pictures and a headless browser ran
  beside it (the cause is not established); the second attempt, with nothing else running, passed.
  Before the second, five leftover `git fsmonitor--daemon` processes were stopped, as phase 3's and
  4's handoffs say ("Running the visual gate"); such a daemon may also be one of the owner's own
  repositories', so none is stopped blindly (the bullet on `core.fsmonitor` below). Snagit's
  editor, found before that round's real-window pass, had held a processor core for about 23 hours
  (81,887 s on one thread) and stopped by itself between 22:23 and 22:35, so every run of
  2026-11-26 before then was made under it and the gate's counted round of 2026-11-27 without it
  (ruling 115; the performance series'
  bullet below says how such a process is found). The script's lock is the folder `heavy-run.lock`
  in the tests' temporary root (`VisualCommit.Tests` in `%TMP%` on Windows, `$TMPDIR` or `/tmp`
  elsewhere); a second run waits, says once who holds the lock and looks again every 10 seconds,
  and takes over a lock whose script and `dotnet test` have both ended. Its exit code is
  `dotnet test`'s, 75 when it gave up waiting. Stop a run from Git Bash with `kill` (Commands):
  Claude Code's TaskStop ended only the top shell of a background command on the laptop, and a run
  started with `&` from a shell without job control ignores SIGINT. A run ended outright keeps the
  lock until its `dotnet test` ends. CI does not use the script; it has not run on Linux or macOS
  yet.
- The owner's global git configuration has `core.fsmonitor=true`, so git starts a
  `git fsmonitor--daemon` for every working tree it runs in, the owner's own repositories among
  them, and the daemon outlives the program that started it (phase 3's handoff, "Running the visual
  gate"); the tests' repositories are isolated from that configuration and start none. So a daemon
  is never stopped blindly. Phase 4's and 6's handoffs give the PowerShell that lists them
  (`Get-CimInstance Win32_Process -Filter "Name='git.exe'" | Where-Object { $_.CommandLine -match 'fsmonitor--daemon run' }`)
  and the pipe that stops every one listed
  (`| ForEach-Object { Stop-Process -Id $_.ProcessId -Force }`); stop only a leftover, a daemon of a
  worktree or another temporary repository of this project's work, and never by that list alone,
  whose command lines name no repository. The pipe each daemon serves tells them apart: it is named
  after the git directory the daemon watches, the drive's colon written `_` (PowerShell, read only:
  `[System.IO.Directory]::GetFiles('\\.\pipe\') | Where-Object { $_ -match 'fsmonitor--daemon\.ipc$' }`;
  on 2026-12-03 it listed thirteen pipes for thirteen daemons: the main tree's, two worktrees'
  under `.git\worktrees\`, the hand checks' two repositories', two source clones' in the session's
  scratch folder, and six of the owner's other projects and their tests' temporary repositories). A
  daemon whose pipe names a path of this project's work is stopped through git,
  `git -C <working tree> fsmonitor--daemon stop`, which reaches that one alone
  (`git -C <path> fsmonitor--daemon status` says whether one runs; phase 3's handoff), and a
  worktree's before the worktree is removed; a pipe under any other path is the owner's and is left.
  A pipe whose folder is gone would name a leftover but not its process: none was on that list, and
  stopping one by its process id needs the pipe's server process read first (Windows'
  `GetNamedPipeServerProcessId`), which no session has done.
- An agent never searches a whole disk and never uses a browser tool. A file search that one of the
  agents of 2026-11-30 left running (`find / -maxdepth 6`) held a processor core from 19:34 until
  the lead stopped it at 21:43, and the real-window runs of that evening after 19:34 (phase 8a's and
  phase 6's parts, the first-run fact's three repeats) and the end of the lagged list were made
  under it (design 13.1's ruling 123). A browser that an agent drives can take the front, and the
  window in front at a real-window start decides what the start meets (the cold listener's bullet
  below; ruling 124).
- The build trims the platform-specific files that packages bring under `runtimes/`, above all
  SkiaSharp's and HarfBuzzSharp's native libraries for 21 platforms (`Directory.Build.targets`,
  D239): it copies no native `.pdb` file (all of them are those two packages'), and on Windows, in
  a build without a `RuntimeIdentifier`, only the build machine's platform, from every package
  (`runtimes/win-x64`, with `win` and `any`; ANGLE's other Windows builds, Avalonia.Native's macOS
  library and Onigwrap's other platforms' builds go too). A test project's `bin/Debug` is about 49 MB instead of about
  589, and the main tree's `bin` and `obj` 0.64 GB instead of 6.96 GB for the same 40 folders
  (2026-10-28; the other 8, 2.27 GB of Release and Debug outputs nothing local runs, were removed
  and not built again). `-p:VisualCommitNativeSymbols=true`
  copies the `.pdb` files again and `-p:VisualCommitAllRuntimes=true` every platform's libraries
  (either also as an environment variable); a portable `dotnet publish` needs the second (phase
  8b). Builds on macOS and Linux keep every platform's libraries.
- The scripted walk-through saves its screenshots under `artifacts/visual/phase-N/scripted/`.
  Every run that takes screenshots, `dotnet test` at the root included, empties that folder
  first and writes it again. So does every separate filtered `dotnet test` of a walk-through
  project (a `--filter-class` or `--filter-method` run, the lagged list's lines among them): it
  empties the phase's folder at its first picture and writes only its own pictures there
  (`VisualRun.StartRun`; one `dotnet test` command is one run, whatever projects it starts). On
  2026-12-01, after a run of six of phase 8a's classes, the main tree's
  `artifacts/visual/phase-8a/scripted/` held part U's six pictures alone. After any filtered run a
  phase's folder is whole again only after its project's whole run (phase 6's: both its projects,
  the Commands row says how), and the real-window pass compares its captures with those pictures.
  `docs/test-reports/phase-N-pictures.sha256` lists the pictures that
  phase N's gate inspected; in Git Bash at the repo root,
  `tr -d '\r' < docs/test-reports/phase-N-pictures.sha256 | sha256sum -c` shows which pictures of
  a later run are the same files (the `tr` removes the line endings a Windows checkout adds,
  which `sha256sum` would take as part of each name); with `--quiet` it prints only those that
  differ, and a picture new since the list is not named at all. A gate writes its list right
  after its two passes, before anything else runs, with
  `find artifacts/visual -name '*.png' | sort | xargs sha256sum > docs/test-reports/phase-N-pictures.sha256`,
  and commits it once the inspection has passed. A round that runs only the real-window pass
  (D246; `docs/plan.md`'s Visual test gate, step 6) first checks the list written after the round
  before: every scripted picture in it must still be the same file
  (`tr -d '\r' < docs/test-reports/phase-N-pictures.sha256 | grep '/scripted/' | sha256sum -c --quiet`
  prints nothing); it writes the list again after that pass.
- The real-window pass is Windows-only and is not part of `dotnet test` at the root. It opens the
  app on the desktop and moves the real mouse for about 45 minutes (phases 0 to 8a and the cold
  listener's eleven launches, D477: 294 tests in 44 min 26 s at phase 8a's gate on 2027-01-01; 145
  in 40 min 56 s on 2026-11-27, before the cold listener joined it; 33 min 35 s for phases 0 to 7b
  at phase 7b's gate): tell the owner before starting it, and run it only as part of the gate. It
  needs an unlocked desktop, Windows' high contrast off, the laptop off its dock and the scripted
  screenshots, so run `dotnet test` first. The command builds the app and the pass in Release; do
  not add `--no-build`: the solution leaves the pass's project out, so `dotnet build` at the root
  does not rebuild it, and a stale build of the pass would run. Its screenshots, the pictures of the
  differences and `run.txt` (scaling, sizes, how much each screenshot differs from the scripted one)
  land under `artifacts/visual/phase-N/real-window/` (the cold listener's `run.txt` alone under
  `artifacts/visual/phase-8a-cold/real-window/`). Its waits (`RealApp.WaitFor`, by the rule of
  `RealApp.Poll`) take a look that fails in UI Automation as "not yet", and a time-out after such
  looks says how many failed and with what (D473). The rule is held with no window by
  `WaitForRuleTests` (21 tests): they run in the whole pass and under their own
  `--filter-class "*WaitForRuleTests"`, and with the project's other classes with no window under
  the Commands row that names the four.
- One real-window check run alone (`--filter-method`) empties its phase's `real-window/` folder,
  as the whole pass does, and takes over the mouse just the same: tell the owner before starting
  it, and run the whole pass again before a gate writes its list of pictures.
- Phase 7a's part of the pass starts the fake of GitHub (`FakeGitHub`) on port 47395 in the test
  process, so phase 7a's walk-through never runs beside it. Near its end it opens one tab in the
  owner's default browser, on the fake's page (D321); the owner closes it before the next run of
  the pass. The part adds about 3 minutes (2 min 55 s alone in D246's second run). Run the pass
  rested and away from the night's scheduled tasks of other programs: at phase 7a's gate a pass at
  02:18 measured Q1 at 2,456 ms while they ran, and 1,400 ms an hour later; at phase 7b's, started
  straight after the default run without a rest, 1,827 ms; at phase 8a's first, on code that is the
  same for Q1, 1,912 and 1,938 ms in two passes that do not stand, started 14 and nine minutes after
  a default run, and 1,626 ms in the pass that stood, started about an hour after the pass before
  it ended (design 13.1's rulings 115 and 116; plan.md's risk 10); at its second, 3,023 ms on the
  laptop's dock, in a pass that does not stand, and 1,862 ms off it in the one that does.
- Phase 7b's walk-through serves its three fakes, of Azure DevOps, GitLab and its own of GitHub, on
  ports 47397, 47398 and 47399, each falling back to a free port when its own is taken (D363, D265's
  fallback); 47396 stays reserved. Every other test uses port 0 or a fake in process.
- Phase 7b's part of the real-window pass (`Phase7bRealWindowPass`, five launches, design 14) serves
  the same three fakes on ports 47397 to 47399 in the test process, so phase 7b's walk-through never
  runs beside it. It opens no browser and clicks no "Copy …", and it signs in by typing the
  scenario's made-up tokens into the real dialogs, with the keychain in memory.
- Phase 8a's part of the real-window pass (`Phase8aRealWindowPass`, 13 launches, design 12) needs
  `winget` on the PATH, or its launches 7 and 8 fail (D449, D453). It starts a second process of
  the app beside the first (the instance guard's launches), minimises the app's window and brings it
  back, and its F4 confirms Windows' Open dialog on git's program, which leaves an entry in the
  user's lists of recent files. The rules it holds with no window are `Phase8aOrderTests`
  (10 tests): they run in the whole pass and under their own `--filter-class "*Phase8aOrderTests"`,
  not under the part's filter. The harness finds every window by its handle
  (`RealApp.TopLevelElementsOf`, from Windows' own list of windows), never by a search of the
  desktop's children through UI Automation: such a search asks every program on the desktop, and on
  2026-11-24 it held launch 6's wait past its 15 s in about two runs of five
  (`docs/phase-8a-design.md` 13.1, ruling 105).
- The cold listener (`Phase8aColdListener`, D474 (3), D477; `docs/phase-8a-design.md` 15.4, 15.8 to
  15.10, 15.13 and 15.14) runs in every real-window pass as a class of its own, outside
  `Phase8aOrder` and in its own order (`Phase8aColdOrder`); no variable turns it on or off. Each of
  its eleven facts starts the app in a fresh process (twelve until D490 removed
  `Cold_first_run_unconsulted`, which had no listener, on 2026-12-06). Every fact has a listener: it
  listens to the app as a screen reader that never reads below what UI Automation hands it (a focus
  event, a notification, a live region's event), reads on purpose only where its `run.txt` says so
  (`Fallback_live_regions` is warm by design, with the speech backend off), and requires one channel
  for each step. It needs no screen reader running, and none may run: a warm client, one that reads
  below what it is handed or tests a point over the window, makes Avalonia's bridge build the nodes
  (the graph's row's among them) that a cold listen must find unbuilt, and so voids the listen; the
  class looks for 13 process names of such programs (`ColdHearing.WarmClientNames`: Narrator's,
  Magnifier's, Inspect's, NVDA's and JAWS's among them) and refuses to run beside one, as it does
  before Windows 10 1709. Every run of it, a filtered one among them, empties at its first fact's
  first line only its own folder, `artifacts/visual/phase-8a-cold/real-window/`; a fact's lines in
  that folder's `run.txt` hold its steps, the app's `speech: ` lines copied from the app's log after
  the app's exit, and its verdict; it takes no picture. **The first-run facts hold the start focus
  and the app's front lines** (D490, D492; design 15.13.4, 15.14.4): `Cold_first_run`,
  `Cold_first_run_behind` and `Cold_first_run_registering` start the app without git (the stand-in
  `none`) and require (`ColdHearing.StartFocusProblems`), from the start to the first key, no
  notification and no live region's event of the app's, at most one focus event of the app's, onto
  the screen's first button (one more after a click that had to bring the window back), UI
  Automation's focused element that button, its context in the control view the group `GitSetup`
  named by the screen's message with no help text (the screen's own unnamed scroll viewer passed
  over), and exactly one `Start focus: {that button}.` line in the app's log. Since D492 they also
  judge the app's front lines (`ColdHearing.StartFrontProblems`), which say whether the window was
  in front at the look and how long it waited for its front. `Cold_first_run` and
  `Cold_first_run_registering` accept either form of a start in front and note which: the window in
  front at the look (`Start focus front: the window is in front.` at Debug), or a wait ended before
  the look (`Start focus front: the window is not in front; …` and then
  `Start focus front: the window is in front after {n} ms.`, both at Info), its front line stamped
  at or after the start's own click on the title bar when that click came after the wait's line; the
  check's click before the first key is noted against the front lines and not judged.
  `Cold_first_run_behind` requires before its click (`ColdHearing.BeforeTheClickProblems`) no focus
  event, no notification and no live region's event of the app's, no look's line and exactly one
  wait's line, and after it exactly one focus event of the app's, onto the first button, the front
  line at or after the click and the look's line after the front line. `Cold_first_run` then Tabs to
  "Check again" in as many presses as the screen's buttons before it (three with winget found) and
  goes on to its Enter there, Choose and its control. **Who has the front at a start decides what a
  first-run fact meets.** Windows lets a program take the foreground when the process that started
  it has the right to it: a test process started from a shell whose ancestors do not own the
  foreground window starts the app behind whatever is in front (so it did on 2026-12-01, with
  another program's maximised window in front), while after one real click of the test process, as
  when another fact has run before it in the same process, the app it starts comes to the front by
  itself. So the first-run facts decide it with Win32 alone before any UI Automation call
  (`RealApp.Front.cs`, D487): `Cold_first_run` and `Cold_first_run_registering` make the window
  topmost without activation and give it one click on its title bar when it is not in front by
  itself, and `Cold_first_run_behind` keeps it behind with `LockSetForegroundWindow` and clicks its
  title bar once the app's log holds its wait's line, a second after that line's stamp and not
  before 3 s after the window's first sight (a look every 100 ms; at most 15 s for the line, after
  which it clicks all the same and the missing line is a problem of the fact), and at once, the fact
  then failing, when the log shows while the window is behind a look's line, an in-front or front
  line, or a close's or a failed read's line; a read that finds the window in front fails the fact
  with nothing clicked. `Cold_first_run` run alone from a test process without the right is clicked
  to the front at the window's first sight; run after `Cold_rows` in the same process (the Commands
  row's two `--filter-method` arguments) it finds the app in front by itself, as at a user's start.
  Until D490 that order met on purpose the race of the start texts with a client's half-made
  connection (one start of three on 2026-12-01, design 13.1's ruling 125); since D490 nothing of the
  screen is announced at a start, and `Cold_first_run_registering`, whose listener registers from
  the window's first sight, holds the start focus given while a client registers. Each first-run
  fact's notes in `run.txt` say which case its start met: "the window came in front by itself", "the
  window came in front by the click on its title bar", or "kept behind: …". Never leave another
  program's maximised window over the middle of the screen's top while the spike's arms run
  (`wip/p8a-spike-start`, never merged): on 2026-12-01 at 03:11 such a window lay over the spike's
  launcher and the app's title bar, the harness refused every click, and the run measured nothing
  (ruling 124).
- The performance series (`Phase8aPerformance`, opt-in through `VISUALCOMMIT_PERF_RUNS`; without the
  variable the real-window pass shows its five facts skipped) measures the start with one and with
  ten restored 100,000-commit tabs, memory, the reload after an outside commit and after a fetch,
  and Pull's settings reads. It is no part of the gate. Its numbers move with whatever else the
  laptop does: on 2026-11-22 two of three series ran their first measure within two minutes of a
  Release build and read 7.8 and 8.2 s where the quiet take read 4.6 s, and the other one, the
  second, met Office's updater, a scheduled task with an idle trigger, which an untouched laptop
  invites (D457; plan.md's risk 10). To see what Windows' Task Scheduler will start in the next ten
  minutes (PowerShell, read only):
  `Get-ScheduledTask | Where-Object State -ne 'Disabled' | ForEach-Object { $i = $_ | Get-ScheduledTaskInfo; if ($i.NextRunTime -and $i.NextRunTime -le (Get-Date).AddMinutes(10)) { "$($i.NextRunTime.ToString('HH:mm:ss')) $($_.TaskPath)$($_.TaskName)" } }`;
  with `$i.LastRunTime -ge (Get-Date '05:50')` as the condition and `LastRunTime` in the text it
  shows what ran since a time. A task with an idle trigger shows no next time, and a task can run
  before the time it shows, so read what ran after the series too. In the alternated series of
  2026-11-23 four of nine pairs met such a task (Windows' `UnifiedConsentSyncTask` twice and
  `RefreshCache` once, Office's `Office Feature Updates` once) and were taken again; that hour M2 read
  from 4.6 to 7.6 s on the laptop in its ordinary state, which is why its bound is 9,500 ms (D458).
  Before a series look also for a process that uses a processor core without pause (two readings of `Get-Process`' `CPU` a few
  seconds apart show it): on 2026-11-24 Adobe's Desktop Service was found to have done so since 2026-11-11, so
  every measure of phase 8a taken before that day was taken under it; with it gone, the series taken again that
  evening read M2 from 3.0 to 5.5 s (D467). A series' numbers are the laptop's of that hour.
  The series and the pass start the
  app from Git Bash, whose PATH finds git itself (`ucrt64\bin\git.exe`); a user's desktop finds
  `cmd\git.exe`, the launcher, which costs a process more per git call (plan.md's risk 10).
- On its dock the laptop's processor does not go above its base speed, about half of what it reaches
  off it (design 13.1's rulings 143 and 144). So a gate's passes, the real-window pass and the
  performance series run with the laptop off the dock, on its own charger, and before them the lead
  reads the fastest core's speed under one busy thread (PowerShell, about 15 seconds, no desktop):
  `$job = Start-Job { $sw = [Diagnostics.Stopwatch]::StartNew(); while ($sw.Elapsed.TotalSeconds -lt 12) {} }; Start-Sleep 3; Get-Counter '\Processor Information(*)\% Processor Performance' -SampleInterval 1 -MaxSamples 6 | ForEach-Object { ($_.CounterSamples | Where-Object InstanceName -notlike '*_total' | Measure-Object CookedValue -Maximum).Maximum }; Remove-Job $job -Force`.
  Its six readings, in per cent of the base speed, have to go well above 100: 91 to 108 on the dock,
  185 to 197 off it. Neither the counter `% Performance Limit` (89 in both states) nor Windows'
  event 37 ("limited by system firmware", logged in both) tells the two apart.
- The live command (`tests/VisualCommit.LiveHostingTests`, D250, D346) acts on the owner's accounts:
  on GitHub, Azure DevOps and GitLab it signs in, clones, lists pull or merge requests and creates one
  in a private sandbox. GitHub's token is a fine-grained one for that repository alone; Azure
  DevOps' reaches D352's organization, which holds other work, so D352's guard keeps every request
  to the sandbox; GitLab's is a fine-grained token of an account that holds the sandbox and four other projects, so D393's guard admits the sandbox project alone (and the account's project list). It
  reads six Windows user variables, never typed in a shell or pasted anywhere:
  `VISUALCOMMIT_LIVE_GITHUB_TOKEN` and `VISUALCOMMIT_LIVE_GITHUB_REPO` (`<owner>/<name>`;
  `docs/phase-7a-design.md` 14.6), `VISUALCOMMIT_LIVE_AZURE_DEVOPS_TOKEN` and
  `VISUALCOMMIT_LIVE_AZURE_DEVOPS_REPO` (`<organization>/<project>/<repository>`), and
  `VISUALCOMMIT_LIVE_GITLAB_TOKEN` and `VISUALCOMMIT_LIVE_GITLAB_REPO` (`<namespace>/<project>`);
  `docs/phase-7b-design.md` 15.8 says how the owner makes them (on 2026-11-05 the owner set the four
  new ones with a PowerShell script of the lead's, outside the repository, that reads each token
  from the clipboard). The organization's name and GitLab's namespace never enter the repository:
  the command's screen keeps them, addresses and ids out of every run.txt (D372, D384), and the lead
  checks each run.txt, fully decoded, before anything from it enters the repository. It runs never
  in CI or the default run: the project is in no solution, and CI's Windows job only builds it
  (D337). At its start it removes what a stopped run left in each sandbox (branches under
  `visualcommit-live/` and their requests, D324), and it closes and deletes what it made. The
  owner is told before it runs, and its offline classes run first, alone, on the same commit (the
  Commands row): their failure stops the run with the tokens. At a gate it runs as D335 says
  (`docs/plan.md`'s Visual test gate, step 4). In a session where the variables are set, every shell
  inherits the tokens: never print the whole environment (`env`, `printenv`, `set`, `export -p`,
  `Get-ChildItem Env:`); read a variable by its name, or filter the list
  (`env | grep -v '^VISUALCOMMIT_LIVE_'`), and tell every agent of that session so. A session whose
  VS Code started before the owner set the variables does not have them in its shells (a process
  inherits the environment it was started with); then give all six to the command's own process
  alone from the Windows user scope, never printed, in PowerShell:
  `foreach ($n in 'VISUALCOMMIT_LIVE_GITHUB_TOKEN','VISUALCOMMIT_LIVE_GITHUB_REPO','VISUALCOMMIT_LIVE_AZURE_DEVOPS_TOKEN','VISUALCOMMIT_LIVE_AZURE_DEVOPS_REPO','VISUALCOMMIT_LIVE_GITLAB_TOKEN','VISUALCOMMIT_LIVE_GITLAB_REPO') { [Environment]::SetEnvironmentVariable($n, [Environment]::GetEnvironmentVariable($n,'User'), 'Process') }; & 'C:\Program Files\Git\bin\bash.exe' scripts/heavy-run.sh --project tests/VisualCommit.LiveHostingTests -c Release`
  followed by the classes' `--filter-class` arguments, if any (Git Bash by its path: PowerShell
  finds no `bash` on `PATH` there, and a bare `bash` could be WSL's). The variables last for that
  one command. Check them only as 15.8 says: each by name, each but
  `VISUALCOMMIT_LIVE_AZURE_DEVOPS_REPO` by length, and true or false for GitHub's `github_pat_`,
  GitLab's `glpat-`, Azure DevOps' 84 characters holding `AZDO`, the Azure DevOps repository's
  sandbox form and the GitLab repository's `/visualcommit-sandbox`; no other character of a token
  or of `VISUALCOMMIT_LIVE_AZURE_DEVOPS_REPO` is printed (GitHub's first checked on 2026-10-30, all
  six on 2026-11-05).
- The Secret Service's real tests (the Commands row "The real keychains' own tests") as typed in a
  shell, with a real pipe, which a table cell cannot hold. Typed `\|`, as a table would escape it,
  `sh` takes the pipe as a plain character: `echo` prints `throwaway | gnome-keyring-daemon …` as
  text into /dev/null, no keyring is unlocked, and the tests run without one:
  `export XDG_DATA_HOME="$(mktemp -d)"; mkdir -p -m 700 "$XDG_DATA_HOME/keyrings"; VISUALCOMMIT_KEYCHAIN_TESTS=secret-service dbus-run-session -- sh -c 'echo throwaway | gnome-keyring-daemon --unlock --components=secrets >/dev/null && dotnet test --project tests/VisualCommit.Hosting.Tests --filter-class "*SecretServiceTokenStoreRealTests"'`
- The first-run checks never use the machine's git for a git that is missing or too old: they point
  the app at a stand-in, `tests/VisualCommit.GitStandIn` (the program `visualcommit-git-stand-in`),
  through the test switch `VISUALCOMMIT_GIT_STAND_IN` (a full path, or `none` for no git;
  `VISUALCOMMIT_GIT_STAND_IN_VERSION` and `VISUALCOMMIT_GIT_STAND_IN_FAILURE` tell the stand-in what
  to answer), or give the session a fake probe. So do the checks of a git that does not work, but
  for phase 8a's F6b and the real-window launch 10: they run the machine's git against a
  configuration line it cannot read (`[user` on line 1), written before the start into the session's
  own global git file (`GitIsolation.SessionGlobalConfigFile`). The harness removes the three
  variables from every test process. A hand run that sets the first shows the first-run screen
  without touching the machine's git: `VISUALCOMMIT_GIT_STAND_IN=none` with the isolating variables
  below.
- One instance runs per data folder since phase 8a (D421): a second start on the same folder,
  `dotnet run` among them, asks the running app to come forward and exits with code 0; if that app
  does not answer, a notice shows with "Try again" and "Close", and the start exits with code 2 when
  the notice is closed. The data folder holds `instance.lock` and `instance.json` for it. A hand run
  with `VISUALCOMMIT_DATA_DIR` set to a folder of its own never meets the owner's running app. The
  guard sits in `Program.Main`, which the headless harness never runs (it starts `AppSession`):
  `SingleInstanceGuardTests` and `InstanceNoticeViewModelTests` (App.Tests) test the guard and its
  notice on temporary data folders, and the real-window pass's phase 8a launches 4 to 6 start the
  built app and meet the guard.
- To run the app without touching the real settings, set the environment variable
  `VISUALCOMMIT_DATA_DIR` to an empty folder first. Without it the app uses the per-user data
  folder: `%APPDATA%\VisualCommit` on Windows, `~/.config/VisualCommit` on Linux,
  `~/Library/Application Support/VisualCommit` on macOS. Since phase 6 the settings screen also
  writes git's own global configuration (D190), which that variable does not move: to keep the
  user's `~/.gitconfig` safe too, also set `GIT_CONFIG_NOSYSTEM=1`, `GIT_CONFIG_GLOBAL` to an empty
  file of its own and `XDG_CONFIG_HOME` to an empty folder, as the test harness does for every app
  session (D220). The app's git calls inherit them. Since phase 7a a sign-in also writes the
  account's token into the operating system's keychain (Windows' Credential Manager, the macOS
  keychain, the Secret Service), and the app reaches github.com, which none of those variables
  changes: to keep the owner's keychain and GitHub out of a hand run too, also set
  `VISUALCOMMIT_KEYCHAIN=memory`, which keeps a token in the app's memory for that session alone
  and touches no keychain (D253, D269), and `VISUALCOMMIT_GITHUB_URL=none`, which turns GitHub off:
  no remote is taken for GitHub's and no request to GitHub's API or its avatars leaves the app
  (git's own calls to a github.com remote still run; `http://127.0.0.1:<port>/` points the app at a
  fake of GitHub instead; `docs/architecture.md`, "Hosting: the provider and GitHub's
  API" and "Tokens and the keychains"). Since phase 7b also set `VISUALCOMMIT_AZURE_DEVOPS_URL=none`
  and `VISUALCOMMIT_GITLAB_URL=none`, which turn Azure DevOps and GitLab off in the same way: left
  unset, each reaches its service (dev.azure.com and `<organization>.visualstudio.com`, gitlab.com),
  and `http://127.0.0.1:<port>/` points it at a fake (`docs/phase-7b-design.md` 1.8). Every test
  process starts with all four. Since phase 8a's fix of the screen reader's route (D474, D475, D486
  to D488, D490, D492), the app on Windows 10 1709 and later also raises UI Automation notifications
  for what takes no focus (the status bar's start and result of an operation, a selected row of the
  graph that moves while the focus is elsewhere, the command palette's highlighted entry, the
  first-run screen's texts, the single-instance notice's status), from a hidden child window of its
  window, while its window is in front; no rule reads whether a client listens. A text asked while
  the window is behind another is not said, except the first-run screen's texts: they are held and
  raised when the window comes to the front (by Avalonia's `Activated` or the window's own
  `WM_NCACTIVATE`, D487). Every text is raised once: on 2026-12-06 D490 retired D486's and D488's
  repeats of the first-run screen's title and body. Instead, at a start, in a window where nothing
  has had the keyboard focus, the first-run screen's first button takes it, with no keyboard frame,
  once the window is in front (on Windows the root of the foreground window, elsewhere Avalonia's
  active window; while it waits behind another window nothing of the screen is said, and the log
  says so at Info, `Start focus front: …`), and the log names the button at Info
  (`Start focus: {the button's automation id}.`); the screen is a group whose automation name is its
  whole message, so that a reader says the message with the focus, and nothing of it is announced
  (heard so with Narrator at a start in front at the owner's fourth listen, 2026-12-06, and at a
  start behind another window, as the window came to the front, at the fifth, 2026-12-30). A showing
  of the screen with the keyboard focus outside it announces its title and then its body, once each,
  held for the front. `VISUALCOMMIT_SPEECH=off` turns the notifications off, and the polite live
  regions speak instead, as on macOS and Linux (the palette's highlight has none;
  `docs/architecture.md`, "Screen readers: the graph's row and the announcements"). Every test
  process starts without that variable: `GitIsolation.MachineIndependence` removes it.
- Windows cleans the temp folder under the tests when a disk is low: Storage Sense, on with "delete
  temporary files that my apps aren't using", removes empty folders under `%TEMP%`, and a git folder
  whose refs are all packed, or that has no commit yet, is no repository without its empty `refs`
  folders (2026-11-24: C: had 1.3 % free, and phase 1's checks 13 and 14 and phase 7a's part A
  failed in their set-up with "is not a bare repository"). Since D468 the test support code proves
  the shared 100,000-commit copies through git before use and makes them again when they are
  damaged, and gives every copy of a blank git folder or of a kept scenario template the folders its
  source had; a copy of either also walks past a folder the cleaner is deleting at that instant;
  `TempFolderCleanerTests` (25 tests, Git.Tests; three are skipped for a root process off Windows)
  holds that. A test in flight is not helped otherwise, so a run that fails in many set-ups at one
  moment with "not a git repository", "is not a bare repository" or "Access to the path … is denied"
  is read against the disk first (PowerShell, read only: `Get-PSDrive C`), and run again.
- A test run that hangs stops itself after 3 minutes and prints `HANG WATCHDOG` with the names of
  the tests that were running; a shared preparation (a scenario template, the 100k-commit repo) is
  held to 10 minutes of its own (D237). A test that really needs longer must raise the limit: the
  environment variable `VISUALCOMMIT_TEST_HANG_SECONDS` sets it. To look closer at a hang, run the
  test project's own program with `-diagnostics -longRunning 10`:
  `tests\<project>\bin\Debug\net10.0\<project>.exe` on Windows,
  `tests/<project>/bin/Debug/net10.0/<project>` elsewhere.
- The user guide (`docs/guide/`, since phase 8a) is an mdBook site of 33 pages.
  `.github/workflows/guide.yml` builds it on every push that touches the guide, the app's source,
  the tests' support code (`tests/VisualCommit.Testing`), the shots, the links' check, the workflow
  itself, the build's props and targets or `global.json`, and when it is started by hand
  (`workflow_dispatch`, D451), and publishes it to GitHub Pages from `master` alone
  (`https://rahimpasha.github.io/VisualCommit/`, the address the app's F1, the palette's row, the
  first-run links and About open); on any other branch the site is the run's artifact `guide-site`.
  A push that changes only docs starts no CI run; one that touches `docs/guide/**` starts the
  guide's workflow, which also runs `AppLinksTests` and `GuideShortcutsPageTests`; read its run as
  CI's. The pictures are made on every build by `tests/VisualCommit.GuideShots`, a project outside
  the solution, and never committed. mdBook is no part of the repository: on the laptop it is
  `D:/Projects/Personal/phase8-work/tools/mdbook-0.5.4/mdbook.exe` (v0.5.4; the workflow downloads
  the Linux archive and checks its SHA-256). Every statement of the pages was checked against the
  source before the guide's merge (the design's rulings 94 and 95): a change to the app's words,
  keys or behaviour needs its page's change, and only the pages and anchors the app links to and the
  shortcuts page's tables are held by tests. A picture is two `<img>` tags, light first, each with
  its `srcset` and with `width`, half the picture's pixel width; no test holds the widths yet (D440,
  D471).
- CI has six jobs: one each for Windows, macOS and Linux, two named "bare ubuntu
  container", one for each way the set-up script has of getting the .NET SDK, and, since phase
  8a, one named "ubuntu 22.04 container, git 2.34 (the floor)", which runs the default tests on
  the oldest git the release supports (D406, D420). Its failure fails the run like any other job's (it ran
  green first on 2026-11-20, run 44727459663, 7,989 tests on git 2.34.1). A push
  that changes only docs does not start a run; one that changes `LICENSE`,
  `THIRD-PARTY-NOTICES.md` or a file in `notices/` does, because the app embeds them (D433).
- `gh run list` shows the duration of a run's latest attempt only. Each job's time comes from
  `gh run view <run id>`, or from the jobs API (`curl` above), whose `steps` also give each step's
  start and end, such as the Test step's.
- In Windows PowerShell write `curl.exe` for the two `curl` commands: plain `curl` is a
  different command there.

Prerequisites on any machine: .NET 10 SDK, Git 2.34.1 or newer (the app's minimum since phase 8a
and the tests', D420), and a way to read CI results: the
GitHub CLI (`gh`), signed in, or `curl`. `scripts/setup-linux.sh` installs what a Linux machine
lacks, git only where there is none: it does not check git's version. The Windows development
machine runs Git 2.56.0.windows.4 since 2026-10-28, first on `PATH`
(`C:/Program Files/Git/ucrt64/bin/git.exe` in Git Bash, `C:\Program Files\Git\cmd\git.exe`
from PowerShell, the same version), where it ran 2.36 before; CI runs 2.34.1 (the floor's job) and 2.43 to 2.56,
so no machine runs 2.36 any more (D248).

## Docs map

| File | Purpose |
|---|---|
| `docs/requirements.md` | Scope: features, interaction model, quality bars |
| `docs/plan.md` | Phases, workflow, visual test gate, risks |
| `docs/status.md` | Current phase and resume point |
| `docs/architecture.md` | How the app is built |
| `docs/decisions.md` | Decisions and their reasons |
| `docs/handoffs/phase-N.md` | What phase N built and what the next phase must know |
| `docs/test-reports/phase-N.md` | Visual checks for phase N: expected results, then outcomes |
| `docs/cloud-sessions.md` | For the owner: working on the project from a Claude Code cloud session |
| `docs/guide/` | The user guide's source: `book.toml`, `guide.css` and, under `src/`, `SUMMARY.md` and the 33 pages; built into a site by `.github/workflows/guide.yml` (D408, D439; `docs/phase-8a-design.md` 11) |
| `docs/brand/icon/` | The icon's candidates as drawn for the owner's choice (D407, D447): `round-1/` the five first marks, `round-2/` the chosen one worked out into its drawings, each round with its `README.md` (the date, the owner's choice and the changes asked for) and `candidates.html`, a sheet of every size on dark and light. The masters the icon's files are made from are in `assets/brand/` (D428) |
| `docs/test-reports/phase-8a-contrast/` | The contrast round's eight lists (D419; `docs/phase-8a-design.md` 2.2): which of phase 7b's pictures show which of the colours the round changed (`colours-any.txt`, `-danger` and five more), and in `colours-none.txt` the 17 that show none, one `phase-N/<folder>/<name>.png` per line; `scripts/scan-contrast.py` writes them again line for line |
| `docs/phase-3-design.md` | Phase 3's design, kept as history; phase 3's decisions (D77 to D133), report and handoff cite its sections as "design N.N" |
| `docs/phase-4-design.md` | Phase 4's design, kept as history; phase 4's decisions (D139 to D152), report, handoff, status and plan outcome cite its sections as "design N.N"; its sections 14.1 to 14.5 say what the build and the review settled |
| `docs/phase-5-design.md` | Phase 5's design, kept as history; phase 5's decisions (D153 to D186), report, handoff, status and plan cite its sections as "design N.N"; its sections 15.8 and 15.9 say what the report, the build, the reviews and the gate settled |
| `docs/phase-6-design.md` | Phase 6's design, kept as history; phase 6's decisions (the design's D203 to D230), report, handoff, status and plan cite its sections as "design N.N"; its "As built" notes and the lead's rulings say what the build and the review settled (what the gate found is in the report's "Found by the gate" and the handoff); its section 16.2 holds the plan's changes, section 18 the work packages |
| `docs/phase-7a-design.md` | Phase 7a's design, kept as history: its decisions D265 to D338 and, in its sections 19 to 21, what D339 to D343 settled; its naming (0.3) and lagged list (0.4), the shared contracts (section 1), one section per work package (2 to 14) with its files, tests and "done when", the open points (15) and, as built, what each wave's build and reviews (16 to 18), the review before the gate (19), the live run (20) and the gate (21) settled; the phase's report, handoff and status cite its sections as "design N.N" |
| `docs/phase-7b-design.md` | Phase 7b's design, kept as history: its decisions D357 to D372, its review's D377 and D378; its scope (0.1), naming (0.3), work packages and waves with the lagged list (0.4), the visual checks' parts (0.5), cost in time (0.6) and earlier pictures (0.7), the shared contracts (section 1), one section per work package (2 to 15) with its files, tests and "done when" and, as built, what its build, hunts and reviews settled (D379 to D390 among them), and the open points (16): what the live command, measurements and the lead settled, what was accepted with what would reopen it (D392 among them) and what waited on the owner; the phase's report, handoff, status and plan cite its sections as "design N.N" (what the gate found is in the report's "Found by the gate") |
| `docs/phase-8a-design.md` | Phase 8a's design, kept as history: its decisions D416 to D446, its review's D447 to D452 and D453, the owner's answer on winget, and, as built, D454 to D473 (D460 and D469 the owner's answers) and, for the fix of the screen reader's route after the owner's first listen, D474 to D490 (D485 the focus event's route repaired, D486 to D488 the first-run screen's start texts, D489 an unchanged outcome said again, D490 the start focus, which retires D486 and D488) and D492 (the start focus given only once its window is in front); its scope against the plan's Delivers list (0.1), naming (0.3), work packages and waves with the lagged list (0.4), the visual checks' parts (0.5), cost in time (0.6) and earlier pictures (0.7), what it asks of the owner (0.8), the shared contracts (section 1, the lead's first package), one section per work package (2 to 12, and 14 for the restore order of ruling 76, written in wave 4, its 14.10 as built, proven and merged, the proof's series taken again by D461) with its files, behaviour, tests, checks and "done when", in section 13 the lead's rulings in short form (75 before the build, 116 by 2026-11-27, 123 by 2026-11-30, 126 by 2026-12-01, 135 by 2026-12-06, 137 by 2026-12-07, 140 by 2026-12-30, 142 by 2026-12-31, 144 by 2027-01-01), what waits on the owner, the open points with what the lead settled and what the review of 2026-11-19 changed (13.5), and in section 15 the narrator package, written on 2026-11-30 before its code: the shared contracts and the contract commit's list (15.1), the packages rows, speech and proof (15.2 to 15.5), what the gate needs after the build and which docs change (15.6), and the open points and decisions as the lead settled them (15.7); then the package start, written after the first real runs, each part before its code: the first-run screen's start texts said again until UI Automation consults their sender (15.8, D486, written on 2026-11-30), front, the release at the front and who has the front at a start (15.9, D487, 2026-12-01), and delivery, a start text that ends at a full consult or when a contact follows a partial one (15.10, D488, 2026-12-01); and the route's repair, the focus event's route to the window mended for every control (15.11, D485); and, after the owner's second listen (ruling 128, 2026-12-06), again: an outcome that leaves the words as they were is said again (15.12, D489); and, after the owner's third listen and the probe starts (ruling 130, 2026-12-06): at a start the first-run screen's first button takes the focus, the screen a group named by its message, D486 and D488 retired (15.13, D490, written on 2026-12-06 before its code, with its "As built"); and, after the owner's fourth listen (ruling 134, 2026-12-06): the first-run screen's start focus waits until its window is in front (15.14, D492, written on 2026-12-06 before its code, with its "As built"); the phase's report, handoff and status cite its sections as "design N.N" |
| `docs/phase-8b-questions.md` | For the start of phase 8b: the questions it asks the owner before its design (plan.md's "Phase 8b"), each with the options, the recommendation and the corrections of the research made for the lead on 2026-11-18, carried here from a folder outside the repository; its prices, versions and terms are of that day, and it records no decision (the 8a handoff's "Do first") |
| `docs/review-before-phase-7.md` | The review of phase 6's cost in time, tokens and disk (2026-10-26), kept as history: what was measured, the causes and the ranked proposals; D239 to D248 cite its sections and proposal ids, and a proposal that no decision names is still only a proposal |
