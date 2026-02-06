using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class PlayerCrouching : MonoBehaviour
{
    [SerializeField]
    private PlayerMove move;

    [SerializeField]
    private CharacterStatus status;

    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private CharacterCheckGround ground;

    [SerializeField]
    private PlayerSliding sliding;

    private float scaleSize = 2;

    private bool prevGround;

    private bool isCrouching;

    private void Start()
    {
        prevGround = ground.CheckGroundStatus();
        isCrouching = false;
    }

    public void OnCrouching(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            StartCrouching();
            isCrouching = true;
        }
        else if (ctx.canceled)
        {
            EndCrouching();
            isCrouching = false;
        }
    }

    public void Update()
    {
        if(!prevGround && ground.CheckGroundStatus() && isCrouching)
        {
            sliding.StartSliding();
        }

        //’n–Ê‚©‚ç—£‚ê‚½ê‡‚µ‚á‚ª‚Ý‚ð‚â‚ß‚é
        if(!ground.CheckGroundStatus())
        {
            //EndCrouching();
        }

        prevGround = ground.CheckGroundStatus();
    }

    private void StartCrouching()
    {
        //‚¿‚Á‚¿‚á‚­‚·‚é
        transform.DOScale(new Vector3(transform.localScale.x, transform.localScale.y / scaleSize, transform.localScale.z), 1f).Play();

        if (move.moveSpeed > status.WarkSpeed)
        {
            sliding.StartSliding();
        }
    }

    private void EndCrouching()
    {
        //‚à‚Æ‚É–ß‚·
        transform.DOScale(new Vector3(transform.localScale.x, 1, transform.localScale.z), 1f).Play();

        sliding.EndSriding();
    }
}
