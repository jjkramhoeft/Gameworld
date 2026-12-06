using System.Text.Json.Serialization;

namespace Gameworld.Domain;

/// <summary>The types of flora.</summary>
public enum FloraType
{
    /// <summary>Woody plants of tree height, palms included.</summary>
    Tree,
    /// <summary>Woody or succulent plants below tree height.</summary>
    Shrub,
    /// <summary>Plants known for the bloom.</summary>
    Flower,
    /// <summary>Soft plants gathered or grown for medicine, poison, dye, fibre or fodder.</summary>
    Herb,
    /// <summary>Plants known for an edible fruit, nut or berry.</summary>
    Fruit,
    /// <summary>Grasses, sedges, reeds and bamboo.</summary>
    Grass,
    /// <summary>Climbers and trailers.</summary>
    Vine,
    /// <summary>Mushrooms and the fungi of grain and wood.</summary>
    Fungus,
    /// <summary>Mosses, lichens, ferns and algae.</summary>
    Moss,
    /// <summary>Plants of fresh water and of the sea.</summary>
    Aquatic,
    /// <summary>Plants and fungi with a supernatural property. The counterpart of a monster.</summary>
    Arcane,
}

/// <summary>The types of fauna.</summary>
public enum FaunaType
{
    /// <summary>Small animals: harmless, a nuisance, or useful in a small way.</summary>
    Critter,
    /// <summary>Ordinary wildlife and livestock, fish included.</summary>
    Animal,
    /// <summary>Large or dangerous natural creatures.</summary>
    Beast,
    /// <summary>Supernatural or legendary creatures.</summary>
    Monster,
}

/// <summary>
/// A kind of flora: a plant that can grow in the world. The flora are a list in the Catalogue,
/// so a kind is added, changed or taken out without touching the generation code.
/// </summary>
/// <param name="Id">The id the generated data knows the kind by. Unique in the list; keep it when
/// the name changes.</param>
/// <param name="Name">The name shown for the kind.</param>
/// <param name="Type">The type of the kind: Tree, Shrub, Flower, Herb, Fruit, Grass, Vine, Fungus,
/// Moss, Aquatic or Arcane.</param>
/// <param name="Biomes">The biomes the kind grows in. A land patch can only get a kind that lists
/// its biome (§13.4).</param>
public sealed partial record FloraKind(
    string Id,
    string Name,
    FloraType Type,
    IReadOnlyList<Biome> Biomes)
{
    /// <summary>
    /// Whether the kind grows in the sea: an ocean patch can only get a kind that is of the sea
    /// (§13.4).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Sea { get; init; }

    /// <summary>
    /// How frequent the kind is, relative to the other kinds that fit a patch. A kind with twice
    /// the frequency is drawn about twice as often. 0 or below means never (§13.4).
    /// </summary>
    public double Frequency { get; init; } = 1;

    /// <summary>
    /// The Supernatural (0 to 100) a patch needs for the kind to grow there. 0 means anywhere. The
    /// arcane plants of the defaults need 60, 75 or 90 (§13.4).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public double MinSupernatural { get; init; }

    /// <summary>
    /// The type of flora the kind stands in for. A patch that gets the kind gets no kind of that
    /// type: the giant mushrooms of the defaults stand in for the trees. By default the kind
    /// stands in for nothing (§13.4).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FloraType? StandsInFor { get; init; }

    /// <summary>
    /// What the kind is: its form, its size, where it grows and what it is used for (§13.4). A
    /// picture of it is drawn from this text, so an invented one needs it to look the same every
    /// time. No generation rule reads it. The text "**missing description**" marks one that is not
    /// written yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the kind: what the peoples of the world make of it and tell about it (§13.4). No
    /// generation rule reads it. The text "**missing description**" marks one that is not written
    /// yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;

    /// <summary>A kind of the default list. An arcane plant is rare beside the ordinary plants.</summary>
    private static FloraKind Make(string id, string name, FloraType type, Biome[] habitat, double minSupernatural = 0, FloraType? standsInFor = null, bool sea = false) =>
        new(id, name, type, habitat)
        {
            Sea = sea,
            Frequency = type == FloraType.Arcane ? 0.25 : 1,
            MinSupernatural = minSupernatural,
            StandsInFor = standsInFor,
            Description = DefaultTexts.Of(DefaultTexts.Flora, id).Description,
            Lore = DefaultTexts.Of(DefaultTexts.Flora, id).Lore,
        };
}

/// <summary>
/// A kind of fauna: a creature that can live in the world. The fauna are a list in the
/// Catalogue, like the flora.
/// </summary>
/// <param name="Id">The id the generated data knows the kind by. Unique in the list; keep it when
/// the name changes.</param>
/// <param name="Name">The name shown for the kind.</param>
/// <param name="Type">The type of the kind: Critter (small), Animal (ordinary wildlife and
/// livestock), Beast (large or dangerous) or Monster (supernatural or legendary).</param>
/// <param name="Biomes">The biomes the kind lives in. A land patch can only get a kind that lists
/// its biome (§13.4).</param>
public sealed partial record FaunaKind(
    string Id,
    string Name,
    FaunaType Type,
    IReadOnlyList<Biome> Biomes)
{
    /// <summary>
    /// Whether the kind lives in the sea: an ocean patch can only get a kind that is of the sea
    /// (§13.4).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Sea { get; init; }

    /// <summary>
    /// How frequent the kind is, relative to the other kinds that fit a patch. A kind with twice
    /// the frequency is drawn about twice as often. 0 or below means never (§13.4).
    /// </summary>
    public double Frequency { get; init; } = 1;

    /// <summary>
    /// The Supernatural (0 to 100) a patch needs for the kind to live there. 0 means anywhere. The
    /// monsters of the defaults need 60, 75 or 90 (§13.4).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public double MinSupernatural { get; init; }

    /// <summary>
    /// What the kind is: its form, its size, where it lives and how it behaves (§13.4). A picture
    /// of it is drawn from this text, so an invented one needs it to look the same every time. No
    /// generation rule reads it. The text "**missing description**" marks one that is not written
    /// yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the kind: what the peoples of the world make of it and tell about it (§13.4). No
    /// generation rule reads it. The text "**missing description**" marks one that is not written
    /// yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;

    /// <summary>A kind of the default list. A beast is less frequent than the smaller animals, and a monster is rare.</summary>
    private static FaunaKind Make(string id, string name, FaunaType type, Biome[] habitat, double minSupernatural = 0, bool sea = false) =>
        new(id, name, type, habitat)
        {
            Sea = sea,
            Frequency = type switch
            {
                FaunaType.Beast => 0.5,
                FaunaType.Monster => 0.25,
                _ => 1,
            },
            MinSupernatural = minSupernatural,
            Description = DefaultTexts.Of(DefaultTexts.Fauna, id).Description,
            Lore = DefaultTexts.Of(DefaultTexts.Fauna, id).Lore,
        };
}

/// <summary>
/// The biome codes of docs/society-generation.md Appendix A: short names for the biomes, for the
/// rows of the default lists.
/// </summary>
internal static class BiomeCodes
{
    internal const Biome
        Ice = Biome.IceAndSnow,
        Tun = Biome.Tundra,
        CSt = Biome.ColdSteppe,
        Bor = Biome.BorealForest,
        CDs = Biome.ColdDesert,
        TGr = Biome.TemperateGrassland,
        WSh = Biome.WoodlandAndShrubland,
        TMx = Biome.TemperateMixedForest,
        TBl = Biome.TemperateBroadleafForest,
        TRn = Biome.TemperateRainForest,
        HDs = Biome.HotDesert,
        Thn = Biome.ThornScrub,
        Sav = Biome.Savanna,
        TDf = Biome.TropicalDryForest,
        TRf = Biome.TropicalRainForest,
        Mgv = Biome.Mangrove,
        Vol = Biome.Volcano;
}
