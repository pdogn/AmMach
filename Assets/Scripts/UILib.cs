using UnityEngine;
using UnityEngine.UI;

public class UILib : MonoBehaviour
{
    [SerializeField] private Image[] selectImage;
    [SerializeField] private Text[] selectText;
    [SerializeField] public GameObject[] panel;

    private int selected;

    private void OnEnable()
    {
        selected = 0;
        UpdateUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            selected += 1;

            if (selected > 3)
            {
                selected -= 4;
            }

            UpdateUI();
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            selected -= 1;

            if (selected < 0)
            {
                selected += 4;
            }

            UpdateUI();
        }
        else if (Input.GetKeyDown(KeyCode.B))
        {
            Time.timeScale = 1;
            InputController.ins.paused = false;
            transform.parent.gameObject.SetActive(false);
        }
        //else if (Input.GetKeyDown(KeyCode.Return) && selected == 3)
        //{
        //    settingPanel.gameObject.SetActive(true);
        //}
    }

    public void UpdateUI()
    {
        for (int i = 0; i < selectImage.Length; i++)
        {
            selectImage[i].enabled = i == selected;
        }

        for (int i = 0; i < selectText.Length; i++)
        {
            selectText[i].color = i == selected ? new Color32(55, 236, 76, 255) : new Color32(255, 255, 255, 255);
        }

        //if (selected != 3)
        //{
        for (int i = 0; i < panel.Length; i++)
        {
            panel[i].SetActive(i == selected);
        }
        //}
    }
}
