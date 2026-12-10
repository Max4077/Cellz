using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ChemoTower : InfoObject
{
    [SerializeField] private float range = 5f;
    [SerializeField] private float fireRate = 1f;
    private float timeTillFire = 0f;
    [SerializeField] private LayerMask layer;

    [SerializeField] private float SFXTimer = 1.5f;


    // Start is called before the first frame update
    void Start()
    {
        timeTillFire = fireRate;
    }

    void Update()
    {
        Attack();
    }

    // Update is called once per frame
    void Attack()
    {
        if (timeTillFire > 0)
        {
            timeTillFire -= Time.deltaTime;
        }
        else
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, range, layer);
            foreach (Collider hit in hits)
            {
                Destroy(hit.gameObject);
                try
                {
                    CellBase cb = hit.GetComponent<CellBase>();
                    cb.Die();
                    if (SFXTimer > 0)
                    {
                        SFXTimer -= Time.deltaTime;
                        SFXManager.PlaySFX(0);
                    }
                    else
                    {
                        SFXTimer = 1.5f;
                    }
                }
                catch
                {
                    Debug.Log("Death Error on Cell");
                }
            }
            timeTillFire = fireRate;
        }
    }

    // gizmo for range (only in editor)
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
