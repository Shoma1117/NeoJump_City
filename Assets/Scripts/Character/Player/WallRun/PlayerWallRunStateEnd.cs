using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

//èIóπèàóù
public class PlayerWallRunStateEnd : MonoBehaviour, IWallRunState
{
    [SerializeField]
    private PlayerWallRun playerWallRun;

    [SerializeField]
    private Rigidbody rb;

    public void RunUpdate()
    {
        //äpìxÇ∆èdóÕÇÇ‡Ç∆Ç…ñﬂÇ∑
        float angle = 0 - transform.eulerAngles.z;
        transform.DOLocalRotateQuaternion(Quaternion.AngleAxis(angle, transform.forward) * transform.localRotation, 0.15f).Play().SetLink(gameObject);

        rb.useGravity = true;

        playerWallRun.ChangeState(playerWallRun.wallRunStart);
    }
}