using System.Text.Json.Serialization;

namespace Gameworld.Domain;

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
/// code.
/// </summary>
/// <param name="Id">The id the generated data knows the race by. Unique in the list; keep it when
/// the name changes.</param>
/// <param name="Name">The name shown for the race.</param>
/// <param name="Enabled">Whether the race lives in the world. A race that is off gets no
/// population, and the races that are on share the land without it.</param>
/// <param name="BiomeFrequency">How frequent the race is in each biome, relative to the other
/// races. The potential population of a patch is shared between the races that are on in proportion
/// to these numbers, so only the proportions between the races within one biome matter. A biome
/// the race does not live in has the frequency 0, and a negative number counts as 0 (society
/// §3.2).</param>
public sealed record Race(
    string Id,
    string Name,
    bool Enabled,
    PerBiome<double> BiomeFrequency)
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
    /// The ids of the other races this race appreciates: peoples it trades with, lives well beside
    /// or looks up to. One-directional: the other race need not appreciate it back. Every id must
    /// be another race of the list, and no id may also stand in HatedRaces. By default, the race
    /// appreciates no race in particular. No generation rule reads it yet; it is meant for the
    /// factions of a region (society §2).
    /// </summary>
    public IReadOnlyList<string> AppreciatedRaces { get; init; } = [];

    /// <summary>
    /// The ids of the other races this race hates: peoples it fears, fights or holds a grudge
    /// against. One-directional: the other race need not hate it back. Every id must be another
    /// race of the list, and no id may also stand in AppreciatedRaces. By default, the race hates no
    /// race in particular. No generation rule reads it yet; it is meant for the factions of a
    /// region (society §2).
    /// </summary>
    public IReadOnlyList<string> HatedRaces { get; init; } = [];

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

    /// <summary>
    /// The leaning of each default race to each type of faction (society-generation.md
    /// Appendix A), from the "Factions" line of its entry in races-basis.md.
    /// </summary>
    private static readonly Dictionary<string, PerFactionType<double>> DefaultLeanings = new()
    {
        //                     Family Race Vocation Belief Magic Place
        ["northmen"] = new(2, 1, 2, 1, 1, 3),
        ["midlanders"] = new(3, 1, 2, 2, 1, 2),
        ["saltroadFolk"] = new(2, 2, 3, 2, 1, 1),
        ["sunlanders"] = new(3, 2, 2, 2, 1, 2),
        ["grassRiders"] = new(2, 3, 1, 1, 1, 0),
        ["rainkeepers"] = new(2, 1, 2, 3, 1, 2),
        ["canalFolk"] = new(2, 1, 3, 1, 1, 1),
        ["elf"] = new(2, 3, 1, 1, 2, 1),
        ["dwarf"] = new(1, 3, 3, 1, 1, 1),
        ["halfling"] = new(2, 1, 1, 1, 0, 3),
        ["gnome"] = new(1, 1, 3, 1, 2, 2),
        ["orc"] = new(1, 3, 2, 1, 1, 0),
        ["hoarkin"] = new(1, 2, 2, 1, 1, 3),
        ["hearthbloods"] = new(2, 2, 1, 1, 1, 2),
        ["widegaze"] = new(1, 2, 2, 1, 2, 2),
        ["amberbloods"] = new(1, 2, 2, 2, 1, 2),
        ["brinefolk"] = new(1, 1, 3, 2, 1, 2),
        ["duskreaders"] = new(2, 1, 2, 1, 2, 2),
        ["noonfolk"] = new(0, 1, 2, 2, 1, 3),
        ["boughwalkers"] = new(2, 2, 2, 1, 1, 2),
        ["shoalfolk"] = new(1, 1, 2, 1, 1, 3),
        ["swiftborn"] = new(0, 1, 2, 1, 1, 3),
        ["flinchless"] = new(1, 1, 3, 1, 1, 1),
        ["lanternkin"] = new(1, 1, 3, 1, 2, 1),
        ["stillfaces"] = new(1, 2, 2, 1, 2, 1),
        ["twofold"] = new(3, 1, 1, 2, 1, 1),
        ["bitterbloods"] = new(1, 2, 3, 1, 2, 2),
        ["catfolk"] = new(1, 2, 2, 2, 1, 1),
    };

    /// <summary>
    /// The races each default race appreciates and hates (society-generation.md Appendix A),
    /// from the "Relations" part of its entry in races-basis.md. A first assignment.
    /// </summary>
    private static readonly Dictionary<string, (string[] Appreciated, string[] Hated)> DefaultRelations = new()
    {
        //               appreciated, hated
        ["northmen"] = (["dwarf", "hoarkin", "widegaze"], ["elf", "hearthbloods"]),
        ["midlanders"] = (["halfling", "dwarf", "gnome", "flinchless", "catfolk"], ["northmen", "grassRiders", "elf"]),
        ["saltroadFolk"] = (["sunlanders", "duskreaders", "lanternkin", "noonfolk", "catfolk"], ["grassRiders", "orc"]),
        ["sunlanders"] = (["saltroadFolk", "noonfolk", "boughwalkers", "twofold", "catfolk"], ["orc", "brinefolk"]),
        ["grassRiders"] = (["widegaze", "brinefolk"], ["orc", "canalFolk", "saltroadFolk"]),
        ["rainkeepers"] = (["boughwalkers", "saltroadFolk", "shoalfolk", "catfolk"], ["canalFolk", "twofold"]),
        ["canalFolk"] = (["lanternkin", "gnome", "dwarf", "catfolk"], ["grassRiders", "elf", "shoalfolk"]),
        ["elf"] = (["halfling", "swiftborn", "amberbloods"], ["midlanders", "canalFolk", "dwarf"]),
        ["dwarf"] = (["gnome", "hearthbloods", "northmen", "midlanders"], ["orc", "elf", "amberbloods"]),
        ["halfling"] = (["midlanders", "elf", "gnome", "swiftborn", "catfolk"], ["orc", "grassRiders"]),
        ["gnome"] = (["dwarf", "halfling", "lanternkin", "swiftborn"], ["orc"]),
        ["orc"] = (["widegaze", "sunlanders", "flinchless"], ["dwarf", "catfolk", "grassRiders"]),
        ["hoarkin"] = (["northmen"], ["hearthbloods"]),
        ["hearthbloods"] = (["dwarf", "northmen", "midlanders"], ["hoarkin"]),
        ["widegaze"] = (["grassRiders", "orc", "northmen"], ["catfolk"]),
        ["amberbloods"] = (["elf", "stillfaces"], ["dwarf", "midlanders", "hearthbloods"]),
        ["brinefolk"] = (["saltroadFolk", "grassRiders", "shoalfolk"], ["canalFolk"]),
        ["duskreaders"] = (["noonfolk", "saltroadFolk"], ["midlanders", "catfolk"]),
        ["noonfolk"] = (["duskreaders", "sunlanders", "catfolk", "swiftborn", "flinchless"], ["midlanders", "northmen"]),
        ["boughwalkers"] = (["rainkeepers", "sunlanders", "shoalfolk"], ["bitterbloods"]),
        ["shoalfolk"] = (["boughwalkers", "brinefolk", "northmen"], ["canalFolk", "bitterbloods"]),
        ["swiftborn"] = (["elf", "gnome", "halfling", "noonfolk", "flinchless", "bitterbloods"], ["midlanders"]),
        ["flinchless"] = (["midlanders", "noonfolk", "swiftborn", "bitterbloods"], ["orc"]),
        ["lanternkin"] = (["gnome", "canalFolk", "saltroadFolk"], ["midlanders"]),
        ["stillfaces"] = (["amberbloods", "catfolk"], ["bitterbloods"]),
        ["twofold"] = (["sunlanders", "rainkeepers"], ["canalFolk"]),
        ["bitterbloods"] = (["noonfolk", "swiftborn", "flinchless"], ["stillfaces"]),
        ["catfolk"] = (["halfling", "noonfolk", "sunlanders", "stillfaces", "midlanders"], ["orc", "duskreaders"]),
    };

    /// <summary>
    /// The favourite colours of each default race, the dearest first (society-generation.md
    /// Appendix A), from the "Appearance" and "Way of life" parts of its entry in races-basis.md.
    /// </summary>
    private static readonly Dictionary<string, string[]> DefaultFavouriteColours = new()
    {
        ["northmen"] = ["red", "blue", "silver"],
        ["midlanders"] = ["blue", "red", "gold", "green"],
        ["saltroadFolk"] = ["indigo", "white", "ochre"],
        ["sunlanders"] = ["indigo", "gold", "red", "orange"],
        ["grassRiders"] = ["skyBlue", "red", "gold"],
        ["rainkeepers"] = ["saffron", "crimson", "green", "rose"],
        ["canalFolk"] = ["red", "yellow", "teal"],
        ["elf"] = ["forestGreen", "grey", "brown", "silver"],
        ["dwarf"] = ["gold", "russet", "black"],
        ["halfling"] = ["yellow", "green", "red"],
        ["gnome"] = ["purple", "gold", "teal"],
        ["orc"] = ["black", "crimson", "tan"],
        ["hoarkin"] = ["white", "skyBlue", "grey"],
        ["hearthbloods"] = ["orange", "red", "black"],
        ["widegaze"] = ["gold", "tan", "black"],
        ["amberbloods"] = ["ochre", "forestGreen", "brown"],
        ["brinefolk"] = ["white", "rose", "russet"],
        ["duskreaders"] = ["black", "grey", "indigo"],
        ["noonfolk"] = ["yellow", "olive", "cream"],
        ["boughwalkers"] = ["brown", "white", "purple"],
        ["shoalfolk"] = ["teal", "cream", "rose"],
        ["swiftborn"] = ["purple", "olive", "orange"],
        ["flinchless"] = ["silver", "white", "crimson"],
        ["lanternkin"] = ["teal", "silver", "black"],
        ["stillfaces"] = ["grey", "brown", "olive"],
        ["twofold"] = ["saffron", "indigo", "gold"],
        ["bitterbloods"] = ["skyBlue", "yellow", "orange"],
        ["catfolk"] = ["tan", "russet", "cream", "gold"],
    };

    /// <summary>
    /// The skin, eye and hair colours of each default race, the commonest first
    /// (society-generation.md section 9.2), from the "Appearance" part of its entry in
    /// races-basis.md. Where that part names no colour, the colours are a first assignment.
    /// </summary>
    private static readonly Dictionary<string, (string[] Skin, string[] Eyes, string[] Hair)> DefaultLooks = new()
    {
        ["northmen"] = (["fairNeutral", "ruddyFair", "veryFairCool"], ["blue", "grey", "green"], ["flaxen", "goldenBlond", "sandy", "lightBrown", "copperRed", "auburn"]),
        ["midlanders"] = (
            ["fairNeutral", "lightBeigeWarm", "ruddyFair", "olive", "veryFairCool"],
            ["earthBrown", "clearBrown", "blue", "grey", "hazelGreen", "green", "amber", "jet"],
            ["darkBrown", "lightBrown", "chestnut", "sandy", "black", "goldenBlond", "softBlack", "auburn", "copperRed", "flaxen"]),
        ["saltroadFolk"] = (["redBrown", "lightBrownGolden", "deepRedBrown"], ["earthBrown", "green", "amber"], ["black", "softBlack", "darkBrown"]),
        ["sunlanders"] = (["darkBrownWarm", "deepBrownCool"], ["earthBrown", "jet"], ["black"]),
        ["grassRiders"] = (["weatheredBronze", "goldenTan"], ["earthBrown", "jet"], ["black"]),
        ["rainkeepers"] = (["mediumBrownNeutral", "lightBrownGolden", "darkBrownWarm"], ["earthBrown", "jet"], ["black", "softBlack"]),
        ["canalFolk"] = (["goldenTan", "lightBeigeWarm"], ["earthBrown", "jet"], ["black"]),
        ["elf"] = (["fairNeutral", "veryFairCool", "mediumBrownNeutral", "darkBrownWarm"], ["green", "gold", "grey"], ["darkBrown", "chestnut", "silverWhite", "black"]),
        ["dwarf"] = (["seamedRuddy", "seamedBrown"], ["earthBrown", "clearBrown", "grey"], ["darkBrown", "black", "auburn", "copperRed", "chestnut"]),
        ["halfling"] = (["fairNeutral", "ruddyFair", "lightBeigeWarm"], ["clearBrown", "hazelGreen", "blue"], ["darkBrown", "lightBrown", "sandy"]),
        ["gnome"] = (["fairNeutral", "lightBeigeWarm"], ["grey", "clearBrown"], ["snowWhite"]),
        ["orc"] = (["greyGreen", "deepOlive", "dunBrown"], ["yellow", "rustBrown"], ["black"]),
        ["hoarkin"] = (["frostPale"], ["rimmedPaleGrey"], ["snowWhite", "ashGrey"]),
        ["hearthbloods"] = (["flushedCopper"], ["emberDark"], ["black", "darkRed"]),
        ["widegaze"] = (["tawny"], ["barPupilGold"], ["sandy", "lightBrown", "darkBrown"]),
        ["amberbloods"] = (["resinFreckledGold"], ["beadAmber"], ["chestnut", "copperRed", "barkBrown"]),
        ["brinefolk"] = (["shellGreyWhite"], ["veryLightGrey", "veryLightGreen"], ["saltPale"]),
        ["duskreaders"] = (["deepBrownGrey"], ["allBlack"], ["black"]),
        // The Noonfolk have no hair at all.
        ["noonfolk"] = (["copperBrownGreenVeined", "deepOliveGreenVeined"], ["green", "gold"], []),
        ["boughwalkers"] = (["darkBrownWarm", "deepRedBrown"], ["hazelGreen"], ["black"]),
        ["shoalfolk"] = (["greyCastBrown", "greenCastBrown"], ["earthBrown", "jet"], ["black"]),
        ["swiftborn"] = (["olive", "mediumBrownNeutral", "deepOlive"], ["earthBrown", "clearBrown", "hazelGreen"], ["ringedDarkAndPale"]),
        // Bred from prisoners of many peoples: skin and hair of every human kind, and always the same eyes.
        ["flinchless"] = (
            ["fairNeutral", "lightBeigeWarm", "olive", "lightBrownGolden", "mediumBrownNeutral", "veryFairCool", "ruddyFair", "goldenTan", "weatheredBronze", "redBrown", "darkBrownWarm", "deepBrownCool"],
            ["silverGrey"],
            ["darkBrown", "black", "lightBrown", "chestnut", "softBlack", "sandy", "goldenBlond", "flaxen", "copperRed", "auburn"]),
        ["lanternkin"] = (["clearPale"], ["lightGreyBlue"], ["ashGrey"]),
        ["stillfaces"] = (["tawnyGrey"], ["earthBrown", "jet"], ["brindledBrownGrey"]),
        ["twofold"] = (["mediumBrownNeutral", "darkBrownWarm"], ["earthBrown", "jet"], ["black"]),
        ["bitterbloods"] = (["oliveBrownBrightPatched"], ["yellowRingedDark"], ["black"]),
        ["catfolk"] = (
            ["lightBeigeWarm", "tawny", "fairNeutral", "redBrown", "lightBrownGolden", "darkBrownWarm", "smokeGrey", "deepBrownCool"],
            ["slitPupilAmber", "slitPupilGold", "slitPupilGreen", "slitPupilCopper", "slitPupilPaleBlue", "oddSlitPupilEyes"],
            ["black", "darkBrown", "sandy", "copperRed", "patchedTwoColour", "ashGrey", "snowWhite"]),
    };

    /// <summary>The human races of the default list (society-generation.md Appendix A): its first seven.</summary>
    private static readonly HashSet<string> DefaultHumanRaces =
        ["northmen", "midlanders", "saltroadFolk", "sunlanders", "grassRiders", "rainkeepers", "canalFolk"];

    /// <summary>
    /// The name style of each default race (society-generation.md Appendix A). A first
    /// assignment: Common for the human races and the races that are their kin or live among
    /// them, Exotic for the Elves and the races of the forest, the water and the gods, Dark for
    /// the Orcs and the races of harsh land, night and poison.
    /// </summary>
    private static readonly Dictionary<string, NameStyle> DefaultNameStyles = new()
    {
        ["northmen"] = NameStyle.Common,
        ["midlanders"] = NameStyle.Common,
        ["saltroadFolk"] = NameStyle.Common,
        ["sunlanders"] = NameStyle.Common,
        ["grassRiders"] = NameStyle.Common,
        ["rainkeepers"] = NameStyle.Common,
        ["canalFolk"] = NameStyle.Common,
        ["elf"] = NameStyle.Exotic,
        ["dwarf"] = NameStyle.Common,
        ["halfling"] = NameStyle.Common,
        ["gnome"] = NameStyle.Common,
        ["orc"] = NameStyle.Dark,
        ["hoarkin"] = NameStyle.Common,
        ["hearthbloods"] = NameStyle.Dark,
        ["widegaze"] = NameStyle.Dark,
        ["amberbloods"] = NameStyle.Exotic,
        ["brinefolk"] = NameStyle.Dark,
        ["duskreaders"] = NameStyle.Dark,
        ["noonfolk"] = NameStyle.Exotic,
        ["boughwalkers"] = NameStyle.Exotic,
        ["shoalfolk"] = NameStyle.Exotic,
        ["swiftborn"] = NameStyle.Common,
        ["flinchless"] = NameStyle.Common,
        ["lanternkin"] = NameStyle.Common,
        ["stillfaces"] = NameStyle.Exotic,
        ["twofold"] = NameStyle.Exotic,
        ["bitterbloods"] = NameStyle.Dark,
        ["catfolk"] = NameStyle.Exotic,
    };

    /// <summary>The height modifier of a race that only lives from a height and up.</summary>
    public static IReadOnlyList<HeightFactorPoint> OnlyFrom(double heightM) => [new(heightM, 0), new(heightM, 1)];

    /// <summary>The height modifier of a race that only lives below a height.</summary>
    public static IReadOnlyList<HeightFactorPoint> OnlyBelow(double heightM) => [new(heightM, 1), new(heightM, 0)];

    /// <summary>
    /// The default list (society-generation.md Appendix A): 28 races, all on. Seven are human
    /// peoples; there is no plain human race. Each frequency is the habitat weight of the race
    /// in the biome (0 avoided, 1 tolerated, 2 good, 3 native) times how common the race is in
    /// the world. Five races have a height modifier; the height does not matter to the others.
    /// </summary>
    public static IReadOnlyList<Race> All { get; } =
    [
        // The Volcano has no column: a seventeenth weight is the one on a Volcano, and only the Dwarves have one.
        //                                    common   Ice Tun CSt Bor CDs TGr WSh TMx TBl TRn HDs Thn Sav TDf TRf Mgv
        Make("northmen", "Northmen", 3, /*          */ 1, 2, 1, 3, 0, 1, 0, 3, 1, 2, 0, 0, 0, 0, 0, 0),
        Make("midlanders", "Midlanders", 5, /*      */ 0, 0, 1, 1, 0, 3, 2, 2, 3, 2, 0, 0, 0, 0, 0, 0),
        Make("saltroadFolk", "Saltroad folk", 3, /* */ 0, 0, 0, 0, 2, 1, 2, 0, 0, 0, 3, 3, 2, 1, 0, 0),
        Make("sunlanders", "Sunlanders", 4, /*      */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 3, 2, 1),
        Make("grassRiders", "Grass riders", 3, /*   */ 0, 1, 3, 1, 2, 3, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0),
        Make("rainkeepers", "Rainkeepers", 4, /*    */ 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 2, 3, 2, 2),
        Make("canalFolk", "Canal folk", 5, /*       */ 0, 0, 1, 0, 0, 2, 1, 2, 3, 3, 0, 0, 0, 2, 1, 1),
        Make("elf", "Elves", 2, /*                  */ 0, 0, 0, 2, 0, 1, 1, 3, 3, 3, 0, 0, 0, 1, 2, 0) with { HeightModifier = OnlyBelow(200) },
        Make("dwarf", "Dwarves", 2.3, /*            */ 1, 2, 1, 2, 1, 1, 1, 2, 1, 1, 0, 0, 0, 0, 0, 0, /* Volcano */ 3) with { HeightModifier = OnlyFrom(200) },
        Make("halfling", "Halflings", 2, /*         */ 0, 0, 1, 1, 0, 3, 3, 2, 2, 1, 0, 0, 1, 1, 1, 0),
        Make("gnome", "Gnomes", 1, /*               */ 0, 1, 1, 2, 1, 1, 2, 2, 3, 1, 0, 1, 1, 1, 0, 0),
        Make("orc", "Orcs", 2, /*                   */ 0, 1, 3, 1, 2, 2, 2, 1, 1, 1, 2, 2, 2, 1, 0, 0),
        Make("hoarkin", "Hoarkin", 1, /*            */ 3, 2, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0),
        Make("hearthbloods", "Hearthbloods", 0.5, 2, 3, 1, 2, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0) with { HeightModifier = [new(100, 0.5), new(400, 1)] },
        Make("widegaze", "Widegaze", 1, /*          */ 0, 0, 3, 0, 1, 3, 0, 0, 0, 0, 0, 1, 2, 0, 0, 0) with { HeightModifier = [new(300, 1), new(500, 0)] },
        Make("amberbloods", "Amberbloods", 1, /*    */ 0, 0, 0, 3, 0, 0, 0, 3, 2, 2, 0, 0, 0, 0, 0, 0),
        Make("brinefolk", "Brinefolk", 1, /*        */ 0, 0, 1, 0, 3, 0, 0, 0, 0, 0, 2, 1, 0, 0, 0, 1),
        Make("duskreaders", "Duskreaders", 1, /*    */ 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 3, 2, 1, 0, 0, 0),
        Make("noonfolk", "Noonfolk", 1, /*          */ 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 2, 3, 3, 1, 0, 0),
        Make("boughwalkers", "Boughwalkers", 1, /*  */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 2, 3, 1),
        Make("shoalfolk", "Shoalfolk", 1, /*        */ 0, 0, 0, 1, 0, 0, 1, 0, 0, 2, 0, 0, 0, 1, 1, 3) with { HeightModifier = [new(20, 1), new(80, 0)] },
        Make("swiftborn", "Swiftborn", 1, /*        */ 0, 0, 0, 0, 0, 2, 3, 1, 2, 0, 0, 1, 1, 0, 0, 0),
        Make("flinchless", "Flinchless", 0.5, /*    */ 0, 0, 1, 0, 0, 2, 2, 1, 2, 0, 0, 0, 1, 0, 0, 0),
        Make("lanternkin", "Lanternkin", 0.5, /*    */ 0, 0, 0, 0, 0, 1, 1, 1, 1, 2, 0, 0, 1, 2, 2, 1),
        Make("stillfaces", "Stillfaces", 1, /*      */ 0, 0, 0, 2, 0, 0, 1, 3, 2, 1, 0, 0, 0, 0, 0, 0),
        Make("twofold", "Twofold", 1, /*            */ 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 2, 1),
        Make("bitterbloods", "Bitterbloods", 0.5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 3, 3),
        Make("catfolk", "Catfolk", 1, /*            */ 0, 0, 1, 0, 1, 2, 1, 1, 1, 1, 2, 2, 3, 2, 2, 1),
    ];

    /// <summary>
    /// A race from its habitat weight per biome (in the order of <see cref="Biome"/>) and how
    /// common it is. The weight on a Volcano, the last one, can be left out: it is then 0.
    /// </summary>
    private static Race Make(string id, string name, double common, params int[] habitat)
    {
        // Rounded, so that 3 · 2.3 is 6.9 and not 6.8999999999999995.
        double F(int k) => Math.Round(common * habitat[k], 10);
        return habitat.Length is not (16 or 17)
            ? throw new ArgumentException($"The race {id} needs one habitat weight per biome; the one on a Volcano can be left out.", nameof(habitat))
            : new(id, name, true, new PerBiome<double>(
            F(0), F(1), F(2), F(3), F(4), F(5), F(6), F(7), F(8), F(9), F(10), F(11), F(12), F(13), F(14), F(15),
            habitat.Length == 17 ? F(16) : 0))
            {
                Human = DefaultHumanRaces.Contains(id),
                NameStyle = DefaultNameStyles[id],
                FactionLeaning = DefaultLeanings[id],
                AppreciatedRaces = DefaultRelations[id].Appreciated,
                HatedRaces = DefaultRelations[id].Hated,
                FavouriteColours = DefaultFavouriteColours[id],
                SkinColours = DefaultLooks[id].Skin,
                EyeColours = DefaultLooks[id].Eyes,
                HairColours = DefaultLooks[id].Hair,
                Description = DefaultTexts.Of(DefaultTexts.Races, id).Description,
                Lore = DefaultTexts.Of(DefaultTexts.Races, id).Lore,
            };
    }
}
