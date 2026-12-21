using System;
using BazaarPoker.Content.EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace BazaarPoker.Components;

public class NewtInteract : NetworkBehaviour
{
    public PurchaseInteraction purchaseInteraction;
    public EntityStateMachine dealerEsm;
    public GameObject fcObj;

    public void Start()
    {
        if (NetworkServer.active && Run.instance)
        {
            purchaseInteraction.SetAvailable(true);
        }

        purchaseInteraction.onDetailedPurchaseServer.AddListener(OnPurchase);

        GameObject trigger = new GameObject("PokerTrigger");
        trigger.transform.parent = gameObject.transform;
        trigger.transform.localPosition = Vector3.zero;
        trigger.AddComponent<BoxCollider>().isTrigger = true;
        trigger.AddComponent<EntityLocator>().entity = gameObject; 
        
        fcObj = new GameObject("ForcedCamera");
        fcObj.transform.parent = gameObject.transform;
        fcObj.transform.localPosition = Vector3.zero;
        fcObj.transform.position = new Vector3(fcObj.transform.position.x, fcObj.transform.position.y, fcObj.transform.position.z + 10);
        fcObj.transform.rotation = Quaternion.Euler(0, 180, 0);

        dealerEsm = EntityStateMachine.FindByCustomName(gameObject, "Dealer");
    }

    [Server]
    public void OnPurchase(CostTypeDef.PayCostContext payCostContext, CostTypeDef.PayCostResults payCostResults)
    {
        if (!NetworkServer.active)
        {
            Debug.LogWarning("[Server] function 'BeebleMemorialManager::OnPurchase(RoR2.Interactor)' called on client");
            return;
        }
        
        Chat.SendBroadcastChat(new Chat.SimpleChatMessage()
        {
            baseToken = "interacted with newt ,.., pull up ui ,.,,."
        });

        if (dealerEsm.state is not DealerLobby)
        {
            dealerEsm.SetState(new DealerLobby());
        }
        
        DealerStorage storage = gameObject.GetComponent<DealerStorage>();
        storage.forcedCameraBase = fcObj;
        storage.AddPlayer(payCostContext.activatorBody);
    }
}