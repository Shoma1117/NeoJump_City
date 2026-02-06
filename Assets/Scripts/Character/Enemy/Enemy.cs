using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEnemyState
{
    public void EnemyStart();
    public void EnemyUpdate();
    public void EnemyEnd();
}

public class Enemy : MonoBehaviour , IDamegable
{
    [SerializeField]
    private CharacterStatus status;

    private GameManager gameManager;

    public GameManager SetGameManager {  set { gameManager = value; } }

    [SerializeField]
    private Transform eyePos;

    [Header("この距離以内なら射撃状態に移行"), SerializeField]
    private float SensingDistance;

    [Header("倒した際に得るスコア"), SerializeField]
    private int haveScore;

    [SerializeField]
    private AudioSource audioSource;

    [Header("撃破音"), SerializeField]
    private AudioClip destoySound;

    [HideInInspector]
    public Transform player;

    public IEnemyState currentState;

    public EnemyMove moveState;
    public EnemyShot shotState;

    private void Start()
    {
        currentState = moveState;

        GetComponent<EnemyMove>().SetTragetPos = player;
        GetComponent<EnemyShot>().SetTargetPos = player;
    }

    private void Update()
    {
        if(status.hp <= 0)
        {
            ScoreManager.AddScore(haveScore);
            audioSource.PlayOneShot(destoySound);
            Destroy(this.gameObject, 0f);
        }

        if (CheckRayHit() && CheckDistance())
        {
            ChengeState(shotState);
        }
        else
        {
            ChengeState(moveState);
        }

        //更新
        currentState.EnemyUpdate();
    }

    public void GetDamege(int damege)
    {
        status.hp -= damege;
    }

    private bool CheckRayHit()
    {
        // 敵の位置からプレイヤーの位置までの方向ベクトルを計算
        Vector3 direction = player.position - eyePos.position;

        // プレイヤーとの間に障害物があるかどうかを判定
        RaycastHit hitInfo;
        if (Physics.Raycast(eyePos.position, direction, out hitInfo))
        {
            // プレイヤーに当たった場合、射線が通る
            if (hitInfo.transform == player)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    //プレイヤーとの距離が一定以内か判定
    private bool CheckDistance()
    {
        float distance = Vector3.Distance(player.position, eyePos.position);

        return distance <= SensingDistance ? true : false;
    }

    public void ChengeState(IEnemyState nextState)
    {
        currentState.EnemyEnd();
        currentState = nextState;
        currentState.EnemyStart();
    }
}


