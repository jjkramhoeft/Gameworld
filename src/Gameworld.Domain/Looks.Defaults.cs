using static Gameworld.Domain.AccessoryKind;
using static Gameworld.Domain.RaceId;
using static Gameworld.Domain.Sex;
using static Gameworld.Domain.WealthLevel;
using static Gameworld.Domain.Worn;

namespace Gameworld.Domain;

// The default lists of the portrait components (society-generation.md section 9): the entries
// of docs/research/portrait-components.md that a race of the default list uses, in the order
// of that note, with its names in sentence case. Who wears a hairstyle, an outfit or an
// accessory follows the column "Worn by" of the note and its tables by race (sections 9.3 and
// 11.2). It is the judgement of society-generation.md section 9: starting values, not tuned.

/// <summary>Who wears what, in the short form the default lists are written in.</summary>
internal static class Worn
{
    /// <summary>The races that dress as the Midlanders do: the Midlanders and the races whose entry in races-basis.md names no dress of its own.</summary>
    internal static readonly RaceId[] Midland = [Midlanders, Flinchless, Stillfaces, Amberbloods];

    /// <summary>The races that wear the dress of a trade of the ploughed lands: the habit, the apron, the mail.</summary>
    internal static readonly RaceId[] Trades = [Northmen, Midlanders, Flinchless, Stillfaces, Amberbloods, Swiftborn];

    /// <summary>The races whose entry in races-basis.md names no hairstyle: they wear the plain ones.</summary>
    internal static readonly RaceId[] PlainHair = [Amberbloods, Brinefolk, Duskreaders, Flinchless, Lanternkin, Stillfaces, Catfolk];

    /// <summary>The races whose destitute wear rags: those whose dress is not the mark of the race.</summary>
    internal static readonly RaceId[] Ragged =
    [
        Northmen, Midlanders, SaltroadFolk, Sunlanders, GrassRiders, Rainkeepers, CanalFolk,
        Halfling, Gnome, Orc, Amberbloods, Swiftborn, Flinchless, Stillfaces, Catfolk,
    ];

    internal static WornBy By(
        Sex? sex = null, RaceId[]? races = null, WealthLevel from = Destitute, WealthLevel to = Rich,
        VocationId[]? vocations = null, int? fromAge = null, int? toAge = null, bool? married = null) => new()
        {
            Sex = sex,
            Races = races ?? [],
            LowestWealth = from,
            HighestWealth = to,
            Vocations = vocations ?? [],
            LowestAge = fromAge,
            HighestAge = toAge,
            Married = married,
        };
}

public sealed partial record SkinColour
{
    /// <summary>The default list: 32 skin colours, twelve human tones and twenty of the other races.</summary>
    public static IReadOnlyList<SkinColour> All { get; } =
    [
        // The human tones, from light to dark
        new("veryFairCool", "Very fair, cool", "very fair skin with a cool pink undertone, lightly freckled"),
        new("fairNeutral", "Fair, neutral", "fair skin with a neutral ivory undertone"),
        new("ruddyFair", "Ruddy fair", "fair skin with a ruddy, wind-reddened flush across the cheeks and nose"),
        new("lightBeigeWarm", "Light beige, warm", "light beige skin with a warm yellow undertone"),
        new("olive", "Olive", "light olive skin, a light brown with a muted green-grey undertone"),
        new("goldenTan", "Golden tan", "golden-tan skin with a warm yellow-gold undertone"),
        new("weatheredBronze", "Weathered bronze", "sun-weathered bronze skin with a warm red-brown cast, creased at the eyes"),
        new("lightBrownGolden", "Light brown, golden", "light brown skin with a warm golden undertone"),
        new("redBrown", "Red-brown", "medium red-brown skin with a warm copper undertone"),
        new("mediumBrownNeutral", "Medium brown, neutral", "medium brown skin with a neutral undertone"),
        new("darkBrownWarm", "Dark brown, warm", "dark brown skin with a warm red undertone"),
        new("deepBrownCool", "Deep brown, cool", "very deep brown skin, near black, with a cool blue sheen in the highlights"),
        // The tones of single races
        new("deepRedBrown", "Deep red-brown", "deep red-brown skin with a warm copper undertone"),
        new("deepOlive", "Deep olive", "deep olive skin, a medium brown with a muted green undertone"),
        new("seamedRuddy", "Seamed ruddy", "ruddy, wind-reddened skin, thick and deeply creased like worked leather"),
        new("seamedBrown", "Seamed brown", "medium brown skin, thick and deeply creased like worked leather"),
        new("greyGreen", "Grey-green", "dull grey-green skin, the colour of weathered slate with a moss cast"),
        new("dunBrown", "Dun brown", "dull grey-brown skin with no warmth in it"),
        new("frostPale", "Frost pale", "very pale white skin with a cold cast, shading to blue-grey at the lips, the eyelids, the nails and the tips of the ears"),
        new("flushedCopper", "Flushed copper", "flushed copper-red skin, as if just in from a hard run"),
        new("tawny", "Tawny", "tawny skin, a light yellow-brown"),
        new("resinFreckledGold", "Resin-freckled gold", "brown-gold skin scattered with small freckles the colour of clear amber resin"),
        new("shellGreyWhite", "Shell grey-white", "smooth grey-white skin with the faint pearly sheen of the inside of a shell"),
        new("deepBrownGrey", "Deep brown, grey", "deep brown skin with a cool grey undertone"),
        new("copperBrownGreenVeined", "Copper-brown, green-veined", "copper-brown skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms"),
        new("deepOliveGreenVeined", "Deep olive, green-veined", "deep olive skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms"),
        new("greyCastBrown", "Grey-cast brown", "smooth medium brown skin with a grey cast and a faint oiled sheen"),
        new("greenCastBrown", "Green-cast brown", "smooth medium brown skin with a green cast and a faint oiled sheen"),
        new("clearPale", "Clear pale", "very pale, thin skin that seems almost clear, with a faint blue-green tracery of veins at the wrists, the throat and the temples"),
        new("tawnyGrey", "Tawny-grey", "tawny-grey skin, a light yellow-brown dulled with grey"),
        new("oliveBrownBrightPatched", "Olive-brown, bright-patched", "dark olive-brown skin broken by patches of bright colour, sky blue and sulphur yellow, across the throat, the shoulders and the outer arms"),
        new("smokeGrey", "Smoke grey", "smooth, even grey skin with a cool cast, the colour of wood smoke"),
    ];
}

public sealed partial record EyeColour
{
    /// <summary>The default list: 27 eye colours, eight human ones and nineteen of the other races.</summary>
    public static IReadOnlyList<EyeColour> All { get; } =
    [
        // The human colours
        new("blue", "Blue", "clear blue eyes"),
        new("grey", "Grey", "clear grey eyes"),
        new("green", "Green", "green eyes"),
        new("hazelGreen", "Hazel-green", "hazel-green eyes, green at the rim and brown around the pupil"),
        new("clearBrown", "Clear brown", "clear light brown eyes"),
        new("earthBrown", "Earth brown", "dark brown eyes"),
        new("jet", "Jet", "eyes so dark that iris and pupil read as one black"),
        new("amber", "Amber", "amber eyes, a clear golden brown"),
        // The colours of single races
        new("gold", "Gold", "clear gold eyes"),
        new("yellow", "Yellow", "small yellow eyes"),
        new("rustBrown", "Rust brown", "small red-brown eyes"),
        new("rimmedPaleGrey", "Rimmed pale grey", "pale grey eyes with a dark rim around the iris"),
        new("emberDark", "Ember dark", "dark eyes with a ruddy light in them, like a coal seen through ash"),
        new("barPupilGold", "Bar-pupil gold", "pale gold eyes whose pupil is a dark horizontal bar, level with the ground"),
        new("beadAmber", "Bead amber", "amber-gold eyes that catch the light like a bead of resin held to the sun"),
        new("veryLightGrey", "Very light grey", "very light grey eyes, almost without colour"),
        new("veryLightGreen", "Very light green", "very light green eyes, almost without colour"),
        new("allBlack", "All black", "large eyes that are wholly black from lid to lid, with no white and no iris, glossy as wet stone"),
        new("silverGrey", "Silver-grey", "pale silver-grey eyes"),
        new("lightGreyBlue", "Light grey-blue", "light grey-blue eyes"),
        new("yellowRingedDark", "Yellow-ringed dark", "dark eyes with a narrow yellow ring around the iris"),
        // The Catfolk: the slit pupil is part of the colour
        new("slitPupilAmber", "Slit-pupil amber", "bright amber eyes whose pupil is a narrow upright slit, like a cat's"),
        new("slitPupilGold", "Slit-pupil gold", "bright gold eyes whose pupil is a narrow upright slit, like a cat's"),
        new("slitPupilCopper", "Slit-pupil copper", "bright copper eyes, a red-gold, whose pupil is a narrow upright slit, like a cat's"),
        new("slitPupilGreen", "Slit-pupil green", "bright green eyes whose pupil is a narrow upright slit, like a cat's"),
        new("slitPupilPaleBlue", "Slit-pupil pale blue", "bright pale blue eyes whose pupil is a narrow upright slit, like a cat's"),
        new("oddSlitPupilEyes", "Odd slit-pupil eyes", "one bright amber eye and one bright pale blue eye, each with a pupil that is a narrow upright slit, like a cat's"),
    ];
}

public sealed partial record HairColour
{
    /// <summary>The default list: 23 hair colours. Ten are the base colours, four those of age and nine those of single races.</summary>
    public static IReadOnlyList<HairColour> All { get; } =
    [
        // The base colours
        new("black", "Black", "jet black hair with a faint blue sheen") { Greying = "greyingDark" },
        new("softBlack", "Soft black", "off-black hair that shows dark brown in sunlight") { Greying = "greyingDark" },
        new("darkBrown", "Dark brown", "dark brown hair") { Greying = "greyingDark" },
        new("chestnut", "Chestnut", "chestnut brown hair with a reddish cast") { Greying = "greyingDark" },
        new("lightBrown", "Light brown", "light ash-brown hair") { Greying = "greyingDark" },
        new("sandy", "Sandy", "sandy dark-blond hair") { Greying = "greyingFair" },
        new("goldenBlond", "Golden blond", "golden blond hair") { Greying = "greyingFair" },
        new("flaxen", "Flaxen", "pale flaxen blond hair, the colour of dry straw") { Greying = "greyingFair" },
        new("copperRed", "Copper red", "bright copper-red hair") { Greying = "greyingFair" },
        new("auburn", "Auburn", "dark auburn hair, red-brown") { Greying = "greyingFair" },
        // The colours of age
        new("greyingDark", "Greying dark", "dark hair streaked with grey at the temples and through the length") { Greying = "ironGrey" },
        new("greyingFair", "Greying fair", "faded blond or red hair turning ash-white at the temples") { Greying = "white" },
        new("ironGrey", "Iron grey", "fully iron-grey hair") { Greying = "white" },
        new("white", "White", "thin white hair of old age"),
        // The colours of single races. Not from age: they do not grey.
        new("silverWhite", "Silver-white", "smooth, shining silver-white hair on a young face"),
        new("ashGrey", "Ash grey", "pale ash-grey hair, even in colour from root to tip, on a young face"),
        new("snowWhite", "Snow white", "dense pure white hair with no yellow in it, on an unlined face"),
        new("darkRed", "Dark red", "deep dark red hair, near black in shadow and wine-red in the light") { Greying = "greyingDark" },
        new("barkBrown", "Bark brown", "dull grey-brown hair, the colour of tree bark") { Greying = "greyingDark" },
        new("saltPale", "Salt pale", "pale, stiff hair bleached almost white, with a dull straw cast"),
        new("ringedDarkAndPale", "Ringed dark and pale", "long hair banded along its whole length in rings of dark brown and pale blond, each ring a hand's width"),
        new("brindledBrownGrey", "Brindled brown-grey", "thick hair streaked unevenly in brown and grey"),
        new("patchedTwoColour", "Patched two-colour", "hair of two colours, black broken by uneven patches and streaks of ginger"),
    ];
}

public sealed partial record Hairstyle
{
    /// <summary>The default list: 46 hairstyles, all on. Every default race has one for each sex.</summary>
    public static IReadOnlyList<Hairstyle> All { get; } =
    [
        // Women
        Make("looseWithCirclet", "Loose with circlet", By(Female, [Midlanders, Flinchless, Elf], toAge: 30, married: false)),
        Make("singleBackBraid", "Single back braid", By(Female, [Northmen, Midlanders, GrassRiders, Rainkeepers, Swiftborn, .. PlainHair])),
        Make("twinLongPlaits", "Twin long plaits", By(Female, [Midlanders, Flinchless], from: Comfortable, toAge: 35)),
        Make("crownBraid", "Crown braid", By(Female, [Northmen, Midlanders, Flinchless], to: Comfortable)),
        Make("knottedTail", "Knotted tail", By(Female, [Northmen])),
        Make("veilAndWimple", "Veil and wimple", By(Female, [Midlanders, Flinchless], from: Common, married: true)),
        Make("nettedSideCoils", "Netted side coils", By(Female, [Midlanders, Flinchless], from: Rich)),
        Make("napeKnot", "Nape knot", By(Female, [SaltroadFolk, .. PlainHair])),
        Make("tieredCurls", "Tiered curls", By(Female, [SaltroadFolk], from: Rich)),
        Make("bluntBraidedWig", "Blunt braided wig", By(races: [SaltroadFolk], from: Comfortable)),
        Make("beadedCornrows", "Beaded cornrows", By(races: [Sunlanders, Shoalfolk])),
        Make("ochrePlaits", "Ochre plaits", By(Female, [Sunlanders], fromAge: 13)),
        Make("shavedHead", "Shaved head", By(Female, [SaltroadFolk, Sunlanders])),
        Make("tallHeadwrap", "Tall headwrap", By(Female, [Sunlanders], married: true)),
        Make("pinnedHighKnot", "Pinned high knot", By(Female, [CanalFolk])),
        Make("trailingCourtHair", "Trailing court hair", By(Female, [CanalFolk], from: Rich)),
        Make("floweredBraid", "Flowered braid", By(Female, [Rainkeepers])),
        Make("wingedHorns", "Winged horns", By(Female, [GrassRiders], from: Comfortable, married: true)),
        Make("croppedShort", "Cropped short", By(Female, [Hearthbloods, Shoalfolk, Flinchless, Catfolk])),
        Make("halfUpSideBraids", "Half-up side braids", By(Female, [Elf, Midlanders], from: Comfortable)),
        // Men
        Make("shortCrop", "Short crop", By(Male, [Midlanders, SaltroadFolk, Hearthbloods, Shoalfolk, .. PlainHair])),
        Make("bowlCrop", "Bowl crop", By(Male, [Midlanders, Flinchless])),
        Make("chinLengthBob", "Chin-length bob", By(Male, [Midlanders, Flinchless], from: Common)),
        Make("tonsure", "Tonsure", By(Male, [Midlanders, Flinchless], vocations: [VocationId.Priest, VocationId.Scribe])),
        Make("longAndLoose", "Long and loose", By(Male, [Northmen, Midlanders, Swiftborn, .. PlainHair])),
        Make("topknot", "Topknot", By(Male, [CanalFolk])),
        Make("shavedCrownWithSideBraids", "Shaved crown with side braids", By(Male, [GrassRiders])),
        Make("bareScalp", "Bare scalp", By(Male, [SaltroadFolk, Sunlanders])),
        Make("warriorBraids", "Warrior braids", By(Male, [Sunlanders], toAge: 35)),
        Make("oiledRinglets", "Oiled ringlets", By(Male, [SaltroadFolk], from: Comfortable)),
        // Written for single races
        Make("combedLongWithBraidedBeard", "Combed long with braided beard", By(Male, [Northmen])),
        Make("patternShavedScalp", "Pattern-shaved scalp", By(races: [Sunlanders])),
        Make("clayAndBeadCrown", "Clay and bead crown", By(races: [Sunlanders], from: Comfortable)),
        Make("oiledLongHair", "Oiled long hair", By(races: [Rainkeepers, Twofold])),
        Make("longAndSweptBack", "Long and swept back", By(races: [Elf])),
        Make("ringedBeardBraids", "Ringed beard braids", By(races: [Dwarf])),
        Make("curlyMop", "Curly mop", By(races: [Halfling])),
        Make("whiteTufts", "White tufts", By(races: [Gnome])),
        Make("pointedCap", "Pointed cap", By(races: [Gnome])),
        Make("coarseCrest", "Coarse crest", By(races: [Orc])),
        Make("roughKnot", "Rough knot", By(races: [Orc])),
        Make("denseCloseCrop", "Dense close crop", By(races: [Hoarkin])),
        Make("hardTieBack", "Hard tie-back", By(races: [Widegaze])),
        Make("hairless", "Hairless", By(races: [Noonfolk])),
        Make("flatSkullBraids", "Flat skull braids", By(races: [Boughwalkers])),
        Make("oiledSlickBack", "Oiled slick-back", By(races: [Bitterbloods])),
    ];
}

public sealed partial record Outfit
{
    /// <summary>The default list: 72 outfits, all on. Every default race has one for each sex at each wealth.</summary>
    public static IReadOnlyList<Outfit> All { get; } =
    [
        // Women
        Make("kirtleAndApron", "Kirtle and apron", By(Female, Midland, from: Poor, to: Common), "grey", "white"),
        Make("strapDressAndBrooches", "Strap dress and brooches", By(Female, [Northmen], from: Poor)),
        Make("sidelessSurcoat", "Sideless surcoat", By(Female, Midland, from: Rich)),
        Make("highBeltedGown", "High-belted gown", By(Female, Midland, from: Comfortable)),
        Make("queensMantle", "Queen's mantle", By(Female, Midland, from: Rich, vocations: [VocationId.Noble])),
        Make("nunsHabit", "Nun's habit", By(Female, Trades, vocations: [VocationId.Priest]), "black", "white"),
        Make("furParka", "Fur parka", By(races: [Northmen], vocations: [VocationId.Hunter, VocationId.Fisher]), "brown", "cream"),
        Make("bandedHerderTunic", "Banded herder tunic", By(races: [Northmen], vocations: [VocationId.Herder])),
        Make("pinnedTunicAndWrap", "Pinned tunic and wrap", By(Female, [Swiftborn])),
        Make("priestessWhites", "Priestess whites", By(Female, [Swiftborn], vocations: [VocationId.Priest]), "white", "purple"),
        Make("jewelledCourtCollar", "Jewelled court collar", By(Female, [SaltroadFolk], from: Rich), accent: "gold"),
        Make("linenSheathAndBroadCollar", "Linen sheath and broad collar", By(Female, [SaltroadFolk], from: Comfortable), "white", "blue"),
        Make("desertBodyWrap", "Desert body wrap", By(Female, [SaltroadFolk])),
        Make("courtKaftan", "Court kaftan", By(races: [SaltroadFolk], from: Rich)),
        Make("wrappedRidingCoat", "Wrapped riding coat", By(races: [GrassRiders])),
        Make("drapedSari", "Draped sari", By(Female, [Rainkeepers])),
        Make("jacketAndHighSkirt", "Jacket and high skirt", By(Female, [CanalFolk], from: Comfortable)),
        Make("layeredCourtRobes", "Layered court robes", By(Female, [CanalFolk], from: Rich)),
        Make("fieldJacketAndStrawHat", "Field jacket and straw hat", By(races: [CanalFolk], to: Common), "cream", "tan"),
        Make("breastClothAndSarong", "Breast cloth and sarong", By(Female, [Rainkeepers])),
        Make("wrapperAndBlouse", "Wrapper and blouse", By(Female, [Sunlanders], from: Poor, to: Comfortable)),
        Make("stripWovenRoyalCloth", "Strip-woven royal cloth", By(races: [Sunlanders], from: Rich)),
        Make("redHerderCloth", "Red herder cloth", By(races: [Sunlanders], to: Common), "red"),
        Make("healersGownAndSatchel", "Healer's gown and satchel", By(Female, Trades, vocations: [VocationId.Healer]), "cream", "white"),
        Make("huntersHoodAndJerkin", "Hunter's hood and jerkin", By(races: Trades, vocations: [VocationId.Hunter, VocationId.Forester]), "olive", "brown"),
        Make("sorceressRobe", "Sorceress robe", By(Female, Trades, from: Common, vocations: [VocationId.Mage, VocationId.Seer])),
        Make("paddedCoatAndMailShirt", "Padded coat and mail shirt", By(Female, Trades, vocations: [VocationId.Soldier, VocationId.Guard, VocationId.Bandit]), "cream", "grey"),
        Make("beggarsRags", "Beggar's rags", By(races: Ragged, to: Destitute), "brown"),
        Make("playersMotley", "Player's motley", By(races: Trades, vocations: [VocationId.Entertainer])),
        // Men
        Make("fieldTunicAndHood", "Field tunic and hood", By(Male, Midland, from: Poor, to: Common), "brown", "cream"),
        Make("smithsLeatherApron", "Smith's leather apron", By(races: [.. Trades, Dwarf], vocations: [VocationId.Smith, VocationId.Smelter]), "brown", "cream"),
        Make("minersHoodAndSeatLeather", "Miner's hood and seat leather", By(races: [.. Trades, Dwarf], vocations: [VocationId.Miner, VocationId.Quarryman]), "cream", "brown"),
        Make("furredGownAndWoundHood", "Furred gown and wound hood", By(Male, Midland, from: Comfortable)),
        Make("doubletAndHose", "Doublet and hose", By(Male, Midland, from: Comfortable, toAge: 40)),
        Make("kingsMantleAndCrown", "King's mantle and crown", By(Male, Midland, from: Rich, vocations: [VocationId.Noble])),
        Make("monksHabit", "Monk's habit", By(Male, Trades, vocations: [VocationId.Priest, VocationId.Scribe, VocationId.Scholar]), "brown"),
        Make("mailAndSurcoat", "Mail and surcoat", By(Male, Midland, from: Comfortable, vocations: [VocationId.Noble, VocationId.Soldier])),
        Make("paddedJackAndKettleHat", "Padded jack and kettle hat", By(Male, Trades, vocations: [VocationId.Guard, VocationId.Soldier]), "cream", "grey"),
        Make("lamellarCoat", "Lamellar coat", By(Male, [GrassRiders, CanalFolk], vocations: [VocationId.Soldier, VocationId.Guard])),
        Make("shoulderPinnedCloakAndTunic", "Shoulder-pinned cloak and tunic", By(Male, [Northmen], from: Poor)),
        Make("citizensToga", "Citizen's toga", By(Male, [Swiftborn], from: Common), "white"),
        Make("oneShoulderWorkTunic", "One-shoulder work tunic", By(Male, [Swiftborn], to: Common), "cream"),
        Make("linenKiltAndBroadCollar", "Linen kilt and broad collar", By(Male, [SaltroadFolk]), "white"),
        Make("veilTurbanAndRobe", "Veil-turban and robe", By(Male, [SaltroadFolk]), "indigo", "white"),
        Make("waistClothAndShoulderCloth", "Waist cloth and shoulder cloth", By(Male, [Rainkeepers])),
        Make("officialsBadgeRobe", "Official's badge robe", By(Male, [CanalFolk], from: Comfortable, vocations: [VocationId.Official, VocationId.Scribe])),
        Make("wideSleevedGrandRobe", "Wide-sleeved grand robe", By(races: [SaltroadFolk, Sunlanders], from: Comfortable)),
        Make("crossedRobeAndSash", "Crossed robe and sash", By(races: [CanalFolk])),
        Make("wizardsRobeAndPointedHat", "Wizard's robe and pointed hat", By(Male, Trades, vocations: [VocationId.Mage, VocationId.Seer, VocationId.Alchemist]), "grey"),
        // Written for single races
        Make("guildCutTownDress", "Guild-cut town dress", By(races: Midland, from: Common, to: Comfortable)),
        Make("indigoWrappedCotton", "Indigo wrapped cotton", By(races: [Sunlanders]), "indigo"),
        Make("woodlandGreysAndGreens", "Woodland greys and greens", By(races: [Elf]), "forestGreen", "grey"),
        Make("thickWoolAndToolBelt", "Thick wool and tool belt", By(races: [Dwarf])),
        Make("brightWaistcoatAndWideHat", "Bright waistcoat and wide hat", By(races: [Halfling])),
        Make("manyPocketedCoat", "Many-pocketed coat", By(races: [Gnome])),
        Make("hideAndWonArmour", "Hide and won armour", By(races: [Orc]), "brown", "grey"),
        Make("singleSealskin", "Single sealskin", By(races: [Hoarkin]), "grey"),
        Make("kiltAndOpenVest", "Kilt and open vest", By(races: [Hearthbloods])),
        Make("plainLongCoatAndCutAwayHat", "Plain long coat and cut-away hat", By(races: [Widegaze]), "grey"),
        Make("paleWrappedLinen", "Pale wrapped linen", By(races: [Brinefolk]), "cream", "black"),
        Make("quiltedRobeAndClothMask", "Quilted robe and cloth mask", By(races: [Duskreaders]), "black"),
        Make("quiltedRobeAndHornVisor", "Quilted robe and horn visor", By(races: [Duskreaders]), "black"),
        Make("hipWrapBareBack", "Hip wrap, bare back", By(races: [Noonfolk])),
        Make("shortWrapsAndPouchBelts", "Short wraps and pouch belts", By(races: [Boughwalkers]), "brown"),
        Make("loinclothAndDiveBelt", "Loincloth and dive belt", By(races: [Shoalfolk]), "cream"),
        Make("hoodLongSleevesAndGloves", "Hood, long sleeves and gloves", By(races: [Lanternkin])),
        Make("wrappedCottonSaffronSash", "Wrapped cotton, saffron sash", By(races: [Twofold], toAge: 29), "cream", "saffron"),
        Make("wrappedCottonIndigoSash", "Wrapped cotton, indigo sash", By(races: [Twofold], fromAge: 30), "cream", "indigo"),
        Make("bareShoulderedHomeWrap", "Bare-shouldered home wrap", By(races: [Bitterbloods])),
        Make("glovesAndWaxedSkin", "Gloves and waxed skin", By(races: [Bitterbloods])),
        Make("looseTailSlitClothes", "Loose tail-slit clothes", By(races: [Catfolk])),
        Make("hoodAndBoundTail", "Hood and bound tail", By(races: [Catfolk], vocations: [VocationId.Merchant, VocationId.Official])),
    ];
}

public sealed partial record Accessory
{
    /// <summary>The default list: 51 accessories, all on, of eight kinds.</summary>
    public static IReadOnlyList<Accessory> All { get; } =
    [
        // Necklaces
        Make("amberAndGlassBeadString", "Amber and glass bead string", Necklace, By(Female, [Northmen])),
        Make("hammerAmulet", "Hammer amulet", Necklace, By(races: [Northmen])),
        Make("twistedNeckRing", "Twisted neck ring", Necklace, By(races: [Northmen, Midlanders, GrassRiders, Orc, Hearthbloods, Widegaze], from: Rich)),
        Make("toothAndBoneString", "Tooth and bone string", Necklace, By(races: [Sunlanders, Orc, Hoarkin, Amberbloods, Catfolk])),
        Make("blueGlazedBeadString", "Blue glazed bead string", Necklace, By(races: [SaltroadFolk], to: Common)),
        Make("cowrieShellString", "Cowrie shell string", Necklace, By(Female, [Sunlanders, Shoalfolk, Catfolk], to: Common)),
        Make("redCoralBeadCollar", "Red coral bead collar", Necklace, By(races: [Sunlanders], from: Rich)),
        Make("marriageThread", "Marriage thread", Necklace, By(Female, [Rainkeepers], married: true)),
        Make("silverAmuletCase", "Silver amulet case", Necklace, By(races: [SaltroadFolk], from: Common)),
        Make("chainOfOffice", "Chain of office", Necklace, By(Male, [Midlanders, Flinchless], from: Rich)),
        Make("ivoryAmuletString", "Ivory amulet string", Necklace, By(races: [Hoarkin])),
        // Earrings
        Make("plainHoopEarrings", "Plain hoop earrings", Earrings, By(races: [SaltroadFolk, Sunlanders, GrassRiders, Rainkeepers, Brinefolk, Noonfolk, Swiftborn, Bitterbloods])),
        Make("pearlDropEarrings", "Pearl drop earrings", Earrings, By(Female, [SaltroadFolk], from: Comfortable)),
        Make("filigreeFlowerEarrings", "Filigree flower earrings", Earrings, By(Female, [Rainkeepers], from: Comfortable)),
        Make("singleEarRing", "Single ear ring", Earrings, By(Male, [SaltroadFolk, GrassRiders])),
        // Bracelets
        Make("bronzeUpperArmBand", "Bronze upper-arm band", Bracelet, By(races: [Sunlanders, Rainkeepers, Dwarf, Orc, Hearthbloods, Catfolk])),
        Make("stackedGlassBangles", "Stacked glass bangles", Bracelet, By(Female, [SaltroadFolk, Rainkeepers], married: true)),
        Make("beastHeadBangle", "Beast-head bangle", Bracelet, By(races: [SaltroadFolk, Brinefolk], from: Rich)),
        Make("serpentArmlet", "Serpent armlet", Bracelet, By(Female, [SaltroadFolk], from: Comfortable)),
        Make("openBrassBangle", "Open brass bangle", Bracelet, By(races: [Sunlanders, Noonfolk, Catfolk])),
        // Rings
        Make("goldSignetRing", "Gold signet ring", Ring, By(races: [Midlanders, SaltroadFolk, Rainkeepers, Dwarf, Halfling, Gnome, Brinefolk, Flinchless], from: Rich)),
        Make("bronzeSealRing", "Bronze seal ring", Ring, By(races: [Midlanders, Dwarf, Halfling, Gnome, Flinchless], from: Common, to: Comfortable)),
        Make("claspedHandsRing", "Clasped-hands ring", Ring, By(races: [Midlanders, Halfling, Flinchless], married: true)),
        Make("cabochonStoneRing", "Cabochon stone ring", Ring, By(races: [Midlanders, Dwarf, Halfling, Gnome, Lanternkin, Bitterbloods], from: Rich)),
        Make("scarabSwivelRing", "Scarab swivel ring", Ring, By(races: [SaltroadFolk], from: Common)),
        Make("archersThumbRing", "Archer's thumb ring", Ring, By(races: [GrassRiders, CanalFolk])),
        // Brooches
        Make("bowFibula", "Bow fibula", Brooch, By(races: [Midlanders], to: Comfortable)),
        Make("ringBrooch", "Ring brooch", Brooch, By(races: [Midlanders, Halfling, Flinchless])),
        Make("penannularCloakBrooch", "Penannular cloak brooch", Brooch, By(Male, [Northmen, Widegaze], from: Common)),
        Make("garnetDiscBrooch", "Garnet disc brooch", Brooch, By(Female, [Midlanders, Widegaze], from: Comfortable)),
        Make("pilgrimBadge", "Pilgrim badge", Brooch, By(races: [Midlanders], to: Common)),
        Make("chainedTriangleBrooches", "Chained triangle brooches", Brooch, By(Female, [SaltroadFolk], married: true)),
        Make("goldStagPlaque", "Gold stag plaque", Brooch, By(races: [GrassRiders], from: Rich)),
        // Crowns
        Make("plainBrowCirclet", "Plain brow circlet", Crown, By(races: [Midlanders, Elf], from: Comfortable)),
        Make("whiteClothDiadem", "White cloth diadem", Crown, By(Male, [SaltroadFolk], from: Rich, vocations: [VocationId.Noble])),
        Make("oakLeafWreath", "Oak-leaf wreath", Crown, By(Male, [Midlanders], vocations: [VocationId.Soldier, VocationId.Guard])),
        Make("beadedFringeCrown", "Beaded fringe crown", Crown, By(Male, [Sunlanders], from: Rich, vocations: [VocationId.Noble])),
        Make("phoenixCrown", "Phoenix crown", Crown, By(Female, [CanalFolk], from: Rich)),
        // Body jewellery
        Make("goldNoseRing", "Gold nose ring", BodyJewellery, By(Female, [SaltroadFolk, Rainkeepers], from: Comfortable, married: true)),
        Make("belledAnklets", "Belled anklets", BodyJewellery, By(Female, [SaltroadFolk, Rainkeepers])),
        Make("jadeBeltPendant", "Jade belt pendant", BodyJewellery, By(races: [CanalFolk], from: Comfortable)),
        // Hair jewellery
        Make("foreheadPendant", "Forehead pendant", HairJewellery, By(Female, [Rainkeepers], from: Comfortable, married: true)),
        Make("carvedHairComb", "Carved hair comb", HairJewellery, By(Female, [CanalFolk])),
        Make("templeRings", "Temple rings", HairJewellery, By(Female, [Midlanders])),
        // Written for single races
        Make("bloodLampVial", "Blood-lamp vial", Necklace, By(races: [Lanternkin], married: true)),
        Make("signalMirrorDisc", "Signal mirror disc", Necklace, By(races: [Widegaze])),
        Make("scentedWristCord", "Scented wrist cord", Bracelet, By(races: [Stillfaces])),
        Make("groovedRelayRing", "Grooved relay ring", Ring, By(races: [Swiftborn], fromAge: 7)),
        Make("shapedSaltCrust", "Shaped salt crust", BodyJewellery, By(races: [Brinefolk])),
        Make("bandedTusks", "Banded tusks", BodyJewellery, By(races: [Orc])),
        Make("shellBraidBeads", "Shell braid beads", HairJewellery, By(races: [Shoalfolk])),
    ];
}
