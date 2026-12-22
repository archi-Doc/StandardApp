// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System.Buffers;
using System.Collections.Generic;

namespace Arc.Internal;

/// <summary>
/// Tracks localized UI properties without retaining their controls.
/// </summary>
internal static class LocalizationTargets
{
    private static readonly List<Entry> Entries = new();
    private static int lastCollectionCount;

    internal static void Register(object target, object? property, string? key)
    {
        lock (Entries)
        {
            Entries.Add(new(new(target), property, key));
            if (Entries.Count % 16 == 0 && GC.CollectionCount(0) != lastCollectionCount)
            {
                Clean();
            }
        }
    }

    internal static void Refresh(Action<object, object?, string?> update)
    {
        // Callbacks can register more targets or dispatch to another UI thread.
        Entry[] snapshot;
        int count;
        lock (Entries)
        {
            Clean();
            count = Entries.Count;
            if (count == 0)
            {
                return;
            }

            snapshot = ArrayPool<Entry>.Shared.Rent(count);
            Entries.CopyTo(snapshot);
        }

        try
        {
            foreach (ref readonly var entry in snapshot.AsSpan(0, count))
            {
                if (entry.Target.TryGetTarget(out var target))
                {
                    update(target, entry.Property, entry.Key);
                }
            }
        }
        finally
        {
            ArrayPool<Entry>.Shared.Return(snapshot, clearArray: true);
        }
    }

    private static void Clean()
    {
        lastCollectionCount = GC.CollectionCount(0);
        Entries.RemoveAll(static entry => !entry.Target.TryGetTarget(out _));
    }

    private readonly record struct Entry(WeakReference<object> Target, object? Property, string? Key);
}
