// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.Disposables.AotSmoke;

/// <summary>
/// Checks of the synchronous disposables.
/// </summary>
internal static class SyncChecks
{
    public static (string Name, Action Run)[] All { get; } =
    [
        ("Action", ActionRunsOnce),
        ("Collection", CollectionDisposesInReverseOrder),
        ("Serial", SerialDisposesThePreviousResource),
        ("SingleAssignment", SingleAssignmentDisposesTheResource),
        ("Guard", GuardKeepsAReleasedResource),
        ("Cancellation", CancellationCancelsOnDispose),
        ("SharedReference", SharedReferenceReleasesWithTheLastLease),
        ("ValueDisposable", ValueDisposableRunsItsAction),
        ("SemaphoreLock", SemaphoreLockReleasesOnDispose),
    ];

    private static void ActionRunsOnce()
    {
        var count = 0;
        var disposable = Disposable.Create(() => count++);

        disposable.Dispose();
        disposable.Dispose();

        Check.Expect(count == 1, "the action runs on the first call only");
    }

    private static void CollectionDisposesInReverseOrder()
    {
        List<int> log = [];

        var first = Disposable.Create(() => log.Add(1));
        var second = Disposable.Create(() => log.Add(2));

        using (var collection = Disposable.Collection())
        {
            collection.Add(first);
            collection.Add(second);
        }

        Check.Expect(log is [2, 1], "the last item added is disposed first");
    }

    private static void SerialDisposesThePreviousResource()
    {
        List<string> log = [];
        var serial = Disposable.Serial();

        serial.Disposable = Disposable.Create(() => log.Add("first"));
        serial.Disposable = Disposable.Create(() => log.Add("second"));
        serial.Dispose();

        Check.Expect(log is ["first", "second"], "an assignment disposes the previous resource");
    }

    private static void SingleAssignmentDisposesTheResource()
    {
        var count = 0;
        var assignment = Disposable.SingleAssignment();

        assignment.Disposable = Disposable.Create(() => count++);
        assignment.Dispose();

        Check.Expect(count == 1 && assignment.IsDisposed, "dispose disposes the assigned resource");
    }

    private static void GuardKeepsAReleasedResource()
    {
        var count = 0;
        var resource = Disposable.Create(() => count++);
        var guard = Disposable.Guard(resource);

        var released = guard.Release();
        guard.Dispose();

        Check.Expect(
            count == 0 && guard.IsReleased,
            "a released resource is not disposed with the guard"
        );

        released.Dispose();

        Check.Expect(count == 1, "the new owner disposes the released resource");
    }

    private static void CancellationCancelsOnDispose()
    {
        var cancellation = Disposable.Cancellation();
        var token = cancellation.Token;

        cancellation.Dispose();

        Check.Expect(token.IsCancellationRequested, "dispose cancels the token");
    }

    private static void SharedReferenceReleasesWithTheLastLease()
    {
        var released = 0;
        var first = Disposable.Shared("value", _ => released++);
        var second = first.AddReference();

        first.Dispose();

        Check.Expect(
            released == 0 && second.Value == "value",
            "a lease remains, so the value stays"
        );

        second.Dispose();

        Check.Expect(released == 1, "the last lease releases the value");
    }

    private static void ValueDisposableRunsItsAction()
    {
        int[] state = [0];

        using (Disposable.CreateValue(static counter => counter[0]++, state))
        {
            Check.Expect(state[0] == 0, "the action waits for dispose");
        }

        Check.Expect(state[0] == 1, "the struct runs its action on dispose");
    }

    private static void SemaphoreLockReleasesOnDispose()
    {
        using var semaphore = new SemaphoreSlim(1);

        using (semaphore.Lock())
        {
            Check.Expect(semaphore.CurrentCount == 0, "the lock holds the semaphore");
        }

        Check.Expect(semaphore.CurrentCount == 1, "dispose releases the semaphore");
    }
}
