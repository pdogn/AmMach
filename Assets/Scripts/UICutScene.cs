using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICutScene : MonoBehaviour
{
    int step = 0;

    [SerializeField] RectTransform nam;
    [SerializeField] RectTransform nu;

    private Vector2 targetPosNu;

    [SerializeField] GameObject textNam;
    [SerializeField] GameObject textNu;

    [SerializeField] List<GameObject> script;
    //[SerializeField] GameObject script2;
    //[SerializeField] GameObject script3;

    [SerializeField] UITutorial tutor;

    void Start()
    {
        step = 0;

        targetPosNu = nu.anchoredPosition + new Vector2(600f, 0);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateStep();

        Run();
    }
    void UpdateStep()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            step++;
        }
    }

    void Run()
    {
        switch (step)
        {
            case 0:
                textNu.SetActive(true);
                ShowText();
                break;
            case 1:
                textNu.SetActive(true);
                ShowText();
                break;
            case 2:
                nu.anchoredPosition = Vector2.Lerp(nu.anchoredPosition, targetPosNu, Time.deltaTime * 7f);

                nu.gameObject.SetActive(false);
                textNam.SetActive(true);
                textNu.SetActive(false);
                ShowText();
                break;
            case 3:
                textNam.SetActive(true);
                textNu.SetActive(false);
                ShowText();
                break;
            case 4:
                tutor.gameObject.SetActive(true);
                gameObject.SetActive(false);
                break;
        }
    }

    void ShowText()
    {
        for(int i=0; i<script.Count; i++)
        {
            script[i].gameObject.SetActive(step == i);
        }
    }
}
