using Gameworld.Domain;
using Gameworld.Generation;
using Gameworld.Generation.People;
using Gameworld.Generation.Stages;

namespace Gameworld.Tests;

/// <summary>The persons of the households of a region: society-generation.md section 7.</summary>
public class PersonTests
{
    private static readonly GridCoord Here = new(3, -2);
    private static readonly RegionId HereId = new(Here);
    private static readonly HouseholdPlace Town = new(SettlementTier.Town, false);
    private static readonly HouseholdPlace Capital = new(SettlementTier.Capital, true);

    private static PersonRules Rules(ParameterSet? parameters = null, uint seed = 7, Catalogue? catalogue = null)
    {
        var p = parameters ?? ParameterSet.Default;
        var c = catalogue ?? Catalogue.Default;
        return new PersonRules(p, c, new LooksRules(c, seed), seed);
    }

    private static Household Home(
        int slot, int family, WealthLevel wealth = WealthLevel.Common, Sex sex = Sex.Male, int age = 40,
        int? faction = null, HouseholdKin? kin = null, params (RaceId Race, long Persons)[] servants) =>
        new(new HouseholdId(HereId, slot), new SettlementId(HereId, 0), faction is { } f ? new FactionId(HereId, f) : null, RaceId.Midlanders, wealth, "Alder", sex, age, family,
            servants.Select(s => new RacePersons(s.Race, s.Persons)).ToArray(), kin);

    private static Faction Faction(FactionType type, params VocationId[] vocations) =>
        new(new FactionId(HereId, 0), FactionRole.Ruling, type, FactionForm.Crown, RaceId.Midlanders, new PatchId(0, 0), null, vocations, null, 0.5);

    /// <summary>What holds for the persons of every household.</summary>
    private static void AssertSound(Household household, IReadOnlyList<Person> persons, ParameterSet parameters)
    {
        Assert.Equal(household.Persons, persons.Count);
        Assert.Equal(Enumerable.Range(0, persons.Count), persons.Select(p => p.Slot));
        Assert.All(persons, p => Assert.Equal(household.Id, p.Household));
        Assert.All(persons, p => Assert.InRange(p.Age, 0, PersonRules.MaxAge));
        Assert.All(persons, p => Assert.False(string.IsNullOrWhiteSpace(p.GivenName)));
        Assert.All(persons, p => Assert.NotNull(p.Looks));

        // The head is the one of the Stub, and the family is as large as the Stub says.
        var head = persons[0];
        Assert.Equal((HouseholdRole.Head, household.HeadSex, household.HeadAge, household.Race), (head.Role, head.Sex, head.Age, head.Race));
        Assert.Single(persons, p => p.Role == HouseholdRole.Head);
        var family = persons.Where(p => p.Role != HouseholdRole.Servant).ToList();
        Assert.Equal(household.Family, family.Count);
        Assert.All(family, p => Assert.Equal((household.Surname, household.Race), (p.Surname, p.Race)));

        // The servants follow the family, each of the race the Stub gives.
        var servants = persons.Skip(household.Family).ToList();
        Assert.All(servants, p => Assert.Equal(HouseholdRole.Servant, p.Role));
        Assert.Equal(
            household.Servants.SelectMany(s => Enumerable.Repeat(s.Race, (int)s.Persons)),
            servants.Select(p => p.Race));
        Assert.All(servants, p => Assert.InRange(p.Age, PersonRules.MinServantAge, PersonRules.MaxServantAge));
        Assert.All(servants, p => Assert.Null(p.Spouse ?? p.Father ?? p.Mother));

        // Husband and wife point at each other and are of age.
        foreach (var p in persons.Where(p => p.Spouse != null))
        {
            var other = persons[p.Spouse!.Value.Slot];
            Assert.Equal(p.Id, other.Spouse);
            Assert.NotEqual(p.Sex, other.Sex);
            Assert.True(p.Age >= PersonRules.MinSpouseAge);
        }
        Assert.True(persons.Count(p => p.Role == HouseholdRole.Spouse) <= 1);
        if (persons.SingleOrDefault(p => p.Role == HouseholdRole.Spouse) is { } spouse) Assert.Equal(0, spouse.Spouse?.Slot);

        // A father is a man and a mother a woman, each old enough to be the parent.
        foreach (var p in persons)
        {
            if (p.Father?.Slot is { } f)
            {
                Assert.Equal(Sex.Male, persons[f].Sex);
                Assert.True(persons[f].Age - p.Age >= PersonRules.ParentAgeGap, $"A father of {persons[f].Age} with a child of {p.Age}.");
            }
            if (p.Mother?.Slot is { } m)
            {
                Assert.Equal(Sex.Female, persons[m].Sex);
                Assert.True(persons[m].Age - p.Age >= PersonRules.ParentAgeGap, $"A mother of {persons[m].Age} with a child of {p.Age}.");
                Assert.True(persons[m].Age - p.Age <= PersonRules.MotherAgeSpan, $"A mother of {persons[m].Age} with a child of {p.Age}.");
            }
        }

        // A child is the child of the head and of its husband or wife; a parent is the parent of the head and its siblings.
        var couple = persons.Where(p => p.Role is HouseholdRole.Head or HouseholdRole.Spouse).ToList();
        foreach (var child in persons.Where(p => p.Role == HouseholdRole.Child))
        {
            Assert.Equal(couple.SingleOrDefault(p => p.Sex == Sex.Male)?.Id, child.Father);
            Assert.Equal(couple.SingleOrDefault(p => p.Sex == Sex.Female)?.Id, child.Mother);
        }
        var parents = persons.Where(p => p.Role == HouseholdRole.Parent).ToList();
        Assert.True(parents.Count <= 2);
        Assert.Equal(parents.Count, parents.Select(p => p.Sex).Distinct().Count());
        if (household.Kin != null) Assert.Empty(parents);
        foreach (var born in persons.Where(p => p.Role is HouseholdRole.Head or HouseholdRole.Sibling))
        {
            Assert.Equal(parents.SingleOrDefault(p => p.Sex == Sex.Male)?.Id, born.Father);
            Assert.Equal(parents.SingleOrDefault(p => p.Sex == Sex.Female)?.Id, born.Mother);
        }
        Assert.All(persons.Where(p => p.Role == HouseholdRole.Sibling), p =>
            Assert.True(Math.Abs(p.Age - head.Age) <= PersonRules.SiblingAgeSpread && p.Age >= PersonRules.MinSiblingAge));

        // A vocation is one of the list, and nobody below the working age has one.
        var vocations = Catalogue.Default.Vocations.Select(v => v.Id).ToHashSet();
        Assert.All(persons.Where(p => p.Vocation != null), p => Assert.Contains(p.Vocation!.Value, vocations));
        Assert.All(family.Where(p => p.Age < parameters.People.WorkingAge), p => Assert.Null(p.Vocation));
    }

    [Fact]
    public void The_defaults_are_those_of_the_doc_and_are_read_from_a_file()
    {
        var p = ParameterSet.Default.People;
        Assert.Equal((0.75, 14, 0.1, 0.6, VocationId.Servant), (p.SpouseChance, p.WorkingAge, p.LandWorkFactor, p.SameVocationChance, p.ServantVocation));

        var read = ParameterSet.FromJson("""{ "People": { "WorkingAge": 12 } }""").People;
        Assert.Equal((12, 0.75), (read.WorkingAge, read.SpouseChance));

        // Every default vocation has a standing on the scale of six, as research/vocations.md gives it.
        var vocations = Catalogue.Default.Vocations;
        Assert.All(vocations, v => Assert.True(1 <= v.Standing.Min && v.Standing.Min <= v.Standing.Max && v.Standing.Max <= 6, v.Id.ToString()));
        IntRange Standing(VocationId id) => vocations.Single(v => v.Id == id).Standing;
        Assert.Equal(
            (new IntRange(6, 6), new IntRange(4, 5), new IntRange(1, 5), new IntRange(2, 2), new IntRange(1, 1)),
            (Standing(VocationId.Noble), Standing(VocationId.Priest), Standing(VocationId.Courtesan), Standing(VocationId.Servant), Standing(VocationId.Beggar)));
        Assert.Equal(13, vocations.Count(v => v.Standing.Min < v.Standing.Max));
    }

    [Fact]
    public void A_household_gets_its_head_its_family_and_its_servants()
    {
        var parameters = ParameterSet.Default;
        var rules = Rules();
        var household = Home(4, family: 5, WealthLevel.Rich, Sex.Female, 44, servants: [(RaceId.Midlanders, 2), (RaceId.Dwarf, 1)]);
        var persons = rules.PersonsOf(household, null, Capital);
        AssertSound(household, persons, parameters);
        Assert.Equal(8, persons.Count);

        // The servants have the vocation of a servant and a surname of their own.
        var servants = persons.Skip(5).ToList();
        Assert.Equal([RaceId.Midlanders, RaceId.Midlanders, RaceId.Dwarf], servants.Select(p => p.Race));
        Assert.All(servants, p => Assert.Equal(VocationId.Servant, p.Vocation));
        Assert.All(servants, p => Assert.False(string.IsNullOrWhiteSpace(p.Surname)));

        // The same household gives the same persons; another household, region or seed gives others.
        // The identities are written without the household, so that two lists differ by the persons only.
        static PersonId? Flat(PersonId? id) => id is { } known ? new PersonId(HereId, 0, known.Slot) : null;
        string Json(IReadOnlyList<Person> list) => DomainJson.Serialize(list.Select(p =>
            p with { Id = Flat(p.Id)!.Value, Spouse = Flat(p.Spouse), Father = Flat(p.Father), Mother = Flat(p.Mother) }));
        Assert.Equal(Json(persons), Json(rules.PersonsOf(household, null, Capital)));
        Assert.NotEqual(Json(persons), Json(rules.PersonsOf(household with { Id = household.Id with { Slot = 5 } }, null, Capital)));
        Assert.NotEqual(Json(persons), Json(rules.PersonsOf(household with { Id = new HouseholdId(new RegionId(3, -1), household.Slot) }, null, Capital)));
        Assert.NotEqual(Json(persons), Json(Rules(seed: 8).PersonsOf(household, null, Capital)));

        // A household of one is its head alone.
        var alone = Home(9, family: 1, WealthLevel.Poor, Sex.Female, 23);
        var only = Assert.Single(rules.PersonsOf(alone, null, Town));
        Assert.Equal((HouseholdRole.Head, Sex.Female, 23, "Alder"), (only.Role, only.Sex, only.Age, only.Surname));
        Assert.Null(only.Spouse);
    }

    [Fact]
    public void Ages_and_family_links_hold_in_every_household()
    {
        var parameters = ParameterSet.Default;
        var rules = Rules();
        var roles = new Dictionary<HouseholdRole, int>();
        var withSpouse = 0;
        var households = 0;
        var levels = Enum.GetValues<WealthLevel>();
        for (var slot = 0; slot < 1200; slot++)
        {
            var household = Home(
                slot,
                family: 1 + slot % 8,
                levels[slot % levels.Length],
                slot % 5 == 0 ? Sex.Female : Sex.Male,
                age: 20 + slot * 7 % 46,
                kin: slot % 6 == 0 ? new HouseholdKin(new HouseholdId(HereId, 0), HouseholdRole.Sibling) : null,
                servants: slot % 4 == 0 ? [(RaceId.Midlanders, 1 + slot % 3)] : []);
            var persons = rules.PersonsOf(household, null, slot % 2 == 0 ? Town : Capital);
            AssertSound(household, persons, parameters);
            foreach (var p in persons) roles[p.Role] = roles.GetValueOrDefault(p.Role) + 1;
            if (household.Family >= 2)
            {
                households++;
                if (persons.Any(p => p.Role == HouseholdRole.Spouse)) withSpouse++;
            }
        }

        // Every position occurs, children most of all, and three heads in four of a family of two or more have a husband or a wife.
        Assert.All(Enum.GetValues<HouseholdRole>(), role => Assert.True(roles.GetValueOrDefault(role) > 0, role.ToString()));
        Assert.True(roles[HouseholdRole.Child] > roles[HouseholdRole.Parent] + roles[HouseholdRole.Sibling]);
        Assert.InRange(withSpouse / (double)households, 0.70, 0.80);

        // Without the chance of a spouse there is none, and with a working age of 0 every person of the family works.
        var changed = parameters with { People = new PeopleParameters { SpouseChance = 0, WorkingAge = 0 } };
        var single = Rules(changed).PersonsOf(Home(3, family: 6), null, Town);
        AssertSound(Home(3, family: 6), single, changed);
        Assert.DoesNotContain(single, p => p.Role == HouseholdRole.Spouse);
        Assert.All(single, p => Assert.NotNull(p.Vocation));
    }

    [Fact]
    public void The_head_of_a_household_holds_a_vocation_that_fits_its_wealth_and_its_place()
    {
        var parameters = ParameterSet.Default;
        var rules = Rules();
        var byId = Catalogue.Default.Vocations.ToDictionary(v => v.Id);
        var seen = new Dictionary<WealthLevel, HashSet<VocationId>>();
        foreach (var wealth in Enum.GetValues<WealthLevel>())
            foreach (var place in new[] { Town, Capital, new HouseholdPlace(SettlementTier.City, false) })
                for (var slot = 0; slot < 150; slot++)
                {
                    var household = Home(slot, family: 4, wealth);
                    var persons = rules.PersonsOf(household, null, place);
                    var vocation = byId[persons[0].Vocation!.Value];
                    Assert.True(PersonRules.Fits(vocation, wealth), $"{vocation.Id} for a {wealth} household.");
                    Assert.True(vocation.LowestTier <= place.Tier, $"{vocation.Id} in a {place.Tier}.");
                    Assert.True(!vocation.OnWater || place.OnWater, $"{vocation.Id} away from water.");
                    if (!seen.TryGetValue(wealth, out var set)) seen[wealth] = set = [];
                    set.Add(vocation.Id);

                    // The others of working age hold the vocation of the head or one that fits the same wealth.
                    foreach (var p in persons.Skip(1).Where(p => p.Vocation != null))
                    {
                        var other = byId[p.Vocation!.Value];
                        Assert.True(other.Id == vocation.Id || PersonRules.Fits(other, wealth), $"{other.Id} in a {wealth} household.");
                        Assert.True(other.Id == vocation.Id || rules.WeightIn(other, place) > 0);
                    }
                }
        Assert.Contains(VocationId.Beggar, seen[WealthLevel.Destitute]);
        Assert.Contains(VocationId.Labourer, seen[WealthLevel.Poor]);
        Assert.Contains(VocationId.Weaver, seen[WealthLevel.Common]);
        Assert.Contains(VocationId.Smith, seen[WealthLevel.Comfortable]);
        Assert.Contains(VocationId.Merchant, seen[WealthLevel.Rich]);
        Assert.DoesNotContain(VocationId.Merchant, seen[WealthLevel.Common]);

        // The standing of a vocation against the five levels of wealth.
        Assert.Equal((1, 1), PersonRules.StandingOf(WealthLevel.Destitute));
        Assert.Equal((5, 6), PersonRules.StandingOf(WealthLevel.Rich));
        Assert.True(PersonRules.Fits(byId[VocationId.Noble], WealthLevel.Rich));
        Assert.False(PersonRules.Fits(byId[VocationId.Noble], WealthLevel.Comfortable));
        Assert.True(PersonRules.Fits(byId[VocationId.Healer], WealthLevel.Common) && PersonRules.Fits(byId[VocationId.Healer], WealthLevel.Rich));

        // The work of the land is rare inside a city or a town, a city trade is not found in a town, and a sailor needs water.
        Assert.Equal(3.5, rules.WeightIn(byId[VocationId.Farmer], Town), 9);
        Assert.Equal(0, rules.WeightIn(byId[VocationId.Merchant], Town));
        Assert.Equal(0.5, rules.WeightIn(byId[VocationId.Merchant], Capital));
        Assert.Equal(0, rules.WeightIn(byId[VocationId.Sailor], Town));
        Assert.Equal(1.2, rules.WeightIn(byId[VocationId.Sailor], Capital));

        // Where no vocation fits the wealth, the nearest lower level gives one; with no vocation at all there is none.
        var few = Catalogue.Default with { Vocations = [byId[VocationId.Labourer], byId[VocationId.Smith]] };
        Assert.Equal(VocationId.Smith, Rules(catalogue: few).FittingVocation(WealthLevel.Rich, Town, 0.5));
        Assert.Equal(VocationId.Labourer, Rules(catalogue: few).FittingVocation(WealthLevel.Common, Town, 0.5));
        Assert.Equal(VocationId.Labourer, Rules(catalogue: few).FittingVocation(WealthLevel.Destitute, Town, 0.5));
        Assert.Null(Rules(catalogue: few with { Vocations = [] }).FittingVocation(WealthLevel.Common, Town, 0.5));
    }

    [Fact]
    public void The_head_of_a_household_of_a_faction_holds_a_vocation_of_the_faction()
    {
        var parameters = ParameterSet.Default;
        var rules = Rules();
        VocationId? Head(Faction faction, PersonRules? with = null, WealthLevel wealth = WealthLevel.Rich) =>
            (with ?? rules).PersonsOf(Home(1, family: 3, wealth, faction: 0), faction, Town)[0].Vocation;

        // Those who lead a faction that gathers no vocation, by its type. The tier of the place does not hold them back.
        Assert.Equal(VocationId.Noble, Head(Faction(FactionType.Family)));
        Assert.Equal(VocationId.Noble, Head(Faction(FactionType.Race)));
        Assert.Equal(VocationId.Merchant, Head(Faction(FactionType.Vocation)));
        Assert.Equal(VocationId.Priest, Head(Faction(FactionType.Belief)));
        Assert.Equal(VocationId.Mage, Head(Faction(FactionType.Magic)));
        Assert.Equal(VocationId.Official, Head(Faction(FactionType.Place)));

        // A faction that gathers vocations: one of them, whatever the wealth of the household.
        Assert.Equal(VocationId.Smith, Head(Faction(FactionType.Vocation, VocationId.Smith), wealth: WealthLevel.Common));
        var company = Enumerable.Range(0, 60)
            .Select(slot => rules.PersonsOf(Home(slot, family: 1, faction: 0), Faction(FactionType.Vocation, VocationId.Soldier, VocationId.Guard), Town)[0].Vocation)
            .ToHashSet();
        Assert.Equal([VocationId.Soldier, VocationId.Guard], company.OrderBy(v => v));

        // A vocation that is not in the list is not held: the head gets one that fits the wealth of the household.
        var off = Catalogue.Default with { Vocations = Catalogue.Default.Vocations.Where(v => v.Id is not (VocationId.Noble or VocationId.Servant)).ToArray() };
        var fallback = Head(Faction(FactionType.Family), Rules(catalogue: off));
        Assert.NotEqual(VocationId.Noble, fallback);
        Assert.True(PersonRules.Fits(Catalogue.Default.Vocations.Single(v => v.Id == fallback), WealthLevel.Rich));

        // And a servant has no vocation when the vocation of the servants is not in the list.
        var served = Rules(catalogue: off).PersonsOf(Home(2, family: 1, servants: [(RaceId.Midlanders, 2)]), null, Town);
        Assert.All(served.Skip(1), p => Assert.Null(p.Vocation));
    }

    [Fact]
    public void The_tier_of_a_place_follows_from_what_it_is()
    {
        Settlement Place(SettlementKind kind, bool capital) => new(new SettlementId(HereId, 0), "Alderbury", kind, capital, new PatchId(0, 0), 1, 10, []);
        Assert.Equal(SettlementTier.Capital, PersonRules.TierOf(Place(SettlementKind.City, true)));
        Assert.Equal(SettlementTier.City, PersonRules.TierOf(Place(SettlementKind.City, false)));
        Assert.Equal(SettlementTier.Town, PersonRules.TierOf(Place(SettlementKind.Town, false)));
    }

    [Fact]
    public void Generated_regions_people_every_household()
    {
        var world = World.Create("cellgen");
        var total = 0;
        foreach (var id in RegionStageRules.RegionsWithin(new RegionId(0, 0), 1))
        {
            var plan = world.PlanOf(id);
            var settlements = SettlementBuilder.Build(world, plan).Settlements;
            var households = HouseholdBuilder.Build(world, plan, settlements);
            var people = PeopleBuilder.Build(world, plan, settlements, households);
            total += people.Persons.Count;

            foreach (var household in households.Households)
                AssertSound(household, people.Of(household).ToList(), world.Parameters);

            // Every person of a city or a town is a person of a household, race by race.
            foreach (var settlement in settlements)
            {
                var slots = households.In(settlement).Select(h => h.Id).ToHashSet();
                var living = people.Persons.Where(p => slots.Contains(p.Household)).ToList();
                Assert.Equal(settlement.Persons, living.Count);
                foreach (var race in settlement.Races)
                    Assert.Equal(race.Persons, living.Count(p => p.Race == race.Race));
            }

            // The head of a branch of a house is the age the kinship allows.
            foreach (var branch in households.Households.Where(h => h.Kin != null))
            {
                var first = households.Households[branch.Kin!.Household.Slot];
                Assert.Equal((first.Faction, first.Surname), (branch.Faction, branch.Surname));
                if (branch.Kin.Relation == HouseholdRole.Child) Assert.True(first.HeadAge - branch.HeadAge >= 18);
            }
        }
        Assert.True(total > 300, $"Only {total} persons.");
    }

    [Fact]
    public void The_households_and_the_persons_of_a_region_are_stored_with_it()
    {
        var world = World.Create("cellgen");
        var id = new RegionId(0, 0);
        Assert.Null(world.FindHouseholds(id));
        Assert.Null(world.FindPeople(id));

        var region = world.Advance(id, RegionStage.Housed);
        Assert.Equal(RegionStage.Housed, region.Stage);
        Assert.Same(world.FindHouseholds(id), region.Households);
        Assert.Null(region.People);
        Assert.Null(world.FindPeople(id));

        var people = world.PeopleOf(id);
        Assert.Equal(RegionStage.Peopled, region.Stage);
        Assert.Same(people, region.People);
        Assert.Same(region.Households, world.HouseholdsOf(id));
        Assert.Equal(region.Settlement!.CityPersons + region.Settlement.TownPersons + region.Settlement.VillagePersons, people.Persons.Count);
        Assert.Equal(region.Plan!.Population.Total, people.Persons.Count);
        Assert.Equal(region.Households!.Households.Sum(h => h.Persons), people.Persons.Count);

        // The stages of the regions around it are not moved by the two stages: they need the region itself only.
        Assert.All(RegionStageRules.Bordering(id), r => Assert.True(world.StageOf(r) < RegionStage.Settled));

        // They come back from the stored form of the region.
        var restored = Region.FromSnapshot(DomainJson.Deserialize<RegionSnapshot>(DomainJson.Serialize(region.ToSnapshot())));
        Assert.Equal(RegionStage.Peopled, restored.Stage);
        Assert.Equal(DomainJson.Serialize(region.Households), DomainJson.Serialize(restored.Households));
        Assert.Equal(DomainJson.Serialize(region.People), DomainJson.Serialize(restored.People));
    }
}
