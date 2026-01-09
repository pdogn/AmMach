using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UILuuTru : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            UIManager.ins.main.gameObject.SetActive(true);
            transform.gameObject.SetActive(false);
        }
    }
}
