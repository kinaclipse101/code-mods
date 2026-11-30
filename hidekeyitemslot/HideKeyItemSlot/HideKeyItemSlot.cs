using BepInEx;
using HarmonyLib;
using MonoMod.Cil;
using RoR2;
using RoR2.UI;

namespace HideKeyItemSlot
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class HideKeyItemSlot : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "HideKeyItemSlot";
        private const string PluginVersion = "1.0.2";
        
        public void Awake()
        {
            Log.Init(Logger);

            Harmony harmony = new Harmony(PluginGUID);
            harmony.CreateClassProcessor(typeof(DisableKeyItemSlotObject)).Patch();
        }

        [HarmonyPatch]
        public class DisableKeyItemSlotObject
        {
            [HarmonyPatch(typeof(RoR2.UI.KeyItemIcon), "ShouldDisplayKeyItemSlot")]
            [HarmonyILManipulator]
            public static void DisableGameObject(ILContext il)
            {
                var c = new ILCursor(il);
                
                /* // return Run.instance.availableKeyItemsDropList.Count > 0;
                   IL_0027: call class RoR2.Run RoR2.Run::get_instance()
                   IL_002c: ldfld class [netstandard]System.Collections.Generic.List`1<valuetype RoR2.PickupIndex> RoR2.Run::availableKeyItemsDropList
                   IL_0031: callvirt instance int32 class [netstandard]System.Collections.Generic.List`1<valuetype RoR2.PickupIndex>::get_Count()
                   IL_0036: ldc.i4.0
                   IL_0037: cgt
                   IL_0039: ret
                 */

                if (c.TryGotoNext(MoveType.Before,
                        x => x.MatchCallOrCallvirt<RoR2.Run>("get_instance"),
                        x => x.MatchLdfld<RoR2.Run>("availableKeyItemsDropList"),
                        x => x.MatchCallOrCallvirt(out _),
                        x => x.MatchLdcI4(out _),
                        x => x.MatchCgt()))
                {
                    c.RemoveRange(6);
                }
                else
                {
                    Log.Error("couldnt ilpatch");
                } 
            }
        }
    }
}
