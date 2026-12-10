using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }
    
    private UIManager uiManager;

    private int currentHealth;
    [SerializeField] private int maxHealth;

    public bool infoMode;
    public TextMeshProUGUI hoveredObjectText;

    public ImmunoTower currentSelectedImmunoTower;

    public GameObject gameOverScreen;

    public int currentPoints;

    private void Awake()
    {
        instance = this;
        
        uiManager = GetComponent<UIManager>();
        currentHealth = maxHealth;

        infoMode = true;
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
        gameOverScreen.SetActive(true);
    }
    public void TryAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ToggleInfoMode()
    {
        infoMode = !infoMode;
    }

    public void SetImmunoTarget(string cellType)
    {
        if(currentSelectedImmunoTower != null) currentSelectedImmunoTower.ChangeTargetType(cellType);
    }
}
