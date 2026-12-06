using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Gameworld.Domain;

/// <summary>
/// The id of a vocation: the 51 vocations of the Catalogue, in the order of the list
/// (society-generation.md section 8). Generated data points at a vocation by it.
/// </summary>
public enum VocationId
{
    Farmer,
    Gardener,
    Herder,
    Fisher,
    Hunter,
    Forester,
    Miner,
    Quarryman,
    Salter,
    Miller,
    Baker,
    Brewer,
    Butcher,
    CharcoalBurner,
    Smelter,
    Tanner,
    Weaver,
    Smith,
    Carpenter,
    Shipwright,
    Mason,
    Potter,
    Glassmaker,
    Leatherworker,
    Tailor,
    Jeweller,
    Artist,
    Artificer,
    Merchant,
    Shopkeeper,
    Carter,
    Sailor,
    Innkeeper,
    Healer,
    Servant,
    Entertainer,
    Courtesan,
    Noble,
    Official,
    Soldier,
    Guard,
    Priest,
    Scribe,
    Scholar,
    Mage,
    Alchemist,
    Seer,
    Labourer,
    Beggar,
    Thief,
    Bandit,
}

/// <summary>The nine sectors the vocations are grouped in.</summary>
public enum VocationSector
{
    LandAndWater,
    Processing,
    Craft,
    TradeAndTransport,
    Service,
    GovernanceAndWar,
    FaithAndLearning,
    Supernatural,
    Margins,
}

/// <summary>
/// The tiers of a place, lowest first. A tier follows from what the place is, not from its
/// head count.
/// </summary>
public enum SettlementTier
{
    Countryside,
    Town,
    City,
    Capital,
}

/// <summary>
/// A vocation: the work a person does. The vocations are a list in the Catalogue, like the
/// races. A person of a city or a town gets its vocation in the Peopled stage
/// (society-generation.md section 7); how the vocations of a place follow from its land is not
/// specified yet (section 8).
/// </summary>
/// <param name="Id">The id the generated data knows the vocation by: a value of
/// <see cref="VocationId"/>, once in the list.</param>
/// <param name="Name">The name shown for the vocation.</param>
/// <param name="Enabled">Whether the vocation exists in the world.</param>
/// <param name="Sector">The sector of the vocation: one of nine (society §8).</param>
/// <param name="LowestTier">The lowest tier of place in which the vocation is found: Countryside,
/// Town, City or Capital (society §8).</param>
public sealed partial record Vocation(
    VocationId Id,
    string Name,
    bool Enabled,
    VocationSector Sector,
    SettlementTier LowestTier)
{
    /// <summary>
    /// The starting share of the labour force of a whole region that holds the vocation, in per
    /// cent. The shares of the defaults sum to 100. They are starting values, not tuned (society
    /// §8).
    /// </summary>
    [Range(0, 100)]
    public double SharePercent { get; init; }

    /// <summary>
    /// The social standing of the vocation, as a range on a scale of six: 1 outcast, 2 poor, 3
    /// common, 4 middling, 5 wealthy, 6 ruling. The head of a household gets a vocation whose
    /// standing fits the wealth of the household: Destitute 1, Poor 2, Common 3, Comfortable 4,
    /// Rich 5 and 6 (society §7 and §8).
    /// </summary>
    public IntRange Standing { get; init; } = new(3, 3);

    /// <summary>
    /// Whether the vocation is only found in a place on water: the shipwright and the sailor
    /// (society §8).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool OnWater { get; init; }

    /// <summary>
    /// The variants of the vocation: the smaller trades it covers, such as the shepherd of the
    /// herder and the armourer of the smith, each with a name, a description and a lore (society
    /// §8).
    /// </summary>
    public IReadOnlyList<VocationVariant> Variants { get; init; } = [];

    /// <summary>
    /// What the vocation is: the work a person of it does (society §8). A picture of it is drawn
    /// from this text, so an invented one needs it to look the same every time. No generation rule
    /// reads it. The text "**missing description**" marks one that is not written yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the vocation: its standing, its customs and its quarrels (society §8). No
    /// generation rule reads it. The text "**missing description**" marks one that is not written
    /// yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;

    private static Vocation Make(
        VocationId id, string name, VocationSector sector, SettlementTier lowestTier, double sharePercent,
        int lowestStanding, int highestStanding, bool onWater, string[] variants)
    {
        var (description, lore) = DefaultTexts.Of(DefaultTexts.Vocations, id);
        return new(id, name, true, sector, lowestTier)
        {
            SharePercent = sharePercent,
            Standing = new IntRange(lowestStanding, highestStanding),
            OnWater = onWater,
            Variants = variants.Select(v =>
            {
                var text = DefaultTexts.Of(DefaultTexts.VocationVariants, (id, v));
                return new VocationVariant(v) { Description = text.Description, Lore = text.Lore };
            }).ToArray(),
            Description = description,
            Lore = lore,
        };
    }
}

/// <summary>A variant of a vocation: a smaller trade it covers.</summary>
/// <param name="Name">The name of the variant, such as shepherd. Unique among the variants of its
/// vocation.</param>
public sealed record VocationVariant(
    string Name)
{
    /// <summary>
    /// What the variant is: the work a person of it does, and what tells that person apart from the
    /// others of the vocation. A picture of it is drawn from this text. No generation rule reads
    /// it. The text "**missing description**" marks one that is not written yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the variant: its standing, its customs and its quarrels. No generation rule
    /// reads it. The text "**missing description**" marks one that is not written yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;
}
