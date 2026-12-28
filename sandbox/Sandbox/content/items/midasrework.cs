using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using HG;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using On.EntityStates.InfiniteTowerSafeWard;
using R2API;
using RoR2;
using RoR2.Hologram;
using RoR2.UI;
using Sandbox.Bases;
using Sandbox.content.components;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Inventory = On.RoR2.Inventory;
using Object = UnityEngine.Object;
using PurchaseInteraction = On.RoR2.PurchaseInteraction;

namespace Sandbox.content;

public class midasrework : EquipmentBase<midasrework>
{
    public override string EquipmentName => "midasrework";
    public override string EquipmentLangTokenName => "MIDASREWORK_CS";
    public override string EquipmentPickupDesc => "Turn an interactable into gold, but pay off that gold with your health";
    public override string EquipmentFullDescription => "";
    public override string EquipmentLore => "";

    public override GameObject EquipmentModel => Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Mystery/PickupMystery.prefab").WaitForCompletion();
    public override Sprite EquipmentIcon => Addressables.LoadAssetAsync<Sprite>("RoR2/Base/Common/MiscIcons/texMysteryIcon.png").WaitForCompletion();

    public static Material baseGoldFlowMat;
    public static Shader evilShader;
    public static HealthBarAPI.BarOverlayIndex midasHealthOverlay;

    public override void Init(ConfigFile config)
    {
        Addressables.LoadAssetAsync<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2.matHalcyoniteShrineGold_mat).Completed +=
            handle =>
            {
                baseGoldFlowMat = Object.Instantiate(handle.Result);
                baseGoldFlowMat.SetFloat(MidasAnimator.SliceHeight, -3.5f);
            };
        midasHealthOverlay = HealthBarAPI.RegisterBarOverlay(new HealthBarAPI.BarOverlayInfo()
        {
            BarInfo = new HealthBar.BarInfo
            {
                color = Color.white,
                sprite = Addressables.LoadAssetAsync<Sprite>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common.texBarrierBarPlaceholder_png).WaitForCompletion(),
                imageType = Image.Type.Sliced,
                sizeDelta = 25f,
                normalizedXMax = 0f,
                normalizedXMin = 0f
            },
            BodySpecific = true,
            ModifyBarInfo = (HealthBar bar, ref HealthBar.BarInfo info) =>
            {
                MidasManager manager = bar.source.GetComponent<MidasManager>();
                info.enabled = manager && manager.debtHealthReduction > 0 && bar.source.body.inventory.HasEquipment(EquipmentDef.equipmentIndex);
                if (manager)
                {
                    info.normalizedXMin = 0f;
                    info.normalizedXMax = (manager.debtHealthReduction)/100f; //manager.CurrentPlating / manager.MaxPlating;
                }
            },
            ModifyHealthValues = (HealthBar bar, ref float cur, ref float max) =>
            {
                // MidasManager manager = bar.source.body.GetComponent<MidasManager>();
                // if (manager && bar.source.body.inventory.HasEquipment(EquipmentDef.equipmentIndex))
                // {
                //     //Log.Debug($"max hp = {max}");
                //     //Log.Debug($"debtHealthReduction = {manager.debtHealthReduction}");
                //    // Log.Debug($"max/manager.debtHealthReduction = {max/manager.debtHealthReduction}");
                //     max -= manager.debtHealthReduction;
                // }
            }
        });
        evilShader = Shader.Find("SpeedtreeOverride/SpeedtreeCustom");
        
        CreateConfig(config);
        CreateLang();
        CreateEquipment();
        Hooks();
    }

    public override void CreateConfig(ConfigFile config)
    {

    }
    
    public override ItemDisplayRuleDict CreateItemDisplayRules()
    {
        return new ItemDisplayRuleDict();
    }

    protected override bool ActivateEquipment(EquipmentSlot slot)
    {
        Log.Debug("activated ,..,");
        // if (slot.characterBody.gameObject.TryGetComponent(out MidasManager storage))
        // {
        //     Log.Debug($"purchawes = {storage.PurchaseInteraction.gameObject}");
        //     Object.Destroy(storage);
        // }
        return false;
    }

    public static List<string> blacklist =
    [
        "GOLDTOTEM_NAME" // gilded coast softlock ., .
    ];

    public override void Hooks()
    {
        //On.RoR2.Items.MultiShopCardUtils.OnPurchase += MultiShopCardUtilsOnOnPurchase;
        
        On.RoR2.PurchaseInteraction.OnInteractionBegin += PurchaseInteractionOnOnInteractionBegin;
        On.RoR2.PurchaseInteraction.CanBeAffordedByInteractor += PurchaseInteractionOnCanBeAffordedByInteractor;
        IL.RoR2.UI.ContextManager.Update += ContextManagerOnUpdate;
        On.RoR2.CharacterBody.OnEquipmentLost += CallOnEquipmentLost;
        On.RoR2.CharacterBody.OnEquipmentGained += CallOnEquipmentGained;
        RecalculateStatsAPI.GetStatCoefficients += RecalculateStatsAPIOnGetStatCoefficients;
    }

    private bool PurchaseInteractionOnCanBeAffordedByInteractor(PurchaseInteraction.orig_CanBeAffordedByInteractor orig, RoR2.PurchaseInteraction self, Interactor activator)
    {
        bool canBeAfforded = orig(self, activator);
        return canBeAfforded || HasEquipmentActive(self, activator.GetComponent<CharacterBody>());
    }

    private void RecalculateStatsAPIOnGetStatCoefficients(CharacterBody sender, RecalculateStatsAPI.StatHookEventArgs args)
    {
        if (sender.TryGetComponent(out MidasManager midasManager) && midasManager.debt > 0)
        {
            //Log.Debug("asdasda " + (1 - midasManager.debtHealthReduction/100f));
            args.healthTotalMult *= 1 - midasManager.debtHealthReduction/100f;
        }
    }

    private void CallOnEquipmentGained(On.RoR2.CharacterBody.orig_OnEquipmentGained orig, CharacterBody self, EquipmentDef equipmentdef)
    {
        orig(self, equipmentdef);

        if (equipmentdef == EquipmentDef)
        {
            self.gameObject.AddComponent<MidasManager>();
        }
    }

    private void CallOnEquipmentLost(On.RoR2.CharacterBody.orig_OnEquipmentLost orig, CharacterBody self, EquipmentDef equipmentdef)
    {
        orig(self, equipmentdef);
        
        if (equipmentdef == EquipmentDef)
        {
            //Object.Destroy(self.gameObject.GetComponent<MidasManager>());
        }
    }

    private void ContextManagerOnUpdate(ILContext il)
    {
        var c = new ILCursor(il);
        
        /*
         * // descriptionTMP.text = text3;
           IL_01c2: ldarg.0
           IL_01c3: ldfld class [Unity.TextMeshPro]TMPro.TextMeshProUGUI RoR2.UI.ContextManager::descriptionTMP
           IL_01c8: ldloc.2
           IL_01c9: callvirt instance void [Unity.TextMeshPro]TMPro.TMP_Text::set_text(string)
         */

        int descriptionLoc = -1;
        if (c.TryGotoNext(MoveType.Before,
                x => x.MatchLdarg(out _),
                x => x.MatchLdfld<ContextManager>("descriptionTMP"),
                x => x.MatchLdloc(out descriptionLoc),
                x => x.MatchCallOrCallvirt<TMP_Text>("set_text")))
        {
        }
        else
        {
            Log.Error("sdfsdfsdfsfsdfs");
        }

        /*
         * // text3 = text5;
           IL_0101: ldloc.s 10
           IL_0103: stloc.2
         */
        
        if (c.TryGotoPrev(MoveType.After,
                x => x.MatchLdloc(out _),
                x => x.MatchStloc(descriptionLoc)))
        {
            c.Emit(OpCodes.Ldarg, 0);
            c.Emit(OpCodes.Ldloc, descriptionLoc);
            c.EmitDelegate<Func<ContextManager, string, string>>((context, description) =>
            {
                if (context.hud.targetMaster?.AsValidOrNull()?.inventory?.AsValidOrNull()?.currentEquipmentIndex != EquipmentDef.equipmentIndex)
                    return description;
                
                if (context.hud.targetMaster.GetBody()?.AsValidOrNull()?.equipmentSlot?.AsValidOrNull()?.stock <= 0 || context.hud.targetMaster.inventory.GetEquipmentDisabled())
                    return description;
                
                description = description.Replace(
                    " <nobr>(<nobr><color=#EFEB1A>$",
                    "..?  <nobr>(<nobr><color=#EFEB1A>$");
                description = description.Replace(
                    " <nobr>(<nobr><color=#ADBDFA> <sprite name=\"LunarCoin\" tint=1>",
                    "..? <nobr>(<nobr><color=#ADBDFA> <sprite name=\"LunarCoin\" tint=1>");
                return description;
            });
            c.Emit(OpCodes.Stloc, descriptionLoc);
        }
        else
        {
            Log.Error("failed to match !!!!");
        }
    }

    public static float moneyCurse = 2f;
    private void PurchaseInteractionOnOnInteractionBegin(PurchaseInteraction.orig_OnInteractionBegin orig, RoR2.PurchaseInteraction self, Interactor activator)
    {
        CharacterBody activatorBody = activator.GetComponent<CharacterBody>();
        if (!HasEquipmentActive(self, activatorBody))
        {
            orig(self, activator);
            return;
        }

        Log.Debug("purchased object = " + self.gameObject);
        Log.Debug("cost = " + self.cost);

        float smallChestCost = Run.instance.GetDifficultyScaledCost(25, Stage.instance.entryDifficultyCoefficient);
        activatorBody.master.GiveMoney((uint)(self.cost * moneyCurse));
        //healthbar effect using relative cost here ,.,.
        var midasManager = activatorBody.GetComponent<MidasManager>();
        if (midasManager.debt == 0)
        {
            midasManager.relativeCost = smallChestCost * 25;
            midasManager.debt = (int)(self.cost * moneyCurse);
            midasManager.prevMoney = activatorBody.master.money;
            HealthBarAPI.AddOverlayToBody(activatorBody, midasHealthOverlay);
            activatorBody.master.OnMoneyValueChanged += MasterOnOnMoneyValueChanged;
        }
        else
        {
            midasManager.debt += (int)(self.cost * moneyCurse);
        }
        Log.Debug($"debt = {midasManager.debt}");
  
        //add midas animator to the model locator or root (cover all multishop terminals( 
        if (self.gameObject.TryGetComponent(out DroneVendorTerminalBehavior dronePurchase))
        {
            foreach (var droneTerminal in dronePurchase.serverMultiShopController._terminals)
            {
                droneTerminal.purchaseInteraction.enabled = false;
                droneTerminal.gameObject.AddComponent<MidasAnimator>();
            }
            dronePurchase.serverMultiShopController.GetComponent<ModelLocator>().modelTransform.gameObject.AddComponent<MidasAnimator>();
            
            if (self.TryGetComponent(out PurchaseAvailabilityIndicator droneTrishopIndicator))
            {
                droneTrishopIndicator.enabled = false;
                droneTrishopIndicator.indicatorObject?.SetActive(false);
                droneTrishopIndicator.disabledIndicatorObject?.SetActive(true);
            }
        }
        else if (self.gameObject.TryGetComponent(out ModelLocator modelLocator) && modelLocator.modelTransform.root != self.gameObject.transform.root)
        {
            modelLocator.modelTransform.gameObject.AddComponent<MidasAnimator>();
        }
        else
        {
            self.gameObject.transform.root.gameObject.AddComponent<MidasAnimator>();
        }

        self.enabled = false;
        if (self.TryGetComponent(out HologramProjector projector))
        {
            projector.enabled = false;
            Object.Destroy(projector.hologramContentInstance);
        }
        if (self.TryGetComponent(out PurchaseAvailabilityIndicator indicator))
        {
            indicator.enabled = false;
            indicator.indicatorObject?.SetActive(false);
            indicator.disabledIndicatorObject?.SetActive(true);
        }
        
        if (activatorBody.hasAuthority)
            activatorBody.equipmentSlot.OnEquipmentExecuted();
        else
            activatorBody.equipmentSlot.CallCmdOnEquipmentExecuted();
    }

    private bool HasEquipmentActive(RoR2.PurchaseInteraction self, CharacterBody activatorBody)
    {
        if (activatorBody?.AsValidOrNull()?.inventory?.AsValidOrNull()?.currentEquipmentIndex != EquipmentDef.equipmentIndex)
        {
            return false;
        }
        
        if (activatorBody.equipmentSlot?.AsValidOrNull().stock <= 0 || activatorBody.inventory.GetEquipmentDisabled())
        {
            return false;
        }
        
        // dont proc on non-lunar coin or money ,.., 
        if (self.costType is not (CostTypeIndex.Money or CostTypeIndex.LunarCoin) || self.cost == 0)
        {
            return false;
        }

        return true;
    }

    private void MasterOnOnMoneyValueChanged(CharacterMaster master)
    {
        if (master.GetBody().TryGetValidComponent(out MidasManager midasManager))
        {
            if (master.money < midasManager.prevMoney)
            {
                midasManager.debt -= (int)(midasManager.prevMoney - master.money);
                if (midasManager.debt < 0)
                    midasManager.debt = 0;
                master.GetBody().RecalculateStats();
            }

            midasManager.prevMoney = master.money;
            Log.Debug($"new debt {midasManager.debt}");
        }
        else
        {
            Log.Error("aa !!");
            master.OnMoneyValueChanged -= MasterOnOnMoneyValueChanged;
        }
    }

    private void MultiShopCardUtilsOnOnPurchase(On.RoR2.Items.MultiShopCardUtils.orig_OnPurchase orig, CostTypeDef.PayCostContext context, int moneycost)
    {
        
    }
}