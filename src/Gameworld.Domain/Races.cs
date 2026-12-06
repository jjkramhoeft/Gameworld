using System.Text.Json.Serialization;

namespace Gameworld.Domain;

/// <summary>
/// The id of a race: the 28 races of the Catalogue, in the order of the list
/// (society-generation.md Appendix A). Generated data points at a race by it.
/// </summary>
public enum RaceId
{
    Northmen,
    Midlanders,
    SaltroadFolk,
    Sunlanders,
    GrassRiders,
    Rainkeepers,
    CanalFolk,
    Elf,
    Dwarf,
    Halfling,
    Gnome,
    Orc,
    Hoarkin,
    Hearthbloods,
    Widegaze,
    Amberbloods,
    Brinefolk,
    Duskreaders,
    Noonfolk,
    Boughwalkers,
    Shoalfolk,
    Swiftborn,
    Flinchless,
    Lanternkin,
    Stillfaces,
    Twofold,
    Bitterbloods,
    Catfolk,
}

/// <summary>One control point of the height modifier of a race: the factor at a height.</summary>
/// <param name="HeightM">Height in metres above sea level.</param>
/// <param name="Factor">What the biome frequencies of the race are multiplied by at that height. 0
/// means the race does not live at that height; a negative number counts as 0.</param>
public sealed record HeightFactorPoint(
    double HeightM,
    double Factor);

/// <summary>
/// A race: a people that can live in the world. The races are a list in the Catalogue, so a
/// race is added, changed or switched off in <see cref="All"/> without touching the generation
/// code. The list is in Races.Defaults.cs.
/// </summary>
/// <param name="Id">The id the generated data knows the race by: a value of <see cref="RaceId"/>, once
/// in the list.</param>
/// <param name="Name">The name shown for the race.</param>
/// <param name="Enabled">Whether the race lives in the world. A race that is off gets no
/// population, and the races that are on share the land without it.</param>
/// <param name="BiomeFrequency">How frequent the race is in each biome, relative to the other
/// races. The potential population of a patch is shared between the races that are on in proportion
/// to these numbers, so only the proportions between the races within one biome matter. A biome
/// the race does not live in is left out or has the frequency 0, and a negative number counts as 0
/// (society §3.2).</param>
public sealed partial record Race(
    RaceId Id,
    string Name,
    bool Enabled,
    IReadOnlyDictionary<Biome, double> BiomeFrequency)
{
    /// <summary>
    /// Whether the race is a human people. The name of a region is drawn from the word lists of the
    /// human races when the lead race of its ruling faction is human, and from the lists of the
    /// other races when it is not. By default, the race is not human (society §2 and §4.10).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Human { get; init; }

    /// <summary>
    /// Which name model the names of the race are drawn from: Common (British given names and
    /// surnames), Exotic (elven) or Dark (dark elven). The surname of a house that rules a region
    /// comes from the model of its lead race, and the names of the persons of the race are meant
    /// to. By default, the race uses Common (society §2, §4.10 and §7).
    /// </summary>
    public NameStyle NameStyle { get; init; } = NameStyle.Common;

    /// <summary>
    /// How the height of the land changes the frequency of the race: control points from the mean
    /// height of a patch to a factor on its biome frequencies. The factor runs in a straight line
    /// between two points and is constant beyond the first and the last. Two points at the same
    /// height make a step: the first holds below that height, the second from that height and up.
    /// So [200 → 0, 200 → 1] is a race that only lives from 200 m and up, and [200 → 1, 200 → 0]
    /// one that only lives below 200 m. By default, the height does not matter to the race (society
    /// §3.2).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<HeightFactorPoint>? HeightModifier { get; init; }

    /// <summary>
    /// How much the race leans to each type of faction, 0 to 3: 3 for the kind of group it forms
    /// first, 0 for a kind it never forms. It weighs the race in the draws for the type and the
    /// lead race of a faction. By default, the race leans to every type alike (society §4.4).
    /// </summary>
    public PerFactionType<double> FactionLeaning { get; init; } = new(1, 1, 1, 1, 1, 1);

    /// <summary>
    /// The other races this race appreciates: peoples it trades with, lives well beside
    /// or looks up to. One-directional: the other race need not appreciate it back. A race does
    /// not list itself, and no race may also stand in HatedRaces. By default, the race
    /// appreciates no race in particular. No generation rule reads it yet; it is meant for the
    /// factions of a region (society §2).
    /// </summary>
    public IReadOnlyList<RaceId> AppreciatedRaces { get; init; } = [];

    /// <summary>
    /// The other races this race hates: peoples it fears, fights or holds a grudge
    /// against. One-directional: the other race need not hate it back. A race does not list
    /// itself, and no race may also stand in AppreciatedRaces. By default, the race hates no
    /// race in particular. No generation rule reads it yet; it is meant for the factions of a
    /// region (society §2).
    /// </summary>
    public IReadOnlyList<RaceId> HatedRaces { get; init; } = [];

    /// <summary>
    /// The ids of the favourite colours of the race, the dearest first: the colours of its dress,
    /// its banners and its goods. Every id must be a colour of the Colours list. The main and the
    /// secondary colour of a faction are drawn mostly from the favourite colours of its lead race,
    /// the first ones most often. So are the colours of the outfit of a person of the race, where
    /// the outfit leaves them to the person (society §9.7). By default, the race has no favourite
    /// colour and its factions and its persons draw from every colour alike (society §2 and §4.9).
    /// </summary>
    public IReadOnlyList<string> FavouriteColours { get; init; } = [];

    /// <summary>
    /// The ids of the skin colours a person of the race can have, the commonest first. Every id
    /// must be a skin colour of the SkinColours list. By default, the looks of a person of the race
    /// hold no skin colour. The colours of a person are drawn from it, the k-th of the list with
    /// the weight 1/k, and a child takes the colour of its father or its mother (society §9.2 and
    /// §9.7).
    /// </summary>
    public IReadOnlyList<string> SkinColours { get; init; } = [];

    /// <summary>
    /// The ids of the eye colours a person of the race can have, the commonest first. Every id must
    /// be an eye colour of the EyeColours list. By default, the looks of a person of the race hold no
    /// eye colour. The colours of a person are drawn from it, the k-th of the list with the weight
    /// 1/k, and a child takes the colour of its father or its mother (society §9.2 and §9.7).
    /// </summary>
    public IReadOnlyList<string> EyeColours { get; init; } = [];

    /// <summary>
    /// The ids of the hair colours a person of the race can have before the hair greys, the
    /// commonest first. Every id must be a hair colour of the HairColours list. By default, the looks
    /// of a person of the race hold no hair colour: a race without hair. The colours of a person
    /// are drawn from it, the k-th of the list with the weight 1/k, and a child takes the colour of
    /// its father or its mother (society §9.2 and §9.7).
    /// </summary>
    public IReadOnlyList<string> HairColours { get; init; } = [];

    /// <summary>
    /// What a person of the race looks like: build, skin, hair, eyes, dress and the marks that tell
    /// the race apart (society §2). A picture of it is drawn from this text, so an invented one
    /// needs it to look the same every time. No generation rule reads it. The text "**missing
    /// description**" marks one that is not written yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the race: where it comes from and what it tells about itself (society §2). No
    /// generation rule reads it. The text "**missing description**" marks one that is not written
    /// yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;

    /// <summary>The frequency of the race in a biome: 0 in a biome it does not live in.</summary>
    public double FrequencyIn(Biome biome) => BiomeFrequency.GetValueOrDefault(biome);

    /// <summary>The height modifier of a race that only lives from a height and up.</summary>
    public static IReadOnlyList<HeightFactorPoint> OnlyFrom(double heightM) => [new(heightM, 0), new(heightM, 1)];

    /// <summary>The height modifier of a race that only lives below a height.</summary>
    public static IReadOnlyList<HeightFactorPoint> OnlyBelow(double heightM) => [new(heightM, 1), new(heightM, 0)];
}
