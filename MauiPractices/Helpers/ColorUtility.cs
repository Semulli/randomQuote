using System;
using System.Collections.Generic;
using Microsoft.Maui.Graphics;

namespace MauiPractices
{
    public static class ColorUtility
    {
        public static class ColorControls
        {
            public static List<Color> GetColorGradient(Color startColor, Color endColor, int steps)
            {
                if (steps < 2)
                    throw new ArgumentOutOfRangeException(nameof(steps), "steps must be >= 2");

                var result = new List<Color>(steps);

                for (int i = 0; i < steps; i++)
                {
                    float t = i / (float)(steps - 1);

                    float r = Lerp(startColor.Red, endColor.Red, t);
                    float g = Lerp(startColor.Green, endColor.Green, t);
                    float b = Lerp(startColor.Blue, endColor.Blue, t);
                    float a = Lerp(startColor.Alpha, endColor.Alpha, t);

                    result.Add(new Color(r, g, b, a));
                }

                return result;
            }

            private static float Lerp(float a, float b, float t) => a + (b - a) * t;
        }
    }
}