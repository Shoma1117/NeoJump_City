using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class FadeText : MonoBehaviour
{
    [SerializeField]
    private CanvasGroup canvasGroup;

    [SerializeField]
    private Ease EaseType;

    [SerializeField]
    private float fadeInterval = 1.5f;

    void Start()
    {
        //“_–Å‚³‚¹‚é
        canvasGroup.DOFade(0.0f, fadeInterval).SetEase(this.EaseType).SetLoops(-1, LoopType.Yoyo).Play().SetLink(gameObject);
    }
}
