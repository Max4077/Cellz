using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CellBase : InfoObject
{
    private GameManager gameManager;

    [SerializeField] protected int healthChangeAmount;

    protected RoundManager rm;

    public void SetRoundManager(RoundManager roundManager)
    {
        rm = roundManager;
    }

    public void SetGameManager(GameManager gameManager)
    {
        //print("setting game manager for one cell");
        this.gameManager = gameManager;
    }
    public void ChangeHealth()
    {
        if(gameManager == null) print("gameManager is null for some reason ");
        gameManager.ChangeHealth(healthChangeAmount);
    }
    public virtual void Die()
    {
        try
        {
            rm.EnemyDead();
        }
        catch
        {

        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Contains("End")) Die();
    }
}
