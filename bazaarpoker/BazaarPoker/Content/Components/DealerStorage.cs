using System;
using System.Collections.Generic;
using BazaarPoker.Content.EntityStates;
using BazaarPoker.Content.EntityStates.Player;
using RoR2;
using RoR2.UI;
using UnityEngine;
using UnityEngine.Networking;
using Object = System.Object;

namespace BazaarPoker.Components;

public class DealerStorage : NetworkBehaviour
{
    
    
    public List<CharacterBody> players = [];
    public List<TargetForcedCamera> forcedCameras = [];
    public GameObject forcedCameraBase;
    public EntityStateMachine dealerEsm;
    public GameObject dealerUIObject;
    public DealerUI dealerUI;
    public DeckController deckController;

    public void Awake()
    {
        forcedCameraBase = GameObject.Find("ForcedCameraBase");
        dealerEsm = EntityStateMachine.FindByCustomName(gameObject, "Dealer");
        
        //ui 
        dealerUIObject = new GameObject("DealerUI");
        
        dealerUI = dealerUIObject.AddComponent<DealerUI>();
        dealerUI.transform.SetParent(HUD.instancesList[0].mainContainer.transform);
        dealerUI.transform.localPosition = Vector3.zero;
        dealerUI.transform.localScale = Vector3.one;
        dealerUI.dealerStorage = this;
        
        deckController = dealerUIObject.AddComponent<DeckController>();
        deckController.dealerUI = dealerUI;
        dealerUIObject.SetActive(false);
    }

    public void AddPlayer(CharacterBody player)
    {
        players.Add(player);
        
        EntityStateMachine bodyEsm = EntityStateMachine.FindByCustomName(player.gameObject, "Body");
        bodyEsm.SetState(new PlayerLobby()
        {
            dealerStorage = this
        });

        TargetForcedCamera tfc = forcedCameraBase.AddComponent<TargetForcedCamera>();
        tfc.targetBody = player;
        forcedCameras.Add(tfc);

        if (LocalUserManager.GetFirstLocalUser().cachedBody == player)
        {
            dealerUIObject.SetActive(true);
            dealerUI.cardsUI.SetActive(true);
        }
    }

    public void RemovePlayer(CharacterBody player)
    {
        int playerIndex = players.IndexOf(player);

        if (LocalUserManager.GetFirstLocalUser().cachedBody == player)
        {
            dealerUIObject.SetActive(false);
            dealerUI.cardsUI.SetActive(false);
        }
        
        players.RemoveAt(playerIndex);
        
        TargetForcedCamera tfc = forcedCameras[playerIndex];
        Destroy(tfc);
        forcedCameras.RemoveAt(playerIndex);

        EntityStateMachine bodyEsm = EntityStateMachine.FindByCustomName(player.gameObject, "Body");
        bodyEsm.SetNextStateToMain();
    }

    public void OnDestroy()
    {
        foreach (CharacterBody body in players)
        {
            RemovePlayer(body);
        }
        
        Destroy(dealerUIObject);
        Destroy(dealerUI.cardsUI);
    }
}