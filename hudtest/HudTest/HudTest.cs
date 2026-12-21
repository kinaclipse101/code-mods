using System;
using BepInEx;
using BepInEx.Bootstrap;
using HudTest.content.component;
using R2API;
using RoR2;
using RoR2.ContentManagement;
using RoR2.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace HudTest
{
    [BepInDependency("iDeathHD.UnityHotReload", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class HudTest : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "HudTest";
        private const string PluginVersion = "1.0.0";

        private static bool UHRInstalled => Chainloader.PluginInfos.ContainsKey("iDeathHD.UnityHotReload");

        private static HudTest instance;
        private AssetBundle hudBundle;
        private GameObject inventoryDisplayPrefab;

        private Texture test1;
        private Texture test12;
        private Texture test13;
        private Texture test14;
        private Texture test15;
        private Texture test16;
        private Texture test17;
        
        public void Awake()
        {
            instance = this;
            Log.Init(Logger);
            
            /*AssetReferenceT<Texture> sceneDef = new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.texShadowProvidenceDiffuse1_png);
            AssetAsyncReferenceManager<Texture>.LoadAsset(sceneDef).Completed += (x) => { };
            AssetReferenceT<Texture> sceneDef2 = new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.texShadowProvidenceDiffuse2_png);
            AssetAsyncReferenceManager<Texture>.LoadAsset(sceneDef2).Completed += (x) => { };
            AssetReferenceT<Texture> sceneDef3 = new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.texShadowProvidenceDiffuse3_png);
            AssetAsyncReferenceManager<Texture>.LoadAsset(sceneDef3).Completed += (x) => { };
            
            AssetReferenceT<Texture> sceneDefem = new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.texShadowProvidenceEmission3_png);
            AssetAsyncReferenceManager<Texture>.LoadAsset(sceneDefem).Completed += (x) => { };
            AssetReferenceT<Texture> sceneDef2norm = new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.texShadowProvidenceNormal1_png);
            AssetAsyncReferenceManager<Texture>.LoadAsset(sceneDef2norm).Completed += (x) => { };
            AssetReferenceT<Texture> sceneDef3norm = new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.texShadowProvidenceNormal2_png);
            AssetAsyncReferenceManager<Texture>.LoadAsset(sceneDef3norm).Completed += (x) => { };
            AssetReferenceT<Texture> sceneDef3n3orm = new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.texShadowProvidenceNormal3_png);
            AssetAsyncReferenceManager<Texture>.LoadAsset(sceneDef3n3orm).Completed += (x) => { };*/
            
            hudBundle = AssetBundle.LoadFromFile(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, "hudbundle"));
            inventoryDisplayPrefab = hudBundle.LoadAsset<GameObject>("ItemInventoryDisplay");
            inventoryDisplayPrefab.AddComponent<ItemInventoryDisplayRotate>();
            inventoryDisplayPrefab.GetComponent<ItemInventoryDisplay>().itemIconPrefab.AddComponent<ItemIconTransformTargeter>();
            
            
            test1 = hudBundle.LoadAsset<Texture>("texShadowProvidenceDiffuse1-2MERGE");
            test12 = hudBundle.LoadAsset<Texture>("texShadowProvidenceDiffuse1-2MERGENORAML");
            test13 = hudBundle.LoadAsset<Texture>("texShadowProvidenceDiffuse3");
            test14 = hudBundle.LoadAsset<Texture>("texShadowProvidenceNormal3");
            test15 = hudBundle.LoadAsset<Texture>("texShadowProvidenceEmission3");
            
            test16 = hudBundle.LoadAsset<Texture>("texShadowProvidenceDiffuse1");
            test17 = hudBundle.LoadAsset<Texture>("texShadowProvidenceNormal1");

            
            On.RoR2.UI.HUD.Awake += HUDOnAwake;
            On.RoR2.UI.ItemInventoryDisplay.AllocateIcons += ItemInventoryDisplayOnAllocateIcons;
        }

        public static Action<int> removeIndexAt;
        public static Action addIndex;

        private void ItemInventoryDisplayOnAllocateIcons(On.RoR2.UI.ItemInventoryDisplay.orig_AllocateIcons orig, ItemInventoryDisplay self, int desireditemcount)
        {
            int removeIndex = -1;
            int adding = -1;
            if (desireditemcount != self.itemIcons.Count)
            {
                if (self.itemIcons.Count > desireditemcount)
                {
                    removeIndex = self.itemIcons.Count - 1;
                }
                if (self.itemIcons.Count < desireditemcount)
                {
                    adding = 1;
                }
            }
            
            orig(self, desireditemcount);

            if (removeIndex != -1)
            {
                Log.Debug($"emitting remove at {self.itemIcons.Count - 1}");
                removeIndexAt?.Invoke(removeIndex);
            }
            if (adding != -1)
            {
                Log.Debug($"emitting add at {self.itemIcons.Count - 1}");
                addIndex?.Invoke();
            }
        }

        private void HUDOnAwake(On.RoR2.UI.HUD.orig_Awake orig, RoR2.UI.HUD self)
        {
            self.itemInventoryDisplay.gameObject.SetActive(false);
            GameObject newInventoryDisplay = GameObject.Instantiate(inventoryDisplayPrefab, self.itemInventoryDisplay.transform.parent);
            self.itemInventoryDisplay = newInventoryDisplay.GetComponent<ItemInventoryDisplay>();
            
            orig(self);
        }

        private void Update()
        {
#if DEBUG
            if (Input.GetKeyUp(KeyCode.F7))
            {
                if (UHRInstalled)
                {
                    Log.Debug(nameof(HudTest) + ".dll");
                    UHRSupport.hotReload(typeof(HudTest).Assembly, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, nameof(HudTest) + ".dll"));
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
