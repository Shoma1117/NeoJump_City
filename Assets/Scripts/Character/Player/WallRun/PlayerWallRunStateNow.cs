using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//走る処理
public class PlayerWallRunStateNow : MonoBehaviour, IWallRunState
{
    [Header("壁走りの速度"), SerializeField]
    private float wallRunSpeed = 5;

    [SerializeField]
    private PlayerWallRun playerWallRun;

    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private CharacterCheckWall checkWall;

    [SerializeField]
    private CharacterCheckGround checkGround;

    [SerializeField]
    private AudioSource audioSource;

    [Header("壁を走った際の足音"), SerializeField]
    private AudioClip[] wallRunFootsteps;

    [Header("足音が鳴る間隔"), SerializeField]
    private float wallRunFootstepsDelayTime;

    //足音を鳴らせるか
    private bool isDelayTime = false;

    //鳴らす足音のインデックス
    private int randomIndex;
    //前回鳴らした足音
    private int prevIndex = 99999;

    public void RunUpdate()
    {
        //走らせる。壁から離れたら終了処理へ
        if (checkWall.CheckLeftWall())
        {
            rb.AddForce(new Vector3(-checkWall.wallNormal.z, 0, checkWall.wallNormal.x) * wallRunSpeed, ForceMode.Force);
        }
        else if (checkWall.CheckRightWall())
        {
            rb.AddForce(new Vector3(checkWall.wallNormal.z, 0, -checkWall.wallNormal.x) * wallRunSpeed, ForceMode.Force);
        }

        //足音を鳴らす
        PlayFootsteps();

        if (!(checkWall.CheckLeftWall() || checkWall.CheckRightWall()))
        {
            playerWallRun.ChangeState(playerWallRun.wallRunExit);
        }
    }

    private void PlayFootsteps()
    {
        if (isDelayTime) return;

        while (true)
        {
            //ランダムな種類の足音を鳴らす
            randomIndex = Random.Range(0, wallRunFootsteps.Length);

            //前回と違う足音なら鳴らす
            if (randomIndex != prevIndex)
            {
                break;
            }
        }

        audioSource.PlayOneShot(wallRunFootsteps[randomIndex]);

        //今回鳴らした音を記憶しておく
        prevIndex = randomIndex;

        //ディレイを入れる
        StartCoroutine(nameof(FootstepsDelay));
    }


    IEnumerator FootstepsDelay()
    {
        isDelayTime = true;
        yield return new WaitForSeconds(wallRunFootstepsDelayTime);
        isDelayTime = false;
    }
}
