using Gameworld.Domain;

namespace Gameworld.Generation.Vocations;

/// <summary>
/// The vocations and their tools (society-generation.md sections 8 and 8.1). It answers which tools a vocation works with. Nothing is drawn here: the vocations of a place and a person, and the emblems of a coat
/// of arms, are later steps that read these answers.
/// </summary>
public sealed class VocationRules
{
    private readonly Dictionary<VocationId, Tool[]> _toolsOf = new();

    public VocationRules(Catalogue catalogue)
    {
        foreach (var vocation in catalogue.Vocations)
            _toolsOf[vocation.Id] = [.. catalogue.Tools.Where(t => t.Vocations.Contains(vocation.Id))];
    }

    /// <summary>
    /// The tools a vocation works with, in the order of the Tools list: the tools that list the
    /// vocation. Empty for a vocation that is not in the list.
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
