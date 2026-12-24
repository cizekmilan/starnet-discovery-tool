namespace CDPSniffer.GUI
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json;
    using System.Text.RegularExpressions;

    internal sealed record FilterPreset(string Name, string Pattern);

    internal static class FilterPresetStore
    {
        public const int MaximumPresetCount = 10;

        private const string DefaultNatPresetPattern = @"^nat\-\d+\.starnet\.cz$";

        public static List<FilterPreset> LoadOrInitialize()
        {
            List<FilterPreset> presets;
            try
            {
                List<FilterPreset?>? savedPresets = JsonSerializer.Deserialize<List<FilterPreset?>>(
                    Properties.Settings.Default.SavedFilterPresets);

                presets = (savedPresets ?? new List<FilterPreset?>())
                    .Where(preset => preset is not null &&
                        !string.IsNullOrWhiteSpace(preset.Name) &&
                        IsValidPattern(preset.Pattern))
                    .Select(preset => new FilterPreset(preset!.Name.Trim(), preset.Pattern))
                    .GroupBy(preset => preset.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(group => group.First())
                    .Take(MaximumPresetCount)
                    .ToList();
            }
            catch (JsonException)
            {
                presets = new List<FilterPreset>();
            }

            if (!Properties.Settings.Default.FilterPresetsInitialized)
            {
                if (presets.Count == 0)
                {
                    presets.Add(new FilterPreset("NATy", DefaultNatPresetPattern));
                }

                Save(presets);
            }

            return presets;
        }

        public static void Save(IEnumerable<FilterPreset> presets)
        {
            List<FilterPreset> normalizedPresets = presets
                .Where(preset =>
                    !string.IsNullOrWhiteSpace(preset.Name) &&
                    IsValidPattern(preset.Pattern))
                .Select(preset => new FilterPreset(preset.Name.Trim(), preset.Pattern))
                .GroupBy(preset => preset.Name, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .Take(MaximumPresetCount)
                .ToList();

            Properties.Settings.Default.SavedFilterPresets = JsonSerializer.Serialize(normalizedPresets);
            Properties.Settings.Default.FilterPresetsInitialized = true;
            Properties.Settings.Default.Save();
        }

        private static bool IsValidPattern(string pattern)
        {
            try
            {
                _ = new Regex(pattern);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
