using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class StemCellTower : InfoObject
{
    [SerializeField] private int CellChamber;
    [SerializeField] private float Timer;
    [SerializeField] private float SpawnTimer;
    [SerializeField] private bool Filled;
    [SerializeField] private GameObject StemHealthCell;
    [SerializeField] private CinemachineSmoothPath path;

    private List<CancerCell> cancerCells = new List<CancerCell>();


    // Start is called before the first frame update
    void Start()
    {
        SpawnTimer = 1.5f;
        Timer = 1.5f;
        CellChamber = 0;
        Filled = false;
        StemHealthCell = Resources.Load<GameObject>("Cells/HealthyCell");
        path = GameObject.Find("Path").GetComponent<CinemachineSmoothPath>();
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
        if (Timer > 0)
        {
            Timer -= Time.deltaTime;
        }
        else
        {
            KillCancerCell();
        }
    }

    private void KillCancerCell()
    {
        if(cancerCells.Count > 0)
        {
            CancerCell cell = cancerCells[0];
            cancerCells.Remove(cell);
            cell.Die();
            Destroy(cell.gameObject);
            CellChamber++;
            Timer = 1.5f;
    }
        if (CellChamber == 3) Filled = true;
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
            
                HealthyCell.GetComponent<CinemachineDollyCart>().m_Path = path;
                HealthyCell.GetComponent<CellBase>().SetGameManager(GameManager.instance);

                CellChamber--;
                SpawnTimer = 1.5f;
                //if (SFXTimer > 0)
                //{
                //SFXTimer -= Time.deltaTime;
                //SFXManager.PlaySFX(2);
                //}
               
                //else
                //{
                //    SFXTimer = 1.5f;
                //}

            }

    }

    //destroys cancer cells and fills the tower

    private void OnTriggerEnter(Collider col)
                    {
        if (col.gameObject.tag.Contains("CancerCell"))
                        {
            print("evil cell encountered");
            //if (Timer > 0)
            //{
            //    Timer -= Time.deltaTime;
            //}

            //if (CellChamber != 3 && Timer <= 0)
            //{
            //    print("destroying cell");
            //    Destroy(col.gameObject);
            //    CellChamber++;
            //    Timer = 1.5f;
            //}

            //if (CellChamber == 3)
            //{
            //    Filled = true;
            //}

            cancerCells.Add(col.GetComponent<CancerCell>());

        }
    }


}
