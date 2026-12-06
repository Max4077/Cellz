using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerSpawner : MonoBehaviour
{
    [Header("Tower Prefabs")]
    public GameObject immunoTower;
    public GameObject chemoTower;
    public GameObject stemTower;

    [Header("Tower Models")]
    public GameObject immunoTowerModel;
    public GameObject chemoTowerModel;
    public GameObject stemTowerModel;

    [Header("MousePosition Object")]
    public Transform mousePosition;

    private void Update()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit, 100))
        {

            mousePosition.position = hit.point;
        }
    }

    public void EnterTowerPlacement(GameObject towerModel)
    {
        mousePosition.gameObject.SetActive(true);
        GameObject towerDisplay = Instantiate(towerModel, mousePosition.position, mousePosition.rotation, mousePosition);
        towerDisplay.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
    }
}
