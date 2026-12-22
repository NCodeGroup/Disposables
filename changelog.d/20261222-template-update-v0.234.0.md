### Changed

- The project template is v0.234.0: a pull request's description names each issue its plan leaves open, and a
  plan's `Issue:` line names only the issues its steps complete; `.template/Update-Project.ps1` reads a relative
  `-TemplateClone`, `.template/apply-plan-step.mjs` fails on an edit in a shape the plan format doesn't give, and
  `.template/Publish-Release.ps1` reads the repository's address again after a failure other than a 4xx answer;
  `/run-feedback` and `/address-feedback` read every page of a pull request's threads and comments; `/replan-step`,
  `/review-plan-diff`, `/ship-plan` and `/triage-issues` are refined, and the `/plan-issue` and `/plan-bugfix`
  Copilot skills read their steps from more parts; the decision records ADR-0925 and ADR-0926 are added.
  ([project-template ADR-0925](docs/decisions/project-template/0925-an-outside-plans-target-is-the-repository-that-holds-the-storys-files.md), [project-template ADR-0926](docs/decisions/project-template/0926-the-baseline-turns-off-approval-settings-that-block-every-merge-in-a-ruleset-of-the-owners.md))
- NCode Review is v1.9.0, and `docs/api-compatibility.md` says how a local pack proves the package validation
  baseline and how a restore recovers from NU1102 right after nuget.org publishes it.
