using static Gameworld.Domain.VocationId;

namespace Gameworld.Domain;

// The default list of tools: the 146 tools of docs/tools-basis.md, in the order of that
// document, which follows the order of the vocation list. The vocations of a tool are its line
// "Fitting vocations", the vocation it stands under first. The emblem weights are the
// judgement of society-generation.md section 8.1: starting values, not tuned.

public sealed partial record Tool
{
    /// <summary>The default list: 146 tools, all on, at least two for each of the 51 default vocations.</summary>
    public static IReadOnlyList<Tool> All { get; } =
    [
        // Farmer
        Make("heavyPlough", "Heavy plough", 2, [Farmer]),
        Make("sickle", "Sickle", 3, [Farmer]),
        Make("flail", "Flail", 1, [Farmer]),
        Make("scythe", "Scythe", 2, [Farmer, Labourer]),
        // Gardener
        Make("spadeIron", "Spade iron", 2, [Gardener, Labourer]),
        Make("beeSkep", "Bee skep", 3, [Gardener]),
        Make("billhook", "Billhook", 2, [Gardener, Forester]),
        // Herder
        Make("shepherdsCrook", "Shepherd's crook", 3, [Herder]),
        Make("ironShears", "Iron shears", 2, [Herder, Tailor]),
        Make("plungeChurn", "Plunge churn", 1, [Herder]),
        // Fisher
        Make("seineNet", "Seine net", 1, [Fisher]),
        Make("eelTrap", "Eel trap", 1, [Fisher]),
        Make("eelSpear", "Eel spear", 2, [Fisher]),
        // Hunter
        Make("boarSpear", "Boar spear", 2, [Hunter]),
        Make("falconsHood", "Falcon's hood", 1, [Hunter]),
        Make("huntingHorn", "Hunting horn", 3, [Hunter]),
        Make("longbow", "Longbow", 2, [Hunter, Soldier, Bandit]),
        // Forester
        Make("fellingAxe", "Felling axe", 3, [Forester]),
        Make("twoManSaw", "Two-man saw", 1, [Forester, Carpenter]),
        // Miner
        Make("minersIronAndHammer", "Miner's iron and hammer", 3, [Miner]),
        Make("wedgeCrowbarAndPick", "Wedge, crowbar and pick", 2, [Miner, Quarryman]),
        Make("windlass", "Windlass", 1, [Miner]),
        Make("diviningRod", "Divining rod", 1, [Miner, Seer]),
        // Quarryman
        Make("quarryWedges", "Quarry wedges", 1, [Quarryman]),
        Make("quarryPick", "Quarry pick", 2, [Quarryman]),
        Make("crowbarAndSledge", "Crowbar and sledge", 1, [Quarryman]),
        // Salter
        Make("leadSaltPan", "Lead salt pan", 1, [Salter]),
        Make("saltRakeAndShovel", "Salt rake and shovel", 1, [Salter]),
        Make("saltBasket", "Salt basket", 1, [Salter]),
        // Miller
        Make("millstones", "Millstones", 2, [Miller]),
        Make("millBillAndThrift", "Mill bill and thrift", 1, [Miller]),
        Make("rotaryQuern", "Rotary quern", 1, [Miller]),
        // Baker
        Make("bakersPeel", "Baker's peel", 2, [Baker]),
        Make("kneadingTrough", "Kneading trough", 0, [Baker]),
        // Brewer
        Make("mashTunAndMasher", "Mash tun and masher", 1, [Brewer]),
        Make("brewingKettle", "Brewing kettle", 1, [Brewer]),
        Make("alembicAndCucurbit", "Alembic and cucurbit", 2, [Brewer, Alchemist]),
        // Butcher
        Make("cleaver", "Cleaver", 2, [Butcher]),
        Make("poleAxe", "Pole axe", 3, [Butcher]),
        // Charcoal burner
        Make("charcoalClamp", "Charcoal clamp", 0, [CharcoalBurner]),
        Make("corrackAndLongShovel", "Corrack and long shovel", 1, [CharcoalBurner]),
        Make("limeKiln", "Lime kiln", 0, [CharcoalBurner, Mason]),
        // Smelter
        Make("bloomeryFurnace", "Bloomery furnace", 0, [Smelter]),
        Make("bellows", "Bellows", 2, [Smelter, Smith]),
        Make("cupel", "Cupel", 1, [Smelter, Jeweller]),
        // Tanner
        Make("unhairingKnifeAndBeam", "Unhairing knife and beam", 1, [Tanner]),
        Make("tanPits", "Tan pits", 0, [Tanner]),
        Make("lunellumAndHerse", "Lunellum and herse", 1, [Tanner]),
        // Weaver
        Make("spindleWhorlAndDistaff", "Spindle, whorl and distaff", 2, [Weaver]),
        Make("loom", "Loom", 1, [Weaver]),
        Make("croppingShearsAndTeasels", "Cropping shears and teasels", 2, [Weaver]),
        // Smith
        Make("anvil", "Anvil", 3, [Smith]),
        Make("hammersAndTongs", "Hammers and tongs", 3, [Smith]),
        // Carpenter
        Make("carpentersAxe", "Carpenter's axe", 2, [Carpenter, Shipwright]),
        Make("adze", "Adze", 2, [Carpenter, Shipwright]),
        Make("auger", "Auger", 1, [Carpenter]),
        Make("plane", "Plane", 1, [Carpenter]),
        Make("poleLathe", "Pole lathe", 0, [Carpenter]),
        Make("plumbRuleLevelAndSquare", "Plumb rule, level and square", 2, [Carpenter, Mason]),
        // Shipwright
        Make("caulkingIronAndMallet", "Caulking iron and mallet", 1, [Shipwright]),
        Make("clenchNailsAndRoves", "Clench nails and roves", 0, [Shipwright]),
        // Mason
        Make("malletAndChisels", "Mallet and chisels", 2, [Mason]),
        Make("treadwheelCrane", "Treadwheel crane", 0, [Mason]),
        Make("lewis", "Lewis", 1, [Mason]),
        Make("trowel", "Trowel", 2, [Mason]),
        // Potter
        Make("pottersWheel", "Potter's wheel", 2, [Potter]),
        Make("potteryKiln", "Pottery kiln", 0, [Potter]),
        Make("stampsAndRoulettes", "Stamps and roulettes", 0, [Potter]),
        // Glassmaker
        Make("blowpipe", "Blowpipe", 1, [Glassmaker]),
        Make("pontil", "Pontil", 0, [Glassmaker]),
        Make("jacksAndShears", "Jacks and shears", 1, [Glassmaker]),
        Make("grozingIron", "Grozing iron", 2, [Glassmaker]),
        // Leatherworker
        Make("roundKnife", "Round knife", 2, [Leatherworker]),
        Make("awl", "Awl", 1, [Leatherworker]),
        Make("shoemakersLast", "Shoemaker's last", 1, [Leatherworker]),
        // Tailor
        Make("thimbleAndNeedle", "Thimble and needle", 1, [Tailor]),
        // Jeweller
        Make("touchstoneAndTouchNeedles", "Touchstone and touch needles", 0, [Jeweller, Merchant]),
        Make("coinDies", "Coin dies", 1, [Jeweller]),
        Make("drawPlate", "Draw plate", 0, [Jeweller]),
        Make("graver", "Graver", 1, [Jeweller]),
        Make("hessianCrucible", "Hessian crucible", 1, [Jeweller, Alchemist]),
        // Artist
        Make("grindingSlabAndMuller", "Grinding slab and muller", 0, [Artist]),
        Make("mineverAndBristleBrushes", "Minever and bristle brushes", 1, [Artist]),
        Make("silverStyle", "Silver style", 0, [Artist]),
        // Artificer
        Make("turnsAndBow", "Turns and bow", 0, [Artificer]),
        Make("screwPlate", "Screw plate", 1, [Artificer]),
        // Merchant
        Make("coinBalance", "Coin balance", 3, [Merchant, Shopkeeper]),
        Make("jettonsAndCountingBoard", "Jettons and counting board", 1, [Merchant, Shopkeeper, Official, Scribe, Scholar]),
        Make("tallyStick", "Tally stick", 1, [Merchant, Innkeeper, Official]),
        Make("steelyard", "Steelyard", 2, [Merchant, Shopkeeper]),
        // Shopkeeper
        Make("standardYard", "Standard yard", 1, [Shopkeeper, Official]),
        Make("standardBushel", "Standard bushel", 1, [Shopkeeper, Official]),
        // Carter
        Make("horseCollar", "Horse collar", 2, [Carter]),
        Make("twoWheeledCart", "Two-wheeled cart", 2, [Carter]),
        Make("packSaddle", "Pack saddle", 1, [Carter]),
        // Sailor
        Make("soundingLeadAndLine", "Sounding lead and line", 1, [Sailor]),
        Make("marinersCompass", "Mariner's compass", 2, [Sailor]),
        Make("marinersAstrolabe", "Mariner's astrolabe", 1, [Sailor]),
        // Innkeeper
        Make("blackJack", "Black jack", 2, [Innkeeper]),
        Make("aleStake", "Ale-stake", 2, [Innkeeper]),
        // Healer
        Make("fleamAndBleedingBowl", "Fleam and bleeding bowl", 3, [Healer]),
        Make("uroscopyFlask", "Uroscopy flask", 2, [Healer]),
        Make("mortarAndPestle", "Mortar and pestle", 3, [Healer, Alchemist]),
        Make("foldingAlmanac", "Folding almanac", 0, [Healer, Seer]),
        // Servant
        Make("cauldron", "Cauldron", 2, [Servant]),
        Make("roastingSpit", "Roasting spit", 1, [Servant]),
        Make("boxwoodComb", "Boxwood comb", 2, [Servant, Courtesan]),
        // Entertainer
        Make("harp", "Harp", 3, [Entertainer]),
        Make("pipeAndTabor", "Pipe and tabor", 2, [Entertainer]),
        Make("hurdyGurdy", "Hurdy-gurdy", 1, [Entertainer, Beggar]),
        // Courtesan
        Make("mirrorInAnIvoryCase", "Mirror in an ivory case", 2, [Courtesan]),
        Make("pomander", "Pomander", 1, [Courtesan]),
        // Noble
        Make("sealMatrix", "Seal matrix", 1, [Noble, Official]),
        Make("knightlySword", "Knightly sword", 3, [Noble, Soldier]),
        Make("spurs", "Spurs", 2, [Noble]),
        // Official
        Make("maceOfOffice", "Mace of office", 3, [Official]),
        // Soldier
        Make("billAndPike", "Bill and pike", 2, [Soldier, Guard]),
        Make("mailShirt", "Mail shirt", 1, [Soldier]),
        Make("halberd", "Halberd", 2, [Soldier, Guard]),
        Make("caltrop", "Caltrop", 2, [Soldier, Bandit]),
        // Guard
        Make("watchmansHorn", "Watchman's horn", 2, [Guard]),
        Make("hornLantern", "Horn lantern", 2, [Guard]),
        Make("fireHook", "Fire hook", 1, [Guard]),
        // Priest
        Make("censerAndIncenseBoat", "Censer and incense boat", 2, [Priest]),
        Make("chalice", "Chalice", 3, [Priest]),
        Make("shamansDrum", "Shaman's drum", 2, [Priest]),
        // Scribe
        Make("quillPenAndPenknife", "Quill pen and penknife", 2, [Scribe]),
        Make("waxTabletAndStylus", "Wax tablet and stylus", 1, [Scribe, Scholar]),
        Make("pricker", "Pricker", 0, [Scribe]),
        // Scholar
        Make("astrolabe", "Astrolabe", 2, [Scholar, Seer]),
        Make("armillarySphere", "Armillary sphere", 3, [Scholar]),
        // Mage
        Make("sealsOfWax", "Seals of wax", 1, [Mage]),
        Make("bookOfConjurations", "Book of conjurations", 2, [Mage]),
        Make("runeStick", "Rune stick", 1, [Mage]),
        // Alchemist
        Make("athanor", "Athanor", 1, [Alchemist]),
        // Seer
        Make("shewStone", "Shew-stone", 1, [Seer]),
        Make("geomanticInstrument", "Geomantic instrument", 0, [Seer]),
        // Labourer
        Make("woodenShovel", "Wooden shovel", 1, [Labourer]),
        Make("wheelbarrow", "Wheelbarrow", 1, [Labourer]),
        // Beggar
        Make("lepersClapper", "Leper's clapper", 1, [Beggar]),
        Make("almsBowl", "Alms bowl", 1, [Beggar]),
        Make("pilgrimBadge", "Pilgrim badge", 2, [Beggar]),
        // Thief
        Make("falseDice", "False dice", 2, [Thief]),
        Make("picklock", "Picklock", 1, [Thief]),
        Make("bollockDagger", "Bollock dagger", 2, [Thief, Bandit]),
        // Bandit
        Make("falchion", "Falchion", 2, [Bandit]),
    ];
}
