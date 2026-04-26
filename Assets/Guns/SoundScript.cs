using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundScript : MonoBehaviour
{

    public AudioSource src;
    public AudioClip Pistol;
    public void pistolSound()
    {
        src.clip = Pistol;
        src.Play();
    }
    
}
