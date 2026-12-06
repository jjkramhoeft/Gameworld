namespace Gameworld.Domain;

/// <summary>
/// The bedrock of a zone: the rock that lies under it. There are nine, and the resource rules
/// know each of them (map-generation.md section 14.1 and Appendix F).
/// </summary>
public enum Bedrock
{
    Shield,
    FoldBelt,
    Granite,
    Volcanic,
    Basalt,
    Ophiolite,
    Carbonate,
    Clastic,
    Alluvium,
}

/// <summary>
/// A bedrock with its name, its weight under each elevation type and its texts. The bedrock of
/// a zone is drawn by the weights (map-generation.md section 14.1).
/// </summary>
/// <param name="Bedrock">The bedrock the entry is for.</param>
/// <param name="Name">The name shown for the bedrock.</param>
/// <param name="Weights">Relative weight of the bedrock under each elevation type. Whole numbers; 0 means never under that type.</param>
public sealed record BedrockType(Bedrock Bedrock, string Name, PerElevationType<int> Weights)
{
    /// <summary>
    /// What the bedrock is and what its land looks like: its rock, its landforms and what is dug
    /// from it (Appendix F). A picture of it is drawn from this text. No generation rule reads it.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the bedrock: what the peoples of the world make of it and tell about it. No
    /// generation rule reads it.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The nine bedrocks, in the order the weighted draw of a zone goes through them. The
    /// descriptions are the columns "Mostly under" and "Gives" of map-generation.md Appendix F.
    /// </summary>
    public static IReadOnlyList<BedrockType> All { get; } =
    [
        new(Bedrock.Shield, "Crystalline shield", new(20, 20, 20, 10)) { Description = "Mostly under flat land, lowland and hills. Gives granite, banded iron, lode gold in the hills, diamonds and kaolin.", Lore = "The oldest rock, the floor of the world. Dwarves say it was laid down before the Dawn and that nothing has happened to it since, which is why they trust it." },
        new(Bedrock.FoldBelt, "Fold belt", new(0, 5, 30, 40)) { Description = "Mostly under hills and mountains. Gives slate, marble, silver, lode gold, garnet and emerald.", Lore = "The earth here was pushed up like a rucked carpet, and seashells lie on the peaks. The priests say it was a flood, and the Dwarves say it was a quarrel." },
        new(Bedrock.Granite, "Granite intrusion", new(0, 3, 15, 20)) { Description = "Mostly under hills and mountains. Gives granite, tin lodes, skarn iron, topaz and beryl, and kaolin.", Lore = "Rock that rose molten and cooled in the dark. The Dwarves cut their oldest holds in it and say the fire left its wealth along the edges." },
        new(Bedrock.Volcanic, "Volcanic arc", new(0, 2, 10, 30)) { Description = "Mostly under mountains. Gives basalt, obsidian, pumice, porphyry copper, gold, rock crystal, alum, sulphur and quicksilver.", Lore = "Young rock that is not yet finished. The ground steams and shakes, and those who mine it grow rich quickly and do not build in stone." },
        new(Bedrock.Basalt, "Flood basalt", new(10, 10, 15, 5)) { Description = "Mostly under flat land, lowland and hills. Gives basalt, native copper, agate and black sands.", Lore = "Black rock that once ran like water over the whole land, layer on layer. The steps of it climb the horizon, and the soil on top is dark and deep." },
        new(Bedrock.Ophiolite, "Ophiolite", new(0, 2, 10, 15)) { Description = "Mostly under hills and mountains. Gives soapstone, massive-sulfide copper and jade.", Lore = "Green rock from the floor of a vanished sea, pushed up among the mountains. Little grows on it, and what does grows nowhere else." },
        new(Bedrock.Carbonate, "Carbonate platform", new(15, 30, 30, 15)) { Description = "Mostly under lowland and hills. Gives limestone, chalk, flint, lead and zinc, skarn iron and cave saltpetre.", Lore = "Rock built of shells, which water hollows out. The rivers go underground, the hills are full of caves, and every cave has its tale of what was put there." },
        new(Bedrock.Clastic, "Clastic basin", new(40, 40, 20, 5)) { Description = "Mostly under flat land and lowland. Gives sandstone, coal, lignite, red-bed copper, rock salt, amber, gypsum and alum shale.", Lore = "Sand and mud laid down by old rivers and turned to stone, with the forests of another age pressed black between the beds. The bones of dragons weather out of it." },
        new(Bedrock.Alluvium, "Unconsolidated cover", new(60, 40, 0, 0)) { Description = "Mostly under flat land and lowland. Gives field stone and clay only.", Lore = "No rock at all, the Dwarves say: only what the rivers and the ice left lying. The farmers call it the best land there is and do not ask what is under it." },
    ];
}
