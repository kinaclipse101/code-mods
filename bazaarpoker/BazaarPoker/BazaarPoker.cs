using BazaarPoker.Components;
using BazaarPoker.Content.EntityStates;
using BazaarPoker.Content.EntityStates.Player;
using BepInEx;
using BepInEx.Bootstrap;
using EntityStates;
using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace BazaarPoker
{
    [BepInDependency("iDeathHD.UnityHotReload", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class BazaarPoker : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "BazaarPoker";
        private const string PluginVersion = "1.0.0";

        private static bool UHRInstalled => Chainloader.PluginInfos.ContainsKey("iDeathHD.UnityHotReload");

        private static GameObject newtBodyPrefab;
        
        public void Awake()
        {
            Log.Init(Logger);

            //idk how to just add it and move on <//3 .,,. 
            ContentAddition.AddEntityState(typeof(DealerLobby), out bool wasAdded2);
            ContentAddition.AddEntityState(typeof(PlayerLobby), out bool wasAdded3);
            
            Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_Base_Shopkeeper.ShopkeeperBody_prefab).Completed += handle =>
            {
                newtBodyPrefab = handle.Result;
                
                PurchaseInteraction interaction = newtBodyPrefab.AddComponent<PurchaseInteraction>();
                interaction.contextToken = "lets go gambling .,.";
                interaction.NetworkdisplayNameToken = "lets go gabling (ping) .,.";
                
                NewtInteract newtInteract = newtBodyPrefab.AddComponent<NewtInteract>();
                newtInteract.purchaseInteraction = interaction;
                
                EntityStateMachine dealerEsm = newtBodyPrefab.AddComponent<EntityStateMachine>();
                dealerEsm.customName = "Dealer";
                dealerEsm.initialStateType = new SerializableEntityStateType(typeof(DealerLobby));
                dealerEsm.mainStateType = new SerializableEntityStateType(typeof(DealerLobby));

                newtBodyPrefab.AddComponent<DealerStorage>();
            };
        }
        
        private void Update()
        {
#if DEBUG
            if (Input.GetKeyUp(KeyCode.F7))
            {
                if (UHRInstalled)
                {
                    Log.Debug(nameof(BazaarPoker) + ".dll");
                    UHRSupport.hotReload(typeof(BazaarPoker).Assembly, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, nameof(BazaarPoker) + ".dll"));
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
