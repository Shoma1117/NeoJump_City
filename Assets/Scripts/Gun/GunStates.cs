using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunStates : MonoBehaviour
{
    [Header("発射ディレイ"), SerializeField]
    private float delayTime = 0.3f;

    public float DelayTime
    {
        get { return delayTime; }
    }

    [Header("マガジン最大数"), SerializeField]
    private int magagineSize = 32;

    public int MagagineSize
    {
        get { return magagineSize; }
    }

    [Header("ダメージ"), SerializeField]
    private int damege = 28;

    public int Damege
    {
        get { return damege; }
    }

    [Header("腰うちの拡散率"), SerializeField]
    private float diffusionRate = 10;

    public float DiffusionRate
    {
        get { return diffusionRate; }
    }

    //残段数
    private int quantity;

    public int Quantity
    {
        get { return quantity; }
        set { quantity = value; }
    }

    private void Start()
    {
        quantity = magagineSize;
    }
}
