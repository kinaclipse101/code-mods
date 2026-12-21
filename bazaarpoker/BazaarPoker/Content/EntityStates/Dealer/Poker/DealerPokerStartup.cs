using System;
using System.Collections.Generic;
using BazaarPoker.Components;
using EntityStates;
using HG.BlendableTypes;
using RoR2;
using UnityEngine;
using UnityEngine.Assertions.Must;
using Object = UnityEngine.Object;

namespace BazaarPoker.Content.EntityStates;

public class DealerPokerStartup : DealerBaseState
{
    private GameObject initialCardAnimLayer;
    private float startUpRadius;
    private float startUpAngle;
    private int cardCount = 52;
    private List<GameObject> initialCardsAnim => dealerStorage.deckController.initialCardsAnim;
    
    public override void OnEnter()
    {
        base.OnEnter();
        
        dealerStorage.dealerUI.lobbyLayer.SetActive(false);
        dealerStorage.dealerUI.handLayer.SetActive(true);
        dealerStorage.dealerUI.pokerLayer.SetActive(true);
        
        Log.Debug("DealerPokerStartup entered");
        
        startUpRadius = 900f;
        initialCardAnimLayer = new GameObject("CardAnimation");
        initialCardAnimLayer.transform.SetParent(dealerStorage.dealerUI.handLayer.transform);
        initialCardAnimLayer.transform.localPosition = Vector3.zero;
        initialCardAnimLayer.transform.localScale = Vector3.one;

        for (int i = 0; i < cardCount; i++)
        {
            initialCardsAnim.Add(Object.Instantiate(dealerStorage.deckController.cardPrefab, initialCardAnimLayer.transform));
        }
        
        foreach (GameObject cardDisplay in initialCardsAnim)
        {
            cardDisplay.transform.localPosition = new Vector3((float)(startUpRadius * Math.Cos(Math.PI * startUpAngle / 180.0)), (float)(startUpRadius * Math.Sin(Math.PI * startUpAngle / 180.0)), 0);
            startUpAngle += 360f/initialCardsAnim.Count + 0.1f;
        }
    }
    
    public override void Update()
    {
        base.Update();
        
        foreach (GameObject card in initialCardsAnim)
        {
            card.transform.localPosition = new Vector3((float)(startUpRadius * Math.Cos(Math.PI * startUpAngle / 180.0)), (float)(startUpRadius * Math.Sin(Math.PI * startUpAngle / 180.0)), 0);
            startUpAngle += 360f/initialCardsAnim.Count + 0.1f;
        }
            
        Log.Debug(startUpRadius);
        startUpRadius = Mathf.Lerp(startUpRadius, 0, Time.deltaTime * 3f);
        startUpRadius -= 0.1f;
        if (startUpRadius < 0)
        {
            startUpRadius = 0;
            outer.SetState(new DealerPokerHandout());
        }
    }
}