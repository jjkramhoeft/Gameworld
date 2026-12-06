using Gameworld.Domain;
using Gameworld.Generation;
using Gameworld.Generation.Vocations;

namespace Gameworld.Tests;

/// <summary>The vocations and their tools: society-generation.md sections 8 and 8.1.</summary>
public class VocationTests
{
    private static readonly Vocation Smith = new(VocationId.Smith, "Smith", true, VocationSector.Craft, SettlementTier.Countryside);
    private static readonly Vocation Farmer = new(VocationId.Farmer, "Farmer", true, VocationSector.LandAndWater, SettlementTier.Countryside);

    private static Tool Tool(string id, double emblemWeight, params VocationId[] vocations) =>
        new(id, id, true, vocations) { EmblemWeight = emblemWeight };

    private static Catalogue With(IReadOnlyList<Vocation> vocations, params Tool[] tools) =>
        Catalogue.Default with { Vocations = vocations, Tools = tools };

    [Fact]
    public void The_default_tools_fit_the_default_vocations()
    {
        var catalogue = Catalogue.Default;
        var tools = catalogue.Tools;
        Assert.Equal(146, tools.Count);
        Assert.Equal(tools.Count, tools.Select(t => t.Id).Distinct().Count());
        Assert.All(tools, t => Assert.True(t.Enabled, t.Id));
        Assert.All(tools, t => Assert.InRange(t.EmblemWeight, 0, 3));

        // Every default vocation has at least two tools, and at least one of them can be its emblem.
        var rules = new VocationRules(catalogue);
        Assert.Equal(51, catalogue.Vocations.Count);
        foreach (var vocation in catalogue.Vocations)
        {
            Assert.True(rules.ToolsOf(vocation.Id).Count >= 2, vocation.Id.ToString());
            Assert.NotEmpty(rules.EmblemsOf(vocation.Id));
        }

        // A tool stands under the vocation it belongs to most, which it lists first.
        Assert.Equal(["anvil", "hammersAndTongs"], tools.Where(t => t.Vocations[0] == VocationId.Smith).Select(t => t.Id));
        Assert.Equal(["bellows", "anvil", "hammersAndTongs"], rules.ToolsOf(VocationId.Smith).Select(t => t.Id));
        Assert.Equal([VocationId.Hunter, VocationId.Soldier, VocationId.Bandit], tools.Single(t => t.Id == "longbow").Vocations);
        Assert.DoesNotContain(rules.EmblemsOf(VocationId.Tanner), t => t.Id == "tanPits");
        Assert.Contains(rules.ToolsOf(VocationId.Tanner), t => t.Id == "tanPits");

        // The world of the defaults has the rules.
        Assert.NotEmpty(World.Create("tools").VocationRules.ToolsOf(VocationId.Farmer));
    }

    [Fact]
    public void The_vocation_ids_are_the_vocations_of_the_list_in_order()
    {
        Assert.Equal(Enum.GetValues<VocationId>(), Catalogue.Default.Vocations.Select(v => v.Id));
    }

    [Fact]
    public void The_default_tools_follow_the_tools_basis()
    {
        // Every entry of docs/tools-basis.md is a tool: its heading is the name, and its line
        // "Fitting vocations" (which can wrap) names the vocations, in the names of the list.
        var idOf = Catalogue.Default.Vocations.ToDictionary(v => v.Name, v => v.Id);
        var lines = File.ReadAllLines(Path.Combine(DomainTests.RepoRoot(), "docs", "tools-basis.md"));
        var documented = new List<(string Name, string Vocations)>();
        string? name = null;
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("#### ")) name = lines[i][5..].Trim();
            if (!lines[i].StartsWith("- **Fitting vocations.**")) continue;
            var text = lines[i]["- **Fitting vocations.**".Length..];
            while (i + 1 < lines.Length && lines[i + 1].StartsWith("  ")) text += " " + lines[++i].Trim();
            var vocations = text.Trim().TrimEnd('.').Split(',', StringSplitOptions.TrimEntries).Select(v => idOf[v]);
            documented.Add((name!, string.Join(",", vocations)));
        }
        Assert.Equal(documented, Catalogue.Default.Tools.Select(t => (t.Name, string.Join(",", t.Vocations))));
    }

    [Fact]
    public void A_tool_or_a_vocation_that_is_off_drops_out()
    {
        var hammer = Tool("hammer", 3, VocationId.Smith);
        var tongs = Tool("tongs", 0, VocationId.Smith, VocationId.Farmer);
        var off = Tool("file", 2, VocationId.Smith) with { Enabled = false };
        var rules = new VocationRules(With([Smith, Farmer], hammer, tongs, off));
        Assert.Equal(["hammer", "tongs"], rules.ToolsOf(VocationId.Smith).Select(t => t.Id));
        Assert.Equal(["hammer"], rules.EmblemsOf(VocationId.Smith).Select(t => t.Id));
        Assert.Equal(["tongs"], rules.ToolsOf(VocationId.Farmer).Select(t => t.Id));
        Assert.Empty(rules.EmblemsOf(VocationId.Farmer));
        Assert.Empty(rules.ToolsOf(VocationId.Mason));

        var noSmith = new VocationRules(With([Smith with { Enabled = false }, Farmer], hammer, tongs));
        Assert.Empty(noSmith.ToolsOf(VocationId.Smith));
        Assert.Equal(["tongs"], noSmith.ToolsOf(VocationId.Farmer).Select(t => t.Id));

        // A tool left without its emblem weight weighs 1.
        Assert.Equal(1, new Tool("x", "X", true, [VocationId.Smith]).EmblemWeight);
    }

    [Fact]
    public void A_wrong_tool_or_vocation_is_refused()
    {
        Vocation[] vocations = [Smith, Farmer];
        Assert.Throws<ArgumentException>(() => new VocationRules(With(vocations, Tool("hammer", 1))));
        Assert.Throws<ArgumentException>(() => new VocationRules(With(vocations, Tool("hammer", 1, VocationId.Smith), Tool("hammer", 2, VocationId.Farmer))));
        Assert.Throws<ArgumentException>(() => new VocationRules(With(vocations, Tool("", 1, VocationId.Smith))));
        Assert.Throws<ArgumentException>(() => new VocationRules(With(vocations, Tool("hammer", -1, VocationId.Smith))));
        Assert.Throws<ArgumentException>(() => new VocationRules(With(vocations, Tool("hammer", double.NaN, VocationId.Smith))));
        Assert.Throws<ArgumentException>(() => new VocationRules(With([Smith, Smith], Tool("hammer", 1, VocationId.Smith))));

        // The world is refused with its catalogue.
        Assert.Throws<ArgumentException>(() => World.Create("tools", catalogue: With(vocations, Tool("hammer", 1))));
    }
}
