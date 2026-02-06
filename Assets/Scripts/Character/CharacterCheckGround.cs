using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCheckGround : MonoBehaviour
{
    [SerializeField]
    float groundCheckRadius = 0.4f;
    [SerializeField]
    float groundCheckOffsetY = 0.45f;
    [SerializeField]
    float groundCheckDistance = 0.2f;
    [SerializeField]
    LayerMask groundLayers = 3;

    RaycastHit hit;

    public bool CheckGroundStatus()
    {
        return Physics.SphereCast(transform.position + groundCheckOffsetY * Vector3.up,
                                  groundCheckRadius,
                                  Vector3.down,
                                  out hit,
                                  groundCheckDistance,
                                  groundLayers,
                                  QueryTriggerInteraction.Ignore);
    }
}
