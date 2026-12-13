# 1016. The package is trim and native AOT compatible, checked by a published smoke application

- **Status:** Accepted
- **Date:** 2026-12-13
- **Deciders:** NCode.Disposables maintainers

## Context

An application that publishes with trimming or native AOT gets a warning for each library whose code the trimmer or
the AOT compiler cannot analyze, and a library that doesn't say it is compatible leaves each consumer to find out.
NCode.Disposables is one assembly with no package dependency, and its code uses no reflection, dynamic code
generation or run-time type construction, so the analyzers find nothing to report. The claim needs two checks: the
analyzers, which read every line of the library, and a native binary, which shows the library runs once the compiler
has trimmed and compiled it ahead of time.

## Decision

**The package is trim and native AOT compatible: its project sets `IsTrimmable` and `IsAotCompatible`, a trim or AOT
analyzer warning fails the build, and a smoke application published with `PublishAot` runs in CI.**

1. `src/NCode.Disposables/NCode.Disposables.csproj` sets `IsTrimmable` and `IsAotCompatible`, which turn on the trim,
   single-file and AOT analyzers and mark the assembly trimmable. Warnings are errors in every project
   ([ADR-0100](project-template/0100-warnings-are-errors-in-every-project.md)), so a finding is fixed in the code and
   never suppressed. A member that cannot be made compatible is annotated with `RequiresUnreferencedCode` or
   `RequiresDynamicCode` and its reason.
2. `tests/NCode.Disposables.AotSmoke` is a console application that creates and disposes one disposable of each kind
   whose behavior could break when the code is trimmed or compiled ahead of time, such as an action, a collection, a
   serial holder, a shared reference, a lock scope and their async forms, and exits 0 only when every check passes. It
   is not a test project, so `dotnet test` skips it, and it is not packed.
3. `build/Test-Aot.ps1` publishes the smoke application with `PublishAot` for the current platform, which fails on
   any compiler warning, and runs the native binary. CI's `build-and-test` job runs it after the Definition of Done.
   `build/gate.ps1` does not, because publishing needs the platform's native toolchain, which a contributor's
   machine may lack.

## Options considered

- Setting the properties alone. Rejected: the analyzers report nothing, and nothing shows the library runs
  after the compiler has trimmed it.
- Running the unit tests as a native AOT binary. Rejected: the test host and the test frameworks use reflection, so a
  published test project would test the frameworks, not the library.
- Publishing the smoke application in `build/gate.ps1`. Rejected: every contributor and every agent would need the
  native toolchain to pass the local gate, and CI covers it with a step of its own.
- The properties, plus a smoke application that CI publishes and runs (chosen).

## Consequences

- A change that adds reflection, dynamic code or a dependency that needs either fails the build or the smoke
  application.
- A kind of disposable the library gains gets a check in the smoke application.
- The CI runner installs the native toolchain for its platform, `clang` and `zlib1g-dev` on Linux, before it
  publishes.
- Package validation against the last published package is unaffected: the properties add assembly metadata and no
  member.

## References

- `src/NCode.Disposables/NCode.Disposables.csproj`, `tests/NCode.Disposables.AotSmoke`, `build/Test-Aot.ps1`,
  `.github/workflows/ci.yml`
- [Prepare .NET libraries for trimming](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/prepare-libraries-for-trimming)
- [Create native AOT compatible libraries](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/libraries)
- [Native AOT deployment prerequisites](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/#prerequisites)
- NCodeGroup/Secrets issue [#103](https://github.com/NCodeGroup/Secrets/issues/103), whose approach this record follows
