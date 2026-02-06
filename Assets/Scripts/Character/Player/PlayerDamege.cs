using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDamege : MonoBehaviour , IDamegable
{
    [SerializeField]
    private CharacterStatus status;

    [SerializeField]
    private float heelStartTime = 3f;

    private float currentHeelTime;

    private int maxHp;

    private void Start()
    {
        currentHeelTime = heelStartTime;

        maxHp = status.hp;
    }

    public void GetDamege(int damege)
    {
        status.hp -= damege;

        currentHeelTime = heelStartTime;
    }

    public void Update()
    {
        if(status.hp == maxHp)     return;

        currentHeelTime -= Time.deltaTime;

        //ˆê’èŽžŠÔ—§‚Á‚Ä‚¢‚½‚ç‰ñ•œ‚·‚é
        if(currentHeelTime <= 0)
        {
            ++status.hp;

            currentHeelTime = 0;
        }
    }
}
