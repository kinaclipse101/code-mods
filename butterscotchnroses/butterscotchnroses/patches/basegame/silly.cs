/*using System;
using System.Collections;
using System.Collections.Generic;
using BNR.patches;
using BepInEx.Configuration;
using R2API;
using RoR2;
using RoR2.UI;
using ShaderSwapper;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Analytics;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace BNR;

public class silly : PatchBase<silly>
{
    private static AssetBundle uiBundle;
    public static GameObject getEquipEffect;
    private static GameObject oldHudPrefab;
    private static GameObject newHudPrefab;
    private static HUD oldHud;
    private static HUD newHud;
    
    public override void Init()
    {
        applyHooks();
    }

    private void applyHooks()
    {
        if (enabled.Value)
        {
            uiBundle = AssetBundle.LoadFromFile(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(butterscotchnroses.instance.Info.Location)!, "oldhudbundle"));
            butterscotchnroses.instance.StartCoroutine(uiBundle.UpgradeStubbedShadersAsync());
            getEquipEffect = uiBundle.LoadAsset<GameObject>("GainEquipmentCharge");
            //ContentAddition.AddEffect(getEquipEffect);
            
            newHudPrefab = uiBundle.LoadAsset<GameObject>("HUD");
            oldHudPrefab = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_UI.HUDSimple_prefab).WaitForCompletion();
            FixHud();
            
            On.RoR2.CameraRigController.InitializeReferences += CameraRigControllerOnInitializeReferences;
            On.RoR2.CameraRigController.UpdateHUD += CameraRigControllerOnUpdateHUD;
            
            
        }
        else
        {

        }
    }

    private void FixHud()
    {
        newHudPrefab.AddComponent<UIController>();
        oldHud = oldHudPrefab.GetComponent<HUD>();
        newHud = newHudPrefab.GetComponent<HUD>();
        
        FixHealthBars();
        FixEnemyBars();
        FixText();
        FixItemIcons();
        FixBuffIcons();
    }

    private void FixBuffIcons()
    {
        newHud.buffDisplay.buffIconPrefab = oldHud.buffDisplay.buffIconPrefab;
    }

    private void FixItemIcons()
    {
        newHud.itemInventoryDisplay.itemIconPrefab = oldHud.itemInventoryDisplay.itemIconPrefab;
    }

    private void FixEnemyBars()
    {
        CombatHealthBarViewer newViewer = newHudPrefab.transform.Find("MainContainer/MainUIArea/CombatHealthBarViewer").GetComponent<CombatHealthBarViewer>();
        CombatHealthBarViewer oldViewer = oldHudPrefab.transform.Find("MainContainer/MainUIArea/CombatHealthBarViewer").GetComponent<CombatHealthBarViewer>();
        newViewer.healthBarPrefab = oldViewer.healthBarPrefab;
    }

    private void FixText()
    {
        var fontAsset = Addressables.LoadAssetAsync<TMP_FontAsset>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_Fonts_SquaresBold.tmpSquaresBoldHUD_asset).WaitForCompletion();
        var fontSharedMat = Addressables.LoadAssetAsync<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_Fonts_SquaresBold.tmpSquaresBoldHUD_asset_tmpSquaresBold_Material_).WaitForCompletion();
        var texts = newHudPrefab.GetComponentsInChildren<HGTextMeshProUGUI>();
        foreach (var text in texts)
        {
            text.m_fontAsset = fontAsset;
            text.fontSharedMaterial = fontSharedMat;
            text.enabled = true;
        }
    }

    private void FixHealthBars()
    {
        var newHealth = newHud.healthBar;
        newHealth.baseSubBarMat = oldHud.healthBar.baseSubBarMat;
        newHealth._style = oldHud.healthBar.style;
        newHealth._allyStyle = oldHud.healthBar._allyStyle;
        newHealth.criticallyHurtImage = oldHud.healthBar.criticallyHurtImage;
        newHealth.deadImage = oldHud.healthBar.deadImage;
        newHealth.maxLastHitTimer = oldHud.healthBar.maxLastHitTimer;
    }

    private IEnumerator CameraRigControllerOnInitializeReferences(On.RoR2.CameraRigController.orig_InitializeReferences orig)
    {
        AsyncOperationHandle<GameObject> handle2 = LegacyResourcesAPI.LoadAsync<GameObject>("Prefabs/DamageNumberManager");
        while (!handle2.IsDone)
        {
            yield return null;
        }
        CameraRigController.DamageNumberManagerPrefab = handle2.Result;
        CameraRigController.HudPrefab = newHudPrefab;
    }

    private void CameraRigControllerOnUpdateHUD(On.RoR2.CameraRigController.orig_UpdateHUD orig, RoR2.CameraRigController self)
    {
        if (self.createHud)
        {
            if (self.hud)
            {
                Object.Destroy(self.hud.gameObject);
            }
            string hUDPath = RoR2.CameraRigController.GetHUDPath();
            if (RoR2.CameraRigController.HudPrefab == null || hUDPath != RoR2.CameraRigController.previousHudPath)
            {
                RoR2.CameraRigController.HudPrefab = newHudPrefab;//LegacyResourcesAPI.Load<GameObject>(hUDPath);
                RoR2.CameraRigController.previousHudPath = hUDPath;
            }
            GameObject gameObject = Object.Instantiate(RoR2.CameraRigController.HudPrefab);
            self.hud = gameObject.GetComponent<HUD>();
            self.hud.cameraRigController = self;
            self.SetPostProcessVolumeExclusive(self.hud.scoreboardPostProcessVolume);
            self.hud.GetComponent<Canvas>().worldCamera = self.uiCam;
            self.hud.GetComponent<CrosshairManager>().cameraRigController = self;
            self.hud.localUserViewer = self.localUserViewer;
            RoR2.CameraRigController.OnHUDUpdated?.Invoke();
        }
    }

    public override void Config(ConfigFile config)
    {
        enabled = config.Bind("BNR - silly",
            "enable patches for silly",
            true,
            "");
        Utils.CheckboxConfig(enabled);
        enabled.SettingChanged += (_, _) => { applyHooks(); };
    }
    
    private ConfigEntry<bool> enabled;
}

public class UIController : MonoBehaviour
{
    private static readonly int hasEquip0 = Animator.StringToHash("hasEquip0");
    private HUD hud;
    private Animator mdlSkillBar;
    private GameObject equipSlot0;
    private bool hasEquipSlot0;
    
    private void OnEnable()
    {
        hud = GetComponent<HUD>();
        mdlSkillBar = gameObject.transform.Find("MainContainer/MainUIArea/SpringCanvas/BottomRightCluster/mdlSkillBar").gameObject.GetComponent<Animator>();
        equipSlot0 = hud.equipmentIcons[0].gameObject;
        
        hud.onTargetMasterDiscovered += HudOnonTargetMasterDiscovered;
    }

    private void HudOnonTargetMasterDiscovered(CharacterMaster master)
    {
        hasEquipSlot0 = master.inventory.GetEquipment(0).equipmentIndex != EquipmentIndex.None;
        
        Log.Debug("hasEquipSlot0 ,..," + hasEquipSlot0);
        mdlSkillBar.SetBool(hasEquip0, true);
        Log.Debug(mdlSkillBar.GetBool(hasEquip0));
        
        master.inventory.onEquipmentChangedClient += InventoryOnonEquipmentChangedClient;
    }

    private void OnDisable()
    {
        hud.onTargetMasterDiscovered -= HudOnonTargetMasterDiscovered;
    }

    private void InventoryOnonEquipmentChangedClient(EquipmentIndex equipIndex, uint slot)
    {
        Log.Debug($"new index {equipIndex} slot {slot}");
        
        if (slot == 0)
        {
            if (!hasEquipSlot0 && equipIndex != EquipmentIndex.None)
            {
                Log.Debug("setting true ,..,");
                hasEquipSlot0 = true;
                Instantiate(silly.getEquipEffect, equipSlot0.transform);
                mdlSkillBar.SetBool(hasEquip0, true);
            }
            else if (equipIndex == EquipmentIndex.None)
            {
                Log.Debug("setting faalse");
                hasEquipSlot0 = false;
                mdlSkillBar.SetBool(hasEquip0, false);
            }
        }
    }
}*/