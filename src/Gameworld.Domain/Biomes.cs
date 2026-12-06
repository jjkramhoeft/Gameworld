
using System.Text.Json.Serialization;

namespace Gameworld.Domain;

/// <summary>
/// The texts of one biome. The biomes are fixed (the <see cref="Biome"/> enum) and the biome
/// rules decide which one a patch gets, so the list of the Catalogue adds nothing to the
/// rules: it holds what a picture of the land is drawn from.
/// </summary>
/// <param name="Biome">The biome the texts belong to.</param>
/// <param name="Name">The name shown for the biome.</param>
public sealed partial record BiomeText(
    Biome Biome,
    string Name)
{
    /// <summary>
    /// What the land of the biome looks like: its ground, its plant cover and its light. A picture
    /// of it is drawn from this text. No generation rule reads it. The text "**missing
    /// description**" marks one that is not written yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the biome: what the peoples of the world make of it and tell about it. No
    /// generation rule reads it. The text "**missing description**" marks one that is not written
    /// yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;

    private static BiomeText B(Biome biome, string name, string description = DefaultTexts.Missing, string lore = DefaultTexts.Missing) =>
        new(biome, name) { Description = description, Lore = lore };
}

/// <summary>
/// One value per biome, such as the frequency of a race in each. In json a biome whose value is
/// the default of the type (0 for a number) is left out.
/// </summary>
public sealed record PerBiome<T>(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T IceAndSnow,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T Tundra,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T ColdSteppe,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T BorealForest,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T ColdDesert,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T TemperateGrassland,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T WoodlandAndShrubland,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T TemperateMixedForest,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T TemperateBroadleafForest,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T TemperateRainForest,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T HotDesert,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T ThornScrub,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T Savanna,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T TropicalDryForest,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T TropicalRainForest,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T Mangrove,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] T Volcano)
{
    public T this[Biome biome] => biome switch
    {
        Biome.IceAndSnow => IceAndSnow,
        Biome.Tundra => Tundra,
        Biome.ColdSteppe => ColdSteppe,
        Biome.BorealForest => BorealForest,
        Biome.ColdDesert => ColdDesert,
        Biome.TemperateGrassland => TemperateGrassland,
        Biome.WoodlandAndShrubland => WoodlandAndShrubland,
        Biome.TemperateMixedForest => TemperateMixedForest,
        Biome.TemperateBroadleafForest => TemperateBroadleafForest,
        Biome.TemperateRainForest => TemperateRainForest,
        Biome.HotDesert => HotDesert,
        Biome.ThornScrub => ThornScrub,
        Biome.Savanna => Savanna,
        Biome.TropicalDryForest => TropicalDryForest,
        Biome.TropicalRainForest => TropicalRainForest,
        Biome.Mangrove => Mangrove,
        Biome.Volcano => Volcano,
        _ => throw new ArgumentOutOfRangeException(nameof(biome), biome, null),
    };
}
