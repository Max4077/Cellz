using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShowPointsRequired : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject pointsText;

    public void OnPointerEnter(PointerEventData eventData)
    {
        pointsText.SetActive(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        pointsText.SetActive(false);
    }
}
