using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class StemCellTower : MonoBehaviour
{
    [SerializeField] private int CellChamber;
    [SerializeField] private float Timer = 1.5f;
    [SerializeField] private float SpawnTimer = 1.5f;
    [SerializeField] private bool Filled;
    [SerializeField] private GameObject StemHealthCell;
    [SerializeField] private float range = 3f;
    [SerializeField] private LayerMask layer;
    private float timeTillFire = 0f;

    [SerializeField] private float SFXTimer = 1.5f;


    // Start is called before the first frame update
    void Start()
    {
        timeTillFire = Timer;
        CellChamber = 0;
        Filled = false;
        StemHealthCell = Resources.Load<GameObject>("Cells/HealthyCell");
    }

    // Update is called once per frame
    void Update()
    {
        Fire(); 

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
                if (SFXTimer > 0)
                {
                SFXTimer -= Time.deltaTime;
                SFXManager.PlaySFX(2);
                }
               
                else
                {
                    SFXTimer = 1.5f;
                }

            }

    }

    //destroys cancer cells and fills the tower

    private void Fire()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, range, layer);
        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("HealthyCell") &&!Filled)
            {
                if (timeTillFire > 0)
                {
                    timeTillFire -= Time.deltaTime;
                }
                else {
                    Destroy(hit.gameObject);
                    try
                    {
                        CellBase cb = hit.GetComponent<CellBase>();
                        cb.Die();
                        if (SFXTimer > 0) {  
                            SFXTimer -= Time.deltaTime; 
                        }
                        else
                        {
                            SFXTimer = 1.5f;
                            SFXManager.PlaySFX(3);
                        }
                            CellChamber++;

                        if (CellChamber == 3)
                        {
                            Filled = true;
                        }
                    }
                    catch
                    {
                        Debug.Log("Death Error on Cell");
                    }
                }
            }
        }
        timeTillFire = Timer;
    }

}
