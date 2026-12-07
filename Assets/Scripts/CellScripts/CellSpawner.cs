using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime;
using System.Runtime.Serialization;
using UnityEngine;

public class CellSpawner : MonoBehaviour
{
    public GameObject cancerInfoA;
    public GameObject cancerInfoB;
    public GameObject cancerInfoC;
    public GameObject healthyInfo;

    [Header("Other Stuff")]
    [SerializeField] RoundManager rm;
    /// <summary>
    /// the cell prefab to spawn
    /// </summary>
    private GameObject cell;
    [SerializeField] private CinemachineSmoothPath path;
    [SerializeField] private GameManager gameManager;

    public int currentRoundSpawnAmount;
    public float spawnDelay = 1;

    /// <summary>
    /// Check this to spawn only cancer cells for debugging
    /// </summary>
    public bool onlyCancerCells = false;

    private IEnumerator spawnCells;

    private void Awake()
    {

    }

    void Start()
    {
        //spawnCells = SpawnCells(spawnAmount, spawnDelay);
        //StartCoroutine(spawnCells);
    }

    public IEnumerator SpawnCells(float delay)
    {
        while (currentRoundSpawnAmount > 0)
        {
            SpawnRandomCell();
            yield return new WaitForSeconds(delay);
        }
    }
    public void SpawnRandomCell()
    {
        int random = Random.Range(0, 4);
        GameObject cell;

        switch (random)
        {
            case 0:
                cell = (GameObject)Instantiate(Resources.Load("Cells/CancerCellA"), transform.position, transform.rotation);
                cell.GetComponent<InfoObject>().infoTextObject = cancerInfoA;
                break;
            case 1:
                cell = (GameObject)Instantiate(Resources.Load("Cells/CancerCellB"), transform.position, transform.rotation);
                cell.GetComponent<InfoObject>().infoTextObject = cancerInfoB;
                break;
            case 2:
                cell = (GameObject)Instantiate(Resources.Load("Cells/CancerCellC"), transform.position, transform.rotation);
                cell.GetComponent<InfoObject>().infoTextObject = cancerInfoC;
                break;
            default:
                cell = (GameObject)Instantiate(Resources.Load("Cells/HealthyCell"), transform.position, transform.rotation);
                cell.GetComponent<InfoObject>().infoTextObject = healthyInfo;
                break;
        }
        CellBase cb = cell.GetComponent<CellBase>();
        cb.SetRoundManager(rm);
        cell.GetComponent<CinemachineDollyCart>().m_Path = path;
        cell.GetComponent<CellBase>().SetGameManager(gameManager);

        rm.EnemySpawn();
        currentRoundSpawnAmount--;
    }

    public void SetSpawnEnemyAmount(int amount)
    {
        currentRoundSpawnAmount = amount;
        StartCoroutine(SpawnCells(1f));
    }
}
