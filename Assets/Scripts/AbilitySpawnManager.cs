using UnityEngine;
using System.Collections.Generic;

public class AbilitySpawnManager : MonoBehaviour
{
    [Header("Ability Prefabs")]    
    public GameObject[] abilityPrefabs;

    [Header("Ability spawn timer")]
    [SerializeField] private float minSpawnTime = 1f;
    [SerializeField] private float maxSpawnTime = 3f;

    private float spawnTimer;
    void Start()
    {
        ResetTimer();
    }

    void Update()
    {
        if (spawnTimer > 0)
        {
            spawnTimer -= Time.deltaTime;
        }
        else
        {
            SpawnRandomAbility();
            ResetTimer();
        }
    }

    private void ResetTimer()
    {
        spawnTimer = Random.Range(minSpawnTime, maxSpawnTime);
    }

    private void SpawnRandomAbility()
    {
        if (abilityPrefabs == null || abilityPrefabs.Length == 0)
        {
            Debug.LogError("Ability Prefabs list is empty!");
            return;
        }
        
        int randomIndex = Random.Range(0, abilityPrefabs.Length); //pick random ability to spawn
        GameObject selectedPrefab = abilityPrefabs[randomIndex];

        Vector3 spawnPos = GameManager.Instance.GetRandomPosition();
        spawnPos.y += 0.5f;
        GameObject newAbility = Instantiate(selectedPrefab, spawnPos, selectedPrefab.transform.rotation);
    }
}