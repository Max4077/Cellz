using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using Unity.VisualScripting;

public class ImmunoTower : InfoObject
{
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float projectileSpeed = 30f;
    private float timeTillFire = 0f;

    private string[] enemyTags = { "CancerCellA", "CancerCellB", "CancerCellC" };
    List<GameObject> enemies = new List<GameObject>();

    [SerializeField] private GameObject currentTarget;
    public string targetEnemyType = "CancerCellA";

    [SerializeField] private GameObject projectilePrefab;

    [SerializeField] private float SFXTimer = 1.5f;
    void Start()
    {
        timeTillFire = fireRate;
        //projectilePrefab = Resources.Load<GameObject>("Towers/Immuno Tower/Immuno Projectile");
    }

    void Update()
    {
        ShootEnemy();
    }

    void TargetFinding()
    {
        enemies.Clear();
        foreach (string tag in enemyTags)
        {
            enemies.AddRange(GameObject.FindGameObjectsWithTag(tag));
        }

        GameObject farthest = null;
        float bestPosition = float.MinValue;

        foreach (GameObject enemy in enemies)
        {
            if (enemy.tag.Equals(targetEnemyType) && enemy.TryGetComponent(out CinemachineDollyCart cart) && cart.m_Position > bestPosition)
            {
                bestPosition = cart.m_Position;
                farthest = enemy;
            }
        }

        currentTarget = farthest;
    }

/// <summary>
///  if tower is on cooldown, it will decrease the time, if not it will shoot and reset the tower to be 
///  on cooldown
/// </summary>
    void ShootEnemy()
    {
        if (currentTarget == null)
        {
            TargetFinding();
        }
        
        if (timeTillFire > 0)
        {
            timeTillFire -= Time.deltaTime;
        }
        else
        {
            if (timeTillFire < 0)
            { 
                if (currentTarget != null)
                {
                    GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                    projectile.GetComponent<Projectile>().SetTarget(currentTarget);
                    projectile.GetComponent<Projectile>().SetSpeed(projectileSpeed);
                    timeTillFire = fireRate;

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
        }
    }

    #region Debug
    public void ChangeTargetType(string newType)
    {
        targetEnemyType = newType;
    }
    public void TargetA()
    {
        ChangeTargetType("CancerCellA");
    }
    public void TargetB()
    {
        ChangeTargetType("CancerCellB");
    }
    public void TargetC()
    {
        ChangeTargetType("CancerCellC");
    }
    protected override void OnMouseDown()
    {
        if (GameManager.instance.infoMode)
        {
            //GameManager.instance.ToggleInfoMode();
            infoTextObject.SetActive(true);

            if (gameObject.name.Contains("Immuno")) GameManager.instance.currentSelectedImmunoTower = this;
        }
    }
    #endregion 
}

