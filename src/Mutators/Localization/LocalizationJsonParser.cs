using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Mutators.Localization
{
    internal static class LocalizationJsonParser
    {
        internal static Dictionary<string, LocalizedEntry> Parse(string json)
        {
            Dictionary<string, LocalizedEntry> entries = [];
            Flatten(JObject.Parse(json), null, entries);
            return entries;
        }

        private static void Flatten(JObject obj, string? prefix, IDictionary<string, LocalizedEntry> output)
        {
            foreach (JProperty property in obj.Properties())
            {
                string key = string.IsNullOrWhiteSpace(prefix) ? property.Name : $"{prefix}.{property.Name}";

                switch (property.Value)
                {
                    case JValue { Type: JTokenType.String } jsonValue:
                        string value = (string)jsonValue!;
                        Add(key, new LocalizedEntry(value, value.Contains('{')), output);
                        break;
                    case JObject jsonObject:
                        Flatten(jsonObject, key, output);
                        break;
                    default:
                        RepoMutators.Logger.LogWarning($"Unable to map {key}: it must be a string or an object!");
                        break;
                }
            }
        }
        
        private static void Add(string key, LocalizedEntry entry, in IDictionary<string, LocalizedEntry> output)
        {
            if (string.IsNullOrWhiteSpace(entry.Value)) return;
            if (!output.TryAdd(key, entry))
            {
                RepoMutators.Logger.LogWarning($"Duplicate key: {key}, skipping...");
            }
        }
    }
}