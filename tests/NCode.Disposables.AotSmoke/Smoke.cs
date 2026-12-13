// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.Disposables.AotSmoke;

/// <summary>
/// Runs every check and reports each result on the console.
/// </summary>
internal static class Smoke
{
    /// <summary>
    /// Returns the process exit code: 0 when every check passes, 1 when any fails.
    /// </summary>
    public static async ValueTask<int> RunAsync()
    {
        var failures = 0;

        foreach (var (name, run) in SyncChecks.All)
        {
            failures += await ReportAsync(name, () =>
            {
                run();
                return ValueTask.CompletedTask;
            });
        }

        foreach (var (name, run) in AsyncChecks.All)
        {
            failures += await ReportAsync(name, run);
        }

        Console.WriteLine(failures == 0 ? "AOT smoke: PASSED" : $"AOT smoke: FAILED ({failures})");
        return failures == 0 ? 0 : 1;
    }

    private static async ValueTask<int> ReportAsync(string name, Func<ValueTask> run)
    {
        try
        {
            await run();
            Console.WriteLine($"PASS {name}");
            return 0;
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"FAIL {name}: {exception.Message}");
            return 1;
        }
    }
}
