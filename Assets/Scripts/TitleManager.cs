using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TitleManager : MonoBehaviour
{
    private void Start()
    {
        ScoreManager.Init();
    }

    public void OnStart(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            MySceneManager.Instance.ChangeScene("GameMain");
        }
    }
}
