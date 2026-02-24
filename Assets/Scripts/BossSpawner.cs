using UnityEngine;
using UnityEngine.Splines;

public class BossSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private SplineContainer targetSpline;

    [Header("Boss Stats")]
    [SerializeField] private int bossHP = 500;
    [SerializeField] private float bossSpeed = 1f;

    public void SpawnBoss(SplineContainer overrideSpline = null)
    {
        // override spline if comes from the factory or from a unique boss scene.
        SplineContainer activeSpline = (overrideSpline != null) ? overrideSpline : targetSpline;

        if (bossPrefab == null || activeSpline == null)
        {
            Debug.LogError($"BossSpawner on {gameObject.name}: Missing Prefab or Spline Container!");
            return;
        }
        Vector3 spawnPos = activeSpline.EvaluatePosition(0f);
        GameObject bossInstance = Instantiate(bossPrefab, spawnPos, Quaternion.identity);
        BossController bossController = bossInstance.GetComponent<BossController>();
        if (bossController != null)
        {
            // Pass the correct spline, HP, and speed to the boss
            bossController.Initialize(activeSpline, bossHP, bossSpeed);

            Debug.Log($"Boss Spawned successfully on {activeSpline.name} with {bossHP} HP.");
        }
        else
        {
            Debug.LogError("The Boss Prefab is missing the BossController script!");
        }
    }
}