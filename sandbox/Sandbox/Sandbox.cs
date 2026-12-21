using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Bootstrap;
using HarmonyLib;
using R2API;
using RoR2;
using RoR2.EntitlementManagement;
using RoR2.Navigation;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using Object = UnityEngine.Object;

namespace Sandbox
{
    [BepInDependency(R2API.DirectorAPI.PluginGUID)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class Sandbox : BaseUnityPlugin
    {
        public const string PluginGUID = "___" + PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "Sandbox";
        private const string PluginVersion = "1.0.0";
        
        public static Sandbox instance;

        private static bool UHRInstalled => Chainloader.PluginInfos.ContainsKey("iDeathHD.UnityHotReload");
        
        public void Awake()
        {
            Log.Init(Logger);
            
            CharacterSpawnCardCatalog.Init();
            On.RoR2.ClassicStageInfo.HandleMixEnemyArtifact += ClassicStageInfoOnHandleMixEnemyArtifact;
        }

        private void ClassicStageInfoOnHandleMixEnemyArtifact(On.RoR2.ClassicStageInfo.orig_HandleMixEnemyArtifact orig, DirectorCardCategorySelection monsterCategories, Xoroshiro128Plus rng)
        {
            orig(monsterCategories, rng);
            
            var dccs = ScriptableObject.CreateInstance<DirectorCardCategorySelection>();
            
            var categoryBasic = new DirectorCardCategorySelection.Category();
            categoryBasic.name = "Basic Monsters";
            categoryBasic.selectionWeight = 3;
            var categoryChampion = new DirectorCardCategorySelection.Category();
            categoryChampion.name = "Champions";
            categoryChampion.selectionWeight = 3;
            var categoryMiniboss = new DirectorCardCategorySelection.Category();
            categoryMiniboss.name = "Minibosses";
            categoryMiniboss.selectionWeight = 3;
  
            List<DirectorCard> basicCards = new List<DirectorCard>();
            List<DirectorCard> championCards = new List<DirectorCard>();
            List<DirectorCard> minibossCards = new List<DirectorCard>();
            
            foreach (var cardInfo in CharacterSpawnCardCatalog.entries)
            {
                if(!cardInfo.bodyPrefab) continue;
                if (cardInfo.card.forbiddenFlags.HasFlag(NodeFlags.NoCharacterSpawn)) continue;
                if (cardInfo.expansionRequirement && !Run.instance.IsExpansionEnabledOrWaived(cardInfo.expansionRequirement.requiredExpansion)) return;
                if (cardInfo.card.forbiddenAsBoss) return;
                
                if (cardInfo.isChampion)
                {
                    championCards.Add(new DirectorCard()
                    {
                        spawnCard = cardInfo.card,
                        selectionWeight = 1
                    });
                }
                else if (cardInfo.card.hullSize == HullClassification.Golem)
                {
                    minibossCards.Add(new DirectorCard()
                    {
                        spawnCard = cardInfo.card,
                        selectionWeight = 1
                    });
                }
                else
                {
                    basicCards.Add(new DirectorCard()
                    {
                        spawnCard = cardInfo.card,
                        selectionWeight = 1
                    });
                }
            }
            
            categoryBasic.cards = basicCards.ToArray();
            categoryMiniboss.cards = minibossCards.ToArray();
            categoryChampion.cards = championCards.ToArray();
            
            Log.Debug($"{categoryBasic.cards.Length} basic, {categoryMiniboss.cards.Length} miniboss, {categoryChampion.cards.Length} champions");

            dccs.categories = [categoryBasic, categoryChampion, categoryMiniboss];
            monsterCategories.CopyFrom(dccs);
        }

        
        
        private void Update()
        {
#if DEBUG
            if (Input.GetKeyUp(KeyCode.F7))
            {
                if (UHRInstalled)
                {
                    Log.Debug(nameof(Sandbox) + ".dll");
                    UHRSupport.hotReload(typeof(Sandbox).Assembly, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, nameof(Sandbox) + ".dll"));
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
