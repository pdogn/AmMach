using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIMain : MonoBehaviour
{
    public static UIMain ins;

    [SerializeField] public Image[] imageSelect;
    [SerializeField] public Text[] textSelect;

    public int selected = 0;

    public bool canMouseClick;

    private void Awake()
    {
        if (ins == null)
        {
            ins = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        selected = 0;
        UpdateUI();
    }

    public void UpdateUI()
    {
        for (int i = 0; i < imageSelect.Length; i++)
        {
            imageSelect[i].gameObject.SetActive(i == selected);
        }

        for (int i = 0; i < textSelect.Length; i++)
        {
            textSelect[i].color = i == selected ? new Color32(228, 197, 98, 225) : new Color32(255, 255, 255, 255);
        }
    }

    public void SetCurrent(int idx)
    {
        selected = idx;
        UpdateUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            selected += 1;

            if(selected > 3)
            {
                selected -= 4;
            }

            UpdateUI();
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            selected -= 1;

            if (selected < 0)
            {
                selected += 4;
            }

            UpdateUI();
        }
        else if (Input.GetKeyDown(KeyCode.Return) || (Input.GetMouseButtonDown(0) && canMouseClick))
        {
            switch (selected)
            {
                case 0:
                    SceneManager.LoadScene(1);
                    break;
                case 1:
                    UIManager.ins.lib.gameObject.SetActive(true);
                    gameObject.SetActive(false);
                    break;
                case 2:
                    UIManager.ins.setting.gameObject.SetActive(true);
                    gameObject.SetActive(false);
                    break;
                case 3:
                    UIManager.ins.hint.gameObject.SetActive(true);
                    break;
                default:
                    break;
            }
        }
    }
}
