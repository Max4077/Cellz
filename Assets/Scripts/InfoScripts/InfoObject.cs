using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;

public class InfoObject : MonoBehaviour
{
    [Header("Info Text Attributes")]
    public GameObject infoTextObject;
    public string hoverText;

    private void OnMouseOver()
    {
        if (GameManager.instance.infoMode)
        {
            GameManager.instance.hoveredObjectText.text = hoverText;
            GameManager.instance.hoveredObjectText.gameObject.SetActive(true);
        }
    }
    private void OnMouseExit()
    {
        GameManager.instance.hoveredObjectText.gameObject.SetActive(false);
    }
    protected virtual void OnMouseDown()
    {
        if (GameManager.instance.infoMode)
        {
            GameManager.instance.ToggleInfoMode();
            infoTextObject.SetActive(true);
        }
    }
}