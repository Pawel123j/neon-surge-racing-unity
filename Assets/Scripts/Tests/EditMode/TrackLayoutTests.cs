using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace NeonSurge.Tests
{
    /// <summary>Builds the runtime circuit in the edit scene and checks how its gates and road segments connect.</summary>
    public sealed class TrackLayoutTests
    {
        // Worked out by hand from the 25 x 16 m centre ellipse, not read from TrackBuilder:
        // gate i sits at i * 90 degrees, 1.6 m above the road, facing the counter-clockwise driving direction.
        private static readonly Vector3[] ExpectedGateCentres =
        {
            new Vector3(25f, 1.6f, 0f), new Vector3(0f, 1.6f, 16f),
            new Vector3(-25f, 1.6f, 0f), new Vector3(0f, 1.6f, -16f),
        };

        private static readonly Vector3[] ExpectedGateForward =
        {
            Vector3.forward, new Vector3(-1f, 0f, 0f), new Vector3(0f, 0f, -1f), Vector3.right,
        };

        // NeonCarController's hitbox is 2.85 m long.
        private const float CarHalfLength = 1.425f;

        private HashSet<GameObject> existing;
        private TrackCheckpoint[] gates;
        private NeonCarController car;

        [SetUp]
        public void BuildCircuit()
        {
            existing = new HashSet<GameObject>(Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None));
            var race = new GameObject("Track layout test race").AddComponent<RaceManager>();
            car = TrackBuilder.Build(race);
            race.Initialize(car);
            gates = Object.FindObjectsByType<TrackCheckpoint>(FindObjectsSortMode.None).OrderBy(gate => gate.Index).ToArray();
        }

        [TearDown]
        public void RemoveCircuit()
        {
            foreach (var created in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
                if (created != null && created.transform.parent == null && !existing.Contains(created))
                    Object.DestroyImmediate(created);
        }

        [Test]
        public void GatesSitOnTheCentreLineFacingTheDrivingDirection()
        {
            Assert.That(gates.Select(gate => gate.Index), Is.EqualTo(new[] { 0, 1, 2, 3 }));
            for (var index = 0; index < gates.Length; index++)
            {
                var gate = gates[index].transform;
                Assert.That(Vector3.Distance(gate.position, ExpectedGateCentres[index]), Is.LessThan(0.01f), "gate " + index + " position");
                Assert.That(Vector3.Dot(gate.forward, ExpectedGateForward[index]), Is.GreaterThan(0.999f), "gate " + index + " facing");
            }
        }

        [Test]
        public void EachSegmentRunsIntoTheNextGateAndTheLastOneClosesOnTheFinish()
        {
            for (var index = 0; index < gates.Length; index++)
            {
                var from = gates[index].transform;
                var to = gates[(index + 1) % gates.Length].transform;
                var segment = to.position - from.position;
                Assert.That(Vector3.Dot(from.forward, segment), Is.GreaterThan(0f), "leaving gate " + index);
                Assert.That(Vector3.Dot(to.forward, segment), Is.GreaterThan(0f), "arriving at gate " + (index + 1) % gates.Length);
            }
        }

        [Test]
        public void FinishGateIsTheFirstGateAheadOfTheStartingGrid()
        {
            var finish = gates[0].transform;
            var halfSize = finish.GetComponent<BoxCollider>().size * 0.5f;
            var grid = finish.InverseTransformPoint(car.transform.position);

            Assert.That(Vector3.Dot(car.transform.forward, finish.forward), Is.GreaterThan(0.99f), "car faces through the finish gate");
            Assert.That(Mathf.Abs(grid.x), Is.LessThan(halfSize.x - 1f), "car lines up inside the gate width");
            Assert.That(grid.z + CarHalfLength, Is.LessThan(-halfSize.z), "car nose starts behind the finish trigger");
            var toFinish = Vector3.Distance(car.transform.position, finish.position);
            for (var index = 1; index < gates.Length; index++)
                Assert.That(Vector3.Distance(car.transform.position, gates[index].transform.position),
                    Is.GreaterThan(toFinish), "gate " + index + " is farther from the grid than the finish");
        }

        [Test]
        public void RacingSurfaceRingClosesWithoutAGap()
        {
            var mesh = GameObject.Find("Oval racing surface").GetComponent<MeshFilter>().sharedMesh;
            var vertices = mesh.vertices;
            var last = vertices.Length - 2;
            Assert.That(Vector3.Distance(vertices[0], vertices[last]), Is.LessThan(0.001f), "inner edge seam");
            Assert.That(Vector3.Distance(vertices[1], vertices[last + 1]), Is.LessThan(0.001f), "outer edge seam");
            Assert.That(mesh.normals.All(normal => normal.y > 0.99f), Is.True, "every road quad faces up");
        }
    }
}
