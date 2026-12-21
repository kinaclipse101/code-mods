using System.Collections.Generic;
using System.Linq;
using BazaarPoker.Components;
using UnityEngine;

namespace BazaarPoker.Content.EntityStates;

public class DealerPokerSwap : DealerBaseState
{
    public override void OnEnter()
    {
        base.OnEnter();
        Log.Debug("DealerPokerSwap entered");

        Card[] cards = dealerStorage.deckController.hand.Where(card => card.cardUI.selected).ToArray();
        if (cards.Length > 0)
        {
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].cardUI.descarded = true;
                dealerStorage.deckController.hand.Remove(cards[i]);
                dealerStorage.deckController.AddCardToPlayer(dealerStorage.deckController.DrawCard());
            }
            
            dealerStorage.deckController.hasSwapped = true;
        }
        
        outer.SetState(new DealerPokerWait());
    }
}