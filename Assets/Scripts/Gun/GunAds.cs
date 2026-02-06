using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public interface IAdsState
{
    public void AdsUpdate();
}

public class GunAds : MonoBehaviour
{
    //adsの状態
    public IAdsState adsState;

    //adsの状態一覧
    public GunAdsNon nonAds;
    public GunAdsOn  onAds ;
    public GunAdsNow nowAds;
    public GunAdsEnd endAds;

    private void Start()
    {
        //デフォルトは非Adsにしておく
        adsState = nonAds;
    }

    public void OnAim(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            ChangeState(onAds);
        }
        if (ctx.canceled)
        {
            ChangeState(endAds);
        }
    }

    public void ChangeState(IAdsState nextAdsState)
    {
        adsState = nextAdsState;
    }

}
