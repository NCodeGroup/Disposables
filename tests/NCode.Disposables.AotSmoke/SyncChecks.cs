// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.Disposables.AotSmoke;

/// <summary>
/// Checks of the synchronous disposables.
/// </summary>
internal static class SyncChecks
{
    public static (string Name, Action Run)[] All { get; } = [("Action", ActionRunsOnce)];

    private static void ActionRunsOnce()
    {
        var count = 0;
        var disposable = Disposable.Create(() => count++);

        disposable.Dispose();
        disposable.Dispose();

        Check.Expect(count == 1, "the action runs on the first call only");
    }
}
