using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerSpawner : MonoBehaviour
{
    [Header("Tower Prefabs")]
    public GameObject immunoTower;
    public GameObject chemoTower;
    public GameObject stemTower;

    [Header("Info Objects")]
    public GameObject immunoInfoText;
    public GameObject chemoInfoText;
    public GameObject stemInfoText;

    [Header("MousePos Object")]
    public Transform mousePosition;

    private GameObject towerDisplay;
    private bool placeMode = false;

    private void Update()
    {
        if (placeMode)
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit, 100))
            {
                if (hit.collider.gameObject.name.Contains("Map"))
                {
                    //print("map hit by raycast");
                    mousePosition.position = hit.point;
                    if (towerDisplay != null && towerDisplay.activeSelf != true) towerDisplay.SetActive(true);
                    if (Input.GetMouseButtonDown(0))
                    {
                        PlaceTower(towerDisplay.name, hit.point);
                        Destroy(towerDisplay);
                        towerDisplay = null;
                        placeMode = false;
                    }
                }
                else if (towerDisplay != null && towerDisplay.activeSelf == true) towerDisplay.SetActive(false);
            }
        }
    }

    public void PreviewTower(GameObject towerModel)
    {
        placeMode = true;
        mousePosition.gameObject.SetActive(true);
        towerDisplay = Instantiate(towerModel, mousePosition.position, mousePosition.rotation, mousePosition);
        towerDisplay.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
    }
    public void PlaceTower(string name, Vector3 targetPosition)
    {
        GameObject g;
        if (name.Contains("Immuno"))
        {
            g = Instantiate(immunoTower, targetPosition, Quaternion.identity);
            g.GetComponent<InfoObject>().infoTextObject = immunoInfoText;
        }
        else if (name.Contains("Chemo"))
        {
            g = Instantiate(chemoTower, targetPosition, Quaternion.identity);
            g.GetComponent<InfoObject>().infoTextObject = chemoInfoText;
        }
        else if (name.Contains("Stem"))
        {
            g = Instantiate(stemTower, targetPosition, Quaternion.identity);
            g.GetComponent<InfoObject>().infoTextObject = stemInfoText;
        }
    }
}
