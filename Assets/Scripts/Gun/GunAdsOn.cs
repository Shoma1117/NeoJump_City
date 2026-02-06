using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunAdsOn : MonoBehaviour , IAdsState
{
    [Header("ADSした際の座標"), SerializeField]
    private Transform adsPosition;

    [Header("ADSした際の視野角"), SerializeField]
    private float adsFov;

    [SerializeField]
    PlayerCameraController cameraController;

    [SerializeField]
    private float adsTimeRequired;

    [SerializeField]
    private GunAds gunAds;

    private Image crossHair;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    public void AdsUpdate()
    {
        //視点移動
        cam.transform.rotation = cameraController.viewPoint.rotation;

        //カメラの座標を銃の前に移動
        cam.transform.position = adsPosition.position;
        cam.fieldOfView = adsFov;

        //クロスヘアを消す
        crossHair.enabled = false; 

        gunAds.ChangeState(gunAds.nowAds);
    }

    public void SetCrossHair(Image crossHair)
    {
        this.crossHair = crossHair;
    }
}
