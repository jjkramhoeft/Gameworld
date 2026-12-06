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
    private readonly Dictionary<string, Vocation> _vocations = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Tool[]> _toolsOf = new(StringComparer.Ordinal);

    /// <exception cref="ArgumentException">
    /// A vocation or a tool has no id or shares its id; a tool lists no vocation, a vocation that is
    /// not in the list, or an emblem weight that is not a number of 0 or more.
    /// </exception>
    public VocationRules(Catalogue catalogue)
    {
        foreach (var vocation in catalogue.Vocations)
        {
            if (string.IsNullOrWhiteSpace(vocation.Id))
                throw new ArgumentException("A vocation of the Catalogue has no id.", nameof(catalogue));
            if (!_vocations.TryAdd(vocation.Id, vocation))
                throw new ArgumentException($"The Catalogue lists the vocation id \"{vocation.Id}\" more than once.", nameof(catalogue));
        }

        var toolIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var tool in catalogue.Tools)
        {
            if (string.IsNullOrWhiteSpace(tool.Id))
                throw new ArgumentException("A tool of the Catalogue has no id.", nameof(catalogue));
            if (!toolIds.Add(tool.Id))
                throw new ArgumentException($"The Catalogue lists the tool id \"{tool.Id}\" more than once.", nameof(catalogue));
            if (tool.Vocations is not { Count: > 0 })
                throw new ArgumentException($"The tool \"{tool.Id}\" lists no vocation.", nameof(catalogue));
            foreach (var vocation in tool.Vocations)
                if (vocation is null || !_vocations.ContainsKey(vocation))
                    throw new ArgumentException($"The tool \"{tool.Id}\" lists \"{vocation}\" in Vocations, which is not a vocation of the Catalogue.", nameof(catalogue));
            if (!(tool.EmblemWeight >= 0) || double.IsInfinity(tool.EmblemWeight))
                throw new ArgumentException($"The tool \"{tool.Id}\" has the emblem weight {tool.EmblemWeight}; it must be a number of 0 or more.", nameof(catalogue));
        }

        // A tool that is off is no tool of any vocation, and a vocation that is off has no tools.
        foreach (var vocation in catalogue.Vocations.Where(v => v.Enabled))
            _toolsOf[vocation.Id] = catalogue.Tools
                .Where(t => t.Enabled && t.Vocations.Contains(vocation.Id, StringComparer.Ordinal))
                .ToArray();
    }

    /// <summary>
    /// The tools a vocation works with, in the order of the Tools list: the tools that are on and
    /// list the vocation. Empty for a vocation that is off or not in the list.
    /// </summary>
    public IReadOnlyList<Tool> ToolsOf(string vocationId) =>
        _toolsOf.TryGetValue(vocationId, out var tools) ? tools : [];

    /// <summary>
    /// The tools of a vocation that can stand for it as an emblem: those of <see cref="ToolsOf"/>
    /// with an emblem weight above 0, in the order of the Tools list. A draw of an emblem weighs
    /// them by <see cref="Tool.EmblemWeight"/>.
    /// </summary>
    public IReadOnlyList<Tool> EmblemsOf(string vocationId) =>
        ToolsOf(vocationId).Where(t => t.EmblemWeight > 0).ToArray();
}
