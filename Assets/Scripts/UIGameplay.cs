using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIGameplay : MonoBehaviour
{
    public UIPause pausePanel;
    public UICutScene tutorialPanel;

    private void Start()
    {
        //if (!PlayerPrefs.HasKey("FirstTime"))
        //{
        //    Tutorial();
        //}
        Tutorial();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Pause();
        }
    }

    public void Pause()
    {
        InputController.ins.paused = true;
        Time.timeScale = 0;
        pausePanel.gameObject.SetActive(true);
    }

    public void Tutorial()
    {
        InputController.ins.paused = true;
        Time.timeScale = 0;
        tutorialPanel.gameObject.SetActive(true);
        PlayerPrefs.SetInt("FirstTime", 1);
    }
}
