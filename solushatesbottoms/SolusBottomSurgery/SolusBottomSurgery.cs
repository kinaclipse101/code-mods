using BepInEx;
using BepInEx.Bootstrap;
using R2API;
using UnityEngine;

namespace SolusBottomSurgery
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class SolusBottomSurgery : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "SolusBottomSurgery";
        private const string PluginVersion = "1.0.0";
        
        public void Awake()
        {
            Log.Init(Logger);
            
            On.RoR2.SolusWing.SolusWingLaserGridController.Awake += SolusWingLaserGridControllerOnAwake;
        }

        private void SolusWingLaserGridControllerOnAwake(On.RoR2.SolusWing.SolusWingLaserGridController.orig_Awake orig, RoR2.SolusWing.SolusWingLaserGridController self)
        {
            int bottomIndex = -1;
            for (int i = 0; i < self.laserRoutines.Length; i++)
            {
                if (self.laserRoutines[i].clip.name != "VerticalClip_BottomUp") continue;
                bottomIndex = i;
                break;
            }

            if (bottomIndex == -1)
                Log.Error("failed to find bottom up clip on grid controller ,., ");
            else
                HG.ArrayUtils.ArrayRemoveAtAndResize(ref self.laserRoutines, bottomIndex);
            
            orig(self);
        }
    }
}
