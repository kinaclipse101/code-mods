namespace BazaarPoker.Content.EntityStates;

public class DealerPokerHandout : DealerBaseState
{
    public override void OnEnter()
    {
        base.OnEnter();
        Log.Debug("DealerPokerHandout entered");
        
        for (int i = 0; i < 5; i++)
        {
            dealerStorage.deckController.AddCardToPlayer(dealerStorage.deckController.DrawCard());
        }
        
        outer.SetState(new DealerPokerWait());
    }
}