using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using RoR2;

namespace SpawnCardEditor
{
    [BepInDependency("iDeathHD.UnityHotReload", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class SpawnCardEditor : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "SpawnCardEditor";
        private const string PluginVersion = "1.0.2";
        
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
        }
        
        private WeightedSelection<DirectorCard> SceneDirectorOnGenerateInteractableCardSelection(On.RoR2.SceneDirector.orig_GenerateInteractableCardSelection orig, SceneDirector self)
        {
            try
            {
                string stageName = Language.GetStringFormatted(SceneCatalog.GetSceneDefForCurrentScene().nameToken);
                string sectionName = string.Format(SelectionSectionFormat, stageName);
                sectionName = RemoveSpacesAndAlike(sectionName);
    
                if (ClassicStageInfo.instance?.interactableDccsPool)
                {
                    foreach (var dccsCategory in ClassicStageInfo.instance.interactableDccsPool.poolCategories)
                    {
                        foreach (var poolEntry in dccsCategory.alwaysIncluded)
                        {
                            StageDCCS(sectionName, poolEntry.dccs);
                        }
                        foreach (var poolEntry in dccsCategory.includedIfConditionsMet)
                        {
                            StageDCCS(sectionName, poolEntry.dccs);
                        }
                        foreach (var poolEntry in dccsCategory.alwaysIncluded)
                        {
                            StageDCCS(sectionName, poolEntry.dccs);
                        }
                    }
                }
                
                if (ClassicStageInfo.instance?.monsterDccsPool)
                {
                    foreach (var dccsCategory in ClassicStageInfo.instance.monsterDccsPool.poolCategories)
                    {
                        foreach (var poolEntry in dccsCategory.alwaysIncluded)
                        {
                            StageDCCS(sectionName, poolEntry.dccs);
                        }
                        foreach (var poolEntry in dccsCategory.includedIfConditionsMet)
                        {
                            StageDCCS(sectionName, poolEntry.dccs);
                        }
                        foreach (var poolEntry in dccsCategory.alwaysIncluded)
                        {
                            StageDCCS(sectionName, poolEntry.dccs);
                        }
                    }
                }

                if (ClassicStageInfo.instance?.interactableCategories)
                {
                    StageDCCS(sectionName, ClassicStageInfo.instance.interactableCategories);
                    
                    for (int i = 0; i < ClassicStageInfo.instance.interactableCategories.categories.Length; i++)
                    {
                        foreach (var card in ClassicStageInfo.instance.interactableCategories.categories[i].cards)
                        {
                            ConfigCard(stageName, card);
                        }
                    }
                }
                
                if (ClassicStageInfo.instance?.monsterCategories)
                {
                    StageDCCS(sectionName, ClassicStageInfo.instance.monsterCategories);
                    
                    for (int i = 0; i < ClassicStageInfo.instance.monsterCategories.categories.Length; i++)
                    {
                        foreach (var card in ClassicStageInfo.instance.monsterCategories.categories[i].cards)
                        {
                            ConfigCard(stageName, card);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.Error("error while generating config for card selection !!!");
                Log.Error(e);
            }

            return orig(self);

            void StageDCCS(string sectionName, DirectorCardCategorySelection dccs)
            {
                for (int i = 0; i < dccs.categories.Length; i++)
                {
                    var category = dccs.categories[i];
                    string configName = string.Format(SelectionNameFormat, category.name, nameof(category.selectionWeight));
                    configName = RemoveSpacesAndAlike(configName);
                        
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
                        
                    dccs.categories[i].selectionWeight = configEntry.Value;
                }
            }
        }

        private static void ConfigCard(string stageName, DirectorCard card)
        {
            string baseSectionName = string.Format(BaseCardSectionFormat, stageName);
            string configName;
            
            if (card.GetSpawnCard() is InteractableSpawnCard spawnCard)
            {
                string interactableSectionName = string.Format(InteractableSectionFormat, spawnCard.name);

                configName = string.Format(InteractableNameFormat, nameof(spawnCard.directorCreditCost));
                spawnCard.directorCreditCost = ConfigEntryInt(interactableSectionName, configName, spawnCard.directorCreditCost);
                
                configName = string.Format(InteractableNameFormat, nameof(spawnCard.maxSpawnsPerStage));
                spawnCard.maxSpawnsPerStage = ConfigEntryInt(interactableSectionName, configName, spawnCard.maxSpawnsPerStage);
                
                configName = string.Format(InteractableNameFormat, nameof(spawnCard.skipSpawnWhenSacrificeArtifactEnabled));
                spawnCard.skipSpawnWhenSacrificeArtifactEnabled = ConfigEntryBool(interactableSectionName, configName, spawnCard.skipSpawnWhenSacrificeArtifactEnabled);
                
                configName = string.Format(EvilNameFormat, stageName, nameof(card.selectionWeight));
                card.selectionWeight = ConfigEntryInt(interactableSectionName, configName, card.selectionWeight);
            
                configName = string.Format(EvilNameFormat, stageName, nameof(card.minimumStageCompletions));
                card.minimumStageCompletions = ConfigEntryInt(interactableSectionName, configName, card.minimumStageCompletions);
            }

            if (card.GetSpawnCard() is CharacterSpawnCard characterCard)
            {
                string monsterSectionName = string.Format(MonsterSectionFormat, characterCard.name);
                
                configName = string.Format(MonsterNameFormat, nameof(characterCard.directorCreditCost));
                characterCard.directorCreditCost = ConfigEntryInt(monsterSectionName, configName, characterCard.directorCreditCost);
                
                configName = string.Format(MonsterNameFormat, nameof(characterCard.forbiddenAsBoss));
                characterCard.forbiddenAsBoss = ConfigEntryBool(monsterSectionName, configName, characterCard.forbiddenAsBoss);
                
                configName = string.Format(MonsterNameFormat, nameof(characterCard.noElites));
                characterCard.noElites = ConfigEntryBool(monsterSectionName, configName, characterCard.noElites);
                
                configName = string.Format(EvilNameFormat, stageName, nameof(card.selectionWeight));
                card.selectionWeight = ConfigEntryInt(monsterSectionName, configName, card.selectionWeight);
            
                configName = string.Format(EvilNameFormat, stageName, nameof(card.minimumStageCompletions));
                card.minimumStageCompletions = ConfigEntryInt(monsterSectionName, configName, card.minimumStageCompletions);
            }
        }
        
        private static StringBuilder builder = new();
        private static StringBuilder builder2 = new();

        private static int ConfigEntryInt(string sectionName, string configName, int value)
        {
            try
            {
                sectionName = RemoveSpacesAndAlike(sectionName);
                configName = RemoveSpacesAndAlike(configName);
                builder.Clear();
                builder.Append(sectionName);
                builder.Append(configName);
            
                if (!configInts.TryGetValue(builder.ToString(), out var configEntryInt))
                {
                    configEntryInt = instance.Config.Bind(sectionName,
                        configName,
                        value,
                        "");
                }
                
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
                sectionName = RemoveSpacesAndAlike(sectionName);
                configName = RemoveSpacesAndAlike(configName);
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
                sectionName = RemoveSpacesAndAlike(sectionName);
                configName = RemoveSpacesAndAlike(configName);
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
        public static string RemoveSpacesAndAlike(string input)
        {
            return Regex.Replace(input, @"['(),]|\{\d+\}", string.Empty);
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
