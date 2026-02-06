using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class GunShot : MonoBehaviour
{
    [SerializeField]
    private GunStates gunStates;

    [SerializeField]
    private GunAds gunAds;

    [SerializeField]
    private LineRenderer line;

    [SerializeField]
    private GameObject Bullet;

    [SerializeField]
    private Transform BulletSpownPos;

    [SerializeField]
    private Transform muzzleFlashSpawnPos;

    [SerializeField]
    private GunRecoil gunRecoil;

    [SerializeField]
    private ParticleSystem muzzleFlashParticle;

    [SerializeField]
    private AudioSource audioSource;

    [Header("銃声"), SerializeField]
    private AudioClip shotSound;

    private Camera cam;

    //発射できるかどうか
    private bool isDelayTime = false;
    private bool pressed = false;

    //画面中央座標
    private Vector2 screenCenter = new Vector2(0.5f, 0.5f);

    public void Start()
    {
        cam = Camera.main;
    }

    public void Update()
    {
        if(pressed && !isDelayTime && (gunStates.Quantity > 0))
        {
            Shot();
        }
    }

    public void OnShot(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            pressed = true;
        }
        else if(ctx.canceled)
        {
            pressed = false;
        }
    }

    private void Shot()
    {
        //ディレイを入れる
        StartCoroutine(nameof(FireDelay));

        //マズルフラッシュエフェクト再生
        muzzleFlashParticle.Play();

        //弾を生成
        MakeBullet();

        //残段数減少
        --gunStates.Quantity;

        //銃声を鳴らす
        audioSource.PlayOneShot(shotSound);

        //反動をつける
        gunRecoil.Recoil();
    }

    IEnumerator FireDelay()
    {
        isDelayTime = true;
        yield return new WaitForSeconds(gunStates.DelayTime);
        isDelayTime = false;
    }

    private void MakeBullet()
    {
        //adsしているならまっすぐ飛ばす
        if (gunAds.adsState == gunAds.nowAds)
        {
            GameObject bulletObje = Instantiate(Bullet, BulletSpownPos);
            Bullet bullet = bulletObje.GetComponent<Bullet>();
            bullet.SetVectorDirection(Camera.main.ViewportPointToRay(screenCenter).direction);
        }

        //してないなら拡散率を設定
        else
        {
            float diffusionRateX = Random.RandomRange(-(gunStates.DiffusionRate / 2), gunStates.DiffusionRate / 2);
            float diffusionRateY = Random.RandomRange(-(gunStates.DiffusionRate / 2), gunStates.DiffusionRate / 2);

            Vector3 direction = new Vector3(Camera.main.ViewportPointToRay(screenCenter).direction.x + diffusionRateX,
                                               Camera.main.ViewportPointToRay(screenCenter).direction.y + diffusionRateY,
                                               Camera.main.ViewportPointToRay(screenCenter).direction.z);

            GameObject bulletObje = Instantiate(Bullet, BulletSpownPos);
            Bullet bullet = bulletObje.GetComponent<Bullet>();
            bullet.SetVectorDirection(direction);
        }
    }
}
