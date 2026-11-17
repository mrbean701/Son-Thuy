using UnityEngine;

/// <summary>
/// Eight sprite facings (D-004), ordered clockwise starting at north. The underlying
/// value is the sprite-sheet column index, so <c>(int)facing</c> can index a row of frames.
/// </summary>
public enum Facing8
{
    North = 0,
    NorthEast = 1,
    East = 2,
    SouthEast = 3,
    South = 4,
    SouthWest = 5,
    West = 6,
    NorthWest = 7,
}

/// <summary>Direction and facing conversions shared by gameplay code and sprite selection.</summary>
public static class Facing8Util
{
    /// <summary>Size of one facing sector in degrees (360 / 8).</summary>
    public const float SectorDegrees = 45f;

    /// <summary>
    /// Snaps a world-space XY direction to the nearest of eight facings. Angles are measured
    /// clockwise from +Y (north), which matches Unity's 2D screen orientation. A near-zero
    /// direction keeps <paramref name="fallback"/> (south by default) instead of snapping noise.
    /// </summary>
    public static Facing8 FromDirection(Vector2 direction, Facing8 fallback = Facing8.South)
    {
        if (direction.sqrMagnitude < 1e-8f)
            return fallback;

        float degrees = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        int sector = Mathf.RoundToInt(degrees / SectorDegrees);
        return (Facing8)(((sector % 8) + 8) % 8);
    }

    /// <summary>Unit vector pointing in the given facing (north = +Y, east = +X).</summary>
    public static Vector2 ToDirection(Facing8 facing)
    {
        float radians = (int)facing * SectorDegrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
    }

    /// <summary>True for the four facings aligned with a screen axis (used for run/idle variants later).</summary>
    public static bool IsCardinal(Facing8 facing)
    {
        return ((int)facing & 1) == 0;
    }
}
