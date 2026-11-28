using System;
using RoR2;
using RoR2.HudOverlay;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace DidYouSeeThat;

public class LookerController : NetworkBehaviour
{
    private OverlayController overlayController;
    private float secondsTimer;
    private float timeout = -1;
    
    public void OnEnable()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void Update()
    {
        if (!NetworkServer.active) return;

        if (!Mathf.Approximately(timeout, -1) && timeout < Time.unscaledTime)
        {
            timeout = -1;
            Time.timeScale = 1;

            RpcRemoveOverlay();
        }
    }

    public void FixedUpdate()
    {
        if (!Run.instance)
        {
            Destroy(gameObject);
            return;
        }
        
        if (!NetworkServer.active) return;
        
        secondsTimer += Time.fixedDeltaTime;
        if (secondsTimer < 1) return;
        secondsTimer = 0;

        if (Mathf.Approximately(timeout, -1) && Run.instance && Random.Range(0f, 100f) < DidYouSeeThat.instance.lookerChance.Value)
        {
            RpcActivateLooker();
        }
    }

    public void ActivateLooker()
    {
        timeout = Time.unscaledTime + DidYouSeeThat.instance.lookerBWTime.Value + 1;
        Log.Debug(timeout);
        overlayController = HudOverlayManager.AddOverlay(LocalUserManager.GetFirstLocalUser().cachedBodyObject, new OverlayCreationParams
        {
            prefab = DidYouSeeThat.instance.lookerOverlayPrefab,
            childLocatorEntry = "ScopeContainer"
        });
    }
    
    [ClientRpc]
    public void RpcActivateLooker()
    {
        ActivateLooker();
    }

    public void RemoveOverlay()
    {
        Time.timeScale = 1;
        HudOverlayManager.RemoveOverlay(overlayController);
    }
    
    [ClientRpc]
    public void RpcRemoveOverlay()
    {
        RemoveOverlay();
    }
}