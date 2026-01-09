using UnityEngine;
using UnityEngine.SceneManagement;

public class UIPause : MonoBehaviour
{
    [SerializeField] GameObject settingPanel;
    public void Continue()
    {
        InputController.ins.paused = false;
        //Time.timeScale = 1;
        settingPanel.gameObject.SetActive(false);
    }

    public void Close()
    {
        InputController.ins.paused = false;
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
