using System;
using System.Collections.Generic;
using HarmonyLib;
using R2API;
using RoR2;
using RoR2.ExpansionManagement;
using UnityEngine.AddressableAssets;

namespace Sandbox;

public static class CharacterSpawnCardCatalog
{
    public class CardInfoHolder(bool isModded, bool isChampion, CharacterBody bodyPrefab, CharacterSpawnCard card, ExpansionRequirementComponent expansionRequirement)
    {
        public bool isModded = isModded;
        public bool isChampion = isChampion;
        public CharacterBody bodyPrefab = bodyPrefab;
        public CharacterSpawnCard card = card;
        public ExpansionRequirementComponent expansionRequirement = expansionRequirement;
    }
    
    public static List<CardInfoHolder> entries = [];
    public static List<DirectorAPI.DirectorCardHolder> moddedEntries = [];
    
    public static void Init()
    {
        Harmony harmony = new Harmony(Sandbox.PluginGUID);
        harmony.CreateClassProcessor(typeof(StealModdedCards)).Patch();

        foreach (var addressable in VanillaCards.cardAddressables)
        {
            Addressables.LoadAssetAsync<CharacterSpawnCard>(addressable).Completed += handle =>
            {
                CharacterBody body = handle.Result.prefab.GetComponent<CharacterMaster>()?.bodyPrefab?.GetComponent<CharacterBody>();
                ExpansionRequirementComponent requirementComponent = body?.GetComponent<ExpansionRequirementComponent>();
                entries.Add(new CardInfoHolder(false, body && body.isChampion, body, handle.Result, requirementComponent));
                Log.Debug(handle.Result);
            };
        }
    }
    
    [HarmonyPatch]
    public class StealModdedCards
    {
        [HarmonyPrefix, HarmonyPatch(typeof(DirectorAPI.Helpers), nameof(DirectorAPI.Helpers.AddNewMonsterToStage), 
             typeof(DirectorAPI.DirectorCardHolder), 
             typeof(bool), 
             typeof(Predicate<RoR2.DirectorCardCategorySelection>), 
             typeof(DirectorAPI.Stage), 
             typeof(string))]
        public static void AddCardPatch2(DirectorAPI.DirectorCardHolder monsterCard,
            bool addToFamilies,
            Predicate<RoR2.DirectorCardCategorySelection> predicate,
            DirectorAPI.Stage stage,
            string? customStageName)
        {
            if (!moddedEntries.Contains(monsterCard))
            {
                Log.Debug("card " + monsterCard.Card.spawnCard.name);
                moddedEntries.Add(monsterCard);
                
                CharacterBody body = monsterCard.Card.spawnCard.prefab.GetComponent<CharacterMaster>()?.bodyPrefab?.GetComponent<CharacterBody>();
                entries.Add(new CardInfoHolder(true, body && body.isChampion, body, (CharacterSpawnCard)monsterCard.Card.spawnCard, null));
            }
        }
    }
}