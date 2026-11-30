using NUnit.Framework;
using UnityEngine;

namespace NeonSurge.Tests
{
    /// <summary>A car can touch the same gate trigger more than once, for example by reversing back through it.</summary>
    public sealed class CheckpointContactTests
    {
        [Test]
        public void SecondContactWithTheStartGateKeepsTheRunningClock()
        {
            var race = new RaceProgress();
            Assert.That(race.RegisterCheckpoint(0), Is.True);
            race.Tick(1.5f);
            Assert.That(race.RegisterCheckpoint(0), Is.False);
            Assert.That(race.TotalTime, Is.EqualTo(1.5f));
            Assert.That(race.CurrentLapTime, Is.EqualTo(1.5f));
            Assert.That(race.CurrentLap, Is.EqualTo(1));
            Assert.That(race.LapsCompleted, Is.Zero);
            Assert.That(race.NextCheckpoint, Is.EqualTo(1));
        }

        [Test]
        public void SecondContactWithTheFinishGateCountsTheLapOnce()
        {
            var race = new RaceProgress();
            race.RegisterCheckpoint(0);
            race.Tick(2f);
            race.RegisterCheckpoint(1);
            race.RegisterCheckpoint(2);
            race.RegisterCheckpoint(3);
            race.Tick(2f);
            Assert.That(race.RegisterCheckpoint(0), Is.True);
            race.Tick(0.5f);
            Assert.That(race.RegisterCheckpoint(0), Is.False);
            Assert.That(race.LapsCompleted, Is.EqualTo(1));
            Assert.That(race.LapTimes, Is.EqualTo(new[] { 4f }));
            Assert.That(race.CurrentLap, Is.EqualTo(2));
            Assert.That(race.CurrentLapTime, Is.EqualTo(0.5f));
            Assert.That(race.NextCheckpoint, Is.EqualTo(1));
        }

        [Test]
        public void ContactWithTheFinishGateAfterTheLastLapIsIgnored()
        {
            var race = new RaceProgress();
            race.RegisterCheckpoint(0);
            for (var lap = 0; lap < RaceProgress.TotalLaps; lap++)
            {
                race.Tick(3f);
                race.RegisterCheckpoint(1);
                race.RegisterCheckpoint(2);
                race.RegisterCheckpoint(3);
                race.RegisterCheckpoint(0);
            }

            Assert.That(race.Finished, Is.True);
            Assert.That(race.RegisterCheckpoint(0), Is.False);
            Assert.That(race.LapsCompleted, Is.EqualTo(RaceProgress.TotalLaps));
            Assert.That(race.LapTimes.Count, Is.EqualTo(RaceProgress.TotalLaps));
            Assert.That(race.TotalTime, Is.EqualTo(9f));
        }

        [Test]
        public void RaceManagerPassesOnlyTheFirstContactPerGate()
        {
            var host = new GameObject("Checkpoint contact test race");
            try
            {
                var race = host.AddComponent<RaceManager>();
                Assert.That(race.RegisterCheckpoint(0), Is.False, "contact before the trial is armed");
                race.BeginTrial();
                Assert.That(race.RegisterCheckpoint(0), Is.True);
                Assert.That(race.RegisterCheckpoint(0), Is.False);
                Assert.That(race.RegisterCheckpoint(1), Is.True);
                Assert.That(race.RegisterCheckpoint(1), Is.False);
                Assert.That(race.Progress.CheckpointsPassed, Is.EqualTo(2));
                Assert.That(race.Progress.LapsCompleted, Is.Zero);
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }
    }
}
