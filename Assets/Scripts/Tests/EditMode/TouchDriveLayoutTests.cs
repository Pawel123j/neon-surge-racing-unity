using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace NeonSurge.Tests
{
    public sealed class TouchDriveLayoutTests
    {
        private static readonly Rect Phone = new Rect(0f, 0f, 2400f, 1080f);

        private static Rect[] Pads(TouchDriveLayout layout)
        {
            return new[] { layout.SteerLeft, layout.SteerRight, layout.Brake, layout.Accelerate, layout.Pause };
        }

        [Test]
        public void PadsStayInsideTheSafeAreaAndDoNotOverlap()
        {
            var notched = new Rect(132f, 0f, 2136f, 1017f);
            foreach (var area in new[] { Phone, notched, new Rect(0f, 0f, 1024f, 768f), new Rect(0f, 0f, 640f, 360f) })
            {
                var pads = Pads(TouchDriveLayout.Create(area));
                for (var i = 0; i < pads.Length; i++)
                {
                    Assert.That(pads[i].xMin, Is.GreaterThanOrEqualTo(area.xMin), "pad " + i + " in " + area);
                    Assert.That(pads[i].yMin, Is.GreaterThanOrEqualTo(area.yMin), "pad " + i + " in " + area);
                    Assert.That(pads[i].xMax, Is.LessThanOrEqualTo(area.xMax), "pad " + i + " in " + area);
                    Assert.That(pads[i].yMax, Is.LessThanOrEqualTo(area.yMax), "pad " + i + " in " + area);
                    for (var j = i + 1; j < pads.Length; j++)
                        Assert.That(pads[i].Overlaps(pads[j]), Is.False, "pads " + i + " and " + j + " in " + area);
                }
            }
        }

        [Test]
        public void SteeringSitsOnTheLeftAndPedalsOnTheRight()
        {
            var layout = TouchDriveLayout.Create(Phone);
            Assert.That(layout.SteerLeft.xMax, Is.LessThan(Phone.center.x));
            Assert.That(layout.SteerRight.xMax, Is.LessThan(Phone.center.x));
            Assert.That(layout.Brake.xMin, Is.GreaterThan(Phone.center.x));
            Assert.That(layout.Accelerate.xMin, Is.GreaterThan(layout.Brake.xMax));
            Assert.That(layout.SteerLeft.width, Is.InRange(TouchDriveLayout.MinimumPadSize, TouchDriveLayout.MaximumPadSize));
        }

        [Test]
        public void NoTouchMeansNoInput()
        {
            var input = TouchDriveLayout.Create(Phone).Evaluate(new List<Vector2>());
            Assert.That(input.Throttle, Is.Zero);
            Assert.That(input.Steering, Is.Zero);
            Assert.That(TouchDriveLayout.Create(Phone).Evaluate(null).Throttle, Is.Zero);
        }

        [Test]
        public void TwoFingersSteerAndAccelerateTogether()
        {
            var layout = TouchDriveLayout.Create(Phone);
            var input = layout.Evaluate(new List<Vector2> { layout.SteerLeft.center, layout.Accelerate.center });
            Assert.That(input.Steering, Is.EqualTo(-1f));
            Assert.That(input.Throttle, Is.EqualTo(1f));

            input = layout.Evaluate(new List<Vector2> { layout.SteerRight.center, layout.Brake.center });
            Assert.That(input.Steering, Is.EqualTo(1f));
            Assert.That(input.Throttle, Is.EqualTo(-1f));
        }

        [Test]
        public void OppositePadsCancelOutAndTouchesOffThePadsAreIgnored()
        {
            var layout = TouchDriveLayout.Create(Phone);
            var input = layout.Evaluate(new List<Vector2>
            {
                layout.SteerLeft.center, layout.SteerRight.center, layout.Brake.center, layout.Accelerate.center
            });
            Assert.That(input.Steering, Is.Zero);
            Assert.That(input.Throttle, Is.Zero);

            input = layout.Evaluate(new List<Vector2> { Phone.center, layout.Pause.center });
            Assert.That(input.Steering, Is.Zero);
            Assert.That(input.Throttle, Is.Zero);
        }

        [Test]
        public void ScreenTouchesAreFlippedIntoGuiSpace()
        {
            var layout = TouchDriveLayout.Create(Phone);
            var screenPoint = new Vector2(layout.Accelerate.center.x, Phone.height - layout.Accelerate.center.y);
            var gui = TouchDriveLayout.ScreenToGui(screenPoint, Phone.height);
            Assert.That(layout.Evaluate(new List<Vector2> { gui }).Throttle, Is.EqualTo(1f));

            var safe = TouchDriveLayout.ScreenRectToGui(new Rect(10f, 40f, 100f, 900f), 1080f);
            Assert.That(safe.y, Is.EqualTo(140f));
            Assert.That(safe.height, Is.EqualTo(900f));
        }

        [Test]
        public void KeyboardAndTouchCombineWithinRange()
        {
            var both = DriveInput.Combine(new DriveInput(1f, -1f), new DriveInput(1f, -1f));
            Assert.That(both.Throttle, Is.EqualTo(1f));
            Assert.That(both.Steering, Is.EqualTo(-1f));
            var opposed = DriveInput.Combine(new DriveInput(1f, 1f), new DriveInput(-1f, 0f));
            Assert.That(opposed.Throttle, Is.Zero);
            Assert.That(opposed.Steering, Is.EqualTo(1f));
        }
    }
}
