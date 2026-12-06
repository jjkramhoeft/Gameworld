using Gameworld.Domain;
using Gameworld.Generation.Basics;

namespace Gameworld.Tests;

/// <summary>Values that several test classes build the same way.</summary>
internal static class TestData
{
    /// <summary>One frequency for every biome.</summary>
    public static Dictionary<Biome, double> Everywhere(double f) =>
        Enum.GetValues<Biome>().ToDictionary(biome => biome, _ => f);

    /// <summary>A frequency for the biomes named, and none for the others.</summary>
    public static Dictionary<Biome, double> Only(params (Biome Biome, double Frequency)[] frequencies) =>
        frequencies.ToDictionary(x => x.Biome, x => x.Frequency);

    // The stand-in races of a test that only needs "some races": the ids of the first eight
    // races of the list, in its order. The first seven have the Common name style. A test that
    // builds its own races gives them its own values; only the id is borrowed.
    public const RaceId A = RaceId.Northmen;
    public const RaceId B = RaceId.Midlanders;
    public const RaceId C = RaceId.SaltroadFolk;
    public const RaceId D = RaceId.Sunlanders;
    public const RaceId E = RaceId.GrassRiders;
    public const RaceId F = RaceId.Rainkeepers;
    public const RaceId G = RaceId.CanalFolk;
    public const RaceId H = RaceId.Elf;

    /// <summary>A race that is on, with its id as its name.</summary>
    public static Race RaceOf(RaceId id, Dictionary<Biome, double> frequency) => new(id, id.ToString(), true, frequency);

    /// <summary>A generator of its own for a purpose and an index.</summary>
    public static Sfc32 Rng(uint purpose, int i) => new(Hashing.Hash4(20261120, purpose, i, 0));
}
