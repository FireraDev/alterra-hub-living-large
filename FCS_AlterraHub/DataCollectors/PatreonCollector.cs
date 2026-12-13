using System;
using System.IO;
using System.Linq;
using FCS_AlterraHub.Configuration;
using FCSCommon.Utilities;

namespace FCS_AlterraHub.DataCollectors
{
    internal static class PatreonCollector
    {
        private static string[] _credits = Array.Empty<string>();

        public static void GetData()
        {
            string path = Path.Combine(Mod.GetAssetPath(), "SupporterCredits.txt");
            if (!File.Exists(path))
                return;

            try
            {
                _credits = File.ReadLines(path)
                    .Select(line => line.Trim())
                    .Where(line => line.Length > 0 && line.Length <= 100)
                    .Distinct(StringComparer.Ordinal)
                    .Take(1000)
                    .ToArray();
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                QuickLogger.Error($"Unable to load Alterra Hub supporter credits: {error.Message}");
            }
        }

        public static string GetPatreon(int index) => _credits[index];

        public static int GetTotalPatrons() => _credits.Length;
    }
}
