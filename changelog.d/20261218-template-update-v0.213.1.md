### Changed

- The project template is v0.213.1: an issue whose work waits on an event no GitHub issue tracks opens with a `Waits
  on` callout that `/triage-issues`, `/plan-issue`, `/decompose-issue` and `/run-issues-all-in` read; the plan
  format, the planning, review and feedback commands and the Copilot skills are refined; `/run-feedback` resolves
  a landing pull request's threads and turns auto-merge off and on once for one the merge queue never took;
  `./build/Update-PublicApi.ps1` exits 0 when every project builds with its updated files, 2 when lines need a hand
  edit and 1 when a build fails for another reason, and adds the `*REMOVED*` line of each shipped entry an
  experimental ID prefix replaces; `build/Update-Baseline.ps1` and `.template/Test-Readme.ps1` read a project's
  `IsPackable` through MSBuild; `.github/workflows/ci.yml` checks the README layout only through `./build/dod.ps1`;
  the code review checks out its base with its tags; the package's release notes link `CHANGELOG.md` and the
  `changelog.d` folder, each only where it exists; the decision records ADR-0913 to ADR-0919 are added.
  ([project-template ADR-0914](docs/decisions/project-template/0914-an-issue-that-waits-on-an-event-no-issue-tracks-opens-with-a-waits-on-callout.md), [project-template ADR-0917](docs/decisions/project-template/0917-the-default-branch-check-reads-workflow-triggers-without-a-package.md))
