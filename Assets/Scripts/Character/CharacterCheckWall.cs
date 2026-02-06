using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCheckWall : MonoBehaviour
{
    private RaycastHit hit;

    [Header("ï«Ç©ÇÁÇ«ÇÃÇ≠ÇÁÇ¢ÇÃãóó£Ç»ÇÁëñÇÍÇÈÇ©"), SerializeField]
    private float distansToWall;

    [Header("ï«ÉåÉCÉÑÅ["), SerializeField]
    private LayerMask wallLayer = 0;

    [HideInInspector]
    public Vector3 wallNormal;

    public bool CheckLeftWall()
    {
        if(Physics.Raycast(transform.position, -transform.right, out hit, distansToWall, wallLayer))
        {
            wallNormal = hit.normal;
            return true;
        }
        return false;
    }

    public bool CheckRightWall()
    {
        if (Physics.Raycast(transform.position, transform.right, out hit, distansToWall, wallLayer))
        {
            wallNormal = hit.normal;
            return true;
        }
        return false;
    }
}
