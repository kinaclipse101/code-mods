using BepInEx;
using BepInEx.Bootstrap;
using EntityStates;
using HG;
using R2API;
using R2API.Networking;
using RoR2;
using RoR2.Projectile;
using RoR2.Skills;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace EvilDropItem
{
    [BepInDependency("iDeathHD.UnityHotReload", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class EvilDropItem : BaseUnityPlugin
    {
        private const string PluginGUID = PluginAuthor + "." + PluginName;
        private const string PluginAuthor = "kina";
        private const string PluginName = "EvilDropItem";
        private const string PluginVersion = "1.0.1";

        private static bool UHRInstalled => Chainloader.PluginInfos.ContainsKey("iDeathHD.UnityHotReload");
        
        public static EvilDropItem instance;

        public static SkillDef primaryThrowItemDefOverride;
        public static GameObject projectilePrefab;
        public static GameObject arcVisualizerPrefab;
        public static GameObject endpointVisualizerPrefab;
        public static GameObject networkPrefab;
        public void Awake()
        {
            Log.Init(Logger);
            instance = this;
            
            Configs.LoadConfigs();

            Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_UI.ItemIcon_prefab).Completed +=
                handle =>
                {
                    handle.Result.AddComponent<ItemIconClicked>();
                };

            SetupProjectile();
            SetupSkillDef();
            
            ContentAddition.AddEntityState<ThrowItemSkillState>(out _);

            CheesePrevention.Hooks();
            NetworkingAPI.RegisterMessageType<RequestItemDrop>();
            
            Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Core.PlayerMaster_prefab).Completed += handle =>
            {
                handle.Result.EnsureComponent<ItemThrowStorageNetworked>();
            };        
        }
        
        private void SetupSkillDef()
        {
            primaryThrowItemDefOverride = ScriptableObject.CreateInstance<SkillDef>();
            primaryThrowItemDefOverride.icon = Addressables.LoadAssetAsync<Sprite>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Drones.texDroneSkillIcons_png_DroneSkillIcons_9_).WaitForCompletion();
            primaryThrowItemDefOverride.activationState = new SerializableEntityStateType(typeof(ThrowItemSkillState));
            primaryThrowItemDefOverride.activationStateMachineName = "Weapon";
            primaryThrowItemDefOverride.beginSkillCooldownOnSkillEnd = true;
            primaryThrowItemDefOverride.mustKeyPress = true;
            primaryThrowItemDefOverride.interruptPriority = InterruptPriority.Skill;
            primaryThrowItemDefOverride.triggeredByPressRelease = true;
            primaryThrowItemDefOverride.dontAllowPastMaxStocks = false;
            primaryThrowItemDefOverride.beginSkillCooldownOnSkillEnd = true;

            ((ScriptableObject)primaryThrowItemDefOverride).name = "ThrowItemSkill";
            primaryThrowItemDefOverride.skillNameToken = "Throw Item";
            primaryThrowItemDefOverride.skillDescriptionToken = "<style=cIsUtility>Throw your items</style> dealing <style=cIsDamage>more damage</style> based on the <style=cIsUtility>amount and quantity of items thrown</style>.";
            
            ContentAddition.AddSkillDef(primaryThrowItemDefOverride);
        }

        private void SetupProjectile()
        {
            projectilePrefab = PrefabAPI.CreateEmptyPrefab("throwItemProjectile");

            ProjectileController controller = projectilePrefab.AddComponent<ProjectileController>();
            controller.authorityHandlesCollisionEvents = true;
            controller.procCoefficient = 1f;
            controller.CanBeParried = true; //hehe ,..,
            controller.allowPrediction = false;
            
            GameObject ghostPrefab = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common.Tier1Orb_prefab)
                .WaitForCompletion()
                .InstantiateClone("throwOrb", true);
            ghostPrefab.AddComponent<ProjectileGhostController>();
            Destroy(ghostPrefab.GetComponent<Rigidbody>());
            controller.ghostPrefab = ghostPrefab;
            controller.ghostPrefabAddress = null;
            
            ProjectileDamage damage = projectilePrefab.AddComponent<ProjectileDamage>();
            damage.damageType = DamageType.Stun1s;
            damage.damageType.damageSource = DamageSource.Primary;
            
            ProjectileSimple simple = projectilePrefab.AddComponent<ProjectileSimple>();
            simple.lifetime = 999999f;
            simple.desiredForwardSpeed = 50f;

            projectilePrefab.AddComponent<ThrowItemProjectileImpact>();
            projectilePrefab.AddComponent<ProjectileNetworkTransform>();
            SphereCollider collier = projectilePrefab.AddComponent<SphereCollider>();
            collier.radius = 0.5f;
            
            Rigidbody rigidBody = projectilePrefab.AddComponent<Rigidbody>();
            rigidBody.useGravity = true;
            rigidBody.isKinematic = false;
            rigidBody.interpolation = RigidbodyInterpolation.Interpolate;
            rigidBody.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rigidBody.mass = 1f;
            rigidBody.drag = 0f;
            rigidBody.angularDrag = 0.05f;
            
            ContentAddition.AddProjectile(projectilePrefab);
            
            Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.BasicThrowableVisualizer_prefab).Completed +=
                handle =>
                {
                    arcVisualizerPrefab = handle.Result;
                };
            Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Huntress.HuntressArrowRainIndicator_prefab).Completed +=
                handle =>
                {
                    endpointVisualizerPrefab = handle.Result;
                };
        }

        private void Update()
        {
#if DEBUG
            if (Input.GetKeyUp(KeyCode.F7))
            {
                if (UHRInstalled)
                {
                    Log.Debug(nameof(EvilDropItem) + ".dll");
                    UHRSupport.hotReload(typeof(EvilDropItem).Assembly, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location)!, nameof(EvilDropItem) + ".dll"));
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
