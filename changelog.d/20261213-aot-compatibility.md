### Added

- The package is trim and native AOT compatible: its assembly is marked trimmable and AOT compatible, so the trim, single-file and AOT analyzers check every build, and CI publishes a smoke application with `PublishAot` that creates and disposes each kind of disposable in a native binary. ([ADR-1016](docs/decisions/1016-the-package-is-trim-and-native-aot-compatible-checked-by-a-published-smoke-application.md))
