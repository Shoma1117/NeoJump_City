using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class GunRelord : MonoBehaviour
{
    [SerializeField]
    private GunStates gunStates;

    [SerializeField]
    private Transform gunPosition;

    [Header("リロードにかかる時間"), SerializeField]
    private float reroadTime;

    //リロードのモーション
    Sequence reroadMotion;

    //モーション数
    private const int motionNum = 3;

    //銃を曲げる角度
    private const float gunAngle = 90;
    //銃を移動させる距離
    private const float gunDistance = 10;

    private void Start()
    {
        //Sequence生成
        reroadMotion = DOTween.Sequence();

        //リロードモーション登録
        reroadMotion.Append(gunPosition.transform.DOLocalRotate(Vector3.forward * gunAngle, reroadTime / motionNum, RotateMode.LocalAxisAdd))
                .Join(gunPosition.transform.DOLocalMoveZ(-0.5f, reroadTime / motionNum))
                .AppendInterval(reroadTime / motionNum)
                .Append(gunPosition.transform.DOLocalRotate(Vector3.forward * -gunAngle, reroadTime / motionNum, RotateMode.LocalAxisAdd))
                .Join(gunPosition.transform.DOLocalMoveZ(0.5f, reroadTime / motionNum))
                .OnComplete(()=>
                {
                    gunStates.Quantity = gunStates.MagagineSize;
                })
                .SetAutoKill(false)
                .SetLink(gameObject); ;
    }

    private void OnReload(InputAction.CallbackContext context)
    {
        reroadMotion.Restart();
    }
}
