using System;
using RoR2;
using ThreeEyedGames;
using UnityEngine;

namespace Sandbox.content.components;

public class MidasAnimator : MonoBehaviour
{
    public static readonly int SliceHeight = Shader.PropertyToID("_SliceHeight");
    private Material instanceMat;
    private Renderer[] renderers;
    private PickupDisplay[] pickupDisplays;
    private TinkerableObjectAttributes[] tinkerObjects;
    private Animator animator;
    
    private void OnEnable()
    {
        instanceMat = Instantiate(midasrework.baseGoldFlowMat);
        renderers = GetComponentsInChildren<Renderer>();
        pickupDisplays = GetComponentsInChildren<PickupDisplay>();
        tinkerObjects = GetComponentsInChildren<TinkerableObjectAttributes>();
        animator = GetComponent<Animator>();
        
        //disable things to make it as if it was purchased .,,.
        if(animator) animator.enabled = false;
        foreach (var tinkerObject in tinkerObjects)
        {
            tinkerObject.enabled = false;
        }
        foreach (var pickup in pickupDisplays) //stop spinning ,.,. no more jollyness .,,.
        {
            pickup.enabled = false;
        }
        
        //add new mat at the end of the array for each material array ,.,. 
        foreach (var renderer in renderers)
        {
            if (renderer.gameObject.GetComponent<Decal>()) return;
            
            //it wont let me use arrayutils becuase its evil i guess ,.,.
            var matArray = new Material[renderer.GetMaterialCount() + 1];
            var mats = renderer.GetMaterialArray();
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i].shader == midasrework.evilShader)
                    mats[i] = instanceMat;
                matArray[i] = mats[i];
            }
            matArray[^1] = instanceMat;
            
            renderer.SetMaterialArray(matArray);
        }

        
    }

    /*
    * [Header(Print Behavior)] [Toggle(PRINT_CUTOFF)] _PrintOn ("Enable Printing", Float) = 0
      _SliceHeight ("Slice Height", Range(-25, 25)) = 5
      _SliceBandHeight ("Print Band Height", Range(0, 200)) = 1
      _SliceAlphaDepth ("Print Alpha Depth", Range(0, 1)) = 0.1
      _SliceAlphaTex ("Print Alpha Texture", 2D) = "gray" {}
      _PrintBoost ("Print Color Boost", Range(0, 10)) = 1
      _PrintBias ("Print Alpha Bias", Range(0, 4)) = 0
      _PrintEmissionToAlbedoLerp ("Print Emission to Albedo Lerp", Range(0, 1)) = 0
    */

    private float duration => 1.6f;
    private float timer;
    private void FixedUpdate()
    {
        if (timer > duration) return;
        
        instanceMat.SetFloat(SliceHeight, (timer/duration) * 18f - 3.5f);
        timer += Time.fixedDeltaTime;
    }

    private void OnDestroy()
    {
        Destroy(instanceMat);
    }
}