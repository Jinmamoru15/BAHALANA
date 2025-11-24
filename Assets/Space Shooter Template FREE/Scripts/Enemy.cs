using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This script defines 'Enemy's' health and behavior. 
/// </summary>
public class Enemy : MonoBehaviour {

    #region FIELDS
    [Tooltip("Health points in integer")]
    public int health;

    [Header("Score Settings")]
    [Tooltip("Points awarded when this enemy is destroyed")]
    public int scoreValue = 10;

    [Tooltip("Enemy's projectile prefab")]
    public GameObject Projectile;

    [Tooltip("VFX prefab generating after destruction")]
    public GameObject destructionVFX;
    public GameObject hitEffect;

    [Header("Sound Effects")]
    [Tooltip("Explosion sound when enemy is destroyed")]
    public AudioClip explosionSound;
    [Tooltip("Volume of explosion sound (0.0 to 1.0)")]
    [Range(0f, 1f)]
    public float explosionVolume = 0.5f;
    
    [HideInInspector] public int shotChance; //probability of 'Enemy's' shooting during tha path
    [HideInInspector] public float shotTimeMin, shotTimeMax; //max and min time for shooting from the beginning of the path
    [HideInInspector] public Wave parentWave; // Reference to the wave that spawned this enemy
    #endregion

    private void Start()
    {
        Invoke("ActivateShooting", Random.Range(shotTimeMin, shotTimeMax));
    }

    //coroutine making a shot
    void ActivateShooting() 
    {
        if (Random.value < (float)shotChance / 100)                             //if random value less than shot probability, making a shot
        {
            GameObject projectile = Instantiate(Projectile, gameObject.transform.position, Quaternion.identity);
            
            // Apply projectile speed scaling
            DirectMoving projectileMovement = projectile.GetComponent<DirectMoving>();
            if (projectileMovement != null)
            {
                projectileMovement.speed *= LevelController.currentProjectileSpeedMultiplier;
            }
        }
    }

    //method of getting damage for the 'Enemy'
    public void GetDamage(int damage) 
    {
        health -= damage;           //reducing health for damage value, if health is less than 0, starting destruction procedure
        if (health <= 0)
            Destruction();
        else
            Instantiate(hitEffect,transform.position,Quaternion.identity,transform);
    }    

    //if 'Enemy' collides 'Player', 'Player' gets the damage equal to projectile's damage value
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (Projectile.GetComponent<Projectile>() != null)
                Player.instance.GetDamage(Projectile.GetComponent<Projectile>().damage);
            else
                Player.instance.GetDamage(1);
        }
    }

    //method of destroying the 'Enemy'
    void Destruction()                           
    {
        // Play explosion sound with volume control
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position, explosionVolume);
        }

        // ADD SCORE when enemy is destroyed
        if (LevelController.instance != null)
        {
            LevelController.instance.AddScore(scoreValue);
        }

        // Notify parent wave that this enemy was destroyed
        if (parentWave != null)
        {
            parentWave.OnEnemyDestroyed();
        }

        Instantiate(destructionVFX, transform.position, Quaternion.identity); 
        Destroy(gameObject);
    }
}