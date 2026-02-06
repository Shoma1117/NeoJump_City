using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMove : MonoBehaviour, IEnemyState
{
    private Transform targetPos;

    public Transform SetTragetPos { set { targetPos = value; } }

    [SerializeField]
    private UnityEngine.AI.NavMeshAgent agent;

    [SerializeField]
    private AudioSource audioSource;

    [Header("足音"), SerializeField]
    private AudioClip[] footsteps;

    [Header("足音が鳴る間隔"), SerializeField]
    private float footstepsDelayTime;

    //足音を鳴らせるか
    private bool isDelayTime = false;

    //鳴らす足音のインデックス
    private int randomIndex;
    //前回鳴らした足音
    private int prevIndex = 99999;

    public void EnemyStart()
    {
        if(agent.isOnNavMesh)
        {
            agent.isStopped = false;
        }
    }

    public void EnemyUpdate()
    {
        if (agent.isOnNavMesh)
        {
            agent.destination = targetPos.position;
        }  

        PlayFootsteps();
    }

    public void EnemyEnd()
    {
        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }
    }

    private void PlayFootsteps()
    {
        if (isDelayTime) return;

        //地上で移動してたら足音を鳴らす
        while (true)
        {
            //ランダムな種類の足音を鳴らす
            randomIndex = Random.Range(0, footsteps.Length);

            //前回と違う足音なら鳴らす
            if (randomIndex != prevIndex)
            {
                break;
            }
        }

        audioSource.PlayOneShot(footsteps[randomIndex]);

        //今回鳴らした音を記憶しておく
        prevIndex = randomIndex;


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
