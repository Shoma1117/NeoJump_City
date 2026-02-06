using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatus : MonoBehaviour
{
    [Header("•à‚«‘¬“x"), SerializeField]
    private float warkSpeed = 4.0f;

    public float WarkSpeed
    {
        get { return warkSpeed; }
    }

    [Header("‘–‚è‘¬“x"), SerializeField]
    private float dashSpeed = 7.0f;

    public float DashSpeed
    {
        get { return dashSpeed; }
    }


    [Header("‘Ì—Í")]
    public int hp = 100;
}
