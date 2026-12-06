using Gameworld.Domain;
using Gameworld.Generation;
using Gameworld.Generation.Races;
using Gameworld.Generation.Settlements;
using Gameworld.Generation.Stages;
using static Gameworld.Tests.TestData;

namespace Gameworld.Tests;

/// <summary>The cities and towns of a region: society-generation.md section 5.2.</summary>
public class SettlementTests
{
    private static readonly GridCoord Here = new(3, -2);

    private static Race Race(RaceId id, double frequency) => RaceOf(id, Everywhere(frequency));

    /// <summary>
    /// A tenth of the persons in the cities, a tenth in the towns and nobody in villages: round
    /// numbers for the tests of how the cities and the towns share their persons.
    /// </summary>
    private static readonly SettlementParameters Tenths = new() { CityShare = 0.1, TownShare = 0.1, VillageShare = 0 };

    /// <summary>
    /// A Parameter Set at 10 persons per km², so that a patch of 100 km² with a food supply of 1
    /// feeds 1,000 persons. Every race of the region is a main race.
    /// </summary>
    private static ParameterSet With(SettlementParameters? settlement) => ParameterSet.Default with
    {
        Planning = ParameterSet.Default.Planning with
        {
            Population = new PopulationParameters { PersonsPerKm2 = 10, ProsperityEffect = 0, MinorityRacesPerRegion = 0 },
        },
        Settlement = settlement ?? Tenths,
    };

    /// <summary>The rules, and the races of a region of one patch: A with three quarters of its persons and B with a quarter.</summary>
    private static (SettlementRules Rules, RegionRaces Races) Rules(SettlementParameters? settlement = null, double areaKm2 = 100)
    {
        var parameters = With(settlement);
        var population = new PopulationRules(parameters, Catalogue.Default with { Races = [Race(A, 3), Race(B, 1)] }, 7);
        var amounts = new ResourceAmount[ResourceCatalog.Count];
        var races = population.Share(default, [new PopulationPatch(Biome.TemperateGrassland, 100, areaKm2, new PatchResources(amounts, 1, 0), 0.5)]);
        return (new SettlementRules(parameters, population), races);
    }

    /// <summary>A Prospect on show that holds both races, A three times as heavy as B.</summary>
    private static SettlementSite Site(int slot, bool city) => new(slot, $"Place {slot}", new PatchId(slot, 0), city ? SettlementKind.City : SettlementKind.Town, [0, 1], [3, 1]);

    private static long Of(IEnumerable<RacePersons> races, RaceId race) => races.Where(r => r.Race == race).Sum(r => r.Persons);

    [Fact]
    public void The_default_shares_are_a_third_in_cities_a_third_in_towns_and_a_third_in_villages()
    {
        var p = ParameterSet.Default.Settlement;
        Assert.Equal((1.0 / 3, 1.0 / 3, 1.0 / 3, 1), (p.CityShare, p.TownShare, p.VillageShare, p.RankExponent));

        // The shares are read from a Parameter Set file, and a file that leaves them out keeps the defaults.
        var read = ParameterSet.FromJson("""{ "Settlement": { "CityShare": 0.25 } }""");
        Assert.Equal((0.25, 1.0 / 3, 1.0 / 3, 1), (read.Settlement.CityShare, read.Settlement.TownShare, read.Settlement.VillageShare, read.Settlement.RankExponent));
    }

    /// <summary>A Prospect for a village that is open to the races given, with the weight of A and of B around it.</summary>
    private static SettlementSite Village(int slot, int[] races, double a, double b) =>
        new(slot, $"Place {slot}", new PatchId(slot, 0), SettlementKind.Village, races, [a, b]);

    [Fact]
    public void The_villages_take_a_third_and_each_holds_the_persons_around_it()
    {
        // 1,000 persons, 750 of A and 250 of B, with the default shares.
        var (rules, races) = Rules(new SettlementParameters());
        SettlementSite[] sites =
        [
            Site(0, city: true), Site(1, city: false), Site(2, city: false),
            Village(3, [0, 1], 1, 1), Village(4, [0], 3, 0), Village(5, [1, 0], 1, 3),
        ];
        var built = rules.Build(Here, races, sites, new PatchId(0, 0));

        // A third in the city, a third in the towns, and the villages take every person they leave.
        Assert.Equal((333, 333, 334, 0), (built.CityPersons, built.TownPersons, built.VillagePersons, built.RuralPersons));
        Assert.All(built.Rural, r => Assert.Equal(0, r.Persons));
        foreach (var race in races.Population.Races)
            Assert.Equal(race.Persons, built.Settlements.Sum(s => Of(s.Races, race.Race)));

        // The city and the towns take 250 of A and 83 of B each, so 250 of A and 84 of B live
        // in the villages. The villages that are open to a race share it by its weight around
        // each: A by 1, 3 and 1, B by 1 and 3 between the two that are open to it.
        var villages = built.Settlements.Where(s => s.Kind == SettlementKind.Village).ToList();
        Assert.Equal(250, villages.Sum(s => Of(s.Races, A)));
        Assert.Equal(84, villages.Sum(s => Of(s.Races, B)));
        var byslot = villages.ToDictionary(s => s.Slot);
        Assert.Equal([new RacePersons(A, 50), new RacePersons(B, 21)], byslot[3].Races);
        Assert.Equal([new RacePersons(A, 150)], byslot[4].Races);
        Assert.Equal([new RacePersons(B, 63), new RacePersons(A, 50)], byslot[5].Races);

        // The villages come after the towns, the one with the most persons first.
        Assert.Equal([0, 1, 2, 4, 5, 3], built.Settlements.Select(s => s.Slot));
        Assert.Equal([1, 2, 3, 4, 5, 6], built.Settlements.Select(s => s.Rank));
        Assert.DoesNotContain(villages, s => s.Capital);

        // A region without a town leaves the third of the towns to its villages.
        var noTowns = rules.Build(Here, races, [Site(0, city: true), Village(3, [0, 1], 1, 1)], new PatchId(0, 0));
        Assert.Equal((333, 0, 667, 0), (noTowns.CityPersons, noTowns.TownPersons, noTowns.VillagePersons, noTowns.RuralPersons));

        // A region without a village keeps its third outside the settlements.
        var noVillages = rules.Build(Here, races, [Site(0, city: true), Site(1, city: false)], new PatchId(0, 0));
        Assert.Equal((333, 333, 0, 334), (noVillages.CityPersons, noVillages.TownPersons, noVillages.VillagePersons, noVillages.RuralPersons));

        // With shares that leave a part of the region out, that part lives outside the settlements.
        (rules, races) = Rules(new SettlementParameters { CityShare = 0.1, TownShare = 0.1, VillageShare = 0.3 });
        var part = rules.Build(Here, races, sites, new PatchId(0, 0));
        Assert.Equal((100, 100, 300, 500), (part.CityPersons, part.TownPersons, part.VillagePersons, part.RuralPersons));
        foreach (var race in races.Population.Races)
            Assert.Equal(race.Persons, Of(part.Rural, race.Race) + part.Settlements.Sum(s => Of(s.Races, race.Race)));

        // A race that no village is open to still lives in the villages: by its weight around each.
        (rules, races) = Rules(new SettlementParameters());
        var closed = rules.Build(Here, races, [Village(3, [0], 1, 1), Village(4, [0], 1, 3)], null);
        Assert.Equal((0, 0, 1000, 0), (closed.CityPersons, closed.TownPersons, closed.VillagePersons, closed.RuralPersons));
        var open = closed.Settlements.ToDictionary(s => s.Slot);
        Assert.Equal([new RacePersons(A, 375), new RacePersons(B, 63)], open[3].Races);
        Assert.Equal([new RacePersons(A, 375), new RacePersons(B, 187)], open[4].Races);

        // No village stands empty where another holds two or more.
        (rules, races) = Rules(new SettlementParameters(), areaKm2: 0.4);
        Assert.Equal(4, races.Population.Total);
        var few = rules.Build(Here, races, [Village(3, [0], 1, 0), Village(4, [0], 0, 0), Village(5, [0], 0, 0)], null);
        Assert.Equal([2L, 1, 1], few.Settlements.Select(s => s.Persons));
        Assert.Equal(4, few.VillagePersons);

        Assert.Equal([3L, 2], SettlementRules.LargestRemainder(5, [1, 1]));
        Assert.Equal([0L, 5], SettlementRules.LargestRemainder(5, [0, 1]));
        Assert.Equal([0L, 0], SettlementRules.LargestRemainder(5, [0, 0]));
    }

    [Fact]
    public void The_cities_and_the_towns_take_their_share_of_the_region_and_split_it_by_rank()
    {
        var (rules, races) = Rules();
        Assert.Equal(1000, races.Population.Total);

        var built = rules.Build(Here, races, [Site(0, city: true), Site(1, city: true), Site(2, city: false), Site(3, city: false), Site(4, city: false)], new PatchId(0, 0));

        // A tenth of the 1,000 persons in the cities and a tenth in the towns.
        Assert.Equal((100, 100, 800), (built.CityPersons, built.TownPersons, built.RuralPersons));

        // The capital has rank 1, the other city rank 2 and the towns the ranks 3 to 5. A place
        // weighs 1 / its rank, and each kind shares its persons by largest remainder.
        Assert.Equal([0, 1, 2, 3, 4], built.Settlements.Select(s => s.Slot));
        Assert.Equal([1, 2, 3, 4, 5], built.Settlements.Select(s => s.Rank));
        Assert.Equal(
            [SettlementKind.City, SettlementKind.City, SettlementKind.Town, SettlementKind.Town, SettlementKind.Town],
            built.Settlements.Select(s => s.Kind));
        Assert.Equal([true, false, false, false, false], built.Settlements.Select(s => s.Capital));
        Assert.Equal([67L, 33, 43, 32, 25], built.Settlements.Select(s => s.Persons));

        // The persons of a place are shared between its races by their weight: three to one.
        Assert.Equal([new RacePersons(A, 50), new RacePersons(B, 17)], built.Settlements[0].Races);
        Assert.Equal([new RacePersons(A, 25), new RacePersons(B, 8)], built.Settlements[1].Races);
        Assert.Equal([new RacePersons(A, 19), new RacePersons(B, 6)], built.Settlements[4].Races);

        // Every person of the region is in a city, in a town or on the land, race by race.
        Assert.Equal([new RacePersons(A, 600), new RacePersons(B, 200)], built.Rural);
        foreach (var race in races.Population.Races)
            Assert.Equal(race.Persons, Of(built.Rural, race.Race) + built.Settlements.Sum(s => Of(s.Races, race.Race)));
    }

    [Fact]
    public void The_capital_is_a_city_whatever_its_Prospect_is_for_and_ranks_first()
    {
        var (rules, races) = Rules();
        var built = rules.Build(Here, races, [Site(0, city: true), Site(1, city: true), Site(2, city: false)], new PatchId(2, 0));

        Assert.Equal([2, 0, 1], built.Settlements.Select(s => s.Slot));
        Assert.All(built.Settlements, s => Assert.Equal(SettlementKind.City, s.Kind));
        Assert.Equal([true, false, false], built.Settlements.Select(s => s.Capital));
        Assert.Equal([55L, 27, 18], built.Settlements.Select(s => s.Persons));

        // The region has no town and no village, so the share of the towns stays outside the settlements.
        Assert.Equal((100, 0, 900), (built.CityPersons, built.TownPersons, built.RuralPersons));

        // Without a capital the cities and the towns follow their Prospects.
        var plain = rules.Build(Here, races, [Site(0, city: true), Site(1, city: false)], null);
        Assert.Equal([SettlementKind.City, SettlementKind.Town], plain.Settlements.Select(s => s.Kind));
        Assert.DoesNotContain(plain.Settlements, s => s.Capital);
        Assert.Equal([100L, 100], plain.Settlements.Select(s => s.Persons));

        // A region without a Prospect on show has no city and no town: all its persons are on the land.
        var none = rules.Build(Here, races, [], null);
        Assert.Empty(none.Settlements);
        Assert.Equal(1000, none.RuralPersons);
    }

    [Fact]
    public void No_city_or_town_stands_empty_where_the_region_has_a_person_for_it()
    {
        SettlementSite[] sites = [Site(0, city: true), .. Enumerable.Range(1, 5).Select(i => Site(i, city: false))];

        // 30 persons: a tenth is 3 for the city, and the 5 towns get a person each, not 3 between them.
        var (rules, races) = Rules(areaKm2: 3);
        var total = races.Population.Total;
        Assert.InRange(total, 30, 31);
        var small = rules.Build(Here, races, sites, new PatchId(0, 0));
        Assert.Equal([3L, 1, 1, 1, 1, 1], small.Settlements.Select(s => s.Persons));
        Assert.Equal(total - 8, small.RuralPersons);

        // 4 persons and 6 places: the capital and the first towns hold one each, and nobody is counted twice.
        (rules, races) = Rules(areaKm2: 0.4);
        Assert.Equal(4, races.Population.Total);
        var tiny = rules.Build(Here, races, sites, new PatchId(0, 0));
        Assert.Equal([1L, 1, 1, 1, 0, 0], tiny.Settlements.Select(s => s.Persons));
        Assert.Equal(0, tiny.RuralPersons);

        // A region without persons has its cities and towns, with nobody in them.
        (rules, races) = Rules(areaKm2: 0);
        var empty = rules.Build(Here, races, sites, null);
        Assert.Equal(6, empty.Settlements.Length);
        Assert.All(empty.Settlements, s => Assert.Equal(0, s.Persons));
    }

    [Fact]
    public void Persons_are_shared_by_largest_remainder_and_the_last_ranks_are_not_left_with_nobody()
    {
        // 36 persons by 1, 1/2, 1/3, 1/4: quotas 17.28, 8.64, 5.76 and 4.32.
        Assert.Equal([17L, 9, 6, 4], SettlementRules.Apportion(36, [1, 1.0 / 2, 1.0 / 3, 1.0 / 4]));
        Assert.Equal([9L, 9, 9, 9], SettlementRules.Apportion(36, [1, 1, 1, 1]));
        // Ties go to the first.
        Assert.Equal([2L, 2, 1], SettlementRules.Apportion(5, [1, 1, 1]));
        // The first would take all five: the others take one each from it.
        Assert.Equal([2L, 1, 1, 1], SettlementRules.Apportion(5, [1, 0.01, 0.01, 0.01]));
        // Fewer persons than places: the first ranks hold one each.
        Assert.Equal([1L, 1, 0], SettlementRules.Apportion(2, [1, 0.5, 0.25]));
        Assert.Equal([0L, 0], SettlementRules.Apportion(0, [1, 1]));
        Assert.Empty(SettlementRules.Apportion(7, []));
    }

    [Fact]
    public void The_shares_and_the_rank_exponent_are_parameters()
    {
        SettlementSite[] sites = [Site(0, city: true), Site(1, city: true), Site(2, city: false), Site(3, city: false)];

        // A share of 0 leaves the kind without persons, and its places stand empty.
        var (rules, races) = Rules(Tenths with { CityShare = 0, TownShare = 0.3 });
        var noCities = rules.Build(Here, races, sites, new PatchId(0, 0));
        Assert.Equal((0, 300, 700), (noCities.CityPersons, noCities.TownPersons, noCities.RuralPersons));

        // Shares that sum to more than 1 are scaled down together: 0.9 and 0.6 are 0.6 and 0.4.
        (rules, races) = Rules(Tenths with { CityShare = 0.9, TownShare = 0.6 });
        Assert.Equal(0.6, rules.CityShare, 12);
        Assert.Equal(0.4, rules.TownShare, 12);
        var all = rules.Build(Here, races, sites, new PatchId(0, 0));
        Assert.Equal((600, 400, 0), (all.CityPersons, all.TownPersons, all.RuralPersons));
        Assert.All(all.Rural, r => Assert.Equal(0, r.Persons));
        Assert.Equal(750, all.Settlements.Sum(s => Of(s.Races, A)));
        Assert.Equal(250, all.Settlements.Sum(s => Of(s.Races, B)));

        // A rank exponent of 0 gives the cities the same size, and the towns the same size.
        (rules, races) = Rules(Tenths with { RankExponent = 0 });
        var even = rules.Build(Here, races, sites, new PatchId(0, 0));
        Assert.Equal([50L, 50, 50, 50], even.Settlements.Select(s => s.Persons));

        // A higher exponent gives the capital more: by 1 / rank² the two cities share 100 as 80 and 20.
        (rules, races) = Rules(Tenths with { RankExponent = 2 });
        var steep = rules.Build(Here, races, sites, new PatchId(0, 0));
        Assert.Equal([80L, 20], steep.Settlements.Take(2).Select(s => s.Persons));
        Assert.Equal(1, rules.RankWeight(1));
        Assert.Equal(0.25, rules.RankWeight(2), 12);
    }

    [Fact]
    public void A_race_is_never_placed_beyond_its_persons_in_the_region()
    {
        // Half the region in one city that weighs B nine times as heavy as A: B has 250 persons only.
        var (rules, races) = Rules(Tenths with { CityShare = 0.5, TownShare = 0 });
        var built = rules.Build(Here, races, [new SettlementSite(0, "Alderbury", new PatchId(0, 0), SettlementKind.City, [1, 0], [1, 9])], new PatchId(0, 0));
        Assert.Equal([new RacePersons(B, 250), new RacePersons(A, 250)], built.Settlements[0].Races);
        Assert.Equal([new RacePersons(A, 500), new RacePersons(B, 0)], built.Rural);

        // A city that lists B only: the persons B cannot fill are of the other race of the region, last in the list.
        var one = rules.Build(Here, races, [new SettlementSite(0, "Alderbury", new PatchId(0, 0), SettlementKind.City, [1], [1, 9])], new PatchId(0, 0));
        Assert.Equal(500, one.Settlements[0].Persons);
        Assert.Equal([new RacePersons(B, 250), new RacePersons(A, 250)], one.Settlements[0].Races);
    }

    [Fact]
    public void Generated_regions_hold_a_third_of_their_persons_in_cities_a_third_in_towns_and_a_third_in_villages()
    {
        var world = World.Create("cellgen");
        long persons = 0, inCities = 0, inTowns = 0, inVillages = 0;
        foreach (var id in RegionStageRules.RegionsWithin(new RegionId(0, 0), 1))
        {
            var plan = world.PlanOf(id);
            var built = SettlementBuilder.Build(world, plan);
            var total = plan.Population.Total;
            persons += total;
            inCities += built.CityPersons;
            inTowns += built.TownPersons;
            inVillages += built.VillagePersons;

            // A settlement on every Prospect on show, and on no other.
            var onShow = Enumerable.Range(0, plan.Prospects.Length).Where(i => plan.Prospects[i].OnShow).ToArray();
            Assert.Equal(onShow, built.Settlements.Select(s => s.Slot).OrderBy(s => s));
            Assert.All(built.Settlements, s => Assert.Equal(plan.Prospects[s.Slot].Patch, s.Patch));
            Assert.Equal(Enumerable.Range(1, built.Settlements.Length), built.Settlements.Select(s => s.Rank));

            // The capital is the seat of the ruling faction: a city, and the first by rank.
            var seat = plan.Factions.Factions.Single(f => f.Role == FactionRole.Ruling).Seat;
            var capital = Assert.Single(built.Settlements, s => s.Capital);
            Assert.Equal(seat, capital.Patch);
            Assert.Equal((1, SettlementKind.City), (capital.Rank, capital.Kind));
            Assert.All(built.Settlements, s => Assert.Equal(s.Capital ? SettlementKind.City : plan.Prospects[s.Slot].For, s.Kind));
            Assert.Contains(built.Settlements, s => s.Kind == SettlementKind.Village);

            // The cities come before the towns and the towns before the villages, and within a kind no place is larger than one before it.
            var kinds = built.Settlements.Select(s => s.Kind).ToArray();
            Assert.Equal(kinds.OrderByDescending(k => k), kinds);
            foreach (var kind in Enum.GetValues<SettlementKind>())
            {
                var sizes = built.Settlements.Where(s => s.Kind == kind).Select(s => s.Persons).ToArray();
                Assert.Equal(sizes.OrderByDescending(n => n), sizes);
            }

            // Nobody stands empty. The races of a city or a town are the races of its Prospect, in
            // its order; a village lists the races that live in it, and they are races of the region.
            Assert.All(built.Settlements, s => Assert.True(s.Persons >= 1));
            var ofRegion = plan.Population.RegionRaces.ToHashSet();
            foreach (var s in built.Settlements)
            {
                Assert.Equal(s.Persons, s.Races.Sum(r => r.Persons));
                if (s.Kind != SettlementKind.Village)
                {
                    Assert.Equal(plan.ProspectRaces[s.Slot], s.Races.Select(r => r.Race));
                    continue;
                }
                Assert.All(s.Races, r => Assert.True(r.Persons >= 1));
                Assert.All(s.Races, r => Assert.Contains(r.Race, ofRegion));
                Assert.Equal(s.Races.Count, s.Races.Select(r => r.Race).Distinct().Count());
            }

            // Every person of the region lives in a city, in a town or in a village, race by race.
            Assert.Equal(plan.Population.Races.Select(r => r.Race), built.Rural.Select(r => r.Race));
            Assert.Equal(0, built.RuralPersons);
            foreach (var race in plan.Population.Races)
                Assert.Equal(race.Persons, built.Settlements.Sum(s => Of(s.Races, race.Race)));

            // Each region is within a person or so of a third for each kind.
            Assert.InRange(built.CityPersons, total / 3.0 - 1, total / 3.0 + 1);
            Assert.InRange(built.TownPersons, total / 3.0 - 1, total / 3.0 + 1);
            Assert.InRange(built.VillagePersons, total / 3.0 - 2, total / 3.0 + 2);
        }
        Assert.InRange((double)inCities / persons, 0.332, 0.335);
        Assert.InRange((double)inTowns / persons, 0.332, 0.335);
        Assert.InRange((double)inVillages / persons, 0.332, 0.335);
    }

    [Fact]
    public void A_settled_region_stores_its_cities_and_towns()
    {
        var world = World.Create("cellgen");
        var id = new RegionId(0, 0);
        Assert.Null(world.FindSettlement(id));

        var region = world.Advance(id, RegionStage.Settled);
        var expected = SettlementBuilder.Build(world, world.PlanOf(id));
        var settlement = region.Settlement!;
        Assert.Equal(DomainJson.Serialize(expected.Settlements), DomainJson.Serialize(settlement.Settlements));
        Assert.Equal(DomainJson.Serialize(expected.Rural), DomainJson.Serialize(settlement.Rural));
        Assert.Same(world.FindSettlement(id)!.Places.Settlements, settlement.Settlements);

        Assert.NotNull(settlement.Capital);
        Assert.Equal(region.Plan!.Population.Total, settlement.CityPersons + settlement.TownPersons + settlement.VillagePersons);
        Assert.Equal(0, settlement.RuralPersons);

        // The cities and towns come back from the stored form of the region.
        var restored = Region.FromSnapshot(DomainJson.Deserialize<RegionSnapshot>(DomainJson.Serialize(region.ToSnapshot())));
        Assert.Equal(DomainJson.Serialize(settlement.Settlements), DomainJson.Serialize(restored.Settlement!.Settlements));
    }
}
