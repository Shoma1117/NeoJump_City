using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    [SerializeField]
    private CharacterCheckGround checkGround;

    [SerializeField]
    private CharacterCheckWall checkWall;

    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private PlayerMove move;

    [SerializeField]
    private float jumpPower;

    [SerializeField]
    private AudioSource audioSource;

    [Header("ジャンプ音"), SerializeField]
    private AudioClip jumpSound;

    [Header("2段ジャンプ音"), SerializeField]
    private AudioClip secondJumpSound;

    private Vector3 jumpForce;

    //2段ジャンプができるかどうか
    bool secondJump = true;

    public void OnJump(InputAction.CallbackContext ctx)
    {
        //ジャンプベクトル設定
        jumpForce = new Vector3(move.moveVector.x, jumpPower, move.moveVector.z);

        //地上ジャンプ
        if (ctx.performed && checkGround.CheckGroundStatus())
        {
            rb.AddForce(jumpForce, ForceMode.Impulse);

            //ジャンプ音を鳴らす
            audioSource.PlayOneShot(jumpSound);
        }
        //壁ジャンプ
        if(ctx.performed && checkWall.CheckLeftWall())
        {
            rb.AddForce(WallJumpVector(jumpPower, checkWall.CheckRightWall()), ForceMode.Impulse);

            //ジャンプ音を鳴らす
            audioSource.PlayOneShot(jumpSound);
        }
        else if(ctx.performed && checkWall.CheckRightWall())
        {
            rb.AddForce(WallJumpVector(jumpPower, checkWall.CheckRightWall()), ForceMode.Impulse);

            //ジャンプ音を鳴らす
            audioSource.PlayOneShot(jumpSound);
        }
        //空中ジャンプ
        else if(ctx.performed && !checkGround.CheckGroundStatus() && secondJump)
        {
            //重力を無視する
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);

            rb.AddForce(jumpForce, ForceMode.Impulse);
            secondJump = false;

            //ジャンプ音を鳴らす
            audioSource.PlayOneShot(secondJumpSound);
        }

        
    }

    public void Update()
    {
        //地上にいるなら空中ジャンプフラグを立てる
        if(checkGround.CheckGroundStatus())
        {
            secondJump = true;
        }
        //壁でもOK
        if(checkWall.CheckLeftWall() || checkWall.CheckRightWall())
        {
            secondJump = true;
        }
    }

    private Vector3 WallJumpVector(float jumpPower, bool isRight)
    {
        if (isRight)
        {
            Vector3 jumpVector = (-transform.right * jumpPower) + (transform.up * jumpPower);
            return jumpVector;
        }
        else
        {
            Vector3 jumpVector = (transform.right * jumpPower + transform.up * jumpPower);
            return jumpVector;
        }
    }
}
