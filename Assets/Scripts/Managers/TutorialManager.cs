using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    private List<GameObject> dialogueObjects = new List<GameObject>();

    private void Awake()
    {
        CollectDialogueObjects();
        
        dialogueObjects[0].SetActive(true);
    }

    private void CollectDialogueObjects()
    {
        for(int i = 0; i < transform.childCount; i++)
        {
            dialogueObjects.Add(transform.GetChild(i).gameObject);
        }
    }
    public void GoToNextDialogue()
    {
        for(int i = 0; i < dialogueObjects.Count; i++)
        {
            if (dialogueObjects[i].activeSelf)
            {
                dialogueObjects[i].SetActive(false);
                try{
                    dialogueObjects[i + 1].SetActive(true);
                }
                catch{
                    print("No Dialogue Objects left in queue");
                    return;
                }
                return;
            }
        }
        print("No Active Dialogue Objects");
    }
}
