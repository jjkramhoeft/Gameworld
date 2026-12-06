namespace Gameworld.Domain;

/// <summary>
/// Integer indices of a grid square. Every grid square of a level holds exactly one Voronoi site,
/// so a grid coordinate is the deterministic identity of a cell.
/// </summary>
public readonly record struct GridCoord(int I, int J) : IComparable<GridCoord>
{
    /// <summary>
    /// Packs (i, j) into one number: (i + 2^21)·2^22 + (j + 2^21). Keys order cells by i first,
    /// then j. Several generation steps break ties "by key".
    /// </summary>
    public long Key => ((long)I + (1L << 21)) * (1L << 22) + ((long)J + (1L << 21));

    public static GridCoord FromKey(long key) =>
        new((int)(key / (1L << 22) - (1L << 21)), (int)(key % (1L << 22) - (1L << 21)));

    public int CompareTo(GridCoord other) => Key.CompareTo(other.Key);

    public GridCoord Offset(int di, int dj) => new(I + di, J + dj);

    public override string ToString() => $"({I}, {J})";
}

/// <summary>Region = coordinate in the region grid.</summary>
public readonly record struct RegionId(GridCoord Coord)
{
    public RegionId(int i, int j) : this(new GridCoord(i, j)) { }
    public override string ToString() => $"R{Coord}";
}

/// <summary>Zone cell = coordinate in the zone grid.</summary>
public readonly record struct ZoneCellId(GridCoord Coord)
{
    public ZoneCellId(int i, int j) : this(new GridCoord(i, j)) { }
    public override string ToString() => $"Z{Coord}";
}

/// <summary>Patch cell = coordinate in the patch grid.</summary>
public readonly record struct PatchCellId(GridCoord Coord)
{
    public PatchCellId(int i, int j) : this(new GridCoord(i, j)) { }
    public override string ToString() => $"P{Coord}";
}

/// <summary>
/// A Zone is one or more zone cells that have merged. It has the identity of its root cell -
/// the cell the others have merged into.
/// </summary>
public readonly record struct ZoneId(ZoneCellId Root)
{
    public ZoneId(int i, int j) : this(new ZoneCellId(i, j)) { }
    public GridCoord Coord => Root.Coord;
    public override string ToString() => $"Zone{Root.Coord}";
}

/// <summary>
/// A Patch is one or more patch cells that have merged. It has the identity of its root cell,
/// and it belongs to the zone of that cell.
/// </summary>
public readonly record struct PatchId(PatchCellId Root)
{
    public PatchId(int i, int j) : this(new PatchCellId(i, j)) { }
    public GridCoord Coord => Root.Coord;
    public override string ToString() => $"Patch{Root.Coord}";
}

/// <summary>
/// The four kinds of entities with a generation state of their own. Each kind has an identity
/// type of its own: <see cref="SettlementId"/>, <see cref="FactionId"/>,
/// <see cref="HouseholdId"/> and <see cref="PersonId"/>.
/// </summary>
public enum EntityKind
{
    /// <summary>A city or a town.</summary>
    Settlement,
    Faction,
    Household,
    Person,
}

// A settlement, a faction, a household and a person = parent + slot index. The identity is
// deterministic, so a Stub is addressable before it is Realised, and played data and authored
// data can point at it. Each kind has a type of its own, so that the ruling faction, a city
// and a household of one region never share an identity. An identity says where the entity
// was generated, not where it is now: it never changes.

/// <summary>A faction = its region + its slot: 0 the ruling faction, 1 the opposition, 2 and up the lesser factions.</summary>
public readonly record struct FactionId(RegionId Region, int Slot)
{
    public override string ToString() => $"{Region}/F{Slot}";
}

/// <summary>A settlement (a city or a town) = its region + its slot: the index of its Prospect among the Prospects of the region.</summary>
public readonly record struct SettlementId(RegionId Region, int Slot)
{
    public override string ToString() => $"{Region}/S{Slot}";
}

/// <summary>A household = its region + its slot: the index among the households of the region.</summary>
public readonly record struct HouseholdId(RegionId Region, int Slot)
{
    public override string ToString() => $"{Region}/H{Slot}";
}

/// <summary>A person = its household + its slot in it: 0 the head, then the family, then the servants.</summary>
public readonly record struct PersonId(HouseholdId Household, int Slot)
{
    public PersonId(RegionId region, int household, int slot) : this(new HouseholdId(region, household), slot) { }

    /// <summary>The region of the household of the person.</summary>
    public RegionId Region => Household.Region;

    public override string ToString() => $"{Household}/P{Slot}";
}
