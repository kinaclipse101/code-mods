using System;
using BepInEx;
using BepInEx.Bootstrap;
using EntityStates.Huntress.HuntressWeapon;
using HG;
using R2API;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ExamplePlugin
{
    [BepInDependency("iDeathHD.UnityHotReload", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class ExamplePlugin : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "ExamplePlugin";
        private const string PluginVersion = "1.0.0";
        
        private static SkillDef huntressDefaultPrimary;

        private static bool UHRInstalled => Chainloader.PluginInfos.ContainsKey("iDeathHD.UnityHotReload");

        private static Texture rainTex;
        
        public void Awake()
        {
            Log.Init(Logger);

            Addressables.LoadAssetAsync<HuntressTrackingSkillDef>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Huntress.HuntressBodyFireSeekingArrow_asset).Completed +=
                handle =>
                {
                    huntressDefaultPrimary = handle.Result;
                };
            Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Huntress.HuntressBody_prefab).Completed +=
                handle =>
                {
                    handle.Result.AddComponent<HuntressShotTracker>();
                };
        }

        public class HuntressShotTracker : MonoBehaviour
        {
            private CharacterBody body;
            public int shotCount;

            private void OnEnable()
            {
                body = GetComponent<CharacterBody>();
                if (!body.AsValidOrNull()) return;

                shotCount = 0;
                body.onSkillActivatedServer += OnSkillActivated;
            }

            private void OnSkillActivated(GenericSkill genericSkill)
            {
                if (genericSkill.skillDef == huntressDefaultPrimary)
                {
                    shotCount++;
                }
            }

            private void OnDisable()
            {
                if(!body.AsValidOrNull()) return;
                
                body.onSkillActivatedServer -= OnSkillActivated;
            }
        }
        
        private void Update()
        {
#if DEBUG
            if (Input.GetKeyUp(KeyCode.F7))
            {
                if (UHRInstalled)
                {
                    Log.Debug(nameof(ExamplePlugin) + ".dll");
                    UHRSupport.hotReload(typeof(ExamplePlugin).Assembly, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, nameof(ExamplePlugin) + ".dll"));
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
