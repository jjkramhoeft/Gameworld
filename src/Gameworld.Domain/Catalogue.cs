using System.Text.Json;

namespace Gameworld.Domain;

/// <summary>
/// The Catalogue: the lists of what the world is made of. It holds the bedrock types, the
/// races, the vocations, the tools, the colours, the portrait components, the flora and the
/// fauna, and the texts of the resources, the biomes and the fixed sets. It is defined in
/// code: each list is the <c>All</c> of its type, and nothing loads a list from a file. The
/// generation reads the lists from here and the numbers from the <see cref="ParameterSet"/>.
/// Section numbers refer to docs/map-generation.md, and those marked "society" to
/// docs/society-generation.md.
/// </summary>
/// <remarks>
/// A catalogue is a value, so that a test can run a rule on a list of its own:
/// <c>Catalogue.Default with { Races = [...] }</c>. The game has one, <see cref="Default"/>.
/// </remarks>
public sealed record Catalogue
{
    /// <summary>
    /// The bedrock types and their relative weight under each elevation type. The bedrock of a
    /// zone is drawn by these weights (§14.1).
    /// </summary>
    public IReadOnlyList<BedrockType> Bedrocks { get; init; } = BedrockType.All;

    /// <summary>
    /// The races: the peoples that can live in the world. The potential population of a region
    /// is shared between the races that are on, by their frequency in the biome of each patch
    /// and their height modifier at its height (society §2 and §3.2).
    /// </summary>
    public IReadOnlyList<Race> Races { get; init; } = Race.All;

    /// <summary>
    /// The vocations: the work a person does, in nine sectors. The persons of the cities and
    /// towns get one (society §7); the vocations of the countryside are not drawn yet
    /// (society §8).
    /// </summary>
    public IReadOnlyList<Vocation> Vocations { get; init; } = Vocation.All;

    /// <summary>
    /// The tools: the things the vocations work with. A tool lists the vocations that work with
    /// it by id, and its emblem weight says how well it serves as the emblem of a coat of arms.
    /// Tools are not drawn yet (society §8.1).
    /// </summary>
    public IReadOnlyList<Tool> Tools { get; init; } = Tool.All;

    /// <summary>
    /// The colours: the named colours of cloth, paint and banners. A race lists its favourite
    /// colours by id, a faction gets a main and a secondary colour from the list, and so does
    /// the outfit of a person (society §4.9, §9.1 and §9.7).
    /// </summary>
    public IReadOnlyList<Colour> Colours { get; init; } = Colour.All;

    /// <summary>
    /// The skin colours: the tones of skin a person can have. A race lists the skin colours of
    /// its persons by id (society §9.2 and §9.7).
    /// </summary>
    public IReadOnlyList<SkinColour> SkinColours { get; init; } = SkinColour.All;

    /// <summary>
    /// The eye colours: the colours of the eyes a person can have, with the pupil where it is
    /// the mark of a race. A race lists the eye colours of its persons by id (society §9.2 and
    /// §9.7).
    /// </summary>
    public IReadOnlyList<EyeColour> EyeColours { get; init; } = EyeColour.All;

    /// <summary>
    /// The hair colours: the colours of the hair a person can have, and the colour each turns
    /// into as the person greys. A race lists the hair colours of its persons by id
    /// (society §9.2 and §9.7).
    /// </summary>
    public IReadOnlyList<HairColour> HairColours { get; init; } = HairColour.All;

    /// <summary>
    /// The hairstyles: how a person wears the hair, and who wears each: the sex, the races, the
    /// wealth, the vocations, the ages and whether married (society §9.3 and §9.7).
    /// </summary>
    public IReadOnlyList<Hairstyle> Hairstyles { get; init; } = Hairstyle.All;

    /// <summary>
    /// The outfits: what a person wears, and who wears each. The outfit of a person has a main
    /// and an accent colour of <see cref="Colours"/>, which an outfit can decide (society §9.4
    /// and §9.7).
    /// </summary>
    public IReadOnlyList<Outfit> Outfits { get; init; } = Outfit.All;

    /// <summary>
    /// The accessories: the jewellery a person wears on the body or in the hair, of eight
    /// kinds, and who wears each. A person can have none, one or several (society §9.5 and
    /// §9.7).
    /// </summary>
    public IReadOnlyList<Accessory> Accessories { get; init; } = Accessory.All;

    /// <summary>
    /// The flora: the plants that can grow in the world. Every patch gets a few of the kinds
    /// that fit its biome (§13.4).
    /// </summary>
    public IReadOnlyList<FloraKind> Flora { get; init; } = FloraKind.All;

    /// <summary>
    /// The fauna: the creatures that can live in the world. Every patch gets a few of the kinds
    /// that fit its biome (§13.4).
    /// </summary>
    public IReadOnlyList<FaunaKind> Fauna { get; init; } = FaunaKind.All;

    /// <summary>
    /// The name, the description and the lore of each of the 27 generated resources and of
    /// their variants (§14 and Appendix G.3). The list only holds texts: which resource and
    /// which variant a patch gets is decided by the resource rules.
    /// </summary>
    public IReadOnlyList<ResourceText> Resources { get; init; } = ResourceText.All;

    /// <summary>
    /// The name, the description and the lore of each biome (§13). The list only holds texts:
    /// which biome a patch gets is decided by the biome rules.
    /// </summary>
    public IReadOnlyList<KindText<Biome>> Biomes { get; init; } = KindTexts.Biomes;

    /// <summary>
    /// The name, the description and the lore of Ocean, Flat Land, Lowland, Hills and
    /// Mountains (§5.1). No generation rule reads it.
    /// </summary>
    public IReadOnlyList<KindText<ElevationType>> ElevationTypes { get; init; } = KindTexts.ElevationTypes;

    /// <summary>
    /// The name, the description and the lore of each of the six types of faction
    /// (society §4.1). No generation rule reads it.
    /// </summary>
    public IReadOnlyList<KindText<FactionType>> FactionTypes { get; init; } = KindTexts.FactionTypes;

    /// <summary>
    /// The name, the description and the lore of each form of faction, such as the crown, the
    /// guild and the free city (society §4.2). No generation rule reads it.
    /// </summary>
    public IReadOnlyList<KindText<FactionForm>> FactionForms { get; init; } = KindTexts.FactionForms;

    /// <summary>
    /// The name, the description and the lore of the city and of the town (society §5.2). No
    /// generation rule reads it.
    /// </summary>
    public IReadOnlyList<KindText<SettlementKind>> SettlementKinds { get; init; } = KindTexts.SettlementKinds;

    /// <summary>
    /// The name, the description and the lore of the countryside, the town, the city and the
    /// capital (society §8). No generation rule reads it.
    /// </summary>
    public IReadOnlyList<KindText<SettlementTier>> SettlementTiers { get; init; } = KindTexts.SettlementTiers;

    /// <summary>The catalogue of the game: every list as its type defines it.</summary>
    public static Catalogue Default { get; } = new();

    /// <summary>
    /// The catalogue as json, for a client that shows the names and the texts. There is no way
    /// back: a catalogue is not read from json.
    /// </summary>
    public string ToJson() => JsonSerializer.Serialize(this, ParameterSet.JsonOptions);
}
