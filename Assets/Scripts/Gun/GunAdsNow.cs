using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;


public class GunAdsNow : MonoBehaviour, IAdsState
{
    [Header("ADSÇµÇΩç€ÇÃç¿ïW"), SerializeField]
    private Transform adsPosition;

    [SerializeField]
    PlayerCameraController cameraController;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    public void AdsUpdate()
    {
        cam.transform.position = adsPosition.position;
        cam.transform.rotation = cameraController.viewPoint.rotation;
    }
}
