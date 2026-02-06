using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public interface IMoveState
{
    public void Move();
}

public class PlayerMove : MonoBehaviour
{
    [SerializeField]
    private CharacterStatus status;

    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private CharacterCheckGround checkGround;

    [SerializeField]
    private AudioSource audioSource;

    [Header("足音"), SerializeField]
    private AudioClip[] footsteps;

    [Header("足音が鳴る間隔"), SerializeField]
    private float footstepsDelayTime;

    [Header("着地音"), SerializeField]
    private AudioClip landing;

    //入力受け取りに使用
    private Vector2 inputMove;

    //移動速度
    [HideInInspector]
    public float moveSpeed;

    //移動方向のベクトル
    [HideInInspector]
    public Vector3 moveVector;

    //足音を鳴らせるか
    private bool isDelayTime = false;

    //鳴らす足音のインデックス
    private int randomIndex;
    //前回鳴らした足音
    private int prevIndex = 99999;

    //前回地面についていたか
    private bool prevcheckGround;

    public void Start()
    {
        moveSpeed = status.DashSpeed;
    }

    private void Update()
    {
        PlayFootsteps();

        //このフレームで着地したなら着地音を鳴らす
        if(!prevcheckGround && checkGround.CheckGroundStatus())
        {
            audioSource.PlayOneShot(landing);
        }

        //着地の状態を記憶しておく
        prevcheckGround = checkGround.CheckGroundStatus();
    }

    private void FixedUpdate()
    {
        Move();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        inputMove = context.ReadValue<Vector2>();
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        //ダッシュ切り替え
        if (moveSpeed != status.DashSpeed && context.performed)
        {
            moveSpeed = status.DashSpeed;
        }
        else if (moveSpeed == status.DashSpeed && context.performed)
        {
            moveSpeed = status.DashSpeed;
        }
    }

    public void Move()
    {
        //移動をやめたらダッシュもやめる
        if (inputMove == Vector2.zero)
        {
            //moveSpeed = status.WarkSpeed;
        }
        //正面以外に移動している場合もやめる


        //移動ベクトルを計算
        moveVector = ((transform.forward * inputMove.y) + (transform.right * inputMove.x)).normalized;

        //フレーム当たりの移動量を計算
        Vector3 moveDelta = moveVector * Time.fixedDeltaTime;

        //移動速度を計算
        Vector3 moveVelocity = new Vector3(
            moveDelta.x * moveSpeed,
            0,
            moveDelta.z * moveSpeed);

        //空中にいるなら速度を大幅に落とす
        if(!checkGround.CheckGroundStatus())
        {
            moveVector /= 20;
        }

        //移動させる
        rb.position += moveVelocity;
    }

    private void PlayFootsteps()
    {
        if (isDelayTime) return;

        //地上で移動してたら足音を鳴らす
        if((inputMove != Vector2.zero) && checkGround.CheckGroundStatus())
        {
            while(true)
            {
                //ランダムな種類の足音を鳴らす
               randomIndex = Random.Range(0, footsteps.Length);

                //前回と違う足音なら鳴らす
                if(randomIndex != prevIndex)
                {
                    break;
                }
            }

            audioSource.PlayOneShot(footsteps[randomIndex]);

            //今回鳴らした音を記憶しておく
            prevIndex = randomIndex;
        }

        //ディレイを入れる
        StartCoroutine(nameof(FootstepsDelay));
    }

    IEnumerator FootstepsDelay()
    {
        isDelayTime = true;
        yield return new WaitForSeconds(footstepsDelayTime);
        isDelayTime = false;
    }
}

