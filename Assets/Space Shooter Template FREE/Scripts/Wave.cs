using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// This script generates an enemy wave. It defines how many enemies will be emerging, their speed and emerging interval. 
/// It also defines their shooting mode. It defines their moving path.
/// </summary>
[System.Serializable]
public class Shooting
{
    [Range(0,100)]
    [Tooltip("probability with which the ship of this wave will make a shot")]
    public int shotChance;

    [Tooltip("min and max time from the beginning of the path when the enemy can make a shot")]
    public float shotTimeMin, shotTimeMax;
}

public class Wave : MonoBehaviour {

    #region FIELDS
    [Tooltip("Enemy's prefab")]
    public GameObject enemy;

    [Tooltip("a number of enemies in the wave")]
    public int count;

    [Tooltip("path passage speed")]
    public float speed;

    [Tooltip("time between emerging of the enemies in the wave")]
    public float timeBetween;

    [Tooltip("points of the path. delete or add elements to the list if you want to change the number of the points")]
    public Transform[] pathPoints;

    [Tooltip("whether 'Enemy' rotates in path passage direction")]
    public bool rotationByPath;

    [Tooltip("if loop is activated, after completing the path 'Enemy' will return to the starting point")]
    public bool Loop;

    [Tooltip("color of the path in the Editor")]
    public Color pathColor = Color.yellow;
    public Shooting shooting;

    [Tooltip("if testMode is marked the wave will be re-generated after 3 sec")]
    public bool testMode;

    [Header("Wave Tracking")]
    [Tooltip("Is this a boss wave?")]
    public bool isBossWave = false;
    
    private int enemiesSpawned = 0;
    private int enemiesAlive = 0;
    #endregion

    private void Start()
    {
        StartCoroutine(CreateEnemyWave()); 
    }

    IEnumerator CreateEnemyWave() //depending on chosen parameters generating enemies and defining their parameters
    {
        for (int i = 0; i < count; i++) 
        {
            GameObject newEnemy;
            newEnemy = Instantiate(enemy, enemy.transform.position, Quaternion.identity);
            
            FollowThePath followComponent = newEnemy.GetComponent<FollowThePath>();
            if (followComponent != null)
            {
                followComponent.path = pathPoints;
                
                // Apply difficulty scaling from LevelController
                followComponent.speed = speed * LevelController.currentSpeedMultiplier;
                
                followComponent.rotationByPath = rotationByPath;
                followComponent.loop = Loop;
                followComponent.SetPath();
            }
            
            Enemy enemyComponent = newEnemy.GetComponent<Enemy>();
            if (enemyComponent != null)
            {
                enemyComponent.shotChance = shooting.shotChance; 
                enemyComponent.shotTimeMin = shooting.shotTimeMin; 
                enemyComponent.shotTimeMax = shooting.shotTimeMax;
                
                // Track this enemy for wave completion
                enemyComponent.parentWave = this;
            }
            
            newEnemy.SetActive(true);
            
            enemiesSpawned++;
            enemiesAlive++;
            
            yield return new WaitForSeconds(timeBetween); 
        }
        
        if (testMode)       //if testMode is activated, waiting for 3 sec and re-generating the wave
        {
            yield return new WaitForSeconds(3);
            StartCoroutine(CreateEnemyWave());
        }
        else if (!Loop)
        {
            // Don't destroy immediately, wait for all enemies to be destroyed
            StartCoroutine(CheckWaveCompletion());
        }
    }

    // Track when enemies from this wave are destroyed
    public void OnEnemyDestroyed()
    {
        enemiesAlive--;
        
        if (enemiesAlive <= 0 && enemiesSpawned >= count)
        {
            WaveCompleted();
        }
    }

    IEnumerator CheckWaveCompletion()
    {
        // Wait until all enemies are destroyed
        while (enemiesAlive > 0)
        {
            yield return new WaitForSeconds(1f);
        }
        
        WaveCompleted();
    }

    void WaveCompleted()
    {
        Debug.Log("Wave completed! Enemies spawned: " + enemiesSpawned);
        
        // Notify LevelController
        if (LevelController.instance != null)
        {
            if (isBossWave)
            {
                LevelController.instance.OnBossDefeated();
            }
            else
            {
                LevelController.instance.OnWaveCompleted();
            }
        }
        
        Destroy(gameObject);
    }

    void OnDrawGizmos()  
    {
        DrawPath(pathPoints);  
    }

    void DrawPath(Transform[] path) //drawing the path in the Editor
    {
        if (path == null || path.Length == 0)
            return;

        Vector3[] pathPositions = new Vector3[path.Length];
        for (int i = 0; i < path.Length; i++)
        {
            if (path[i] != null)
                pathPositions[i] = path[i].position;
        }
        Vector3[] newPathPositions = CreatePoints(pathPositions);
        Vector3 previosPositions = Interpolate(newPathPositions, 0);
        Gizmos.color = pathColor;
        int SmoothAmount = path.Length * 20;
        for (int i = 1; i <= SmoothAmount; i++)
        {
            float t = (float)i / SmoothAmount;
            Vector3 currentPositions = Interpolate(newPathPositions, t);
            Gizmos.DrawLine(currentPositions, previosPositions);
            previosPositions = currentPositions;
        }
    }

    Vector3 Interpolate(Vector3[] path, float t) 
    {
        int numSections = path.Length - 3;
        int currPt = Mathf.Min(Mathf.FloorToInt(t * numSections), numSections - 1);
        float u = t * numSections - currPt;
        Vector3 a = path[currPt];
        Vector3 b = path[currPt + 1];
        Vector3 c = path[currPt + 2];
        Vector3 d = path[currPt + 3];
        return 0.5f * ((-a + 3f * b - 3f * c + d) * (u * u * u) + (2f * a - 5f * b + 4f * c - d) * (u * u) + (-a + c) * u + 2f * b);
    }

    Vector3[] CreatePoints(Vector3[] path)  //using interpolation method calculating the path along the path points
    {
        Vector3[] pathPositions;
        Vector3[] newPathPos;
        int dist = 2;
        pathPositions = path;
        newPathPos = new Vector3[pathPositions.Length + dist];
        Array.Copy(pathPositions, 0, newPathPos, 1, pathPositions.Length);
        newPathPos[0] = newPathPos[1] + (newPathPos[1] - newPathPos[2]);
        newPathPos[newPathPos.Length - 1] = newPathPos[newPathPos.Length - 2] + (newPathPos[newPathPos.Length - 2] - newPathPos[newPathPos.Length - 3]);
        if (newPathPos[1] == newPathPos[newPathPos.Length - 2])
        {
            Vector3[] LoopSpline = new Vector3[newPathPos.Length];
            Array.Copy(newPathPos, LoopSpline, newPathPos.Length);
            LoopSpline[0] = LoopSpline[LoopSpline.Length - 3];
            LoopSpline[LoopSpline.Length - 1] = LoopSpline[2];
            newPathPos = new Vector3[LoopSpline.Length];
            Array.Copy(LoopSpline, newPathPos, LoopSpline.Length);
        }
        return (newPathPos);
    }
}