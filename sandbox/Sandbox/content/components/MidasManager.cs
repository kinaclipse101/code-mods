using RoR2;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sandbox.content;

public class MidasManager : MonoBehaviour
{
    public PurchaseInteraction PurchaseInteraction;
    public float debtHealthReduction => Utils.InverseHyperbolicScaling(100, 25f/4f, (debt/relativeCost) * 25);
    public uint prevMoney;
    public int debt;
    public float relativeCost;
}