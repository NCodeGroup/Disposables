### Added

- The package is trim and native AOT compatible: its assembly is marked trimmable and AOT compatible, so the trim, single-file and AOT analyzers check every build, and CI publishes a smoke application with `PublishAot` that creates and disposes the actions, collections, serial and single-assignment holders, guards, cancellations, shared references and semaphore lock scopes, sync and async, and a value disposable, in a native binary. ([ADR-1016](docs/decisions/1016-the-package-is-trim-and-native-aot-compatible-checked-by-a-published-smoke-application.md))
