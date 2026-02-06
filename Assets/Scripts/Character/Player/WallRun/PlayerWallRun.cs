using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PlayerWallRun : MonoBehaviour
{
    private IWallRunState wallRunState;
    //状態一覧
    public PlayerWallRunStateStart wallRunStart;
    public PlayerWallRunStateNow wallRunNow;
    public PlayerWallRunStateEnd wallRunExit;

    private void Start()
    {
        wallRunState = wallRunStart;
    }

    private void FixedUpdate()
    {
        wallRunState.RunUpdate();
    }

    public void ChangeState(IWallRunState nextState)
    {
        wallRunState = nextState;
    }
}

//インターフェイス
public interface IWallRunState
{
    public void RunUpdate();
}