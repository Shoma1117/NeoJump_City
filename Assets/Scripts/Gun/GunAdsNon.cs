using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunAdsNon : MonoBehaviour , IAdsState
{
    [SerializeField]
    PlayerCameraController cameraController;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    public void AdsUpdate()
    {
        //”ñAds‚ÌƒJƒƒ‰‘€ì
        cam.transform.position = cameraController.viewPoint.position;
        cam.transform.rotation = cameraController.viewPoint.rotation;
    }
}
