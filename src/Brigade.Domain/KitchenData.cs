namespace Brigade.Domain;

/// <summary>The stored kitchen data is inconsistent (dangling reference, cycle, bad price).</summary>
public class KitchenDataException(string message) : Exception(message);

public static class KitchenData
{
    public static T Require<T>(IReadOnlyDictionary<string, T> items, string id, string kind, string usedBy) =>
        items.TryGetValue(id, out var item)
            ? item
            : throw new KitchenDataException($"'{usedBy}' references unknown {kind} '{id}'.");
}
