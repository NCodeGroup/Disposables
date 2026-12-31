### Changed

- The project template is v0.255.0, from v0.252.0: `.template/check-instructions.mjs` fails when the instruction files
  fill an agent's context; `.githooks/commit-msg` refuses a commit whose first line isn't Conventional Commits, and a
  pull request's title follows the same rule through `pr-format: AGENTS.md#Pull requests`; every `*.lock.json` and
  `*.lock` file is a protected path; and the plan format opens with a handoff checklist.
  ([project-template ADR-0976](docs/decisions/project-template/0976-an-instruction-file-loads-with-the-files-its-rules-govern-within-a-size-limit.md), [project-template ADR-0978](docs/decisions/project-template/0978-commit-subjects-and-pull-request-titles-follow-conventional-commits.md))
