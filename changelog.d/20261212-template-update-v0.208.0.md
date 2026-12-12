### Added

- Claude Code gets `/plan-fable` and `/replan-fable`, which a person starts to plan, or to re-plan a step that came
  back after two Opus re-plans, on the Fable model, for the rare plan that needs very deep thinking; they have no
  Copilot version. ([project-template ADR-0908](docs/decisions/project-template/0908-a-person-starts-plan-fable-and-replan-fable-to-plan-on-fable.md))

### Changed

- The project template is v0.208.0: each Copilot skill longer than one read is split into its `SKILL.md` and parts in
  its own `references/` folder, each file held to 16,000 bytes; `.template/Get-PlanState.ps1` prints
  `protected-paths`, from which `/ship-plan` and `/run-issues-all-in` build the pull request's list of protected
  paths changed; `/ship-plan` takes the extra instruction `answered`, which `/run-issues`, `/run-issues-all-in`,
  `/run-feedback` and `/run-epic` give it; `/replan-step` reads `PLAN.md` itself, and it and `/review-plan-diff` try a
  step that gives code in a fenced block in a clone before they hand it off; `/review-plan-diff` runs the generator
  and the suites one at a time; `/plan-issue` acts only on comments of the run's own login or of an owner, member or
  collaborator; `/decompose-issue` files only the stories ahead of one in a repository not created yet, `/triage-issues`
  fetches `origin` before it judges an issue done, `/analyze-decision` updates the records a new one supersedes,
  `/run-epic` counts a release whose publication failed once a later release holds its commit as published; and the Best
  Practices answer for `dynamic_analysis_unsafe` checks for `unsafe` code, which `/best-practices` runs.
  ([project-template ADR-0906](docs/decisions/project-template/0906-a-shipped-skill-longer-than-one-read-is-split-into-parts-in-its-own-folder.md), [project-template ADR-0907](docs/decisions/project-template/0907-a-split-skills-files-keep-within-a-read-limit-and-a-split-proves-its-text-unchanged.md))
