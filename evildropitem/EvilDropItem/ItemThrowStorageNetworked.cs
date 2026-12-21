using System;
using System.Collections.Generic;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace EvilDropItem;

public class ItemThrowStorageNetworked : NetworkBehaviour
{
    public SyncListInt itemIndexes = [];
    
    public override void OnStartClient()
    {
        itemIndexes.Callback += SyncListIntChanged;
    }

    public void OnEnable()
    {
        GetComponent<CharacterMaster>().onBodyStart += body =>
        {
            SyncListIntChanged(SyncList<int>.Operation.OP_ADD, -1);
        };
    }

    private void SyncListIntChanged(SyncList<int>.Operation op, int itemindex)
    {
        var characterBody = GetComponent<CharacterMaster>().GetBody();
        
        if(characterBody.skillLocator.primary.skillDef != EvilDropItem.primaryThrowItemDefOverride && itemIndexes.Count > 0)
            characterBody.skillLocator.primary.SetSkillOverride(this, EvilDropItem.primaryThrowItemDefOverride, GenericSkill.SkillOverridePriority.Contextual);
        else if (itemIndexes.Count == 0)
        {
            characterBody.skillLocator.primary.UnsetSkillOverride(this, EvilDropItem.primaryThrowItemDefOverride, GenericSkill.SkillOverridePriority.Contextual);
            return;
        }
        
        characterBody.skillLocator.primary.maxStock = itemIndexes.Count;
        characterBody.skillLocator.primary.baseStock = itemIndexes.Count;
        characterBody.skillLocator.primary.stock = itemIndexes.Count;
        characterBody.skillLocator.primary.skillDef.baseMaxStock = itemIndexes.Count;
    }
}