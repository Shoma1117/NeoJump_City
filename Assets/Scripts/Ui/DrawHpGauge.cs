using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DrawHpGauge : MonoBehaviour
{
    [SerializeField]
    private Slider hpBar;

    private CharacterStatus status;

    private void Start()
    {
        hpBar.value = status.hp;
    }

    private void Update()
    {
        hpBar.value = status.hp;
    }

    public void SetStatus(CharacterStatus status)
    {
        this.status = status;
    }
}
