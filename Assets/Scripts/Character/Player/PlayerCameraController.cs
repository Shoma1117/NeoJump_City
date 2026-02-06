using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraController : MonoBehaviour
{
    [SerializeField]
    public Transform viewPoint;                //カメラの位置オブジェクト

    [SerializeField]
    private float mouseSensitivity = 1f;        //マウス感度

    [SerializeField]
    private Transform adsPosition;              //ADSした際のカメラの座標

    [SerializeField]
    private GunAds gunAds;                      //ADS情報

    private Vector2 mouseInput;                 //ユーザーのマウス入力を格納

    private float verticalMouseInput;           //y軸の回転を格納　回転を制限したいから

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        //回転関数
        PlayerRotate();
    }

    public void PlayerRotate()
    {
        //変数にユーザーのマウスの動きを格納
        mouseInput = new Vector2(Input.GetAxisRaw("Mouse X") * mouseSensitivity,
            Input.GetAxisRaw("Mouse Y") * mouseSensitivity);

        //横回転を反映
        transform.rotation = Quaternion.Euler
            (transform.eulerAngles.x,
            transform.eulerAngles.y + mouseInput.x,         //マウスのx軸の入力を足す
            transform.eulerAngles.z);

        //変数にy軸のマウス入力分の数値を足す
        verticalMouseInput += mouseInput.y;

        //変数の数値を丸める（上下の視点制御）
        verticalMouseInput = Mathf.Clamp(verticalMouseInput, -60f, 60f);

        //縦の視点回転を反映
        viewPoint.rotation = Quaternion.Euler
            (-verticalMouseInput,
            viewPoint.transform.rotation.eulerAngles.y,
            viewPoint.transform.rotation.eulerAngles.z);
    }

    private void LateUpdate()
    {
        gunAds.adsState.AdsUpdate();
    }
}
