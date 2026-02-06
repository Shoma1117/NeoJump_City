using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DrawScore : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;

    private void Update()
    {
        text.text = ScoreManager.Score.ToString();
    }
}
