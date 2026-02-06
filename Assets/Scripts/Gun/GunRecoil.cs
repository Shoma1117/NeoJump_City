using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class GunRecoil : MonoBehaviour
{
    [SerializeField]
    private GameObject gunObject;

    [Header("e‚Ì—h‚ê‚Ì‹­‚³"), SerializeField]
    private int gunVibrato = 10;

    [Header("FOV‚Ì—h‚ê‚Ì‹­‚³"), SerializeField]
    private float fovVibrato = 1f;

    [Header("ƒJƒƒ‰‚ª‚Ç‚±‚Ü‚Å‰ñ“]‚·‚é‚©"), SerializeField]
    private float maxCamRecoilAngle = 5.0f;

    private Transform gunDefultposition;

    private Vector3 camDefultAngle;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;

        //ƒfƒtƒHƒ‹ƒg‚ÌÝ’è‚ð•Û‘¶‚µ‚Ä‚¨‚­
        gunDefultposition = gunObject.transform;
        camDefultAngle = cam.transform.eulerAngles;
    }

    public void Recoil()
    {
        //e‚ðU“®‚³‚¹‚é
        gunObject.transform.DOKill();
        gunObject.transform.DOShakePosition(1f, 0.01f, gunVibrato, 1, false, true).Play();
        gunObject.transform.position = gunDefultposition.position;

        //ƒJƒƒ‰‚ÌFOV‚ð—h‚ç‚·
        float sin = Mathf.Sin(6.28f * Mathf.PI * 1f * Time.time) * fovVibrato;
        cam.fieldOfView += sin;

        //ƒJƒƒ‰‚Ì‰ñ“]‚ð—h‚ç‚·
        cam.transform.DOKill();
        float angle = (float)Random.Range(-maxCamRecoilAngle, maxCamRecoilAngle);
        //cam.transform.DORotate(new Vector3(0, 0, angle), 4, RotateMode.Fast).Play().OnComplete(() =>
        //{
        //    cam.transform.eulerAngles = camDefultAngle;
        //});
        cam.transform.eulerAngles = new Vector3(0, 0, angle);
    }
}
