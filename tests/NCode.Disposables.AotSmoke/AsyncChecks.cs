// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.Disposables.AotSmoke;

/// <summary>
/// Checks of the asynchronous disposables.
/// </summary>
internal static class AsyncChecks
{
    public static (string Name, Func<ValueTask> Run)[] All { get; } =
    [
        ("AsyncAction", AsyncActionRunsOnce),
        ("AsyncCollection", AsyncCollectionDisposesInReverseOrder),
        ("AsyncSharedReference", AsyncSharedReferenceReleasesWithTheLastLease),
        ("SemaphoreLockAsync", SemaphoreLockAsyncReleasesOnDispose),
    ];

    private static async ValueTask AsyncActionRunsOnce()
    {
        var count = 0;
        var disposable = AsyncDisposable.Create(() => count++);

        await disposable.DisposeAsync();
        await disposable.DisposeAsync();

        Check.Expect(count == 1, "the action runs on the first call only");
    }

    private static async ValueTask AsyncCollectionDisposesInReverseOrder()
    {
        List<int> log = [];

        var first = AsyncDisposable.Create(() => log.Add(1));
        var second = AsyncDisposable.Create(() => log.Add(2));

        await using (var collection = AsyncDisposable.Collection())
        {
            collection.Add(first);
            collection.Add(second);
        }

        Check.Expect(log is [2, 1], "the last item added is disposed first");
    }

    private static async ValueTask AsyncSharedReferenceReleasesWithTheLastLease()
    {
        var released = 0;
        var first = AsyncDisposable.Shared("value", _ =>
        {
            released++;
            return ValueTask.CompletedTask;
        });
        var second = first.AddReference();

        await first.DisposeAsync();

        Check.Expect(
            released == 0 && second.Value == "value",
            "a lease remains, so the value stays"
        );

        await second.DisposeAsync();

        Check.Expect(released == 1, "the last lease releases the value");
    }

    private static async ValueTask SemaphoreLockAsyncReleasesOnDispose()
    {
        using var semaphore = new SemaphoreSlim(1);

        using (await semaphore.LockAsync())
        {
            Check.Expect(semaphore.CurrentCount == 0, "the lock holds the semaphore");
        }

        Check.Expect(semaphore.CurrentCount == 1, "dispose releases the semaphore");
    }
}
