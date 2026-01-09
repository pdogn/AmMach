using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITutorial : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            InputController.ins.paused = false;
            Time.timeScale = 1;
            gameObject.SetActive(false);
        }
    }
}
