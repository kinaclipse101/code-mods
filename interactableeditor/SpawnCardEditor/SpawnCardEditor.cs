using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using RoR2;
using UnityEngine;
using Path = System.IO.Path;

namespace SpawnCardEditor
{
    [BepInDependency("iDeathHD.UnityHotReload", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class SpawnCardEditor : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "SpawnCardEditor";
        private const string PluginVersion = "1.0.0";
        
        private static SpawnCardEditor instance;
        private static Dictionary<string, ConfigEntry<int>> configInts = [];
        private static Dictionary<string, ConfigEntry<float>> configFloats = [];
        private static Dictionary<string, ConfigEntry<bool>> configBools = [];
        private const string SelectionSectionFormat = "stages - {0}";
        private const string SelectionNameFormat = "{0} - {1}";
        private const string BaseCardSectionFormat = "stages - {0}";
        private const string BaseCardNameFormat = "cards - {0} - {1}";
        private const string InteractableSectionFormat = "interactables - {0}";
        private const string InteractableNameFormat = "{0}";
        private const string MonsterSectionFormat = "monsters - {0}";
        private const string MonsterNameFormat = "{0}";

        private const string EvilNameFormat = "{0} - {1}";

        private static bool UHRInstalled => Chainloader.PluginInfos.ContainsKey("iDeathHD.UnityHotReload");
        
        public void Awake()
        {
            instance = this;
            
            Log.Init(Logger);
            
            On.RoR2.SceneDirector.GenerateInteractableCardSelection += SceneDirectorOnGenerateInteractableCardSelection;
            var customFile = new ConfigFile(Path.Combine(Paths.ConfigPath, "kina.SpawnCardEditor.cfg"), true);
            customFile.Reload();
            customFile.
            Log.Debug("sanasjdad a" + customFile.Count);
        }
        
        private WeightedSelection<DirectorCard> SceneDirectorOnGenerateInteractableCardSelection(On.RoR2.SceneDirector.orig_GenerateInteractableCardSelection orig, SceneDirector self)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            
            try
            {
                string stageName = SceneCatalog.GetSceneDefForCurrentScene().cachedName; //Language.GetStringFormatted(SceneCatalog.GetSceneDefForCurrentScene().nameToken);
                string sectionName = string.Format(SelectionSectionFormat, stageName);
                //sectionName = RemoveSpacesAndAlike(sectionName);
    
                if (ClassicStageInfo.instance && ClassicStageInfo.instance.interactableCategories)
                {
                    for (int i = 0; i < ClassicStageInfo.instance.interactableCategories.categories.Length; i++)
                    {
                        Stopwatch stopwatch2 = new Stopwatch();
                        stopwatch2.Start();
                        
                        var category = ClassicStageInfo.instance.interactableCategories.categories[i];
                        string configName = string.Format(SelectionNameFormat, category.name, nameof(category.selectionWeight));
                        
                        builder.Clear();
                        builder.Append("contents :");
                        foreach (var card in category.cards)
                        {
                            builder.Append(card.spawnCard.name);
                            builder.Append(", ");
                        }
                        
                        builder2.Clear();
                        builder2.Append(sectionName);
                        builder2.Append(configName);
                        
                        if (!configFloats.TryGetValue(builder2.ToString(), out var configEntry))
                        {
                            configEntry = instance.Config.Bind(sectionName,
                                configName,
                                category.selectionWeight,
                                builder.ToString());
                        }
                        
                        ClassicStageInfo.instance.interactableCategories.categories[i].selectionWeight = configEntry.Value;
                        Log.Debug($"2 {stopwatch2.Elapsed.Milliseconds}ms");
                    }
                    
                    for (int i = 0; i < ClassicStageInfo.instance.interactableCategories.categories.Length; i++)
                    {
                        Stopwatch stopwatch3 = new Stopwatch();
                        stopwatch3.Start();
                        foreach (var card in ClassicStageInfo.instance.interactableCategories.categories[i].cards)
                        {
                            ConfigCard(stageName, card);
                        }
                        Log.Debug($"3 {stopwatch3.Elapsed.Milliseconds}ms");
                    }
                    
                    for (int i = 0; i < ClassicStageInfo.instance.monsterCategories?.categories.Length; i++)
                    {
                        Stopwatch stopwatch4 = new Stopwatch();
                        stopwatch4.Start();
                        
                        var category = ClassicStageInfo.instance.monsterCategories.categories[i];
                        string configName = string.Format(SelectionNameFormat, category.name, nameof(category.selectionWeight));
                        
                        builder.Clear();
                        builder.Append("contents : ");
                        foreach (var card in category.cards)
                        {
                            builder.Append(card.spawnCard.name);
                            builder.Append(", ");
                        }
                        
                        builder2.Clear();
                        builder2.Append(sectionName);
                        builder2.Append(configName);
                        
                        if (!configFloats.TryGetValue(builder2.ToString(), out var configEntry))
                        {
                            configEntry = instance.Config.Bind(sectionName,
                                configName,
                                category.selectionWeight,
                                builder.ToString());
                        }
                        
                        ClassicStageInfo.instance.monsterCategories.categories[i].selectionWeight = configEntry.Value;
                        Log.Debug($"4 {stopwatch4.Elapsed.Milliseconds}ms");
                    }

                    
                    for (int i = 0; i < ClassicStageInfo.instance.monsterCategories?.categories.Length; i++)
                    {
                        Stopwatch stopwatch5 = new Stopwatch();
                        stopwatch5.Start();
                        foreach (var card in ClassicStageInfo.instance.monsterCategories.categories[i].cards)
                        {
                            ConfigCard(stageName, card);
                        }
                        Log.Debug($"4 {stopwatch5.Elapsed.Milliseconds}ms");
                    }
                }
            }
            catch (Exception e)
            {
                Log.Error("error while generating config for card selection !!!");
                Log.Error(e);
            }
            
            Log.Debug($"took {stopwatch.Elapsed.Milliseconds}ms");
            Log.Debug($"asfa {sw.Elapsed.Milliseconds}ms");
            sw.Reset();

            return orig(self);
        }

        private static void ConfigCard(string stageName, DirectorCard card)
        {
            string configName;

            switch (card.GetSpawnCard())
            {
                case InteractableSpawnCard spawnCard:
                    Stopwatch test = new Stopwatch();
                    test.Start();
                    string interactableSectionName = string.Format(InteractableSectionFormat, spawnCard.name);

                    configName = string.Format(InteractableNameFormat, "directorCreditCost");
                    spawnCard.directorCreditCost = ConfigEntryInt(interactableSectionName, configName, spawnCard.directorCreditCost);

                    configName = string.Format(InteractableNameFormat, "maxSpawnsPerStage");
                    spawnCard.maxSpawnsPerStage = ConfigEntryInt(interactableSectionName, configName, spawnCard.maxSpawnsPerStage);
                
                    configName = string.Format(InteractableNameFormat, "skipSpawnWhenSacrificeArtifactEnabled");
                    spawnCard.skipSpawnWhenSacrificeArtifactEnabled = ConfigEntryBool(interactableSectionName, configName, spawnCard.skipSpawnWhenSacrificeArtifactEnabled);
                
                    configName = string.Format(EvilNameFormat, stageName, "selectionWeight");
                    card.selectionWeight = ConfigEntryInt(interactableSectionName, configName, card.selectionWeight);
            
                    configName = string.Format(EvilNameFormat, stageName, "minimumStageCompletions");
                    card.minimumStageCompletions = ConfigEntryInt(interactableSectionName, configName, card.minimumStageCompletions);
                    Log.Debug($"test {test.Elapsed.Milliseconds}ms");
                    break;
                case CharacterSpawnCard characterCard:
                    string monsterSectionName = string.Format(MonsterSectionFormat, characterCard.name);
                
                    configName = string.Format(MonsterNameFormat, "directorCreditCost");
                    characterCard.directorCreditCost = ConfigEntryInt(monsterSectionName, configName, characterCard.directorCreditCost);
                
                    configName = string.Format(MonsterNameFormat, "forbiddenAsBoss");
                    characterCard.forbiddenAsBoss = ConfigEntryBool(monsterSectionName, configName, characterCard.forbiddenAsBoss);
                
                    configName = string.Format(MonsterNameFormat, "noElites");
                    characterCard.noElites = ConfigEntryBool(monsterSectionName, configName, characterCard.noElites);
                
                    configName = string.Format(EvilNameFormat, stageName, "selectionWeight");
                    card.selectionWeight = ConfigEntryInt(monsterSectionName, configName, card.selectionWeight);
            
                    configName = string.Format(EvilNameFormat, stageName, "minimumStageCompletions");
                    card.minimumStageCompletions = ConfigEntryInt(monsterSectionName, configName, card.minimumStageCompletions);
                    break;
            }
        }
        
        private static StringBuilder builder = new();
        private static StringBuilder builder2 = new();
        private static Stopwatch sw = new Stopwatch();
        private static int ConfigEntryInt(string sectionName, string configName, int value)
        {
            try
            {
                //sectionName = RemoveSpacesAndAlike(sectionName);
                //configName = RemoveSpacesAndAlike(configName);
                builder.Clear();
                builder.Append(sectionName);
                builder.Append(configName);
            
                sw.Start();
                if (!configInts.TryGetValue(builder.ToString(), out var configEntryInt))
                {
                    configEntryInt = instance.Config.Bind(sectionName,
                        configName,
                        value,
                        "");
                }
                sw.Stop();
                
                return configEntryInt.Value;
            }
            catch (Exception e)
            {
                Log.Error($"error while ocnfig entrying {configName}");
                Log.Error(e);
            }
            
            return value;
        }
        
        private static float ConfigEntryFloat(string sectionName, string configName, float value)
        {
            try
            {
                //sectionName = RemoveSpacesAndAlike(sectionName);
                //configName = RemoveSpacesAndAlike(configName);
                builder.Clear();
                builder.Append(sectionName);
                builder.Append(configName);

                if (!configFloats.TryGetValue(builder.ToString(), out var configEntryFloat))
                {
                    configEntryFloat = instance.Config.Bind(sectionName,
                        configName,
                        value,
                        "");
                }

                return configEntryFloat.Value;
            }
            catch (Exception e)
            {
                Log.Error($"error while ocnfig entrying {configName}");
                Log.Error(e);
            }
            
            return value;
        }
        
        private static bool ConfigEntryBool(string sectionName, string configName, bool value)
        {
            try
            {
                //sectionName = RemoveSpacesAndAlike(sectionName);
                //configName = RemoveSpacesAndAlike(configName);
                builder.Clear();
                builder.Append(sectionName);
                builder.Append(configName);
                
                if (!configBools.TryGetValue(builder.ToString(), out var configEntryBool))
                {
                    configEntryBool = instance.Config.Bind(sectionName,
                        configName,
                        value,
                        "");
                }

                return configEntryBool.Value;
            }
            catch (Exception e)
            {
                Log.Error($"error while ocnfig entrying {configName}");
                Log.Error(e);
            }
                
            return value;
        }
        
        //stolen from dbtk :plead;<>.,
        private static Dictionary<string, string> regexCache = [];
        public static string RemoveSpacesAndAlike(string input)
        {
            if (!regexCache.TryGetValue(input, out string output))
            {
                output = Regex.Replace(input, @"['(),]|\{\d+\}", string.Empty);
            }
            return output;
        }

        
        private void Update()
        {
#if DEBUG
            if (Input.GetKeyUp(KeyCode.F7))
            {
                if (UHRInstalled)
                {
                    Log.Debug(nameof(SpawnCardEditor) + ".dll");
                    UHRSupport.hotReload(typeof(SpawnCardEditor).Assembly, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, nameof(SpawnCardEditor) + ".dll"));
                }
                else
                {
                    Log.Debug("couldnt finds unity hot reload !!");
                }
            }
#endif  
        }
    }
}
