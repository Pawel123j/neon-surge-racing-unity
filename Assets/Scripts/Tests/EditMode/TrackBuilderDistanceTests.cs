using NUnit.Framework;
using UnityEngine;

namespace NeonSurge.Tests
{
    public sealed class TrackBuilderDistanceTests
    {
        // Mirrors the private TrackBuilder geometry (RadiusX = 25, RadiusZ = 16).
        private const float RadiusX = 25f;
        private const float RadiusZ = 16f;
        private const int Samples = 3600;
        private const float Margin = 0.05f;

        private static Vector3 EllipsePoint(float angle)
        {
            return new Vector3(Mathf.Cos(angle) * RadiusX, 0f, Mathf.Sin(angle) * RadiusZ);
        }

        private static Vector3 OutwardNormal(float angle)
        {
            return new Vector3(Mathf.Cos(angle) / RadiusX, 0f, Mathf.Sin(angle) / RadiusZ).normalized;
        }

        private static bool IsOffRoad(Vector3 point)
        {
            return TrackBuilder.DistanceFromRoad(point) > TrackBuilder.TrackHalfWidth;
        }

        [Test]
        public void PointsJustInsideBothEdgesAreOnRoad()
        {
            var offset = TrackBuilder.TrackHalfWidth - Margin;
            for (var index = 0; index < Samples; index++)
            {
                var angle = Mathf.PI * 2f * index / Samples;
                var center = EllipsePoint(angle);
                var normal = OutwardNormal(angle);
                var outer = center + normal * offset;
                var inner = center - normal * offset;
                Assert.That(IsOffRoad(outer), Is.False, $"outer edge at θ={angle} read {TrackBuilder.DistanceFromRoad(outer)}");
                Assert.That(IsOffRoad(inner), Is.False, $"inner edge at θ={angle} read {TrackBuilder.DistanceFromRoad(inner)}");
            }
        }

        [Test]
        public void PointsJustOutsideBothEdgesAreOffRoad()
        {
            var offset = TrackBuilder.TrackHalfWidth + Margin;
            for (var index = 0; index < Samples; index++)
            {
                var angle = Mathf.PI * 2f * index / Samples;
                var center = EllipsePoint(angle);
                var normal = OutwardNormal(angle);
                var outer = center + normal * offset;
                var inner = center - normal * offset;
                Assert.That(IsOffRoad(outer), Is.True, $"outer edge at θ={angle} read {TrackBuilder.DistanceFromRoad(outer)}");
                Assert.That(IsOffRoad(inner), Is.True, $"inner edge at θ={angle} read {TrackBuilder.DistanceFromRoad(inner)}");
            }
        }

        [Test]
        public void CentreLineReadsZeroDistance()
        {
            for (var index = 0; index < 360; index++)
            {
                var angle = Mathf.PI * 2f * index / 360;
                Assert.That(TrackBuilder.DistanceFromRoad(EllipsePoint(angle)), Is.LessThan(1e-3f));
            }
        }
    }
}
