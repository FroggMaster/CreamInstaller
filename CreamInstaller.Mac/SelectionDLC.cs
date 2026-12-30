using System;
using System.Collections.Concurrent;
using System.Linq;

namespace CreamInstaller;

public enum DLCType
{
    None = 0,
    Steam,
    SteamHidden,
    Epic,
    EpicEntitlement
}

internal sealed class SelectionDLC : IEquatable<SelectionDLC>
{
    internal static readonly ConcurrentDictionary<SelectionDLC, byte> All = new();

    internal readonly string Id;
    private string _name;
    internal string Name
    {
        get => _name;
        set
        {
            _name = value;
            DlcChanged?.Invoke();
        }
    }
    internal event Action DlcChanged;
    private bool enabled;
    internal readonly DLCType Type;
    internal readonly string GameId;
    internal string Icon;
    internal string Product;
    internal string Publisher;
    internal bool IsNew;
    private Selection selection;

    private SelectionDLC(DLCType type, string gameId, string id, string name)
    {
        Type = type;
        GameId = gameId;
        Id = id;
        _name = name;
        _ = All.TryAdd(this, 0);
    }

    internal bool Enabled
    {
        get => enabled;
        set
        {
            if (enabled == value) return;
            enabled = value;
            DlcChanged?.Invoke();
        }
    }

    internal void NotifyChanged() => DlcChanged?.Invoke();

    internal Selection Selection
    {
        get => selection;
        set
        {
            if (ReferenceEquals(selection, value))
                return;
            // Remove from previous selection's per-game dictionary
            if (selection is not null)
                _ = selection.DLCById.TryRemove(Id, out _);
            selection = value;
            if (value is null)
            {
                _ = All.TryRemove(this, out _);
            }
            else
            {
                _ = All.TryAdd(this, default);
                _ = value.DLCById.TryAdd(Id, this);
                Enabled = Name != "Unknown" && value.Enabled;
            }
            DlcChanged?.Invoke();
        }
    }

    public bool Equals(SelectionDLC other)
        => other is not null && (ReferenceEquals(this, other) ||
                                 Type == other.Type && GameId == other.GameId && Id == other.Id);

    internal static SelectionDLC GetOrCreate(DLCType type, string gameId, string id, string name)
    {
        // Search per-selection dictionaries first (authoritative, deduplicated by ID)
        foreach (Selection s in Selection.All.Keys)
            if (s.DLCById.TryGetValue(id, out SelectionDLC existing)
                && existing.GameId == gameId
                && (existing.Type == type
                    || (type is DLCType.Steam or DLCType.SteamHidden
                        && existing.Type is DLCType.Steam or DLCType.SteamHidden)))
                return existing;
        // Fall back to the global pool for unassociated DLCs
        return FromId(type, gameId, id) ?? new SelectionDLC(type, gameId, id, name);
    }

    internal static SelectionDLC FromId(DLCType type, string gameId, string dlcId)
        => All.Keys.FirstOrDefault(dlc => dlc.Type == type && dlc.GameId == gameId && dlc.Id == dlcId);

    public override bool Equals(object obj) => ReferenceEquals(this, obj) || obj is SelectionDLC other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((int)Type, GameId, Id);
}