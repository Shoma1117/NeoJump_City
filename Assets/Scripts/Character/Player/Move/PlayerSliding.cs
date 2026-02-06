using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSliding : MonoBehaviour
{
    [SerializeField]
    private PhysicMaterial physic;

    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private PlayerMove move;

    [Header("標準摩擦係数"), SerializeField]
    private float defulutDynamicFriction = 0.6f;

    [Header("摩擦係数"), SerializeField]
    private float dynamicFriction = 0.2f;

    [Header("次にスライディングができるまで"), SerializeField]
    private float coolTime = 1.5f;

    bool isCoolTime = false;

    public void StartSliding()
    {
        //クールタイム中はできない
        if (isCoolTime) return;

        //摩擦係数を下げ滑らせる
        physic.dynamicFriction = dynamicFriction;

        //移動速度に比例して力を加える
        rb.AddForce(rb.velocity.normalized, ForceMode.Impulse);

        //クールタイムスタート
        StartCoroutine(nameof(CoolTime));
    }

    public void EndSriding()
    {
        physic.dynamicFriction = defulutDynamicFriction;
    }

    IEnumerator CoolTime()
    {
        isCoolTime = true;
        yield return new WaitForSeconds(coolTime);
        isCoolTime = false;
    }
}
