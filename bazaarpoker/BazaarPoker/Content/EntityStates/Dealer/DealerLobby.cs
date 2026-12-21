using System.Collections.Generic;
using BazaarPoker.Components;
using EntityStates;
using HG.BlendableTypes;
using RoR2;
using UnityEngine;
using UnityEngine.Assertions.Must;

namespace BazaarPoker.Content.EntityStates;

public class DealerLobby : DealerBaseState
{
    public override void OnEnter()
    {
        base.OnEnter();
        Log.Debug("DealerLobby entered");
    }
}