using System.ComponentModel.DataAnnotations;

namespace Gameworld.Domain;

/// <summary>
/// A tool: a thing a vocation works with, such as the anvil of the smith or the sickle of the
/// farmer. The tools are a list in the Catalogue, like the vocations, so the code knows no
/// tool by name. A tool names the vocations that work with it. Nothing draws a tool yet: the
/// coats of arms of families, guilds and some cities are to take their charges from the tools
/// of a vocation, and the portrait of a person can show them (society-generation.md
/// section 8.1).
/// </summary>
/// <param name="Id">The id the generated data knows the tool by, in camelCase like heavyPlough.
/// Unique in the list; keep it when the name changes.</param>
/// <param name="Name">The name shown for the tool.</param>
/// <param name="Enabled">Whether the tool exists in the world. A tool that is off is no tool of any
/// vocation.</param>
/// <param name="Vocations">The ids of the vocations that work with the tool, the vocation it
/// belongs to most first. Every id must be a vocation of the Vocations list, and a tool lists at
/// least one (society §8.1).</param>
public sealed partial record Tool(
    string Id,
    string Name,
    bool Enabled,
    IReadOnlyList<string> Vocations)
{
    /// <summary>
    /// How well the tool serves as the emblem of its vocations on a coat of arms, a banner or a
    /// sign: the weight it has when an emblem is drawn among the tools of a vocation. 0 means
    /// never: a tool that cannot be drawn as one plain figure, such as a kiln or a pit. The
    /// defaults run from 0 to 3, and 3 is the tool that is the sign of its trade, such as the anvil
    /// of the smith (society §8.1).
    /// </summary>
    [Range(0, 10)]
    public double EmblemWeight { get; init; } = 1;

    /// <summary>
    /// What the tool is: its form, what it is made of and how it is used (society §8.1). A picture
    /// of it is drawn from this text, so an invented one needs it to look the same every time. No
    /// generation rule reads it. The text "**missing description**" marks one that is not written
    /// yet.
    /// </summary>
    public string Description { get; init; } = DefaultTexts.Missing;

    /// <summary>
    /// The lore of the tool: what the peoples of the world make of it and tell about it (society
    /// §8.1). No generation rule reads it. The text "**missing description**" marks one that is not
    /// written yet.
    /// </summary>
    public string Lore { get; init; } = DefaultTexts.Missing;

    private static Tool Make(string id, string name, double emblemWeight, string[] vocations)
    {
        var (description, lore) = DefaultTexts.Of(DefaultTexts.Tools, id);
        return new(id, name, true, vocations) { EmblemWeight = emblemWeight, Description = description, Lore = lore };
    }
}
