using System;
using NUnit.Framework;
using UnityEngine;

namespace SonThuy.Tests
{
    /// <summary>
    /// EditMode tests for the eight-way facing math (D-004). Facing8Util is pure managed code,
    /// so these run in batchmode without a scene, a player, or an input device.
    /// </summary>
    public class Facing8Tests
    {
        private const float AngleTolerance = 1e-3f;

        /// <summary>(a) Each of the eight compass vectors must land in its own sector.</summary>
        [TestCase(0f, 1f, Facing8.North)]
        [TestCase(1f, 1f, Facing8.NorthEast)]
        [TestCase(1f, 0f, Facing8.East)]
        [TestCase(1f, -1f, Facing8.SouthEast)]
        [TestCase(0f, -1f, Facing8.South)]
        [TestCase(-1f, -1f, Facing8.SouthWest)]
        [TestCase(-1f, 0f, Facing8.West)]
        [TestCase(-1f, 1f, Facing8.NorthWest)]
        public void FromDirection_MapsEightCompassVectors(float x, float y, Facing8 expected)
        {
            Assert.AreEqual(expected, Facing8Util.FromDirection(new Vector2(x, y)),
                $"direction ({x}, {y}) should snap to {expected}");
        }

        /// <summary>The cardinal/diagonal split must not collapse: all eight values appear.</summary>
        [Test]
        public void FromDirection_CompassSweep_CoversAllEightFacings()
        {
            var seen = new bool[8];
            for (int i = 0; i < 8; i++)
            {
                float radians = i * Facing8Util.SectorDegrees * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
                seen[(int)Facing8Util.FromDirection(direction)] = true;
            }

            for (int i = 0; i < seen.Length; i++)
                Assert.IsTrue(seen[i], $"facing {(Facing8)i} was never produced by a 45-degree sweep");
        }

        /// <summary>(b) A zero direction must keep the caller's fallback, not snap to noise.</summary>
        [Test]
        public void FromDirection_ZeroVector_ReturnsFallback()
        {
            Assert.AreEqual(Facing8.South, Facing8Util.FromDirection(Vector2.zero),
                "the default fallback is South");
            Assert.AreEqual(Facing8.NorthWest, Facing8Util.FromDirection(Vector2.zero, Facing8.NorthWest),
                "an explicit fallback must win over the default");
        }

        /// <summary>Sub-threshold magnitude (stick jitter) counts as zero and keeps the fallback.</summary>
        [Test]
        public void FromDirection_NearZeroVector_ReturnsFallback()
        {
            Vector2 jitter = new Vector2(1e-5f, 1e-5f);
            Assert.AreEqual(Facing8.East, Facing8Util.FromDirection(jitter, Facing8.East),
                "noise below the dead zone must not change the facing");
        }

        /// <summary>
        /// (c) A 360-degree sweep in 15-degree steps must always yield a defined facing and must
        /// never skip a sector between adjacent steps.
        /// </summary>
        [Test]
        public void ScanFullCircle_StepsAdvanceAtMostOneSector()
        {
            const int steps = 24; // 360 / 15
            Facing8 previous = Facing8Util.FromDirection(new Vector2(0f, 1f));

            for (int i = 0; i < steps; i++)
            {
                float degrees = i * 15f;
                float radians = degrees * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));

                Facing8 current = Facing8Util.FromDirection(direction);
                Assert.IsTrue(Enum.IsDefined(typeof(Facing8), current),
                    $"{degrees} degrees produced undefined facing {(int)current}");

                int step = (((int)current - (int)previous) % 8 + 8) % 8;
                Assert.LessOrEqual(step, 1,
                    $"{degrees} degrees jumped {step} sectors ({(int)previous} -> {(int)current})");

                previous = current;
            }
        }

        /// <summary>
        /// (d) Snapping to a facing and back must stay inside half a sector (22.5 degrees) of the
        /// original normalized direction.
        /// </summary>
        [Test]
        public void RoundTrip_StaysWithinHalfSector()
        {
            float limit = Facing8Util.SectorDegrees * 0.5f + AngleTolerance;

            for (int i = 0; i < 24; i++)
            {
                float degrees = i * 15f;
                float radians = degrees * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)).normalized;

                Facing8 facing = Facing8Util.FromDirection(direction);
                Vector2 snapped = Facing8Util.ToDirection(facing);

                Assert.AreEqual(1f, snapped.magnitude, AngleTolerance,
                    $"ToDirection({facing}) must be a unit vector");
                float deviation = Vector2.Angle(direction, snapped);
                Assert.LessOrEqual(deviation, limit,
                    $"{degrees} degrees deviated {deviation:F2} degrees from {facing}");
            }
        }

        /// <summary>The facing enum doubles as a sprite column index, so the order is part of the contract.</summary>
        [Test]
        public void ToDirection_FollowsClockwiseSheetOrder()
        {
            Assert.AreEqual(0f, Vector2.Angle(Vector2.up, Facing8Util.ToDirection(Facing8.North)), AngleTolerance);
            Assert.AreEqual(0f, Vector2.Angle(Vector2.right, Facing8Util.ToDirection(Facing8.East)), AngleTolerance);
            Assert.AreEqual(0f, Vector2.Angle(Vector2.down, Facing8Util.ToDirection(Facing8.South)), AngleTolerance);
            Assert.AreEqual(0f, Vector2.Angle(Vector2.left, Facing8Util.ToDirection(Facing8.West)), AngleTolerance);
            Assert.AreEqual(0, (int)Facing8.North);
            Assert.AreEqual(4, (int)Facing8.South);
            Assert.AreEqual(7, (int)Facing8.NorthWest);
        }

        /// <summary>Only the four axis-aligned facings are cardinal.</summary>
        [Test]
        public void IsCardinal_TrueOnlyForAxisAlignedFacings()
        {
            for (int i = 0; i < 8; i++)
            {
                Facing8 facing = (Facing8)i;
                bool expected = facing == Facing8.North || facing == Facing8.East
                                || facing == Facing8.South || facing == Facing8.West;
                Assert.AreEqual(expected, Facing8Util.IsCardinal(facing), $"IsCardinal({facing})");
            }
        }
    }
}
