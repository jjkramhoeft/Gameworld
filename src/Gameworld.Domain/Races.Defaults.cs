using static Gameworld.Domain.RaceId;

namespace Gameworld.Domain;

// The default list of races (docs/society-generation.md Appendix A), in the order of the RaceId
// enum. An entry holds what is the race's own. The two grids below the list hold what is read
// across the races: how common each race is in each biome, and how much it leans to each type
// of faction. The description and the lore of a race are in DefaultTexts.Races.cs.
//
// Everything comes from the entry of the race in docs/races-basis.md: the relations from its
// "Relations" part, the favourite colours from "Appearance" and "Way of life", the skin, eye
// and hair colours from "Appearance" (society-generation.md section 9.2) and the leanings from
// its "Factions" line. The relations, the name styles and the colours of a race whose
// "Appearance" names none are a first assignment.

public sealed partial record Race
{
    /// <summary>
    /// The default list: 28 races, all on. Seven are human peoples; there is no plain human
    /// race. A race has the Common name style unless its entry names another: Common for the
    /// human races and the races that are their kin or live among them, Exotic for the Elves and
    /// the races of the forest, the water and the gods, Dark for the Orcs and the races of harsh
    /// land, night and poison. Five races have a height modifier; the height does not matter to
    /// the others. The colours are listed the dearest or the commonest first.
    /// </summary>
    public static IReadOnlyList<Race> All { get; } =
    [
        R(Northmen, "Northmen") with
        {
            Human = true,
            AppreciatedRaces = [Dwarf, Hoarkin, Widegaze],
            HatedRaces = [Elf, Hearthbloods],
            FavouriteColours = ["red", "blue", "silver"],
            SkinColours = ["fairNeutral", "ruddyFair", "veryFairCool"],
            EyeColours = ["blue", "grey", "green"],
            HairColours = ["flaxen", "goldenBlond", "sandy", "lightBrown", "copperRed", "auburn"],
        },
        R(Midlanders, "Midlanders") with
        {
            Human = true,
            AppreciatedRaces = [Halfling, Dwarf, Gnome, Flinchless, Catfolk],
            HatedRaces = [Northmen, GrassRiders, Elf],
            FavouriteColours = ["blue", "red", "gold", "green"],
            SkinColours = ["fairNeutral", "lightBeigeWarm", "ruddyFair", "olive", "veryFairCool"],
            EyeColours = ["earthBrown", "clearBrown", "blue", "grey", "hazelGreen", "green", "amber", "jet"],
            HairColours = ["darkBrown", "lightBrown", "chestnut", "sandy", "black", "goldenBlond", "softBlack", "auburn", "copperRed", "flaxen"],
        },
        R(SaltroadFolk, "Saltroad folk") with
        {
            Human = true,
            AppreciatedRaces = [Sunlanders, Duskreaders, Lanternkin, Noonfolk, Catfolk],
            HatedRaces = [GrassRiders, Orc],
            FavouriteColours = ["indigo", "white", "ochre"],
            SkinColours = ["redBrown", "lightBrownGolden", "deepRedBrown"],
            EyeColours = ["earthBrown", "green", "amber"],
            HairColours = ["black", "softBlack", "darkBrown"],
        },
        R(Sunlanders, "Sunlanders") with
        {
            Human = true,
            AppreciatedRaces = [SaltroadFolk, Noonfolk, Boughwalkers, Twofold, Catfolk],
            HatedRaces = [Orc, Brinefolk],
            FavouriteColours = ["indigo", "gold", "red", "orange"],
            SkinColours = ["darkBrownWarm", "deepBrownCool"],
            EyeColours = ["earthBrown", "jet"],
            HairColours = ["black"],
        },
        R(GrassRiders, "Grass riders") with
        {
            Human = true,
            AppreciatedRaces = [Widegaze, Brinefolk],
            HatedRaces = [Orc, CanalFolk, SaltroadFolk],
            FavouriteColours = ["skyBlue", "red", "gold"],
            SkinColours = ["weatheredBronze", "goldenTan"],
            EyeColours = ["earthBrown", "jet"],
            HairColours = ["black"],
        },
        R(Rainkeepers, "Rainkeepers") with
        {
            Human = true,
            AppreciatedRaces = [Boughwalkers, SaltroadFolk, Shoalfolk, Catfolk],
            HatedRaces = [CanalFolk, Twofold],
            FavouriteColours = ["saffron", "crimson", "green", "rose"],
            SkinColours = ["mediumBrownNeutral", "lightBrownGolden", "darkBrownWarm"],
            EyeColours = ["earthBrown", "jet"],
            HairColours = ["black", "softBlack"],
        },
        R(CanalFolk, "Canal folk") with
        {
            Human = true,
            AppreciatedRaces = [Lanternkin, Gnome, Dwarf, Catfolk],
            HatedRaces = [GrassRiders, Elf, Shoalfolk],
            FavouriteColours = ["red", "yellow", "teal"],
            SkinColours = ["goldenTan", "lightBeigeWarm"],
            EyeColours = ["earthBrown", "jet"],
            HairColours = ["black"],
        },
        R(Elf, "Elves") with
        {
            NameStyle = NameStyle.Exotic,
            HeightModifier = OnlyBelow(200),
            AppreciatedRaces = [Halfling, Swiftborn, Amberbloods],
            HatedRaces = [Midlanders, CanalFolk, Dwarf],
            FavouriteColours = ["forestGreen", "grey", "brown", "silver"],
            SkinColours = ["fairNeutral", "veryFairCool", "mediumBrownNeutral", "darkBrownWarm"],
            EyeColours = ["green", "gold", "grey"],
            HairColours = ["darkBrown", "chestnut", "silverWhite", "black"],
        },
        R(Dwarf, "Dwarves") with
        {
            HeightModifier = OnlyFrom(200),
            AppreciatedRaces = [Gnome, Hearthbloods, Northmen, Midlanders],
            HatedRaces = [Orc, Elf, Amberbloods],
            FavouriteColours = ["gold", "russet", "black"],
            SkinColours = ["seamedRuddy", "seamedBrown"],
            EyeColours = ["earthBrown", "clearBrown", "grey"],
            HairColours = ["darkBrown", "black", "auburn", "copperRed", "chestnut"],
        },
        R(Halfling, "Halflings") with
        {
            AppreciatedRaces = [Midlanders, Elf, Gnome, Swiftborn, Catfolk],
            HatedRaces = [Orc, GrassRiders],
            FavouriteColours = ["yellow", "green", "red"],
            SkinColours = ["fairNeutral", "ruddyFair", "lightBeigeWarm"],
            EyeColours = ["clearBrown", "hazelGreen", "blue"],
            HairColours = ["darkBrown", "lightBrown", "sandy"],
        },
        R(Gnome, "Gnomes") with
        {
            AppreciatedRaces = [Dwarf, Halfling, Lanternkin, Swiftborn],
            HatedRaces = [Orc],
            FavouriteColours = ["purple", "gold", "teal"],
            SkinColours = ["fairNeutral", "lightBeigeWarm"],
            EyeColours = ["grey", "clearBrown"],
            HairColours = ["snowWhite"],
        },
        R(Orc, "Orcs") with
        {
            NameStyle = NameStyle.Dark,
            AppreciatedRaces = [Widegaze, Sunlanders, Flinchless],
            HatedRaces = [Dwarf, Catfolk, GrassRiders],
            FavouriteColours = ["black", "crimson", "tan"],
            SkinColours = ["greyGreen", "deepOlive", "dunBrown"],
            EyeColours = ["yellow", "rustBrown"],
            HairColours = ["black"],
        },
        R(Hoarkin, "Hoarkin") with
        {
            AppreciatedRaces = [Northmen],
            HatedRaces = [Hearthbloods],
            FavouriteColours = ["white", "skyBlue", "grey"],
            SkinColours = ["frostPale"],
            EyeColours = ["rimmedPaleGrey"],
            HairColours = ["snowWhite", "ashGrey"],
        },
        R(Hearthbloods, "Hearthbloods") with
        {
            NameStyle = NameStyle.Dark,
            HeightModifier = [new(100, 0.5), new(400, 1)],
            AppreciatedRaces = [Dwarf, Northmen, Midlanders],
            HatedRaces = [Hoarkin],
            FavouriteColours = ["orange", "red", "black"],
            SkinColours = ["flushedCopper"],
            EyeColours = ["emberDark"],
            HairColours = ["black", "darkRed"],
        },
        R(Widegaze, "Widegaze") with
        {
            NameStyle = NameStyle.Dark,
            HeightModifier = [new(300, 1), new(500, 0)],
            AppreciatedRaces = [GrassRiders, Orc, Northmen],
            HatedRaces = [Catfolk],
            FavouriteColours = ["gold", "tan", "black"],
            SkinColours = ["tawny"],
            EyeColours = ["barPupilGold"],
            HairColours = ["sandy", "lightBrown", "darkBrown"],
        },
        R(Amberbloods, "Amberbloods") with
        {
            NameStyle = NameStyle.Exotic,
            AppreciatedRaces = [Elf, Stillfaces],
            HatedRaces = [Dwarf, Midlanders, Hearthbloods],
            FavouriteColours = ["ochre", "forestGreen", "brown"],
            SkinColours = ["resinFreckledGold"],
            EyeColours = ["beadAmber"],
            HairColours = ["chestnut", "copperRed", "barkBrown"],
        },
        R(Brinefolk, "Brinefolk") with
        {
            NameStyle = NameStyle.Dark,
            AppreciatedRaces = [SaltroadFolk, GrassRiders, Shoalfolk],
            HatedRaces = [CanalFolk],
            FavouriteColours = ["white", "rose", "russet"],
            SkinColours = ["shellGreyWhite"],
            EyeColours = ["veryLightGrey", "veryLightGreen"],
            HairColours = ["saltPale"],
        },
        R(Duskreaders, "Duskreaders") with
        {
            NameStyle = NameStyle.Dark,
            AppreciatedRaces = [Noonfolk, SaltroadFolk],
            HatedRaces = [Midlanders, Catfolk],
            FavouriteColours = ["black", "grey", "indigo"],
            SkinColours = ["deepBrownGrey"],
            EyeColours = ["allBlack"],
            HairColours = ["black"],
        },
        R(Noonfolk, "Noonfolk") with
        {
            NameStyle = NameStyle.Exotic,
            AppreciatedRaces = [Duskreaders, Sunlanders, Catfolk, Swiftborn, Flinchless],
            HatedRaces = [Midlanders, Northmen],
            FavouriteColours = ["yellow", "olive", "cream"],
            // The Noonfolk have no hair at all.
            SkinColours = ["copperBrownGreenVeined", "deepOliveGreenVeined"],
            EyeColours = ["green", "gold"],
            HairColours = [],
        },
        R(Boughwalkers, "Boughwalkers") with
        {
            NameStyle = NameStyle.Exotic,
            AppreciatedRaces = [Rainkeepers, Sunlanders, Shoalfolk],
            HatedRaces = [Bitterbloods],
            FavouriteColours = ["brown", "white", "purple"],
            SkinColours = ["darkBrownWarm", "deepRedBrown"],
            EyeColours = ["hazelGreen"],
            HairColours = ["black"],
        },
        R(Shoalfolk, "Shoalfolk") with
        {
            NameStyle = NameStyle.Exotic,
            HeightModifier = [new(20, 1), new(80, 0)],
            AppreciatedRaces = [Boughwalkers, Brinefolk, Northmen],
            HatedRaces = [CanalFolk, Bitterbloods],
            FavouriteColours = ["teal", "cream", "rose"],
            SkinColours = ["greyCastBrown", "greenCastBrown"],
            EyeColours = ["earthBrown", "jet"],
            HairColours = ["black"],
        },
        R(Swiftborn, "Swiftborn") with
        {
            AppreciatedRaces = [Elf, Gnome, Halfling, Noonfolk, Flinchless, Bitterbloods],
            HatedRaces = [Midlanders],
            FavouriteColours = ["purple", "olive", "orange"],
            SkinColours = ["olive", "mediumBrownNeutral", "deepOlive"],
            EyeColours = ["earthBrown", "clearBrown", "hazelGreen"],
            HairColours = ["ringedDarkAndPale"],
        },
        R(Flinchless, "Flinchless") with
        {
            AppreciatedRaces = [Midlanders, Noonfolk, Swiftborn, Bitterbloods],
            HatedRaces = [Orc],
            FavouriteColours = ["silver", "white", "crimson"],
            // Bred from prisoners of many peoples: skin and hair of every human kind, and always the same eyes.
            SkinColours = ["fairNeutral", "lightBeigeWarm", "olive", "lightBrownGolden", "mediumBrownNeutral", "veryFairCool", "ruddyFair", "goldenTan", "weatheredBronze", "redBrown", "darkBrownWarm", "deepBrownCool"],
            EyeColours = ["silverGrey"],
            HairColours = ["darkBrown", "black", "lightBrown", "chestnut", "softBlack", "sandy", "goldenBlond", "flaxen", "copperRed", "auburn"],
        },
        R(Lanternkin, "Lanternkin") with
        {
            AppreciatedRaces = [Gnome, CanalFolk, SaltroadFolk],
            HatedRaces = [Midlanders],
            FavouriteColours = ["teal", "silver", "black"],
            SkinColours = ["clearPale"],
            EyeColours = ["lightGreyBlue"],
            HairColours = ["ashGrey"],
        },
        R(Stillfaces, "Stillfaces") with
        {
            NameStyle = NameStyle.Exotic,
            AppreciatedRaces = [Amberbloods, Catfolk],
            HatedRaces = [Bitterbloods],
            FavouriteColours = ["grey", "brown", "olive"],
            SkinColours = ["tawnyGrey"],
            EyeColours = ["earthBrown", "jet"],
            HairColours = ["brindledBrownGrey"],
        },
        R(Twofold, "Twofold") with
        {
            NameStyle = NameStyle.Exotic,
            AppreciatedRaces = [Sunlanders, Rainkeepers],
            HatedRaces = [CanalFolk],
            FavouriteColours = ["saffron", "indigo", "gold"],
            SkinColours = ["mediumBrownNeutral", "darkBrownWarm"],
            EyeColours = ["earthBrown", "jet"],
            HairColours = ["black"],
        },
        R(Bitterbloods, "Bitterbloods") with
        {
            NameStyle = NameStyle.Dark,
            AppreciatedRaces = [Noonfolk, Swiftborn, Flinchless],
            HatedRaces = [Stillfaces],
            FavouriteColours = ["skyBlue", "yellow", "orange"],
            SkinColours = ["oliveBrownBrightPatched"],
            EyeColours = ["yellowRingedDark"],
            HairColours = ["black"],
        },
        R(Catfolk, "Catfolk") with
        {
            NameStyle = NameStyle.Exotic,
            AppreciatedRaces = [Halfling, Noonfolk, Sunlanders, Stillfaces, Midlanders],
            HatedRaces = [Orc, Duskreaders],
            FavouriteColours = ["tan", "russet", "cream", "gold"],
            SkinColours = ["lightBeigeWarm", "tawny", "fairNeutral", "redBrown", "lightBrownGolden", "darkBrownWarm", "smokeGrey", "deepBrownCool"],
            EyeColours = ["slitPupilAmber", "slitPupilGold", "slitPupilGreen", "slitPupilCopper", "slitPupilPaleBlue", "oddSlitPupilEyes"],
            HairColours = ["black", "darkBrown", "sandy", "copperRed", "patchedTwoColour", "ashGrey", "snowWhite"],
        },
    ];

    // A RaceId is one of its named values, so the two grids need no arm for any other. A race that
    // is missing from a grid is still a warning of the compiler (CS8509).
#pragma warning disable CS8524

    /// <summary>
    /// The frequency of each default race in each biome. A row is how common the race is in the
    /// world, then its habitat weight in each biome, in the order of <see cref="Biome"/>: 0
    /// avoided, 1 tolerated, 2 good, 3 native. The frequency is the two multiplied. It is a grid
    /// because only the proportions between the races within one biome matter: read it down a
    /// column.
    /// </summary>
    private static Dictionary<Biome, double> Habitat(RaceId id) => id switch
    {
        // common, then:     Ice Tun CSt Bor CDs TGr WSh TMx TBl TRn HDs Thn Sav TDf TRf Mgv Vol
        Northmen => Weights(3, /*       */ 1, 2, 1, 3, 0, 1, 0, 3, 1, 2, 0, 0, 0, 0, 0, 0, 0),
        Midlanders => Weights(5, /*     */ 0, 0, 1, 1, 0, 3, 2, 2, 3, 2, 0, 0, 0, 0, 0, 0, 0),
        SaltroadFolk => Weights(3, /*   */ 0, 0, 0, 0, 2, 1, 2, 0, 0, 0, 3, 3, 2, 1, 0, 0, 0),
        Sunlanders => Weights(4, /*     */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 3, 2, 1, 0),
        GrassRiders => Weights(3, /*    */ 0, 1, 3, 1, 2, 3, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0),
        Rainkeepers => Weights(4, /*    */ 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 2, 3, 2, 2, 0),
        CanalFolk => Weights(5, /*      */ 0, 0, 1, 0, 0, 2, 1, 2, 3, 3, 0, 0, 0, 2, 1, 1, 0),
        Elf => Weights(2, /*            */ 0, 0, 0, 2, 0, 1, 1, 3, 3, 3, 0, 0, 0, 1, 2, 0, 0),
        Dwarf => Weights(2.3, /*        */ 1, 2, 1, 2, 1, 1, 1, 2, 1, 1, 0, 0, 0, 0, 0, 0, 3),
        Halfling => Weights(2, /*       */ 0, 0, 1, 1, 0, 3, 3, 2, 2, 1, 0, 0, 1, 1, 1, 0, 0),
        Gnome => Weights(1, /*          */ 0, 1, 1, 2, 1, 1, 2, 2, 3, 1, 0, 1, 1, 1, 0, 0, 0),
        Orc => Weights(2, /*            */ 0, 1, 3, 1, 2, 2, 2, 1, 1, 1, 2, 2, 2, 1, 0, 0, 0),
        Hoarkin => Weights(1, /*        */ 3, 2, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0),
        Hearthbloods => Weights(0.5, /* */ 2, 3, 1, 2, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0),
        Widegaze => Weights(1, /*       */ 0, 0, 3, 0, 1, 3, 0, 0, 0, 0, 0, 1, 2, 0, 0, 0, 0),
        Amberbloods => Weights(1, /*    */ 0, 0, 0, 3, 0, 0, 0, 3, 2, 2, 0, 0, 0, 0, 0, 0, 0),
        Brinefolk => Weights(1, /*      */ 0, 0, 1, 0, 3, 0, 0, 0, 0, 0, 2, 1, 0, 0, 0, 1, 0),
        Duskreaders => Weights(1, /*    */ 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 3, 2, 1, 0, 0, 0, 0),
        Noonfolk => Weights(1, /*       */ 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 2, 3, 3, 1, 0, 0, 0),
        Boughwalkers => Weights(1, /*   */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 2, 3, 1, 0),
        Shoalfolk => Weights(1, /*      */ 0, 0, 0, 1, 0, 0, 1, 0, 0, 2, 0, 0, 0, 1, 1, 3, 0),
        Swiftborn => Weights(1, /*      */ 0, 0, 0, 0, 0, 2, 3, 1, 2, 0, 0, 1, 1, 0, 0, 0, 0),
        Flinchless => Weights(0.5, /*   */ 0, 0, 1, 0, 0, 2, 2, 1, 2, 0, 0, 0, 1, 0, 0, 0, 0),
        Lanternkin => Weights(0.5, /*   */ 0, 0, 0, 0, 0, 1, 1, 1, 1, 2, 0, 0, 1, 2, 2, 1, 0),
        Stillfaces => Weights(1, /*     */ 0, 0, 0, 2, 0, 0, 1, 3, 2, 1, 0, 0, 0, 0, 0, 0, 0),
        Twofold => Weights(1, /*        */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 2, 1, 0),
        Bitterbloods => Weights(0.5, /* */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 3, 3, 0),
        Catfolk => Weights(1, /*        */ 0, 0, 1, 0, 1, 2, 1, 1, 1, 1, 2, 2, 3, 2, 2, 1, 0),
    };

    /// <summary>The leaning of each default race to each type of faction, 0 to 3.</summary>
    private static PerFactionType<double> Leaning(RaceId id) => id switch
    {
        // Family, Race, Vocation, Belief, Magic, Place
        Northmen => /*     */ new(2, 1, 2, 1, 1, 3),
        Midlanders => /*   */ new(3, 1, 2, 2, 1, 2),
        SaltroadFolk => /* */ new(2, 2, 3, 2, 1, 1),
        Sunlanders => /*   */ new(3, 2, 2, 2, 1, 2),
        GrassRiders => /*  */ new(2, 3, 1, 1, 1, 0),
        Rainkeepers => /*  */ new(2, 1, 2, 3, 1, 2),
        CanalFolk => /*    */ new(2, 1, 3, 1, 1, 1),
        Elf => /*          */ new(2, 3, 1, 1, 2, 1),
        Dwarf => /*        */ new(1, 3, 3, 1, 1, 1),
        Halfling => /*     */ new(2, 1, 1, 1, 0, 3),
        Gnome => /*        */ new(1, 1, 3, 1, 2, 2),
        Orc => /*          */ new(1, 3, 2, 1, 1, 0),
        Hoarkin => /*      */ new(1, 2, 2, 1, 1, 3),
        Hearthbloods => /* */ new(2, 2, 1, 1, 1, 2),
        Widegaze => /*     */ new(1, 2, 2, 1, 2, 2),
        Amberbloods => /*  */ new(1, 2, 2, 2, 1, 2),
        Brinefolk => /*    */ new(1, 1, 3, 2, 1, 2),
        Duskreaders => /*  */ new(2, 1, 2, 1, 2, 2),
        Noonfolk => /*     */ new(0, 1, 2, 2, 1, 3),
        Boughwalkers => /* */ new(2, 2, 2, 1, 1, 2),
        Shoalfolk => /*    */ new(1, 1, 2, 1, 1, 3),
        Swiftborn => /*    */ new(0, 1, 2, 1, 1, 3),
        Flinchless => /*   */ new(1, 1, 3, 1, 1, 1),
        Lanternkin => /*   */ new(1, 1, 3, 1, 2, 1),
        Stillfaces => /*   */ new(1, 2, 2, 1, 2, 1),
        Twofold => /*      */ new(3, 1, 1, 2, 1, 1),
        Bitterbloods => /* */ new(1, 2, 3, 1, 2, 2),
        Catfolk => /*      */ new(1, 2, 2, 2, 1, 1),
    };

#pragma warning restore CS8524

    /// <summary>A default race that is on, with its row of the two grids and its texts.</summary>
    private static Race R(RaceId id, string name) => new(id, name, true, Habitat(id))
    {
        FactionLeaning = Leaning(id),
        Description = DefaultTexts.Of(DefaultTexts.Races, id).Description,
        Lore = DefaultTexts.Of(DefaultTexts.Races, id).Lore,
    };

    private static Dictionary<Biome, double> Weights(double common, params ReadOnlySpan<int> habitat)
    {
        var biomes = Enum.GetValues<Biome>();
        if (habitat.Length != biomes.Length)
            throw new ArgumentException($"A race needs one habitat weight per biome: {biomes.Length}, not {habitat.Length}.", nameof(habitat));
        var frequency = new Dictionary<Biome, double>();
        for (var k = 0; k < biomes.Length; k++)
        {
            // Rounded, so that 3 · 2.3 is 6.9 and not 6.8999999999999995.
            if (habitat[k] != 0) frequency[biomes[k]] = Math.Round(common * habitat[k], 10);
        }
        return frequency;
    }
}
