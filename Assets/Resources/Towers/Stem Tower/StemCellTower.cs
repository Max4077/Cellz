using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StemCellTower : MonoBehaviour
{
    [SerializeField] private int CellChamber;
    [SerializeField] private float Timer;
    [SerializeField] private float SpawnTimer;
    [SerializeField] private bool Filled;
    [SerializeField] private GameObject StemHealthCell;

    // Start is called before the first frame update
    void Start()
    {
        SpawnTimer = 1.5f;
        Timer = 1.5f;
        CellChamber = 0;
        Filled = false;
        StemHealthCell = Resources.Load<GameObject>("Cells/HealthyCell");
    }

    // Update is called once per frame
    void Update()
    {
        if (Filled)
        {
            CreateHealthlyCells();

            if (CellChamber == 0)
            {
                Filled = false;
            }

        }

    }
    //Creates healthly cells and resets the filled bool
    void CreateHealthlyCells()
    {

            if (SpawnTimer > 0)
            {
                SpawnTimer -= Time.deltaTime;
            }

            if (SpawnTimer < 0)
            {
                GameObject HealthyCell = Instantiate(StemHealthCell, transform.position, Quaternion.identity);
                CellChamber--;
                SpawnTimer = 1.5f;
                
            }

    }

    //destroys cancer cells and fills the tower

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("CancerCell"))
        {

            if (Timer > 0)
            {
                Timer -= Time.deltaTime;
            }

            if (CellChamber != 3 && Timer < 0)
            {
                Destroy(collision.gameObject);
                CellChamber++;
                Timer = 1.5f;
            }

            if (CellChamber == 3)
            {
                Filled = true;
            }

        }
    }
 

}
