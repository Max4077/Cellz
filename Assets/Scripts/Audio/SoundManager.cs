using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    [SerializeField] static private AudioSource[] SoundFX = new AudioSource[5];
    [SerializeField]  private AudioSource[] Test = new AudioSource[5];

    // Start is called before the first frame update
    void Start()
    {
         SoundFX = Test;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void PlaySFX(int track)
    {
        SoundFX[track].enabled = true;
        SoundFX[track].Play();
    }
}
