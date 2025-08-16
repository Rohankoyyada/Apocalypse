using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SFX : MonoBehaviour
{
    public static SFX Instance { get; private set; }

    [Header("Audio Source (2D)")]
    public AudioSource source; // drag the AudioSource here

    [Header("Clips")]
    public AudioClip shootClip;
    public AudioClip uiClickClip;
    public AudioClip zombieSpawnClip;
   

    [Header("Volumes")]
    [Range(0f, 1f)] public float shootVol = 1f;
    [Range(0f, 1f)] public float uiVol = 1f;
    [Range(0f, 1f)] public float zombieVol = 1f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (source == null) source = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }

    public void PlayShoot()
    {
        if (source && shootClip) source.PlayOneShot(shootClip, shootVol);
    }


    public void PlayUIClick()
    {
        if (source && uiClickClip) source.PlayOneShot(uiClickClip, uiVol);
       
    }

    public void PlayZombieSpawn()
    {
        if (source && zombieSpawnClip) source.PlayOneShot(zombieSpawnClip, zombieVol);
    }
}
