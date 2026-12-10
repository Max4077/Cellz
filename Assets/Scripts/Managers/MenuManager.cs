using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void LoadTutorial()
    {
        SceneManager.LoadScene("TutorialScene");
    }
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1Scene");
    }
    public void LoadLevel2()
    {
        SceneManager.LoadScene("Level2Scene");
    }
}
