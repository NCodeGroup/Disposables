### Changed

- The project template is v0.252.0, from v0.245.0: Copilot CLI and Claude Code load each instruction file once, so
  `CLAUDE.md` imports no file and Claude Code reads `AGENTS.md` through `.claude/rules/agents.md`;
  `.github/copilot/settings.json` starts Copilot CLI on the long context tier; the tag workflow queues every waiting
  run; `.template/watch-pull-requests.mjs` wakes a run for a failed check or the last one; and the commands and rules
  take many smaller fixes.
  ([project-template ADR-0962](docs/decisions/project-template/0962-the-tag-workflow-queues-every-push-run.md), [project-template ADR-0968](docs/decisions/project-template/0968-the-watcher-wakes-a-run-for-a-failed-or-the-last-check.md), [project-template ADR-0970](docs/decisions/project-template/0970-each-agent-tool-loads-each-instruction-file-once.md), [project-template ADR-0972](docs/decisions/project-template/0972-a-repository-that-names-copilot-clis-model-names-its-context-tier-too.md))
