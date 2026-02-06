using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShot : MonoBehaviour , IEnemyState
{
    private Transform targetPos;

    public Transform SetTargetPos { set { targetPos = value; } }

    [SerializeField]
    private float delayTime;

    [SerializeField]
    private GameObject Bullet;

    [SerializeField]
    private Transform bulletSpawnPos;

    [SerializeField]
    private Animator anim;

    [SerializeField]
    private AudioSource audioSource;

    [Header("èeê∫"), SerializeField]
    private AudioClip shotSound;

    //î≠éÀÇ≈Ç´ÇÈÇ©Ç«Ç§Ç©
    private bool isDelayTime = false;

    public void EnemyStart()
    {
        anim.SetBool("ShotCon", true);
    }

    public void EnemyUpdate()
    {
        if (!isDelayTime)
        {
            StartCoroutine(nameof(FireDelay));

            MakeBullet();

            //èeê∫Çñ¬ÇÁÇ∑
            audioSource.PlayOneShot(shotSound);
        }
        transform.LookAt(targetPos);
        transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
    }

    public void EnemyEnd()
    {
        anim.SetBool("ShotCon", false);
    }

    private IEnumerator FireDelay()
    {
        isDelayTime = true;
        yield return new WaitForSeconds(delayTime);
        isDelayTime = false;
    }

    private void MakeBullet()
    {
        //ñ⁄ïWÇ‹Ç≈ÇÃÉxÉNÉgÉãÇåvéZ
        Vector3 direction = targetPos.position - transform.position;
        direction = new Vector3(direction.x, direction.y - 1, direction.z);

        GameObject bulletObje = Instantiate(Bullet, bulletSpawnPos);
        Bullet bullet = bulletObje.GetComponent<Bullet>();
        bullet.SetVectorDirection(direction.normalized);
    }
}
