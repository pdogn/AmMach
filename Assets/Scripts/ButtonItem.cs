using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonItem : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] int idx;


    public void OnPointerEnter(PointerEventData eventData)
    {
        UIMain.ins.SetCurrent(idx);
        UIMain.ins.canMouseClick = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIMain.ins.canMouseClick = false;
    }

}
