using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

namespace PlateauToolkit.Rendering.Tests
{
    public class EnvironmentControllerTests
    {
        // 期待値は NOAA 近似式 (https://gml.noaa.gov/grad/solcalc/solareqns.PDF) による高度・方位角（北0°・東90°）
        const float k_ToleranceDeg = 1f;

        [TestCase(35.6895f, 139.69171f, "2026-11-17 00:00", 25.5f, 141.3f)] // 東京 11/17 9:00 JST
        [TestCase(35.6895f, 139.69171f, "2026-11-17 03:00", 35.0f, 189.7f)] // 東京 11/17 12:00 JST
        [TestCase(35.6895f, 139.69171f, "2026-11-17 06:00", 15.7f, 232.2f)] // 東京 11/17 15:00 JST
        [TestCase(35.6895f, 139.69171f, "2026-03-20 03:00", 53.6f, 184.4f)] // 東京 春分 12:00 JST
        [TestCase(35.6895f, 139.69171f, "2026-06-21 03:00", 77.2f, 198.4f)] // 東京 夏至 12:00 JST
        [TestCase(43.06f, 141.35f, "2026-12-22 03:00", 23.2f, 186.8f)] // 札幌 冬至 12:00 JST
        [TestCase(-33.87f, 151.21f, "2026-06-21 02:00", 32.7f, 359.0f)] // シドニー 6/21 12:00 AEST
        public void CalculateSunDirection_MatchesNoaa(float latitude, float longitude, string utc, float altitude, float azimuth)
        {
            var go = new GameObject();
            try
            {
                var controller = go.AddComponent<EnvironmentController>();
                DateTime time = DateTime.ParseExact(utc, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

                Vector3 sun = controller.CalculateSunDirection(time, latitude, longitude);

                Assert.That(sun.x, Is.EqualTo(altitude).Within(k_ToleranceDeg), "altitude");
                Assert.That(Mathf.Abs(Mathf.DeltaAngle(sun.y, azimuth)), Is.LessThanOrEqualTo(k_ToleranceDeg), "azimuth");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
