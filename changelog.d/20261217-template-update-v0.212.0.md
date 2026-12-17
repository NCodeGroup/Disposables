### Added

- `.template/Test-NestedCalls.ps1` names each call or `new` expression nested in another call's arguments in a C#
  file, and with `-Base` only those a change adds; the C# conventions name it, and `/review-plan-diff` runs it on a
  change's C# files.

### Changed

- The project template is v0.212.0: `/plan-fable` and `/replan-fable` work from a session on any model;
  `/run-issues`, `/run-issues-all-in` and `/run-feedback` recommend, and under `merge: auto` land, a pull request
  whose plan names in its Goal each failed run it fixes, without re-running those runs; `/ship-plan` files a plan's
  follow-ups only once the plan has landed; the plan format, which the Copilot skills read from parts
  `plan-format-1.md` to `plan-format-11.md`, and the planning, review and feedback commands are refined;
  `./build/dod.ps1` checks the library's README layout with `.template/Test-Readme.ps1` and takes `-SkipCoverage`;
  `build/Update-Baseline.ps1` replaces an earlier baseline entry file no release published;
  `.github/workflows/raise-baseline.yml` keeps the whole history, so a raise to a new major version can compute its
  Nerdbank.GitVersioning version; `.template/Get-PlanState.ps1` names no pull request an earlier plan closed on a
  branch of the same name; a decision record that several later records amend keeps each number in its status.
  ([project-template ADR-0909](docs/decisions/project-template/0909-a-session-on-any-model-starts-plan-fable-which-hands-the-planning-to-a-subagent-on-fable.md), [project-template ADR-0912](docs/decisions/project-template/0912-a-pull-request-whose-plan-fixes-the-failed-runs-lands-while-the-line-is-stopped.md))
