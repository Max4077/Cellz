using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;

public class InfoObject : MonoBehaviour
{
    public GameManager gameManager;

    private void Awake()
    {
        gameManager = GameObject.Find("Canvas").GetComponent<GameManager>();
    }

    private void OnMouseDown()
    {
        if (gameManager.infoMode) gameManager.DisplayInfoText(gameObject.name);
    }
}
