using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }
    
    private UIManager uiManager;

    private int currentHealth;
    [SerializeField] private int maxHealth;

    public bool infoMode;
    public TextMeshProUGUI hoveredObjectText;

    public ImmunoTower currentSelectedImmunoTower;

    [SerializeField] private float SFXTimer = 1.5f;

    #region Debug
    public CellSpawner spawner;
    public GameObject chemoTower;
    public GameObject immunoTower;


    public void ToggleChemoTower()
    {
        chemoTower.SetActive(!chemoTower.activeSelf);
    }
    public void ToggleImmunoTower()
    {
        immunoTower.SetActive(!immunoTower.activeSelf);
    }
    #endregion Debug

    private void Awake()
    {
        instance = this;
        
        uiManager = GetComponent<UIManager>();
        currentHealth = maxHealth;

        infoMode = false;
    }

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        else if (currentHealth <= 0) GameOver();

        uiManager.UpdateHealthText(currentHealth);
    }

    public void GameOver()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    public void ToggleInfoMode()
    {
        infoMode = !infoMode;
    }

    public void SetImmunoTarget(string cellType)
    {
        if(currentSelectedImmunoTower != null) currentSelectedImmunoTower.ChangeTargetType(cellType);
        if (SFXTimer > 0)
        {
            SFXManager.PlaySFX(1);
            SFXTimer -= Time.deltaTime;
        }
        else
        {
            SFXTimer = 1.5f;
        }
    }
}
