### Changed

- The project template is v0.245.0, from v0.238.0: `.github/copilot/settings.json` starts Copilot CLI on the Sonnet
  model and keeps its co-author trailer off; `.template/watch-pull-requests.mjs` waits on pull requests and on a
  commit's Actions runs with no model turns, so `/run-issues`, `/run-feedback`, `/run-epic` and `/ship-plan` wait on
  it; `build/dod.ps1 -Serial` tests the solution's projects one after another; a Claude Code command longer than one
  read is split into parts in `.claude/command-parts/`; a review whose reviewer failed counts as no review; and the
  commands and rules take many smaller fixes.
  ([project-template ADR-0947](docs/decisions/project-template/0947-coordinators-stay-thin-stages-run-in-fresh-contexts-and-code-does-the-mechanics-and-the-waiting.md), [project-template ADR-0948](docs/decisions/project-template/0948-copilot-clis-co-author-trailer-stays-off-too.md), [project-template ADR-0953](docs/decisions/project-template/0953-a-claude-code-command-longer-than-one-read-is-split-as-a-skill-is.md), [project-template ADR-0957](docs/decisions/project-template/0957-a-review-whose-reviewer-failed-is-no-review.md))
