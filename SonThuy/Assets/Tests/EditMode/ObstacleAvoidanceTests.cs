using NUnit.Framework;
using SonThuy.Actors;

namespace SonThuy.Tests
{
    /// <summary>
    /// t44 maths: the numbers that decide whether a Thủy Binh is blocked, which way it goes around and how often it
    /// is allowed to change its mind. They are pure functions on <see cref="EnemyBrain"/> exactly so the rules can
    /// be asserted without a scene - the PlayMode side (ThuyBinhPlayModeTests) proves the walk itself.
    /// </summary>
    public class ObstacleAvoidanceTests
    {
        [Test]
        public void BlockedWindow_CountsAsBlocked_BelowFortyPercentOfTheAskedDistance()
        {
            Assert.IsTrue(EnemyBrain.CountsAsBlocked(1f, 0f), "a body that did not move at all is blocked");
            Assert.IsTrue(EnemyBrain.CountsAsBlocked(1f, 0.39f), "39% of the asked distance is a block");
            Assert.IsFalse(EnemyBrain.CountsAsBlocked(1f, 0.40f), "exactly 40% is the boundary, not a block");
            Assert.IsFalse(EnemyBrain.CountsAsBlocked(1f, 0.41f), "41% is slow, not blocked");
            Assert.IsFalse(EnemyBrain.CountsAsBlocked(1f, 1f), "full travel is never a block");
        }

        [Test]
        public void BlockedWindow_WithNothingAsked_IsNeverABlock()
        {
            Assert.IsFalse(EnemyBrain.CountsAsBlocked(0f, 0f), "a window that asked for nothing cannot be blocked");
            Assert.IsFalse(EnemyBrain.CountsAsBlocked(0f, 0.5f), "and a free slide is not a block either");
        }

        [Test]
        public void SideProbe_ReachesTheSideDistancePlusTheBodyRadius()
        {
            Assert.AreEqual(2f, EnemyBrain.SideProbeLength(0f), 1e-4f, "a probe from a point reaches 2.0 m");
            Assert.AreEqual(2.35f, EnemyBrain.SideProbeLength(0.35f), 1e-4f, "plus the body radius");
            Assert.AreEqual(2f, EnemyBrain.SideProbeLength(-1f), 1e-4f, "a negative radius cannot shorten the probe");
        }

        [Test]
        public void SideChoice_TakesTheRoomierSide()
        {
            Assert.AreEqual(1, EnemyBrain.ChooseDetourSide(2f, 0.4f, 0f, 0f), "more room on the left wins");
            Assert.AreEqual(-1, EnemyBrain.ChooseDetourSide(0.4f, 2f, 0f, 0f), "more room on the right wins");
        }

        [Test]
        public void SideChoice_BreaksATieTowardsTheFloorCentre()
        {
            Assert.AreEqual(1, EnemyBrain.ChooseDetourSide(2f, 2f, 1f, 3f), "equal room: the left probe stays nearer the centre");
            Assert.AreEqual(-1, EnemyBrain.ChooseDetourSide(2f, 2f, 3f, 1f), "equal room: the right probe stays nearer the centre");
            Assert.AreEqual(1, EnemyBrain.ChooseDetourSide(2f, 2.04f, 1f, 3f), "a 4 cm difference is a tie, so the body goes left (the side nearer the centre)");
        }

        [Test]
        public void SideFlips_AreAllowedAtMostOnceEveryEightTenthsOfASecond()
        {
            Assert.IsTrue(EnemyBrain.FlipAllowed(10f, float.NegativeInfinity), "the first flip is always allowed");
            Assert.IsTrue(EnemyBrain.FlipAllowed(10f, 9.2f), "exactly 0.8 s later is allowed again");
            Assert.IsFalse(EnemyBrain.FlipAllowed(10f, 9.5f), "0.5 s later is refused");
            Assert.IsFalse(EnemyBrain.FlipAllowed(10f, 9.999f), "1 ms later is refused");
        }

        [Test]
        public void FollowClearance_MatchesTheDesignNote()
        {
            Assert.AreEqual(0.45f, EnemyBrain.FollowClearance, 1e-4f, "the walk keeps 0.45 m off the face it follows");
        }
    }
}
