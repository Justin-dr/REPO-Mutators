using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace Mutators.Localization
{
    internal class LocalizationTableLoader
    {
        private const string ResourcePrefix = "Mutators.Localization.Languages.";
        
        internal static void RegisterAll()
        {
            Assembly assembly = typeof(LocalizationTableLoader).Assembly;
            SharedTableData sharedTableData = CreateSharedTableData();

            List<StringTable> tables = [];
            foreach (string resource in assembly.GetManifestResourceNames().Where(name => name.StartsWith(ResourcePrefix) && name.EndsWith(".json")))
            {
                string localeCode = resource[ResourcePrefix.Length..^".json".Length];
                using StreamReader reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
                Dictionary<string, LocalizedEntry> entries = LocalizationJsonParser.Parse(reader.ReadToEnd());

                tables.Add(CreateTable(sharedTableData, localeCode, entries));
            }

            tables.ForEach(REPOLib.Modules.Localization.RegisterStringTable);
        }

        private static SharedTableData CreateSharedTableData()
        {
            SharedTableData sharedTableData = ScriptableObject.CreateInstance<SharedTableData>();
            sharedTableData.name = $"{MyPluginInfo.PLUGIN_GUID} Shared Data";
            sharedTableData.hideFlags = HideFlags.HideAndDontSave;
            sharedTableData.TableCollectionName = MyPluginInfo.PLUGIN_GUID;
            AccessTools.PropertySetter(typeof(SharedTableData), nameof(SharedTableData.TableCollectionNameGuid))
                .Invoke(sharedTableData, [Guid.NewGuid()]);
            
            return sharedTableData;
        }


        private static StringTable CreateTable(SharedTableData shared, string localeCode, Dictionary<string, LocalizedEntry> entries)
        {
            StringTable table = ScriptableObject.CreateInstance<StringTable>();
            table.name = $"{MyPluginInfo.PLUGIN_GUID}_{localeCode}";
            table.hideFlags = HideFlags.HideAndDontSave;
            table.SharedData = shared;
            table.LocaleIdentifier = new LocaleIdentifier(localeCode);

            foreach ((string key, LocalizedEntry localizedEntry) in entries)
            {
                if (string.IsNullOrWhiteSpace(localizedEntry.Value)) continue;
                
                StringTableEntry stringTableEntry = table.AddEntry(key, localizedEntry.Value);
                stringTableEntry.IsSmart = localizedEntry.IsSmart;
            }

            return table;
        }
    }
}