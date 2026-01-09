using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIPOup : MonoBehaviour
{
    private void OnEnable()
    {
        InputController.ins.paused = true;
        Time.timeScale = 0;
    }

    public void Close()
    {
        InputController.ins.paused = false;
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
