using EntityStates;
using RoR2;

namespace EvilDropItem;

public class ThrowItemSkillState : AimThrowableBase
{
    public override void OnEnter()
    {
        maxDistance = 50f;
        rayRadius = 0f;
        arcVisualizerPrefab = EvilDropItem.arcVisualizerPrefab;
        projectilePrefab = EvilDropItem.projectilePrefab;
        endpointVisualizerPrefab = EvilDropItem.endpointVisualizerPrefab;
        endpointVisualizerRadiusScale = 4f;
        damageCoefficient = 1f;
            
        base.OnEnter();
    }
        
    public override void OnExit()
    {
        base.OnExit();
            
        skillLocator.primary.UnsetSkillOverride(characterBody.master.GetComponent<ItemThrowStorageNetworked>(), EvilDropItem.primaryThrowItemDefOverride, GenericSkill.SkillOverridePriority.Contextual);
    }
}