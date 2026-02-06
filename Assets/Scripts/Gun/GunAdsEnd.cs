using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunAdsEnd : MonoBehaviour , IAdsState
{
    [SerializeField]
    PlayerCameraController cameraController;

    [SerializeField]
    private float adsTimeRequired;

    [SerializeField]
    private GunAds gunAds;

    private Image crossHair;

    private Camera cam;

    //標準のFOV
    private float defaultFov;

    private void Start()
    {
        cam = Camera.main;
        defaultFov = cam.fieldOfView;
    }

    public void AdsUpdate()
    {
        //視点移動
        cam.transform.rotation = cameraController.viewPoint.rotation;

        //Ads終了時のカメラ操作
        cam.transform.position = cameraController.viewPoint.position;
        cam.fieldOfView = defaultFov;

        //クロスヘアを表示する
        crossHair.enabled = true;

        gunAds.ChangeState(gunAds.nonAds);
    }

    public void SetCrossHair(Image crossHair)
    {
        this.crossHair = crossHair;
    }
}
