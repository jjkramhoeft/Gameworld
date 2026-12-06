using Gameworld.Domain;

namespace Gameworld.Generation.Vocations;

/// <summary>
/// The vocations and their tools (society-generation.md sections 8 and 8.1). It checks the two
/// lists of the Catalogue when the world is created and answers which tools a vocation works
/// with. Nothing is drawn here: the vocations of a place and a person, and the emblems of a coat
/// of arms, are later steps that read these answers.
/// </summary>
public sealed class VocationRules
{
    private readonly Dictionary<VocationId, Vocation> _vocations = new();
    private readonly Dictionary<VocationId, Tool[]> _toolsOf = new();

    /// <exception cref="ArgumentException">
    /// A vocation is listed twice; a tool has no id or shares its id, or lists no vocation, or has
    /// an emblem weight that is not a number of 0 or more.
    /// </exception>
    public VocationRules(Catalogue catalogue)
    {
        foreach (var vocation in catalogue.Vocations)
            if (!_vocations.TryAdd(vocation.Id, vocation))
                throw new ArgumentException($"The Catalogue lists the vocation {vocation.Id} more than once.", nameof(catalogue));

        var toolIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var tool in catalogue.Tools)
        {
            if (string.IsNullOrWhiteSpace(tool.Id))
                throw new ArgumentException("A tool of the Catalogue has no id.", nameof(catalogue));
            if (!toolIds.Add(tool.Id))
                throw new ArgumentException($"The Catalogue lists the tool id \"{tool.Id}\" more than once.", nameof(catalogue));
            if (tool.Vocations is not { Count: > 0 })
                throw new ArgumentException($"The tool \"{tool.Id}\" lists no vocation.", nameof(catalogue));
            if (!(tool.EmblemWeight >= 0) || double.IsInfinity(tool.EmblemWeight))
                throw new ArgumentException($"The tool \"{tool.Id}\" has the emblem weight {tool.EmblemWeight}; it must be a number of 0 or more.", nameof(catalogue));
        }

        // A tool that is off is no tool of any vocation, and a vocation that is off has no tools.
        foreach (var vocation in catalogue.Vocations.Where(v => v.Enabled))
            _toolsOf[vocation.Id] = catalogue.Tools
                .Where(t => t.Enabled && t.Vocations.Contains(vocation.Id))
                .ToArray();
    }

    /// <summary>
    /// The tools a vocation works with, in the order of the Tools list: the tools that are on and
    /// list the vocation. Empty for a vocation that is off or not in the list.
    /// </summary>
    public IReadOnlyList<Tool> ToolsOf(VocationId vocation) =>
        _toolsOf.TryGetValue(vocation, out var tools) ? tools : [];

    /// <summary>
    /// The tools of a vocation that can stand for it as an emblem: those of <see cref="ToolsOf"/>
    /// with an emblem weight above 0, in the order of the Tools list. A draw of an emblem weighs
    /// them by <see cref="Tool.EmblemWeight"/>.
    /// </summary>
    public IReadOnlyList<Tool> EmblemsOf(VocationId vocation) =>
        ToolsOf(vocation).Where(t => t.EmblemWeight > 0).ToArray();
}
