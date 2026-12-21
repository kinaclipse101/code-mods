using System;
using UnityEngine;

namespace HudTest.content.component;

public class ItemIconTransformTargeter : MonoBehaviour
{
    public Vector3 targetLocalPos = Vector3.zero;

    public void Update()
    {
        if (targetLocalPos != Vector3.zero)
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetLocalPos, Time.deltaTime);
        }
    }
}