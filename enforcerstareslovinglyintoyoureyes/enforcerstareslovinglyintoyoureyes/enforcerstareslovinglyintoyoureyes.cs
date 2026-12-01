using BepInEx;
using BepInEx.Bootstrap;
using R2API;
using RoR2;
using UnityEngine;

namespace enforcerstareslovinglyintoyoureyes
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class enforcerstareslovinglyintoyoureyes : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "enforcerstareslovinglyintoyoureyes";
        private const string PluginVersion = "1.0.1";
        
        private static AssetBundle oldIconBundle;
        
        public void Awake()
        {
            Log.Init(Logger);
            
            oldIconBundle = AssetBundle.LoadFromFile(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, "enforcerstareslovinglyintoyoureyes"));
            
            RoR2Application.onLoadFinished += OnLoadFinished;
        }

        private void OnLoadFinished()
        {
            if (DLC4Content.BodyPrefabs.Enforcer2Body != null && oldIconBundle != null)
            {
                DLC4Content.BodyPrefabs.Enforcer2Body.portraitIcon = oldIconBundle.LoadAsset<Texture>("texEnforcer2BodyIconOld");
            }
        }
    }
}
