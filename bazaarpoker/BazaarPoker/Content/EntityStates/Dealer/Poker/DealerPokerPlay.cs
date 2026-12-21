namespace BazaarPoker.Content.EntityStates;

public class DealerPokerPlay : DealerBaseState
{
    public override void OnEnter()
    {
        base.OnEnter();
        Log.Debug("DealerPokerPlay entered");
    }
}