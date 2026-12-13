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

        using (var collection = Disposable.Collection())
        {
            collection.Add(Disposable.Create(() => log.Add(1)));
            collection.Add(Disposable.Create(() => log.Add(2)));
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
        var guard = Disposable.Guard(Disposable.Create(() => count++));

        var released = guard.Release();
        guard.Dispose();

        Check.Expect(
            count == 0 && guard.IsReleased,
            "a released resource is not disposed with the guard"
        );

        released.Dispose();

        Check.Expect(count == 1, "the new owner disposes the released resource");
    }
}
