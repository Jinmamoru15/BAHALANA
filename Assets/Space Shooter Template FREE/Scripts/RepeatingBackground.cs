using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary> 
/// This script attaches to 'Background' object, and would move it up if the object went down below the viewport border. 
/// This script is used for creating the effect of infinite movement. 
/// </summary> 
public class RepeatingBackground : MonoBehaviour 
{ 
    [Tooltip("vertical size of the sprite in the world space. Attach box collider2D to get the exact size")] 
    public float verticalSize;

    [Header("Background Music")]
    [Tooltip("Background music na mag-loop continuously")]
    public AudioClip backgroundMusic;
    
    [Tooltip("Volume ng background music (0.0 to 1.0)")]
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;
    
    private AudioSource audioSource;

    private void Start()
    {
        // Setup audio source para sa background music
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Configure audio source settings
        if (backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.volume = musicVolume;
            audioSource.loop = true; // Enable looping - auto uulit pag natapos
            audioSource.playOnAwake = false;
            audioSource.Play(); // Start playing
        }
    }

    private void Update() 
    { 
        if (transform.position.y < -verticalSize) //if sprite goes down below the viewport move the object up above the viewport 
        { 
            RepositionBackground(); 
        } 
    } 

    void RepositionBackground() 
    { 
        Vector2 groundOffSet = new Vector2(0, verticalSize * 2f); 
        transform.position = (Vector2)transform.position + groundOffSet; 
    } 
}