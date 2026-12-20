### Changed

- The project template is v0.227.0: `.template/check-markdown.mjs` fails a list item that only links a decision
  record, so each such item in the decision records names its record's title; `.template/check-default-branch.mjs`
  checks the default branch for Stop the Line, which `/run-issues`, `/run-issues-all-in`, `/run-feedback` and
  `/run-epic` run; `.template/apply-plan-step.mjs` applies a step of `PLAN.md` in the planning dry runs, and
  `.template/read-skill.mjs` and `.template/template-owned.txt` are added; the state script prints
  `in-pre-release: yes` or `no` for the line it computes; a plan whose files all lie in another repository is an
  outside plan that the planning, orchestrating, review, shipping and finishing commands handle; `/plan-fable`
  sizes the work before it designs it; the plan format, the commands and the Copilot skills are refined; the
  decision records ADR-0920 to ADR-0924 are added.
  ([project-template ADR-0920](docs/decisions/project-template/0920-an-outside-plan-commits-in-its-targets-clone-and-lands-through-a-draft-pull-request.md), [project-template ADR-0923](docs/decisions/project-template/0923-the-state-script-names-its-computed-pre-release-line-in-pre-release.md))
