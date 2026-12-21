using BazaarPoker.Components;
using EntityStates;
using RoR2.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BazaarPoker.Content.EntityStates.Player;

public class PlayerLobby : BaseState
{
    public DealerStorage dealerStorage;

    public override void OnEnter()
    {
        base.OnEnter();
        Log.Debug("PlayerLobby entered");
    }

    public override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.O))
        {
            dealerStorage.RemovePlayer(characterBody);
        }
    }
}