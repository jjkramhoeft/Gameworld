
namespace Gameworld.Domain;

/// <summary>Resources are split in groups to make trade and needs calculation more manageable.</summary>
public enum ResourceGroup
{
    Food,
    Materials,
    Fuel,
    Luxuries,
    Metals,
    Animals,
    Building,
    Tools,
    Gear,
    Weapons,
    Clothing,
}

/// <summary>
/// The 27 raw resources the generation gives every patch an amount for. The order is the
/// resource index of map-generation.md Appendix D: a new resource goes last, so the picks of
/// the others keep their hashes.
/// </summary>
public enum Resource
{
    Grain,
    Produce,
    Orchard,
    Livestock,
    Fish,
    WildFoodAndGame,
    Timber,
    Stone,
    Clay,
    Crystal,
    Fibre,
    Fuel,
    Salt,
    IronOre,
    CopperOre,
    Tin,
    SilverAndLead,
    Gold,
    GemsAndPearls,
    Spices,
    StimulantsAndSugar,
    FursAndIvory,
    Dyes,
    HorsesAndPackAnimals,
    Reagents,
    Herbs,
    ArcaneMaterials,
}

/// <summary>Potentials are what the land can yield. Deposits are rare finds that often need to be mined.</summary>
public enum ResourceOrigin
{
    Potential,
    Deposit,
}

public static class ResourceCatalog
{
    public const int Count = 27;

    /// <summary>A resource is listed for a patch when its amount is at least this.</summary>
    public const double ListedAmount = 0.25;

    public static IReadOnlyList<Resource> All { get; } = Enum.GetValues<Resource>();

    /// <summary>The groups that only hold produced resources: nothing in them is generated with the map.</summary>
    public static bool IsOnlyProduced(ResourceGroup group) =>
        group is ResourceGroup.Building or ResourceGroup.Tools or ResourceGroup.Gear
            or ResourceGroup.Weapons or ResourceGroup.Clothing;

    public static ResourceGroup GroupOf(Resource resource) => resource switch
    {
        Resource.Grain or Resource.Produce or Resource.Orchard or Resource.Livestock
            or Resource.Fish or Resource.WildFoodAndGame => ResourceGroup.Food,
        // Salt is a generated resource of its own; the readme table lists it under Materials (Preserver).
        Resource.Timber or Resource.Stone or Resource.Clay or Resource.Crystal
            or Resource.Fibre or Resource.Salt or Resource.Reagents or Resource.Herbs => ResourceGroup.Materials,
        Resource.Fuel => ResourceGroup.Fuel,
        Resource.IronOre or Resource.CopperOre or Resource.Tin or Resource.SilverAndLead
            or Resource.Gold => ResourceGroup.Metals,
        Resource.GemsAndPearls or Resource.Spices or Resource.StimulantsAndSugar
            or Resource.FursAndIvory or Resource.Dyes or Resource.ArcaneMaterials => ResourceGroup.Luxuries,
        Resource.HorsesAndPackAnimals => ResourceGroup.Animals,
        _ => throw new ArgumentOutOfRangeException(nameof(resource)),
    };

    /// <summary>
    /// The abbreviation of a resource: three letters, a capital at the start of each word
    /// of the name, different for every resource even when case is ignored
    /// (map-generation.md Appendix G.3). None of them is the id of a default race, so
    /// orchard is Och and not Orc.
    /// </summary>
    public static string AbbreviationOf(Resource resource) => resource switch
    {
        Resource.Grain => "Grn",
        Resource.Produce => "Prd",
        Resource.Orchard => "Och",
        Resource.Livestock => "LvS",
        Resource.Fish => "Fsh",
        Resource.WildFoodAndGame => "WFG",
        Resource.Timber => "Tmb",
        Resource.Stone => "Stn",
        Resource.Clay => "Cly",
        Resource.Crystal => "Crl",
        Resource.Fibre => "Fbr",
        Resource.Fuel => "Ful",
        Resource.Salt => "Sal",
        Resource.IronOre => "IrO",
        Resource.CopperOre => "CpO",
        Resource.Tin => "Tin",
        Resource.SilverAndLead => "SiL",
        Resource.Gold => "Gld",
        Resource.GemsAndPearls => "GmP",
        Resource.Spices => "Spc",
        Resource.StimulantsAndSugar => "StS",
        Resource.FursAndIvory => "FrI",
        Resource.Dyes => "Dye",
        Resource.HorsesAndPackAnimals => "HrP",
        Resource.Reagents => "Rgt",
        Resource.Herbs => "Hrb",
        Resource.ArcaneMaterials => "ArM",
        _ => throw new ArgumentOutOfRangeException(nameof(resource)),
    };
}

/// <summary>
/// The texts of one generated resource and of its variants. The resources are fixed (the
/// <see cref="Resource"/> enum), so the list of the Catalogue adds nothing to the rules: it
/// holds what a picture or a text of a resource is made from.
/// </summary>
/// <param name="Resource">The resource the texts belong to: one of the 27 generated resources.</param>
/// <param name="Name">The name shown for the resource.</param>
public sealed partial record ResourceText(
    Resource Resource,
    string Name)
{
    /// <summary>
    /// What the resource is: what it looks like as a good, raw and as it is traded (§14). A picture
    /// of it is drawn from this text, so an invented one needs it to look the same every time. No
    /// generation rule reads it. The text "**missing description**" marks one that is not written
    /// yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the resource: what the peoples of the world make of it and tell about it (§14).
    /// No generation rule reads it. The text "**missing description**" marks one that is not
    /// written yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The variants of the resource, by the name the resource rules give them, such as rye for
    /// grain and star metal for the arcane materials (Appendices B and D).
    /// </summary>
    public IReadOnlyList<ResourceVariant> Variants { get; init; } = [];

    /// <summary>The texts of a variant, or null when the list has none for that name.</summary>
    public ResourceVariant? Variant(string? name) =>
        name is null ? null : Variants.FirstOrDefault(v => v.Name == name);

    private static ResourceText R(Resource resource, string name, ResourceVariant[] variants, string description = DefaultTexts.Missing, string lore = DefaultTexts.Missing) =>
        new(resource, name) { Description = description, Lore = lore, Variants = variants };

    private static ResourceVariant V(string name, string description = DefaultTexts.Missing, string lore = DefaultTexts.Missing) =>
        new(name) { Description = description, Lore = lore };

    /// <summary>A variant that is a kind of the default flora: it takes the texts of that kind.</summary>
    private static ResourceVariant F(string name, string floraId) =>
        V(name, DefaultTexts.Of(DefaultTexts.Flora, floraId).Description, DefaultTexts.Of(DefaultTexts.Flora, floraId).Lore);
}

/// <summary>The texts of one variant of a resource.</summary>
/// <param name="Name">The name of the variant, exactly as the resource rules give it: the texts are
/// found by it.</param>
public sealed record ResourceVariant(
    string Name)
{
    /// <summary>
    /// What the variant is: what it looks like, raw and as it is traded (§14). A picture of it is
    /// drawn from this text, so an invented one needs it to look the same every time. No generation
    /// rule reads it. The text "**missing description**" marks one that is not written yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the variant: what the peoples of the world make of it and tell about it (§14).
    /// No generation rule reads it. The text "**missing description**" marks one that is not
    /// written yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;
}

/// <summary>The amount of one resource in a patch, in [0, 1], with its variant ("grain: rye").</summary>
public readonly record struct ResourceAmount(double Amount, string? Variant, ResourceOrigin Origin)
{
    public bool IsListed => Amount >= ResourceCatalog.ListedAmount;
}

/// <summary>
/// The resources of one patch: an amount and a variant for each of the 27 raw resources, and
/// the two summary numbers that feed the Prospect scores.
/// </summary>
public sealed record PatchResources(IReadOnlyList<ResourceAmount> Amounts, double Food, double Wealth)
{
    public static PatchResources None { get; } =
        new(new ResourceAmount[ResourceCatalog.Count], 0, 0);

    public ResourceAmount this[Resource resource] => Amounts[(int)resource];

    public double AmountOf(Resource resource) => Amounts[(int)resource].Amount;

    /// <summary>The resources with an amount of at least 0.25.</summary>
    public IEnumerable<(Resource Resource, ResourceAmount Amount)> Listed =>
        ResourceCatalog.All.Select(r => (r, Amounts[(int)r])).Where(x => x.Item2.IsListed);
}
