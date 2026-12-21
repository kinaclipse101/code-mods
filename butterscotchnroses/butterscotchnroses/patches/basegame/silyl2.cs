using System.Collections.Generic;
using System.Linq;
using BNR.patches;
using BepInEx.Configuration;
using On.RoR2.UI;
using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Analytics;

namespace BNR;

public class sily2 : PatchBase<sily2>
{
    public override void Init()
    {
        applyHooks();
    }

    private void applyHooks()
    {
        if (enabled.Value)
        {
            Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Huntress.HuntressBody_prefab).Completed +=
                handle =>
                {
                    HuntressContractKiller contract = handle.Result.AddComponent<HuntressContractKiller>();
                    contract.trackingPrefab = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Huntress.HuntressTrackingContractTarget_prefab).WaitForCompletion();
                    contract.killShotPrefab = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Huntress.HuntressContractCompletedIndicator_prefab).WaitForCompletion();
                };
            
            On.RoR2.HuntressContractKiller.SearchForTarget += HuntressContractKillerOnSearchForTarget;
        }
        else
        {
            CharacterBodyAPI.ModdedBodyFlag flag = R2API.CharacterBodyAPI.ReserveBodyFlag();   
            CharacterBodyAPI.HasModdedBodyFlag()
                RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common
    }

    private void HuntressContractKillerOnSearchForTarget(On.RoR2.HuntressContractKiller.orig_SearchForTarget orig, HuntressContractKiller self)
    {
        Log.Debug("searhing .,,.");
        orig(self);
        Log.Debug($"target null ? {self.contractTarget?.name}");
        
        self.search.teamMaskFilter = TeamMask.all;
        self.search.teamMaskFilter.RemoveTeam(self.teamComponent.teamIndex);
        self.search.teamMaskFilter.RemoveTeam(TeamIndex.Neutral);
        self.search.searchDirection = self.characterBody.inputBank.GetAimRay().direction;
        self.search.filterByLoS = true;
        self.search.searchOrigin = self.transform.position;
        self.search.sortMode = BullseyeSearch.SortMode.None;
        //self.search.maxDistanceFilter = 999;
        //self.search.maxAngleFilter = 360;
        self.search.RefreshCandidates();
        self.search.FilterOutGameObject(self.gameObject);
        self.contractTarget = self.search.GetResults().FirstOrDefault();
    }

    public override void Config(ConfigFile config)
    {
        enabled = config.Bind("BNR - sill2",
            "enable patches for sill2",
            true,
            "");
        Utils.CheckboxConfig(enabled);
        enabled.SettingChanged += (_, _) => { applyHooks(); };
    }
    
    private ConfigEntry<bool> enabled;
}