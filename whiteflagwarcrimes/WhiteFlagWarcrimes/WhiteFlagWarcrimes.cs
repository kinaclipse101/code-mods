using System;
using BepInEx;
using BepInEx.Bootstrap;
using HarmonyLib;
using R2API;
using RoR2;
using SS2;
using SS2.Equipments;
using UnityEngine;

namespace WhiteFlagWarcrimes
{
    [BepInDependency("iDeathHD.UnityHotReload", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(SS2Main.GUID)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class WhiteFlagWarcrimes : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "WhiteFlagWarcrimes";
        private const string PluginVersion = "1.0.0";

        private static bool UHRInstalled => Chainloader.PluginInfos.ContainsKey("iDeathHD.UnityHotReload");
        
        public void Awake()
        {
            Log.Init(Logger);
            Harmony harmony = new Harmony(Info.Metadata.GUID);
            harmony.PatchAll();
        }

        [HarmonyPostfix, HarmonyPatch(typeof(WhiteFlag), nameof(WhiteFlag.Init))]
        public static void WhiteFlagPrefix(WhiteFlag __instance)
        {
            Log.Debug("asfdasdasdasdasdsa");
            __instance._flagObject.AddComponent<warcrimes>();
        }

        public class warcrimes : MonoBehaviour
        {
            public void Awake()
            {
                var buffWards = GetComponents<BuffWard>();
                foreach (var ward in buffWards)
                {
                    if (!ward)
                        ward.enabled = false;
                }
            }
        }

        private void Update()
        {
#if DEBUG
            if (Input.GetKeyUp(KeyCode.F7))
            {
                if (UHRInstalled)
                {
                    Log.Debug(nameof(WhiteFlagWarcrimes) + ".dll");
                    UHRSupport.hotReload(typeof(WhiteFlagWarcrimes).Assembly, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, nameof(WhiteFlagWarcrimes) + ".dll"));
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
