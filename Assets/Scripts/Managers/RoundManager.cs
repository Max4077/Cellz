using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Runtime.Serialization;

public class RoundManager : MonoBehaviour
{
    [SerializeField] private CellSpawner cs;
    [SerializeField] private GameObject srButton;
    [SerializeField] private TMP_Text roundText;
    private int enemiesAlive = 0;
    private int enemiesLeftToSpawn;
    private int currentRound = 0;
    private bool roundStarted;
    private readonly string roundStartText = "Start Next Round";
    private string roundHappeningText = "Round in progress";

    public void StartRound()
    {
        if (roundStarted) return;
        TMP_Text srButtonText = srButton.GetComponentInChildren<TMP_Text>();
        srButtonText.text = roundHappeningText;
        currentRound++;
        roundText.text = $"Round #: {currentRound}";
        roundStarted = true;
        enemiesLeftToSpawn = FindEnemyAmount();
        cs.SetSpawnEnemyAmount(FindEnemyAmount());
        Debug.Log($"Round {currentRound} Started! Spawning {FindEnemyAmount()} enemies.");
    }

    public int FindEnemyAmount()
    {
        int amount = currentRound * 3;
        return amount;
    }

    public void RoundEnd()
    {
        TMP_Text srButtonText = srButton.GetComponentInChildren<TMP_Text>();
        srButtonText.text = roundStartText;
    }

    public void EnemySpawn()
    {
        enemiesAlive++;
        enemiesLeftToSpawn--;
        Debug.Log("Enemy Spawned");
    }

    public void EnemyDead()
    {
        enemiesAlive--;

        //check if enemies left in round, if not end round
        if (roundStarted && enemiesAlive <= 0 && enemiesLeftToSpawn <= 0)
        {
            roundStarted = false;
            RoundEnd();
        }
        Debug.Log("Enemy Dies");
    }
}