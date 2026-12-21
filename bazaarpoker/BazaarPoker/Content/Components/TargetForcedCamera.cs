using System;
using System.Collections.ObjectModel;
using RoR2;

namespace BazaarPoker.Components;

public class TargetForcedCamera : ForcedCamera
{
    public CharacterBody targetBody;
    
    private void Update()
    {
        foreach (CameraRigController cameraRigController in CameraRigController.readOnlyInstancesList)
        {
            if (cameraRigController.targetBody != targetBody) return;
            if (!cameraRigController.hasOverride)
            {
                cameraRigController.SetOverrideCam(this, entryLerpDuration);
            }
        }
    }
}