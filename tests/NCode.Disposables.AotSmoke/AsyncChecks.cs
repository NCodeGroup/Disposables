// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.Disposables.AotSmoke;

/// <summary>
/// Checks of the asynchronous disposables.
/// </summary>
internal static class AsyncChecks
{
    public static (string Name, Func<ValueTask> Run)[] All { get; } =
    [("AsyncAction", AsyncActionRunsOnce)];

    private static async ValueTask AsyncActionRunsOnce()
    {
        var count = 0;
        var disposable = AsyncDisposable.Create(() => count++);

        await disposable.DisposeAsync();
        await disposable.DisposeAsync();

        Check.Expect(count == 1, "the action runs on the first call only");
    }
}
