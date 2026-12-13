// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.Disposables.AotSmoke;

/// <summary>
/// Fails a smoke check.
/// </summary>
internal static class Check
{
    /// <summary>
    /// Throws when <paramref name="condition"/> is <see langword="false"/>.
    /// </summary>
    public static void Expect(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
