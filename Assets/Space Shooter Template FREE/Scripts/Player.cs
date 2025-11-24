using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// This script defines which sprite the 'Player" uses and its health.
/// </summary>

public class Player : MonoBehaviour
{
    [Header("Health Settings")]
    [Tooltip("Maximum health (number of hearts)")]
    public int maxHealth = 5;
    
    [Tooltip("Current health")]
    public int currentHealth;
    
    [Tooltip("Heart UI images array (5 hearts)")]
    public Image[] heartImages;
    
    [Tooltip("Full heart sprite")]
    public Sprite fullHeartSprite;
    
    [Tooltip("Empty heart sprite")]
    public Sprite emptyHeartSprite;

    [Header("Invincibility Settings")]
    [Tooltip("Invincibility duration after getting hit (seconds)")]
    public float invincibilityDuration = 2f;
    
    [Tooltip("Blink speed during invincibility")]
    public float blinkSpeed = 0.1f;
    
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;

    [Header("VFX")]
    public GameObject destructionFX;

    [Header("Sound Effects")]
    [Tooltip("Explosion sound when player is destroyed")]
    public AudioClip explosionSound;
    
    [Tooltip("Volume of explosion sound (0.0 to 1.0)")]
    [Range(0f, 1f)]
    public float explosionVolume = 0.7f;

    public static Player instance; 

    private void Awake()
    {
        if (instance == null) 
            instance = this;
            
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // Initialize health to max
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    //method for damage processing by 'Player'
    public void GetDamage(int damage)
    {
        // Check if invincible
        if (isInvincible)
        {
            Debug.Log("Player is invincible! No damage taken.");
            return;
        }

        // Take damage
        currentHealth -= damage;
        Debug.Log("Player hit! Health: " + currentHealth + "/" + maxHealth);

        // Update UI
        UpdateHealthUI();

        // Start invincibility
        StartCoroutine(InvincibilityCoroutine());

        // Check if dead
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Destruction();
        }
    }

    // Update heart UI display
    void UpdateHealthUI()
    {
        if (heartImages == null || heartImages.Length == 0)
        {
            Debug.LogWarning("Heart images not assigned!");
            return;
        }

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                if (i < currentHealth)
                {
                    // Show full heart
                    heartImages[i].sprite = fullHeartSprite;
                    heartImages[i].enabled = true;
                }
                else
                {
                    // Show empty heart
                    heartImages[i].sprite = emptyHeartSprite;
                    heartImages[i].enabled = true;
                }
            }
        }

        // Blink hearts when damaged
        if (currentHealth > 0 && currentHealth < maxHealth)
        {
            StartCoroutine(BlinkHeartsCoroutine());
        }
    }

    // Invincibility with blinking effect
    IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;
        float elapsedTime = 0f;

        // Blink player sprite
        while (elapsedTime < invincibilityDuration)
        {
            // Toggle sprite visibility
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }

            yield return new WaitForSeconds(blinkSpeed);
            elapsedTime += blinkSpeed;
        }

        // Make sure sprite is visible at the end
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        isInvincible = false;
        Debug.Log("Invincibility ended");
    }

    // Blink hearts when damaged
    IEnumerator BlinkHeartsCoroutine()
    {
        if (heartImages == null || heartImages.Length == 0)
            yield break;

        // Blink 3 times
        for (int blink = 0; blink < 3; blink++)
        {
            // Hide hearts
            foreach (Image heart in heartImages)
            {
                if (heart != null)
                {
                    Color color = heart.color;
                    color.a = 0.3f; // Semi-transparent
                    heart.color = color;
                }
            }

            yield return new WaitForSeconds(0.1f);

            // Show hearts
            foreach (Image heart in heartImages)
            {
                if (heart != null)
                {
                    Color color = heart.color;
                    color.a = 1f; // Fully visible
                    heart.color = color;
                }
            }

            yield return new WaitForSeconds(0.1f);
        }
    }

    // Heal player (for power-ups)
    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        UpdateHealthUI();
        Debug.Log("Player healed! Health: " + currentHealth + "/" + maxHealth);
    }

    //'Player's' destruction procedure
    void Destruction()
    {
        Debug.Log("Player destroyed! Game Over!");
        
        // Play explosion sound
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position, explosionVolume);
        }
        
        Instantiate(destructionFX, transform.position, Quaternion.identity);
        
        // Disable player controls
        if (PlayerMoving.instance != null)
        {
            PlayerMoving.instance.enabled = false;
        }
        if (PlayerShooting.instance != null)
        {
            PlayerShooting.instance.enabled = false;
        }
        
        // Show Game Over screen
        if (LevelController.instance != null)
        {
            LevelController.instance.ShowGameOver();
        }
        
        Destroy(gameObject);
    }
}