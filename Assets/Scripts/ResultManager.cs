using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ResultManager : MonoBehaviour
{
    public void OnStart(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            MySceneManager.Instance.ChangeScene("Title");
        }
    }
}
