using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DrawTime : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;

    [SerializeField]
    private GameManager gameManager;

    private void Update()
    {
        text.text = ((int)(gameManager.timeLimit / 60)).ToString("00") + ":" + ((int)gameManager.timeLimit % 60).ToString("00");
    }
}
