using System.Collections.Generic;
using UnityEngine;

namespace NeonSurge
{
    /// <summary>Throttle and steering in the range [-1, 1], combined from keyboard and touch.</summary>
    public struct DriveInput
    {
        public float Throttle;
        public float Steering;

        public DriveInput(float throttle, float steering)
        {
            Throttle = throttle;
            Steering = steering;
        }

        public static DriveInput Combine(DriveInput first, DriveInput second)
        {
            return new DriveInput(Mathf.Clamp(first.Throttle + second.Throttle, -1f, 1f),
                Mathf.Clamp(first.Steering + second.Steering, -1f, 1f));
        }
    }

    /// <summary>
    /// On-screen driving pads for touch screens. Rectangles use IMGUI coordinates
    /// (origin top-left) and sit inside the device safe area: steering pads bottom-left,
    /// brake and throttle bottom-right, and a pause button above the throttle pad.
    /// </summary>
    public sealed class TouchDriveLayout
    {
        public const float MinimumPadSize = 72f;
        public const float MaximumPadSize = 220f;

        public Rect SteerLeft { get; private set; }
        public Rect SteerRight { get; private set; }
        public Rect Brake { get; private set; }
        public Rect Accelerate { get; private set; }
        public Rect Pause { get; private set; }

        public static TouchDriveLayout Create(Rect safeArea)
        {
            var size = Mathf.Clamp(Mathf.Min(safeArea.width, safeArea.height) * 0.2f, MinimumPadSize, MaximumPadSize);
            var gap = size * 0.18f;
            var margin = size * 0.25f;
            var top = safeArea.yMax - margin - size;

            var steerLeft = new Rect(safeArea.xMin + margin, top, size, size);
            var steerRight = new Rect(steerLeft.xMax + gap, top, size, size);
            var accelerate = new Rect(safeArea.xMax - margin - size, top, size, size);
            var brake = new Rect(accelerate.xMin - gap - size, top, size, size);
            var pauseSize = size * 0.55f;
            var pause = new Rect(accelerate.center.x - pauseSize * 0.5f, accelerate.yMin - gap - pauseSize, pauseSize, pauseSize);

            return new TouchDriveLayout
            {
                SteerLeft = steerLeft,
                SteerRight = steerRight,
                Brake = brake,
                Accelerate = accelerate,
                Pause = pause
            };
        }

        /// <summary>Converts a screen position (origin bottom-left) to IMGUI coordinates (origin top-left).</summary>
        public static Vector2 ScreenToGui(Vector2 screenPosition, float screenHeight)
        {
            return new Vector2(screenPosition.x, screenHeight - screenPosition.y);
        }

        /// <summary>Converts a screen-space rectangle such as Screen.safeArea to IMGUI coordinates.</summary>
        public static Rect ScreenRectToGui(Rect screenRect, float screenHeight)
        {
            return new Rect(screenRect.x, screenHeight - screenRect.yMax, screenRect.width, screenRect.height);
        }

        /// <summary>
        /// Every finger on a pad counts, so a player can steer and accelerate at once.
        /// Opposite pads held together cancel out, matching the keyboard.
        /// </summary>
        public DriveInput Evaluate(IList<Vector2> guiPointers)
        {
            bool left = false, right = false, gas = false, brake = false;
            if (guiPointers != null)
            {
                for (var index = 0; index < guiPointers.Count; index++)
                {
                    var point = guiPointers[index];
                    left |= SteerLeft.Contains(point);
                    right |= SteerRight.Contains(point);
                    gas |= Accelerate.Contains(point);
                    brake |= Brake.Contains(point);
                }
            }

            return new DriveInput((gas ? 1f : 0f) - (brake ? 1f : 0f), (right ? 1f : 0f) - (left ? 1f : 0f));
        }
    }
}
