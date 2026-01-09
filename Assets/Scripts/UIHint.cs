using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIHint : MonoBehaviour
{
    public void QuitGame()
    {
        Application.Quit();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
