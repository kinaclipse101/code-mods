using System.Collections.Generic;
using System.Linq;
using RoR2;
using RoR2.Projectile;
using UnityEngine;
using UnityEngine.Networking;

namespace EvilDropItem;

public class ThrowItemProjectileImpact : MonoBehaviour, IProjectileImpactBehavior
{
    private bool checkedFirstUpdate;
    private CharacterMaster ownerMaster;
    private ProjectileDamage projectileDamage;
    private ProjectileController projectileController;
    private List<int> itemIndexes = [];

    public void FixedUpdate()
    {
        if (checkedFirstUpdate) return;
        checkedFirstUpdate = true;
        if(!NetworkServer.active) return;
            
        projectileDamage = gameObject.GetComponent<ProjectileDamage>();
        projectileController = gameObject.GetComponent<ProjectileController>();
        ownerMaster = gameObject.GetComponent<ProjectileController>()?.owner?.GetComponent<CharacterBody>()?.master;

        var masterStorage = ownerMaster?.GetComponent<ItemThrowStorageNetworked>();
        
        Log.Debug("trying to set master storage, ., ");
        
        if (masterStorage)
        {
            foreach (var index in masterStorage.itemIndexes.ToArray())
            {
                itemIndexes.Add(index);
                masterStorage.itemIndexes.Remove(index);
            }
        }
    }

    public void OnEnable()
    {
        checkedFirstUpdate = false;
    }

    public void OnProjectileImpact(ProjectileImpactInfo impactInfo)
    {
        if(!NetworkServer.active) return;
        if(itemIndexes.Count == 0) return;
        
        Log.Debug("impact ,., spawning new ,.., ., " + itemIndexes.Count);

        float angle = 360f / itemIndexes.Count;
        Vector3 vector = Quaternion.AngleAxis(Random.Range(0, 360), Vector3.up) * (Vector3.up * 20f + Vector3.forward * 5f);
        Quaternion quaternion = Quaternion.AngleAxis(angle, Vector3.up);

        if (itemIndexes.Count == 1)
        {
            vector = Quaternion.AngleAxis(0, Vector3.up) * (Vector3.up * 20f);
            quaternion = Quaternion.AngleAxis(0, Vector3.up);
        }

        float itemWeight = 0f;
        foreach (var index in itemIndexes)
        {
            ItemDef itemDef = ItemCatalog.GetItemDef((ItemIndex)index);
            itemWeight += itemDef.tier switch
            {
                ItemTier.Tier1 => 2f,
                ItemTier.VoidTier1 => 2f,
                ItemTier.Tier2 => 5f,
                ItemTier.VoidTier2 => 5f,
                ItemTier.Tier3 => 7f,
                ItemTier.VoidTier3 => 7f,
                ItemTier.Boss => 10f,
                ItemTier.VoidBoss => 10f,
                ItemTier.Cursed => 10f,
                ItemTier.FoodTier => 10f,
                ItemTier.Lunar => 3f,
                ItemTier.NoTier => 0f,
                ItemTier.Page => 5f,
                ItemTier.Hex => 0f,
                _ => 5f
            };
            
            CreatePickupDropletCopied(new GenericPickupController.CreatePickupInfo
            {
                pickup = new UniquePickup
                {
                    pickupIndex = PickupCatalog.FindPickupIndex((ItemIndex)index),
                    decayValue = 0f,
                },
                artifactFlag = (GenericPickupController.PickupArtifactFlag)(-1225),
                duplicated = true,
                recycled = true
            }, impactInfo.estimatedPointOfImpact with {y = impactInfo.estimatedPointOfImpact.y + 1f}, vector);
            
            vector = quaternion * vector;
        }

        itemIndexes = [];
        
        //stolen from projectileimpactexplosion
        
        BlastAttack blast = new BlastAttack
        {
            //from willowisp 
            baseDamage = projectileDamage.damage * itemWeight/3f,
            baseForce = 40f + itemWeight * 100f,
            radius = 4f,
            teamIndex = TeamIndex.None,
            damageColorIndex = DamageColorIndex.Item,
            falloffModel = BlastAttack.FalloffModel.None,
            crit = projectileDamage.crit,
            attacker = (projectileController.owner ? projectileController.owner.gameObject : null),
            inflictor = base.gameObject,
            position = impactInfo.estimatedPointOfImpact,
            procChainMask = projectileController.procChainMask,
            procCoefficient = projectileController.procCoefficient,
            damageType = DamageType.Stun1s
        };

        blast.Fire();
        
        Destroy(gameObject);
    }

    public static void CreatePickupDropletCopied(GenericPickupController.CreatePickupInfo pickupInfo, Vector3 position, Vector3 velocity)
    {
        GameObject obj = Instantiate(PickupDropletController.pickupDropletPrefab, position, Quaternion.identity);
        PickupDropletController component = obj.GetComponent<PickupDropletController>();
        if ((bool)component)
        {
            component.createPickupInfo = pickupInfo;
            component.NetworkpickupState = pickupInfo.pickup;
        }
        Rigidbody component2 = obj.GetComponent<Rigidbody>();
        component2.velocity = velocity;
        component2.AddTorque(Random.Range(150f, 120f) * Random.onUnitSphere);
        NetworkServer.Spawn(obj);
    }
}