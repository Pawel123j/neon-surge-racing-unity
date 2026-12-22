// Minimal stand-ins for the UnityEngine types used by RaceProgress.cs and TouchDriveLayout.cs.
// They follow Unity's documented behaviour (Rect.Contains excludes xMax/yMax, Rect.Overlaps
// is strict), so the shared tests check the same maths that runs in the game.
using System;

namespace UnityEngine
{
    public struct Vector2
    {
        public float x;
        public float y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public override string ToString()
        {
            return "(" + x.ToString("F2") + ", " + y.ToString("F2") + ")";
        }
    }

    public struct Rect
    {
        public Rect(float x, float y, float width, float height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }

        public float x { get; set; }
        public float y { get; set; }
        public float width { get; set; }
        public float height { get; set; }
        public float xMin { get { return x; } }
        public float yMin { get { return y; } }
        public float xMax { get { return x + width; } }
        public float yMax { get { return y + height; } }
        public Vector2 center { get { return new Vector2(x + width / 2f, y + height / 2f); } }

        public bool Contains(Vector2 point)
        {
            return point.x >= xMin && point.x < xMax && point.y >= yMin && point.y < yMax;
        }

        public bool Overlaps(Rect other)
        {
            return other.xMax > xMin && other.xMin < xMax && other.yMax > yMin && other.yMin < yMax;
        }

        public override string ToString()
        {
            return "(x:" + x.ToString("F2") + ", y:" + y.ToString("F2") + ", width:" + width.ToString("F2") +
                   ", height:" + height.ToString("F2") + ")";
        }
    }

    public static class Mathf
    {
        public static float Clamp(float value, float min, float max)
        {
            return value < min ? min : value > max ? max : value;
        }

        public static float Min(float a, float b)
        {
            return Math.Min(a, b);
        }
    }
}
