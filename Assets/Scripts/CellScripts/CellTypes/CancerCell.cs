using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CancerCell : CellBase
{
    public int cellType = 0;
    public int pointsAmount = 10;

    public override void Die()
    {
        GameManager.instance.currentPoints += pointsAmount;
        rm.EnemyDead();
    }
}
