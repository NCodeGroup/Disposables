### Changed

- The project template is v0.238.0, from v0.234.0: a plan can hold its pull request for a person's check with a
  `- Hold:` line under its Decisions, which no run lands under `merge: auto`; `.github/workflows/code-review-pin.yml`
  adds the `Code review pin` job, which loads the NCode Review release a pull request pins; the merge gate requires
  that job once the repository baseline has run; the landing check compares a pull request's `Release:` line with
  `version.json`; the repository baseline sets who may create issues and pull requests and dismisses the Scorecard
  alerts a person can't clear; a labelled tag such as `v1.0.0-rc.1` is a prerelease a person makes by hand; and the
  commands and rules take many smaller fixes.
  ([project-template ADR-0943](docs/decisions/project-template/0943-a-plan-can-hold-its-pull-request-for-a-persons-check.md), [project-template ADR-0944](docs/decisions/project-template/0944-a-pin-update-of-ncode-review-loads-the-release-before-it-merges.md), [project-template ADR-0945](docs/decisions/project-template/0945-the-landing-check-compares-a-pull-requests-release-line-with-its-heads-version.md))
