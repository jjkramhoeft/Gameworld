
namespace Gameworld.Domain;

/// <summary>
/// The texts of one value of a fixed set of the domain model: an elevation type, a biome, a type
/// or a form of faction, a kind of settlement or a settlement tier. The sets are enums and the
/// rules decide which value a thing gets, so a list of these in the Catalogue adds nothing
/// to the rules: it holds what a picture or a text is made from.
/// </summary>
/// <param name="Kind">The value the texts belong to.</param>
/// <param name="Name">The name shown for it.</param>
public sealed record KindText<TKind>(
    TKind Kind,
    string Name)
    where TKind : struct, Enum
{
    /// <summary>
    /// What it is and looks like. A picture of it is drawn from this text. No generation rule reads
    /// it. The text "**missing description**" marks one that is not written yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// Its lore: what the peoples of the world make of it and tell about it. No generation rule
    /// reads it. The text "**missing description**" marks one that is not written yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;
}

/// <summary>
/// The default texts of the fixed sets. A description is the line the docs have for the value;
/// where they have none it is written here, and so is every lore. A value that K gets no text
/// for has DefaultTexts.Missing.
/// </summary>
public static class KindTexts
{
    private static KindText<T> K<T>(T kind, string name, string description = DefaultTexts.Missing, string lore = DefaultTexts.Missing)
        where T : struct, Enum =>
        new(kind, name) { Description = description, Lore = lore };

    /// <summary>The elevation types (readme, "Elevation type"). The descriptions say what the land looks like.</summary>
    public static IReadOnlyList<KindText<ElevationType>> ElevationTypes { get; } =
    [
        K(ElevationType.Ocean, "Ocean", "Open salt water to the horizon: grey-green swell, white surf on the shore, gulls and a far sail. No one lives on it, but ships cross it and fishers work its edge.", "The Northmen call it the whale road and the Shoalfolk call it home. To everyone else it is the edge of the world, and what comes over it is trade or raiders."),
        K(ElevationType.FlatLand, "Flat Land", "Level land under a wide sky, with a far, straight horizon: plains, river flats and marsh. Rivers wind slowly across it, roads run straight, and a tower is seen from a day away.", "There is nowhere to hide and nothing to stop an army or a flood. The people of the plain build mounds, dikes and walls, and watch the horizon."),
        K(ElevationType.Lowland, "Lowland", "Gently rolling country of low rises and broad, shallow valleys, easy to plough and to cross. Fields, hedges and woods cover the swells, and a village lies in every hollow.", "The settled land, where the Old Realms laid their roads and the kingdoms of the Scattered Age hold their courts. Every field has a name and an owner."),
        K(ElevationType.Hills, "Hills", "Steep, rounded heights and narrow valleys with quick streams. Pasture and wood on the slopes, rock showing at the crests, winding roads, and a fort or a tower on many a hilltop.", "The hill people keep sheep, feuds and their own counsel. The plains have always called them thieves, and have always hired them as soldiers."),
        K(ElevationType.Mountains, "Mountains", "High ranges of bare rock, with snow on the peaks, cliffs, scree and deep gorges. Forest clings to the lower slopes, torrents fall white to the valleys, and the few roads cross by high passes.", "The gods live on the peaks and the Dwarves under them. A pass is a kingdom's gate, and the peoples of the heights have never been ruled for long."),
    ];

    /// <summary>The types of faction: what binds the members (society-generation.md section 4.1).</summary>
    public static IReadOnlyList<KindText<FactionType>> FactionTypes { get; } =
    [
        K(FactionType.Family, "Family", "Bound by blood and marriage: a house and its household.", "The oldest bond, and the one that outlasts every other. A house remembers a slight for five generations and a kindness for two."),
        K(FactionType.Race, "Race", "Bound by a people: one race, its clans and its customs.", "A people looks after its own first. In the Ashen Years each of them learnt who would open a gate to it, and none has forgotten."),
        K(FactionType.Vocation, "Vocation", "Bound by work: a trade, its masters and its monopoly.", "A trade is a brotherhood with secrets, dues and a feast day. Its masters decide who may work, and call that protecting the craft."),
        K(FactionType.Belief, "Belief", "Bound by a faith: a temple, an order, a sect.", "A faith holds what the crown cannot reach: the conscience, the calendar and the dead. It is also the largest landlord in most kingdoms."),
        K(FactionType.Magic, "Magic", "Bound by the arcane: a college, a circle, a cabal.", "The sorcerer-kings ruled the Old Realms and broke them. Every bond of mages since has been watched for the same ambition, usually with reason."),
        K(FactionType.Place, "Place", "Bound by a home: a town or a valley that rules itself.", "Town air makes free, the saying goes: a year and a day inside the walls, and no lord may claim you. Those who share a wall or a valley defend it together."),
    ];

    /// <summary>The forms of faction: the name of a type in a role (society-generation.md section 4.2).</summary>
    public static IReadOnlyList<KindText<FactionForm>> FactionForms { get; } =
    [
        K(FactionForm.Crown, "Crown", "A ruling house.", "Each kingdom is sure that it is the heir of an Old Realm. A crown reaches as far as its court can ride, and is disputed at every death."),
        K(FactionForm.House, "House", "A rival house in opposition, or a great house under the ruler.", "A great house keeps its own hall, its own colours and its own list of wrongs. It serves the crown until the day it sees a better claim, which is often its own."),
        K(FactionForm.Horde, "Horde", "A herding people of open land.", "The herding peoples are a scatter of camps until one khan is raised over all. Then they are a single army, and the settled lands learn its name."),
        K(FactionForm.Clan, "Clan", "A people under its chiefs.", "Everyone in it is kin, and the chief is the first among cousins. He rules by the consent of the elders, and they remind him of it."),
        K(FactionForm.Hold, "Hold", "A people in rough land with ore.", "A gate, a granary and a ledger. The hold keeps seven years of grain and every contract it ever signed, and has never yet opened to a siege."),
        K(FactionForm.Enclave, "Enclave", "A people that lives under the ruler of another.", "A people living by its own law inside another's land, by an old grant. It pays for the grant in each reign, and keeps the parchment safe."),
        K(FactionForm.MerchantRepublic, "Merchant republic", "Rule by the guilds of the trading towns.", "Ruled by those with ships and warehouses, who elect one of themselves and watch him closely. It fights its wars with hired soldiers and its ledgers."),
        K(FactionForm.Guild, "Guild", "A guild of one trade, in opposition or under the ruler.", "The masters of one trade, sworn together. They fix the price, the wage and the number of shops, bury their dead and feast their saint."),
        K(FactionForm.TempleState, "Temple state", "Rule by a faith.", "The god is the ruler and the high priest the steward. The tithe is the tax, the temple granary is the treasury, and heresy is treason."),
        K(FactionForm.Sect, "Sect", "A faith of the poor against the ruler.", "It begins with a preacher and the poor. The temple calls it heresy and the crown calls it rebellion, and it thinks little of either."),
        K(FactionForm.Order, "Order", "A faith with a rule of its own, in opposition or under the ruler.", "Sworn men and women under a rule and a master, with houses in many lands. An order answers to its own head and outlives the kings who gave it land."),
        K(FactionForm.Magocracy, "Magocracy", "Rule by the mages.", "The sorcerer-kings come again, its neighbours say. The mages answer that those who understand the world should govern it, as they said the last time."),
        K(FactionForm.Cabal, "Cabal", "The mages against the ruler.", "Mages who took no oath to a college or broke the one they took. They meet masked, and want what the sorcerer-kings had."),
        K(FactionForm.Circle, "Circle", "The mages under the ruler.", "The licensed mages of a realm, sworn to the ruler and to each other. They police their own, which is the price of being left alone."),
        K(FactionForm.FreeCity, "Free city", "Towns that rule themselves, as the ruler or against it.", "It owes no lord anything but a yearly gift. The citizens man the walls themselves, ring the great bell in danger, and shut the gates on princes."),
        K(FactionForm.Commune, "Commune", "Free farmers that rule themselves, as the ruler or against it.", "Farmers who swore an oath together and kept it. They meet under a tree, vote by raised hands, and have beaten armies of knights with pikes."),
        K(FactionForm.CharteredTown, "Chartered town", "A town with a charter of its own under the ruler.", "Its freedoms are written in a charter kept in a chest with three locks. Each new ruler confirms it, for a fee."),
    ];

    /// <summary>The kinds of settlement: a city or a town (society-generation.md section 5.2). The descriptions say what the place looks like.</summary>
    public static IReadOnlyList<KindText<SettlementKind>> SettlementKinds { get; } =
    [
        K(SettlementKind.Village, "Village", "A cluster of low farmhouses with thatched or turf roofs round a green or along one muddy lane: barns, byres and kitchen gardens, a well, a small shrine and a threshing floor, with a mill or a smithy at the edge. Strip fields, pasture and woodland begin behind the last fence, and there is no wall.", "A village is one harvest, one well and a handful of surnames. Everyone is kin or a neighbour's kin, a stranger is news for a month, and the elders settle what the lord's bailiff does not hear of."),
        K(SettlementKind.Town, "Town", "A small market place: a square with a well, a temple, an inn, a row of workshops and a weekly market, behind a ditch and a palisade or a low wall. Fields and gardens begin at the last house.", "A town is where the country comes on market day. Everyone knows whose daughter you are, and the lord's bailiff lives in the big house by the square."),
        K(SettlementKind.City, "City", "A large walled place: stone walls with towers and gates, crowded streets of tall, narrow houses, guild halls, a great temple, markets for every trade, and a castle or a palace. Its smoke is seen from far off, and suburbs spill out along the roads.", "A city eats more people than are born in it, and fills up again from the villages. They come because behind its walls no one asks who their father was."),
    ];

    /// <summary>The tiers of a place, lowest first (society-generation.md section 8). The descriptions say what life in the tier is like.</summary>
    public static IReadOnlyList<KindText<SettlementTier>> SettlementTiers { get; } =
    [
        K(SettlementTier.Countryside, "Countryside", "The land outside the towns: villages, hamlets and lone farms among fields, pasture and wood, with a mill on the stream, a small shrine and a manor house. Where most people live, and where nearly all of them work the land.", "Nine people in ten live here and are born, wed and buried within sight of one tower. The year is the plough, the scythe and the feast days."),
        K(SettlementTier.Town, "Town", "The life of a small market town: a few streets of craftsmen and shopkeepers round a market square, where the country comes to sell and buy. Everyone knows everyone, and a guild is a dozen masters.", "A townsman is a farmer's grandson with a trade. The guild, the market cross and the council of twelve are the whole of public life."),
        K(SettlementTier.City, "City", "The life of a city: whole streets given to one trade, great merchants and their warehouses, schools, courts and temples, and crowds of labourers, servants, beggars and thieves. Here are the rare crafts that a town cannot feed.", "A city has a stranger in every street and a guild for every craft, the thieves and the beggars included. What is new begins here, and what is banned is sold here."),
        K(SettlementTier.Capital, "Capital", "The seat of a ruler: a city with a court. A palace or a citadel above the roofs, the halls of the officials, the mint and the treasury, the houses of the great families, envoys from other lands, and the finest craftsmen there are, who work for the court.", "Where the court sits, everything is for sale and everyone is a petitioner. The capital lives on the taxes of the realm, and is the first place to riot."),
    ];

    /// <summary>
    /// The biomes, in the order of the Biome enum (map-generation.md section 13). The description
    /// of a biome is the real land it stands for, from the column "Stands for" of
    /// docs/research/flora-and-fauna.md section 2. The Volcano is not in that table: its description
    /// is written here, and so is the lore of every biome: what the peoples of docs/races-basis.md
    /// make of the land.
    /// </summary>
    public static IReadOnlyList<KindText<Biome>> Biomes { get; } =
    [
        K(Biome.IceAndSnow, "Ice & snow",
            "Ice caps and polar barrens: the high Arctic, Greenland, the Antarctic coast.",
            "The Hoarkin gave up their own warmth to live here, and sleep through the dark half of the year. Everyone else holds that the ice is where the world was left unfinished."),
        K(Biome.Tundra, "Tundra",
            "Arctic tundra, and alpine tundra above the tree line.",
            "A land with no trees to hide in and no night in summer. The herders follow the reindeer across it, and the dead of the Dawn lie whole in its frozen ground."),
        K(Biome.ColdSteppe, "Cold steppe",
            "The Mongolian and Kazakh steppe, the high plateau steppe, Patagonia.",
            "The sea of grass. The Grass riders hold that it belongs to no one and that walls are an insult to it. Every few generations it empties itself onto the settled lands."),
        K(Biome.BorealForest, "Boreal forest",
            "The taiga of Siberia, Scandinavia and Canada.",
            "The Northmen farm its edge and do not go far in. It is a week of the same tree in every direction, and what lives in the middle has no dealings with people."),
        K(Biome.ColdDesert, "Cold desert",
            "The Gobi, the Taklamakan, the Great Basin.",
            "The caravans cross it from well to well, and a well is worth a kingdom. Buried cities of the Old Realms show in the sand after a storm, and are gone after the next."),
        K(Biome.TemperateGrassland, "Temperate grassland",
            "Prairie, the Pontic steppe, the pampas. Most of it is farmland where people live.",
            "The bread land. Most of it is under the plough, and every army that ever marched came across it. The barrows of forgotten kings are the only hills."),
        K(Biome.WoodlandAndShrubland, "Woodland & shrubland",
            "Mediterranean woodland and scrub, chaparral. At its cool end an open oak, pine and juniper woodland.",
            "The land of the olive, the vine and the goat. The Old Realms were richest here and cut the forest for their fleets. The goats have seen to it that it did not come back."),
        K(Biome.TemperateMixedForest, "Temperate mixed forest",
            "The conifer and hardwood forests of the Baltic, New England and Manchuria.",
            "Half cleared and half not: the Midlanders call the cleared half the kingdom and the rest the wood. Charcoal burners, outlaws and hermits live in the rest."),
        K(Biome.TemperateBroadleafForest, "Temperate broadleaf forest",
            "The oak and beech forests of western Europe, and the broadleaf forests of eastern China and Japan.",
            "The old forest of the Elves, who garden it and are losing it, an acre at a time, to the plough. The oldest oaks were saplings in the Dawn."),
        K(Biome.TemperateRainForest, "Temperate rain forest",
            "The Pacific Northwest, Valdivia, New Zealand, the Atlantic oakwoods.",
            "It rains two days in three and moss covers whatever stands still. The Amberbloods end their lives here, standing as trees, and the groves are counted as graveyards."),
        K(Biome.HotDesert, "Hot desert",
            "The Sahara, Arabia, the Sonoran desert.",
            "The Duskreaders cross it by night and the Saltroad folk from well to well. The sorcerer-kings are said to have made it, out of a land that had displeased them."),
        K(Biome.ThornScrub, "Thorn scrub",
            "The Sahel, the Horn of Africa, the Caatinga, the Chaco, the Indian thorn forest.",
            "Everything here has a thorn or a sting, and every tree is someone's. The herders fold their cattle in rings of cut thorn, and the lions test them nightly."),
        K(Biome.Savanna, "Savanna",
            "The African and Indian savannas.",
            "The long grass of the Sunlanders, their cattle and their kings. It burns each dry season and is green a week after the rain, and the herds of game follow the green."),
        K(Biome.TropicalDryForest, "Tropical dry forest",
            "The monsoon forests of India and Indochina (teak and sal), the dry forests of Central America.",
            "The Rainkeepers' land of two seasons: half the year the trees are bare and the reservoirs sink, and then the monsoon breaks and everything is forgiven."),
        K(Biome.TropicalRainForest, "Tropical rain forest",
            "The Amazon, the Congo, the Malay archipelago.",
            "The Boughwalkers live in its crown and seldom touch the ground. Below, it is dusk at noon. Outsiders die of its fevers, and so it has never been conquered."),
        K(Biome.Mangrove, "Mangrove",
            "The Sundarbans and other mangrove coasts.",
            "Neither land nor sea, and under the law of neither. The Shoalfolk live on stilts at its edge, and the Bitterbloods fled into it to be let alone."),
        K(Biome.Volcano, "Volcano",
            "A lone fire mountain: a steep, dark cone with a smoking crater, black lava fields and grey ash on its flanks, and hot springs and yellow sulphur vents at its foot. Little grows on it but birch, heather and fireweed. Etna, Hekla, Fuji.",
            "Every people says a smith or a dragon lives under it, and the Dwarves do not contradict either. The soil at its foot is the richest there is, so it is farmed between its tempers."),
    ];
}
