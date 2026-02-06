using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject player;
    private CharacterStatus playerHp;

    [SerializeField]
    private Transform playerPos;

    [SerializeField]
    private GameObject enemy;

    [SerializeField]
    private List<Transform> enemyPosList;

    [SerializeField]
    private DrawQuantity drawQuantity;

    [SerializeField]
    private Image crossHair;

    [SerializeField]
    private DrawHpGauge hpGauge;

    public float timeLimit = 300.0f;

    //“G‚ª—N‚¯‚é‚©‚Ç‚¤‚©
    private bool canSpawnEnemy = true;

    //“G‚ª—N‚­‚Ü‚Å‚ÌŠÔ
    private float enemySpawnCoolTime = 10f;

    private void Awake()
    {
        player = Instantiate(player, playerPos);
        playerHp = player.GetComponent<CharacterStatus>();

        drawQuantity.SetGunStates = player.GetComponentInChildren<GunStates>();

        player.GetComponentInChildren<GunAdsOn>().SetCrossHair(crossHair);
        player.GetComponentInChildren<GunAdsEnd>().SetCrossHair(crossHair);

        hpGauge.SetStatus(player.GetComponent<CharacterStatus>());
    }

    private void Update()
    {
        //ŠÔ‚ğŒ¸­‚³‚¹‚é
        timeLimit -= Time.deltaTime;

        if(canSpawnEnemy)
        {
            canSpawnEnemy = false;

            SpawnEnemy();

            StartCoroutine(nameof(EnemySpawnTime));
        }
        if(timeLimit < 0)
        {
            MySceneManager.Instance.ChangeScene("Result");
        }

        if(playerHp.hp < 0)
        {
            MySceneManager.Instance.ChangeScene("Result");
        }
    }

    private IEnumerator EnemySpawnTime()
    {
        yield return new WaitForSeconds(enemySpawnCoolTime);
        canSpawnEnemy = true;
    }

    private void SpawnEnemy()
    {
        int enemySpawnPos = Random.RandomRange(0, enemyPosList.Count);
        GameObject enemyInstance = Instantiate(enemy, enemyPosList[enemySpawnPos]);

        enemyInstance.GetComponent<Enemy>().player = player.transform;
        enemyInstance.GetComponent<Enemy>().SetGameManager = this;
    }
}
