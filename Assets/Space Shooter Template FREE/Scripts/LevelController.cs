using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#region Serializable classes
[System.Serializable]
public class EnemyWaves 
{
    [Tooltip("time for wave generation from the moment the game started")]
    public float timeToStart;

    [Tooltip("Enemy wave's prefab")]
    public GameObject wave;
}

[System.Serializable]
public class DifficultyTier
{
    public int scoreThreshold;
    public float speedMultiplier;
    public float projectileSpeedMultiplier;
    public string tierName;
}
#endregion

public class LevelController : MonoBehaviour {

    [Header("=== MAIN MENU SETTINGS ===")]
    [Tooltip("Main Menu Panel GameObject")]
    public GameObject mainMenuPanel;
    
    [Tooltip("Play Button")]
    public Button playButton;
    
    [Tooltip("Story Button")]
    public Button storyButton;
    
    [Header("=== VICTORY/GAME OVER SETTINGS ===")]
    [Tooltip("Victory Panel (shown when boss is defeated)")]
    public GameObject victoryPanel;
    
    [Tooltip("Game Over Panel (shown when player dies)")]
    public GameObject gameOverPanel;
    
    [Tooltip("Final Score Text on Victory screen")]
    public Text victoryFinalScoreText;
    public TMPro.TextMeshProUGUI victoryFinalScoreTMPText;
    
    [Tooltip("Final Score Text on Game Over screen")]
    public Text gameOverFinalScoreText;
    public TMPro.TextMeshProUGUI gameOverFinalScoreTMPText;
    
    [Tooltip("Restart Button on Victory screen")]
    public Button victoryRestartButton;
    
    [Tooltip("Restart Button on Game Over screen")]
    public Button gameOverRestartButton;

    [Header("=== STORY SETTINGS ===")]
    [Tooltip("Story Panel GameObject")]
    public GameObject storyPanel;
    
    [Tooltip("Image component na mag-display ng story slides")]
    public Image slideImage;
    
    [Tooltip("6 Story Sprites in order (1-6)")]
    public Sprite[] storySlides;
    
    [Tooltip("Next Button")]
    public Button nextButton;
    
    [Tooltip("Skip Button")]  
    public Button skipButton;
    
    private int currentSlideIndex = 0;
    private bool isStoryPlaying = false;

    [Header("=== SCORE SETTINGS ===")]
    [Tooltip("Text component to display the score")]
    public Text scoreText;
    
    [Tooltip("TextMeshPro component (alternative to Text)")]
    public TMPro.TextMeshProUGUI scoreTMPText;
    
    private int currentScore = 0;

    [Header("=== DIFFICULTY SCALING ===")]
    [Tooltip("Difficulty tiers based on score")]
    public DifficultyTier[] difficultyTiers = new DifficultyTier[]
    {
        new DifficultyTier { scoreThreshold = 0, speedMultiplier = 1.0f, projectileSpeedMultiplier = 1.0f, tierName = "Easy" },
        new DifficultyTier { scoreThreshold = 100, speedMultiplier = 1.2f, projectileSpeedMultiplier = 1.2f, tierName = "Normal" },
        new DifficultyTier { scoreThreshold = 500, speedMultiplier = 1.5f, projectileSpeedMultiplier = 1.5f, tierName = "Hard" },
        new DifficultyTier { scoreThreshold = 1000, speedMultiplier = 1.8f, projectileSpeedMultiplier = 1.8f, tierName = "Expert" },
        new DifficultyTier { scoreThreshold = 2000, speedMultiplier = 2.2f, projectileSpeedMultiplier = 2.2f, tierName = "Master" },
        new DifficultyTier { scoreThreshold = 3000, speedMultiplier = 2.5f, projectileSpeedMultiplier = 2.5f, tierName = "Insane" }
    };

    private int currentDifficultyTier = 0;
    public static float currentSpeedMultiplier = 1.0f;
    public static float currentProjectileSpeedMultiplier = 1.0f;

    [Header("=== WAVE SYSTEM ===")]
    [Tooltip("Current wave number")]
    public int currentWave = 0;
    
    [Tooltip("Maximum waves before boss (50 for testing, 100 for full game)")]
    public int maxWaves = 50;
    
    [Tooltip("Time between waves (seconds)")]
    public float timeBetweenWaves = 5f;
    
    [Tooltip("Final Boss wave prefab")]
    public GameObject finalBossWave;
    
    [Tooltip("Show wave number UI")]
    public Text waveText;
    public TMPro.TextMeshProUGUI waveTMPText;
    
    private bool bossSpawned = false;
    private bool isSpawningWaves = false;
    
    private bool gameHasStarted = false;

    [Header("=== GAME SETTINGS ===")]
    [Tooltip("Enemy wave prefabs to randomly spawn")]
    public GameObject[] enemyWavePrefabs;
    
    [Tooltip("Use original enemy waves array (if you want specific timed waves)")]
    public bool useOriginalWaveSystem = false;
    public EnemyWaves[] enemyWaves;

    public GameObject powerUp;
    public float timeForNewPowerup;
    public GameObject[] planets;
    public float timeBetweenPlanets;
    public float planetsSpeed;
    List<GameObject> planetsList = new List<GameObject>();

    Camera mainCamera;
    
    public static LevelController instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    private void Start()
    {
        mainCamera = Camera.main;
        
        // Setup Main Menu
        SetupMainMenu();
        
        // Setup Story System
        SetupStorySystem();
        
        // Setup Score System
        SetupScoreSystem();
    }

    #region MAIN MENU
    void SetupMainMenu()
    {
        // Show main menu panel
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }

        // Hide other panels
        if (storyPanel != null)
        {
            storyPanel.SetActive(false);
        }
        
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        // Setup button listeners
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);
        }

        if (storyButton != null)
        {
            storyButton.onClick.AddListener(OnStoryButtonClicked);
        }
        
        // Setup restart buttons
        if (victoryRestartButton != null)
        {
            victoryRestartButton.onClick.AddListener(RestartGame);
        }
        
        if (gameOverRestartButton != null)
        {
            gameOverRestartButton.onClick.AddListener(RestartGame);
        }

        // Disable player controls initially
        if (PlayerMoving.instance != null)
        {
            PlayerMoving.instance.enabled = false;
        }

        if (PlayerShooting.instance != null)
        {
            PlayerShooting.instance.enabled = false;
        }

        gameHasStarted = false;
    }

    void OnPlayButtonClicked()
    {
        Debug.Log("Play Button Clicked - Starting Game!");
        
        // Hide main menu
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }
        
        StartGame();
    }

    void OnStoryButtonClicked()
    {
        Debug.Log("Story Button Clicked - Showing Story!");
        
        // Hide main menu
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }
        
        // Start story
        StartStory();
    }
    #endregion

    #region STORY SYSTEM
    void SetupStorySystem()
    {
        // Setup story button listeners
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(ShowNextSlide);
        }

        if (skipButton != null)
        {
            skipButton.onClick.AddListener(SkipStory);
        }
    }

    void StartStory()
    {
        if (storySlides.Length == 0)
        {
            Debug.LogError("Walang story slides! I-assign mo sa Inspector!");
            StartGame();
            return;
        }

        currentSlideIndex = 0;
        isStoryPlaying = true;

        if (storyPanel != null)
        {
            storyPanel.SetActive(true);
        }

        ShowSlide(currentSlideIndex);
    }

    void ShowSlide(int index)
    {
        if (index >= 0 && index < storySlides.Length)
        {
            if (slideImage != null)
            {
                slideImage.sprite = storySlides[index];
            }

            if (nextButton != null)
            {
                TMPro.TextMeshProUGUI tmpText = nextButton.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                if (tmpText != null)
                {
                    tmpText.text = (index == storySlides.Length - 1) ? "START GAME" : "NEXT";
                }
                else
                {
                    Text buttonText = nextButton.GetComponentInChildren<Text>();
                    if (buttonText != null)
                    {
                        buttonText.text = (index == storySlides.Length - 1) ? "START GAME" : "NEXT";
                    }
                }
            }

            Debug.Log("Showing slide " + (index + 1) + " of " + storySlides.Length);
        }
    }

    void ShowNextSlide()
    {
        if (!isStoryPlaying) return;

        currentSlideIndex++;

        if (currentSlideIndex >= storySlides.Length)
        {
            EndStory();
        }
        else
        {
            ShowSlide(currentSlideIndex);
        }
    }

    void SkipStory()
    {
        Debug.Log("Story skipped!");
        EndStory();
    }

    void EndStory()
    {
        isStoryPlaying = false;

        if (storyPanel != null)
        {
            storyPanel.SetActive(false);
        }

        StartGame();
    }
    #endregion

    #region SCORE SYSTEM
    void SetupScoreSystem()
    {
        currentScore = 0;
        currentWave = 0;
        currentDifficultyTier = 0;
        currentSpeedMultiplier = 1.0f;
        currentProjectileSpeedMultiplier = 1.0f;
        UpdateScoreDisplay();
        UpdateWaveDisplay();
    }

    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreDisplay();
        CheckDifficultyIncrease();
        Debug.Log("Score: " + currentScore + " (+" + points + " points)");
    }

    void CheckDifficultyIncrease()
    {
        for (int i = difficultyTiers.Length - 1; i >= 0; i--)
        {
            if (currentScore >= difficultyTiers[i].scoreThreshold && i > currentDifficultyTier)
            {
                currentDifficultyTier = i;
                currentSpeedMultiplier = difficultyTiers[i].speedMultiplier;
                currentProjectileSpeedMultiplier = difficultyTiers[i].projectileSpeedMultiplier;
                
                Debug.Log("=== DIFFICULTY INCREASED! ===");
                Debug.Log("Tier: " + difficultyTiers[i].tierName);
                Debug.Log("Speed Multiplier: " + currentSpeedMultiplier + "x");
                Debug.Log("Projectile Speed: " + currentProjectileSpeedMultiplier + "x");
                
                break;
            }
        }
    }

    void UpdateScoreDisplay()
    {
        string scoreString = "SCORE: " + currentScore.ToString();

        if (scoreText != null)
        {
            scoreText.text = scoreString;
        }

        if (scoreTMPText != null)
        {
            scoreTMPText.text = scoreString;
        }
    }

    void UpdateWaveDisplay()
    {
        string waveString = "WAVE: " + currentWave.ToString() + "/" + maxWaves.ToString();

        if (waveText != null)
        {
            waveText.text = waveString;
        }

        if (waveTMPText != null)
        {
            waveTMPText.text = waveString;
        }
    }

    public void OnWaveCompleted()
    {
        // This is now optional - only used if waves call it manually
        // The continuous spawning system tracks waves automatically
        Debug.Log("Wave completed callback received");
    }

    void SpawnFinalBoss()
    {
        if (finalBossWave == null)
        {
            Debug.LogError("Final Boss Wave not assigned!");
            return;
        }

        bossSpawned = true;
        isSpawningWaves = false; // Stop spawning regular waves
        
        Debug.Log("=== FINAL BOSS APPROACHING! ===");

        StartCoroutine(SpawnBossAfterDelay(3f));
    }

    IEnumerator SpawnBossAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (Player.instance != null)
        {
            Instantiate(finalBossWave);
            Debug.Log("FINAL BOSS SPAWNED!");
        }
    }

    public void OnBossDefeated()
    {
        Debug.Log("=== BOSS DEFEATED! YOU WIN! ===");
        isSpawningWaves = false;
        gameHasStarted = false;
        
        ShowVictoryScreen();
    }
    
    void ShowVictoryScreen()
    {
        Debug.Log("Showing Victory Screen!");
        
        // Show victory panel
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
        
        // Display final score
        string scoreString = "FINAL SCORE: " + currentScore.ToString();
        if (victoryFinalScoreText != null)
        {
            victoryFinalScoreText.text = scoreString;
        }
        if (victoryFinalScoreTMPText != null)
        {
            victoryFinalScoreTMPText.text = scoreString;
        }
        
        // Pause game (optional)
        Time.timeScale = 1f; // Keep running so particles/effects play
    }
    
    public void ShowGameOver()
    {
        Debug.Log("=== GAME OVER ===");
        isSpawningWaves = false;
        gameHasStarted = false;
        
        // Show game over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        // Display final score
        string scoreString = "FINAL SCORE: " + currentScore.ToString();
        if (gameOverFinalScoreText != null)
        {
            gameOverFinalScoreText.text = scoreString;
        }
        if (gameOverFinalScoreTMPText != null)
        {
            gameOverFinalScoreTMPText.text = scoreString;
        }
    }
    
    void RestartGame()
    {
        Debug.Log("Restarting game...");
        
        // Reset time scale (in case it was paused)
        Time.timeScale = 1f;
        
        // Hide all panels
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        // Reload scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    public int GetScore()
    {
        return currentScore;
    }

    public void ResetScore()
    {
        currentScore = 0;
        currentWave = 0;
        currentDifficultyTier = 0;
        currentSpeedMultiplier = 1.0f;
        currentProjectileSpeedMultiplier = 1.0f;
        bossSpawned = false;
        UpdateScoreDisplay();
        UpdateWaveDisplay();
    }
    #endregion

    #region GAME CONTROL
    void StartGame()
    {
        Debug.Log("Game Starting!");

        ResetScore();

        if (PlayerMoving.instance != null)
        {
            PlayerMoving.instance.enabled = true;
        }

        if (PlayerShooting.instance != null)
        {
            PlayerShooting.instance.enabled = true;
        }

        gameHasStarted = true;

        StartGameSystems();
    }

    void StartGameSystems()
    {
        if (useOriginalWaveSystem)
        {
            // Use original timed wave system
            for (int i = 0; i < enemyWaves.Length; i++) 
            {
                StartCoroutine(CreateEnemyWave(enemyWaves[i].timeToStart, enemyWaves[i].wave));
            }
        }
        else
        {
            // Use continuous wave spawning
            StartCoroutine(ContinuousWaveSpawning());
        }

        StartCoroutine(PowerupBonusCreation());
        StartCoroutine(PlanetsCreation());
    }
    #endregion

    #region CONTINUOUS WAVE SPAWNING
    IEnumerator ContinuousWaveSpawning()
    {
        isSpawningWaves = true;

        // Initial delay before first wave
        yield return new WaitForSeconds(3f);

        while (isSpawningWaves && gameHasStarted && currentWave < maxWaves)
        {
            if (Player.instance == null)
            {
                // Player is dead, stop spawning
                isSpawningWaves = false;
                break;
            }

            // Check if ready for boss
            if (currentWave >= maxWaves)
            {
                Debug.Log("Reached max waves! Preparing for boss...");
                break;
            }

            // Spawn random wave from array
            if (enemyWavePrefabs != null && enemyWavePrefabs.Length > 0)
            {
                int randomIndex = Random.Range(0, enemyWavePrefabs.Length);
                GameObject selectedWave = enemyWavePrefabs[randomIndex];

                if (selectedWave != null)
                {
                    Instantiate(selectedWave);
                    currentWave++; // INCREMENT WAVE IMMEDIATELY AFTER SPAWN
                    UpdateWaveDisplay();
                    Debug.Log("Spawned wave " + currentWave + "/" + maxWaves + ": " + selectedWave.name);
                }
            }
            else
            {
                Debug.LogError("No enemy wave prefabs assigned! Add waves to 'Enemy Wave Prefabs' array.");
                isSpawningWaves = false;
                break;
            }

            // Wait before next wave
            yield return new WaitForSeconds(timeBetweenWaves);
        }

        Debug.Log("Continuous wave spawning ended. Current wave: " + currentWave);
        
        // Check if we should spawn boss
        if (currentWave >= maxWaves && !bossSpawned)
        {
            SpawnFinalBoss();
        }
    }
    #endregion

    #region GAME SYSTEMS (Original Code)
    IEnumerator CreateEnemyWave(float delay, GameObject Wave) 
    {
        if (delay != 0)
            yield return new WaitForSeconds(delay);
        if (Player.instance != null)
            Instantiate(Wave);
    }

    IEnumerator PowerupBonusCreation() 
    {
        while (gameHasStarted) 
        {
            yield return new WaitForSeconds(timeForNewPowerup);
            if (!gameHasStarted) break;
            
            Instantiate(
                powerUp,
                new Vector2(
                    Random.Range(PlayerMoving.instance.borders.minX, PlayerMoving.instance.borders.maxX), 
                    mainCamera.ViewportToWorldPoint(Vector2.up).y + powerUp.GetComponent<Renderer>().bounds.size.y / 2), 
                Quaternion.identity
            );
        }
    }

    IEnumerator PlanetsCreation()
    {
        for (int i = 0; i < planets.Length; i++)
        {
            planetsList.Add(planets[i]);
        }
        yield return new WaitForSeconds(10);
        
        while (gameHasStarted)
        {
            if (!gameHasStarted) break;
            
            int randomIndex = Random.Range(0, planetsList.Count);
            GameObject newPlanet = Instantiate(planetsList[randomIndex]);
            planetsList.RemoveAt(randomIndex);
            
            if (planetsList.Count == 0)
            {
                for (int i = 0; i < planets.Length; i++)
                {
                    planetsList.Add(planets[i]);
                }
            }
            newPlanet.GetComponent<DirectMoving>().speed = planetsSpeed;

            yield return new WaitForSeconds(timeBetweenPlanets);
        }
    }
    #endregion
}