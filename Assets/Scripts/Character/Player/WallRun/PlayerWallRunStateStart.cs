using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

//開始処理。壁の判定をとる
public class PlayerWallRunStateStart : MonoBehaviour, IWallRunState
{
    [SerializeField]
    private PlayerWallRun playerWallRun;

    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private CharacterCheckWall checkWall;

    [SerializeField]
    private CharacterCheckGround checkGround;

    public float angle = 10;

    [HideInInspector]
    public enum WhichWall
    {
        non,
        right,
        left
    }

    [HideInInspector]
    public WhichWall whichWall = WhichWall.non;

    public void RunUpdate()
    {
        //角度を傾け壁走り状態に移行
        if (checkWall.CheckLeftWall() && !checkGround.CheckGroundStatus())
        {
            //左壁
            whichWall = WhichWall.left;
            RunStart();
        }
        if (checkWall.CheckRightWall() && !checkGround.CheckGroundStatus())
        {
            //右壁
            whichWall = WhichWall.right;
            RunStart();
        }
    }

    private void RunStart()
    {
        if (whichWall == WhichWall.left)
        {
            transform.DOLocalRotateQuaternion(Quaternion.AngleAxis(-angle, transform.forward) * transform.localRotation, 0.15f).Play().SetLink(gameObject);
        }
        else if (whichWall == WhichWall.right)
        {
            transform.DOLocalRotateQuaternion(Quaternion.AngleAxis(angle, transform.forward) * transform.localRotation, 0.15f).Play().SetLink(gameObject);
        }

        rb.useGravity = false;

        //壁に張り付いたら下に落ちないようにする
        rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
        
        playerWallRun.ChangeState(playerWallRun.wallRunNow);
    }
}
