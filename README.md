# VisualCommit

A cross-platform desktop Git client: a visual commit graph, staging, branching, rebasing and
conflict resolution with clicks, right-clicks, double-clicks and drag-and-drop. It drives the real
`git` executable, so it behaves exactly like the command line. No telemetry, and no account
needed: signing in to GitHub, GitLab or Azure DevOps only adds that service's features.

VisualCommit is in early development. It opens, initialises and clones repositories in tabs that
come back after a restart, and draws a repository's commit graph with its branches, tags and
stashes; 100,000 commits load in a few seconds and the first rows show in under two. A left
panel lists branches, remotes, tags and stashes with ahead/behind counts and a filter, a details
panel shows a commit's message and changed files, and changes made in a terminal appear by
themselves. It stages and commits by file, hunk and line, and runs branch, merge, reset,
cherry-pick, revert, fetch, pull, push, stash and tag operations from context menus,
drag-and-drop and the toolbar. It rebases (from the menus, by dragging a branch, or
interactively: reorder, squash, fixup, reword, drop), continues, skips or aborts what git stopped,
and resolves conflicts in its own resolver or an external merge tool. It shows a file's history
across renames and its blame, the reflog with restore, and an activity log of the git commands it
ran; it searches commits by message, author, SHA, file or the text of their changes, compares two
commits or branches, and hides or solos branches in the graph. Undo and redo step back and forward
through the session's git actions, and a checkout that would overwrite uncommitted changes is
refused, with an offer to stash them first. Workspaces group repositories on a dashboard that
shows each one's branch, ahead/behind counts and uncommitted changes, and fetches or pulls them all
at once. A command palette (Ctrl+Shift+P) and a fixed set of keyboard shortcuts reach every main
action. A settings screen sets git's own identity, pull mode and merge tool, the auto-fetch
interval and an editor, and the theme is dark, light or follows the system. A checkout, merge or
rebase that would overwrite an ignored file is refused unless a setting allows it. In the
settings screen's Accounts section it signs in to GitHub, GitLab (gitlab.com) and Azure DevOps
(dev.azure.com) with a personal access token each, kept in the operating system's keychain. Its own
git calls to those hosts over HTTPS then use the account's token, and it browses and clones the
account's repositories, lists a repository's pull requests (GitLab's merge requests) in the left
panel (open in the browser, check out, copy the link), creates one from a branch's menu, marks a
branch's request with a badge in the graph and shows the authors' GitHub avatars. When git is
missing, too old or not working, a first-run screen says which and leads to a working git: the
official download on Windows, the Command Line Tools or Homebrew on macOS, the distribution's
package on Linux, a git chosen by hand, "Check again" without a restart and, on Windows where
winget exists, an install or update through winget after a confirm. F1 opens the user guide's site
in the browser, which the guide's workflow publishes from `master` to GitHub Pages; its pages are
in `docs/guide/`. Every interactive control but the scroll bars has an accessible name, and the
commit graph's selected row is exposed to screen readers. A second start on the same data folder
brings the running window forward. The installers and the public release come next.
[docs/status.md](docs/status.md) says which phase is being built and [docs/plan.md](docs/plan.md)
what each phase adds.

## Build and run

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and Git 2.34.1 or newer. On an
Ubuntu or Debian machine that lacks them, `bash scripts/setup-linux.sh` installs them together
with the system libraries the tests use. It installs the distribution's git only where there is
none and does not check its version, so a machine whose git is older than 2.34.1 needs a newer one
by other means.

```
dotnet build
dotnet run --project src/VisualCommit.App
dotnet test
```

`dotnet test` runs the unit and integration tests and a scripted walk-through of the whole app in
a headless window; it saves screenshots under `artifacts/visual/`. It does not open a window and
does not touch your settings or your keychain, and local fakes stand in for GitHub, GitLab and
Azure DevOps. It runs as many test projects at once as the machine has processors. On the
development laptop `bash scripts/heavy-run.sh` runs at most four at once (see CLAUDE.md): in
November 2026 that took about 1 h 55 min for 8,936 tests; for today's 9,192 it is not measured. The
first run builds a 100,000-commit test repository in the temporary folder, which later runs reuse.
The tests need Git 2.34.1 or newer, as the app does. All commands, including the Windows-only
real-window test pass, are listed in [CLAUDE.md](CLAUDE.md#commands).

Windows is developed and tested first. macOS and Linux are built and tested by CI on every push
that changes more than documentation.

## How the repository is laid out

| Folder | Contents |
|---|---|
| `src/VisualCommit.Core` | Models and interfaces; no UI and no process calls |
| `src/VisualCommit.Git` | Everything that starts `git` or reads its output |
| `src/VisualCommit.Hosting` | The hosting services: the API clients of GitHub, GitLab and Azure DevOps on a shared HTTP core, the signed-in accounts, pull and merge requests, avatars and the keychain stores; no UI and no git process |
| `src/VisualCommit.App` | The Avalonia app: views, view models, theme |
| `src/VisualCommit.AskPass` | The small helper git starts to ask the app for a password or passphrase, and, as git's credential helper, to hand git the signed-in account's token |
| `tests/` | Unit and integration tests, headless UI tests, the two passes of the visual test gate, the user guide's pictures, a stand-in for git that the first-run checks use, and an opt-in command against real GitHub, GitLab and Azure DevOps |
| `tools/VisualCommit.IconBuilder` | The tool that makes the icon's `.ico`, `.icns` and PNG files from its SVG masters; run by hand, never shipped |
| `assets/brand/` | The icon's SVG masters and, in `generated/`, the `.icns`, the `.iconset` and Linux's PNGs made from them (the `.ico` and the app's two PNGs go to `src/VisualCommit.App/Assets/Icon/`) |
| `notices/` | The notice files the third-party components ship themselves, which the app embeds and shows under Settings, About |
| `docs/` | Requirements, plan, architecture, decisions, a handoff and test report for each phase, and the user guide's source (`docs/guide/`) |

[docs/architecture.md](docs/architecture.md) describes how the app is built.

## A personal project, shared freely

I build VisualCommit in my own time and share it freely, in the hope that it is useful to other
developers. It is not a commercial product: it comes with no warranty and no promise of support,
and you use it at your own risk. VisualCommit runs real git commands on your repositories, so keep
a backup or a remote copy of work that matters to you. The full terms are in the
[MIT licence](LICENSE).

VisualCommit is an independent project. It is not affiliated with, sponsored or endorsed by the
Git project, GitHub, GitLab or Microsoft; those names belong to their owners.

Rahim Khajei

## Licence

VisualCommit was created by Rahim Khajei and is released under the [MIT licence](LICENSE).
The third-party work its build ships on Windows, macOS and Linux is listed in
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md), and the notice files those components ship
themselves are kept in [notices/](notices/). The app shows all of them under Settings, About.

## Name

The MIT licence covers the code, and the icon's files in `assets/brand/` and those made from them,
so a package of VisualCommit may carry them. It does not cover the name or the icon as marks: if
you redistribute a changed version of VisualCommit, please give it another name and another icon,
so that users can tell your version from this one.
