using BazaarPoker.Components;
using EntityStates;

namespace BazaarPoker.Content.EntityStates;

public class DealerBaseState : BaseState
{
    public DealerStorage dealerStorage;

    public override void OnEnter()
    {
        base.OnEnter();
        
        dealerStorage = gameObject.GetComponent<DealerStorage>();
    }
}