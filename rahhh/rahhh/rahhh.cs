using System.Reflection;
using BepInEx;
using HarmonyLib;
using RoR2;
using RoR2.EntitlementManagement;

namespace rahhh
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class rahhh : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "rahhh";
        private const string PluginName = "rahhh";
        private const string PluginVersion = "1.0.0";
        
        public void Awake()
        {
            Harmony harmony = new Harmony(PluginGUID);
            harmony.CreateClassProcessor(typeof(Patches)).Patch();
        }

        [HarmonyPatch]
        public static class Patches
        {
            private static MethodBase TargetMethod() => AccessTools.Method(typeof(BaseUserEntitlementTracker<LocalUser>), "UserHasEntitlement");

            private static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }
    }
}
