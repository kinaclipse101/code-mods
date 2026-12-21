using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace EvilDropItem;

public class Configs
{
    public static ConfigEntry<bool> FUCKING;
    public static ConfigEntry<bool> cheatScrappers;
    public static ConfigEntry<bool> cheatPrinters;
    public static ConfigEntry<bool> cheatCauldrons;
    public static ConfigEntry<bool> enableWithInspect;
    public static ConfigEntry<string> itemTierBlacklist;
    public static List<ItemTier> blacklistTiers = [];
    public static ConfigEntry<string> itemDefBlacklist;
    public static List<ItemDef> blacklistItems = [];

    public static void LoadConfigs()
    {
        FUCKING = EvilDropItem.instance.Config.Bind("BetterDropItemFixButAwesome",
            "FUCKING",
            false,
            "fucking ,..,");

        cheatScrappers = EvilDropItem.instance.Config.Bind("BetterDropItemFixButAwesome",
            "allow scrappers when items are on the floor,..,",
            true,
            "");

        cheatPrinters = EvilDropItem.instance.Config.Bind("BetterDropItemFixButAwesome",
            "allow printers when items are on the floor,..,",
            false,
            "");

        cheatCauldrons = EvilDropItem.instance.Config.Bind("BetterDropItemFixButAwesome",
            "allow cauldrons when items are on the floor,..,",
            false,
            "");

        enableWithInspect = EvilDropItem.instance.Config.Bind("BetterDropItemFixButAwesome",
            "pick items to drop from scoreboard when inspect setting is enabled,..,",
            false,
            "");
        enableWithInspect.SettingChanged += HandleInspectSetting;
        On.RoR2.UI.MainMenu.MainMenuController.Start += (orig, self) =>
        {
            orig(self);
            HandleInspectSetting(null, null);
        };

        itemTierBlacklist = EvilDropItem.instance.Config.Bind("BetterDropItemFixButAwesome",
            "item tier blacklist",
            "VoidTier1,VoidTier2,VoidTier3,VoidBoss,NoTier,Hex,Lunar",
            "options .,,. Tier1,VoidTier1,Tier2,VoidTier2,Tier3,VoidTier3,Boss,VoidBoss,Cursed,FoodTier,Lunar,NoTier,Page,Hex");
        itemTierBlacklist.SettingChanged += HandleTierBlacklist;
        HandleTierBlacklist(null, null);

        RoR2.ItemCatalog.availability.onAvailable += () =>
        {
            itemDefBlacklist = EvilDropItem.instance.Config.Bind("BetterDropItemFixButAwesome",
                "item blacklist",
                "CaptainDefenseMatrix",
                "items to blacklist ,., uses internal name (you can get it from debug toolkit autocomplete or ror2 wiki if you dont know it ,.,,");
            itemDefBlacklist.SettingChanged += HandleItemBlacklist;
            HandleItemBlacklist(null, null);
        };
    }
    private static void HandleInspectSetting(object sender, EventArgs eventArgs)
    {
        bool? useInspect = RoR2.LocalUserManager.GetFirstLocalUser()?.userProfile?.useInspectFeature;
        if (useInspect == null)
        {
            Log.Warning("inspect feature is null .,.,");
            return;
        }

        if (useInspect == true && enableWithInspect.Value)
        {
            Log.Debug("remoivg");
            Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_UI.ItemIconScoreboard_InGame_prefab).Completed +=
                handle =>
                {
                    ItemIconClicked existing = handle.Result.GetComponent<ItemIconClicked>();
                    if(existing)
                        Object.Destroy(existing);
                };
        }
        else
        {
            Log.Debug("addi");
            Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_UI.ItemIconScoreboard_InGame_prefab).Completed +=
                handle =>
                {
                    if(!handle.Result.GetComponent<ItemIconClicked>())
                        handle.Result.AddComponent<ItemIconClicked>();
                };
        }
    }

    public static void HandleTierBlacklist(object sender, EventArgs eventArgs)
    {
        blacklistTiers = [];
        foreach (var tierName in itemTierBlacklist.Value.Split(","))
        {
            ItemTier? tier = tierName.Replace("\n", "").Replace(" ", "") switch
            {
                "Tier1" => ItemTier.Tier1,
                "VoidTier1" => ItemTier.VoidTier1,
                "Tier2" => ItemTier.Tier2,
                "VoidTier2" => ItemTier.VoidTier2,
                "Tier3" => ItemTier.Tier3,
                "VoidTier3" => ItemTier.VoidTier3,
                "Boss" => ItemTier.Boss,
                "VoidBoss" => ItemTier.VoidBoss,
                "NoTier" => ItemTier.NoTier,
                "Page" => ItemTier.Page,
                "Hex" => ItemTier.Hex,
                "Cursed" => ItemTier.Cursed,
                "FoodTier" => ItemTier.FoodTier,
                "Lunar" => ItemTier.Lunar,
                _ => null
            };
            if(tier != null)
                blacklistTiers.Add((ItemTier)tier);
        }
    }
    
    public static void HandleItemBlacklist(object sender, EventArgs eventArgs)
    {
        blacklistItems = [];
        foreach (var itemName in itemDefBlacklist.Value.Split(","))
        {
            Log.Debug($"adding {itemName}");
            ItemDef def = ItemCatalog.GetItemDef(ItemCatalog.FindItemIndex(itemName.Replace("\n", "").Replace(" ", "")));
            if (def)
            {
                Log.Debug($"added {itemName}");
                blacklistItems.Add(def);
            }
        }
    }
}