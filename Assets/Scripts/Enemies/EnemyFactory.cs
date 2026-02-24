using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class EnemyFactory : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private SplineContainer splineContainer;

    [Header("Enemy Settings")]
    [SerializeField] private int minNumber = 1;
    [SerializeField] private int maxNumber = 3;
    [SerializeField] private float enemySpeed = 2f;

    [Header("Wave Settings")]
    [SerializeField] private int initialEnemiesPerWave = 3;
    [SerializeField] private int enemiesIncreasePerWave = 2;
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private float timeBetweenEnemySpawns = 0.5f;
    [SerializeField] private int wavesPerLevel = 10;

    [Header("Boss Settings")]
    [SerializeField] private BossSpawner bossSpawner;
    [SerializeField] private int bossLevelThreshold = 3; // After level 3, spawn boss

    private int currentWave = 0;
    private bool isSpawningFrozen = false;
    private bool justUnfroze = false;
    private int activeEnemiesCount = 0;
    private bool isLevelActive = true;
    private float currentSpeedMultiplier = 1f;
    private int currentNumberRangeIncrease = 0;
    private bool isBossLevel = false;

    void Start()
    {
        StartCoroutine(WaveLoop());
    }

    /// <summary>
    /// Triggered by GameManager. We check the levelNumber to decide 
    /// if we spawn normal waves or the final boss.
    /// </summary>
    public void StartNewLevel(int levelNumber, float speedMultiplier, int numberRangeIncrease)
    {
        // Reset state for the new level
        this.enabled = true;
        currentWave = 0;
        currentSpeedMultiplier = speedMultiplier;
        currentNumberRangeIncrease = numberRangeIncrease;
        isLevelActive = true;

        // Check if we have reached the boss threshold
        if (levelNumber > bossLevelThreshold)
        {
            PrepareBossLevel();
            return;
        }

        isBossLevel = false;

        // Update enemy number ranges for normal level progression
        maxNumber += numberRangeIncrease;

        Debug.Log($"EnemyFactory: Starting Level {levelNumber} with speed {speedMultiplier} and max number {maxNumber}");

        // Restart wave loop for normal enemies
        StopAllCoroutines();
        StartCoroutine(WaveLoop());
    }

    private void PrepareBossLevel()
    {
        Debug.Log("EnemyFactory: Level threshold met. Preparing Boss Encounter.");
        isBossLevel = true;
        isLevelActive = false; // Disable normal wave loop
        StopAllCoroutines();

        // We trigger the boss immediately if the screen is already clear,
        // otherwise RegisterEnemyDestroyed will trigger it once count hits 0.
        if (activeEnemiesCount <= 0)
        {
            TriggerBossSpawn();
        }
    }

    private void TriggerBossSpawn()
    {
        if (bossSpawner != null)
        {          
            bossSpawner.SpawnBoss(splineContainer);
        }
        else
        {
            Debug.LogError("EnemyFactory: BossSpawner reference missing!");
        }

        // Disable normal spawning logic entirely during boss fight
        this.enabled = false;
    }

    public void RegisterEnemySpawned()
    {
        activeEnemiesCount++;
    }

    public void RegisterEnemyDestroyed()
    {
        activeEnemiesCount--;

        // Case A: Normal Level Complete
        if (!isLevelActive && !isBossLevel && activeEnemiesCount <= 0)
        {
            OnLevelComplete();
        }
        // Case B: Transitioning to Boss (waiting for screen to clear)
        else if (isBossLevel && activeEnemiesCount <= 0)
        {
            TriggerBossSpawn();
        }
    }

    private void OnLevelComplete()
    {
        Debug.Log($"All enemies cleared! Level complete.");
        GameManager.Instance.OnLevelCompleted();
    }

    public void FreezeSpawning(float duration)
    {
        StartCoroutine(FreezeSpawningCoroutine(duration));
    }

    private IEnumerator FreezeSpawningCoroutine(float duration)
    {
        isSpawningFrozen = true;
        yield return new WaitForSeconds(duration);
        isSpawningFrozen = false;
        justUnfroze = true;
    }

    private IEnumerator WaveLoop()
    {
        while (isLevelActive)
        {
            yield return StartCoroutine(SpawnWave());

            if (currentWave >= wavesPerLevel)
            {
                Debug.Log($"Completed {wavesPerLevel} waves. Waiting for all enemies to be cleared...");
                isLevelActive = false;

                if (activeEnemiesCount <= 0)
                {
                    OnLevelComplete();
                }

                yield break;
            }

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private IEnumerator SpawnWave()
    {
        currentWave++;
        int enemiesInWave = initialEnemiesPerWave + (currentWave - 1) * enemiesIncreasePerWave;

        for (int i = 0; i < enemiesInWave; i++)
        {
            while (isSpawningFrozen)
            {
                yield return null;
            }

            yield return StartCoroutine(SpawnSingleEnemy());
        }
    }

    private IEnumerator SpawnSingleEnemy()
    {
        if (enemyPrefab == null || splineContainer == null)
        {
            Debug.LogError("Enemy prefab or SplineContainer is not assigned");
            yield break;
        }

        if (justUnfroze)
        {
            justUnfroze = false;
            yield return new WaitForSeconds(timeBetweenEnemySpawns * 2f);
        }

        Vector3 spawnPos = splineContainer.EvaluatePosition(0f);
        int randomNumber = Random.Range(minNumber, maxNumber + 1);
        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        EnemyController controller = enemy.GetComponent<EnemyController>();
        if (controller != null)
        {
            float adjustedSpeed = enemySpeed * currentSpeedMultiplier;
            controller.Initialize(splineContainer, randomNumber, adjustedSpeed);
            controller.SetFactory(this);
        }

        RegisterEnemySpawned();
        yield return new WaitForSeconds(timeBetweenEnemySpawns);
    }
}