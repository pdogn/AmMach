using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UISetting : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            Time.timeScale = 1;
            gameObject.SetActive(false);
            UIManager.ins.main.gameObject.SetActive(true);
        }
    }
}
