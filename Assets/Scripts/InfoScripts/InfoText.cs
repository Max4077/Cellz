using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoText : MonoBehaviour
{
    public void Vanish()
    {
        this.gameObject.SetActive(false);
        if (this.gameObject.name.Contains("Immuno")) GameManager.instance.currentSelectedImmunoTower = null;
    }
}
