using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DrawQuantity : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;

    private GunStates status;

    public GunStates SetGunStates { set { status = value; } }

    private void Update()
    {
        //Žc’e•\Ž¦
        text.text = status.Quantity.ToString();
    }
}
