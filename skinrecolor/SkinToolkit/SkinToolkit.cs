using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using SkinToolkit.Achievements;
using SkinToolkit.RecoloredSkins;
using UnityEngine;

namespace SkinToolkit
{
    [BepInDependency("iDeathHD.UnityHotReload", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class SkinToolkit : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "SkinToolkit";
        private const string PluginVersion = "1.0.0";

        private static bool UHRInstalled => Chainloader.PluginInfos.ContainsKey("iDeathHD.UnityHotReload");

        public static SkinToolkit instance;
        public static ConfigEntry<bool> effectRecolorCommand;
        
        public void Awake()
        {
            Log.Init(Logger);
            instance = this;
            
            RecoloredSkinManager.Start();
            SkinVFXManager.Hook();
            Commands.Hook();
            AchievementTest.SetupJsonAchievements();
            //start loading vfx here rather than content addition so you can async 
            RoR2.Run.onRunStartGlobal += run =>
            {
                Commands.originalSkinIndex = -1;
            };
            
            effectRecolorCommand = Config.Bind("SkinToolkit", "enable testing vfx replacements command (may cause slightly longer startup", false, "");
            Utils.CheckboxConfig(effectRecolorCommand);
        }
        
        private void Update()
        {
#if DEBUG
            if (Input.GetKeyUp(KeyCode.F7))
            {
                if (UHRInstalled)
                {
                    Log.Debug(nameof(SkinToolkit) + ".dll");
                    UHRSupport.hotReload(typeof(SkinToolkit).Assembly, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, nameof(SkinToolkit) + ".dll"));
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
