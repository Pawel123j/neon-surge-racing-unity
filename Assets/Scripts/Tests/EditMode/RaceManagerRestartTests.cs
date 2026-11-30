using NUnit.Framework;
using UnityEngine;

namespace NeonSurge.Tests
{
    /// <summary>Restart through RaceManager: the run is cleared, the car returns to the grid and waits for BEGIN.</summary>
    public sealed class RaceManagerRestartTests
    {
        // The grid RaceManager.Initialize gives the car; the README asks the player to start behind the start line.
        private static readonly Vector3 Grid = new Vector3(25f, 0.05f, -7f);

        private GameObject raceObject;
        private GameObject carObject;
        private RaceManager race;
        private NeonCarController car;

        [SetUp]
        public void CreateRace()
        {
            raceObject = new GameObject("Restart test race");
            carObject = new GameObject("Restart test car");
            race = raceObject.AddComponent<RaceManager>();
            car = carObject.AddComponent<NeonCarController>();
            race.Initialize(car);
        }

        [TearDown]
        public void DestroyRace()
        {
            Object.DestroyImmediate(carObject);
            Object.DestroyImmediate(raceObject);
        }

        [Test]
        public void RestartMidRaceClearsTheRunAndParksTheCarOnTheGrid()
        {
            race.BeginTrial();
            race.RegisterCheckpoint(0);
            race.RegisterCheckpoint(1);
            car.transform.SetPositionAndRotation(new Vector3(0f, 0.05f, 16f), Quaternion.Euler(0f, -90f, 0f));

            race.RestartTrial();

            Assert.That(race.CanDrive, Is.False, "waits on the start screen");
            Assert.That(race.Progress.Started, Is.False);
            Assert.That(race.Progress.CheckpointsPassed, Is.Zero);
            Assert.That(race.Progress.TotalTime, Is.Zero);
            Assert.That(Vector3.Distance(car.transform.position, Grid), Is.LessThan(0.001f));
            Assert.That(Vector3.Dot(car.transform.forward, Vector3.forward), Is.GreaterThan(0.9999f));
            Assert.That(race.RegisterCheckpoint(0), Is.False, "gate contacts are ignored until BEGIN");

            race.BeginTrial();
            Assert.That(race.CanDrive, Is.True);
            Assert.That(race.RegisterCheckpoint(0), Is.True, "a fresh run starts at the start gate");
            Assert.That(race.Progress.CurrentLap, Is.EqualTo(1));
        }

        [Test]
        public void RestartFromPauseNeedsBeginAndResumesUnpaused()
        {
            race.BeginTrial();
            race.RegisterCheckpoint(0);
            race.TogglePause();
            Assert.That(race.CanDrive, Is.False);

            race.RestartTrial();
            race.TogglePause();
            Assert.That(race.CanDrive, Is.False, "Escape does nothing on the start screen");

            race.BeginTrial();
            Assert.That(race.CanDrive, Is.True, "the new run is not paused");
            Assert.That(race.Progress.Started, Is.False);
        }

        [Test]
        public void BeginDuringARunningTrialKeepsItsProgress()
        {
            race.BeginTrial();
            race.RegisterCheckpoint(0);
            race.RegisterCheckpoint(1);

            race.BeginTrial();

            Assert.That(race.Progress.Started, Is.True);
            Assert.That(race.Progress.CheckpointsPassed, Is.EqualTo(2));
        }
    }
}
