using UnityEngine;
using UnityEngine.Splines;
using System.Collections;
using TMPro;
public class BossController : EnemyController
{
    [Header("Boss Behavior")]   
    private int maxHP;
    [SerializeField] private int bossDamage = 10;

    [Header("Look At Player")]
    [SerializeField] private Transform playerTransform;    

    [Header("Orbital Animation")]
    [SerializeField] private Transform ring1;
    [SerializeField] private Transform ring2;
    [SerializeField] private float ring1Speed = 50f;
    [SerializeField] private float ring2Speed = -30f;

    [Header("Visual Feedback (Hit Flash)")]
    [SerializeField] private Renderer coreRenderer;
    [SerializeField] private int coreMaterialIndex = 2; 
    [SerializeField][ColorUsage(true, true)] private Color hitColor = Color.red;
    [SerializeField] private float flashDuration = 0.2f;
    private Material coreMaterial;
    private Color originalCoreColor;
    private static readonly int EmissionColorProp = Shader.PropertyToID("_EmissionColor");

    [Header("Cluster Settings")]
    [SerializeField] private GameObject minionPrefab;
    [SerializeField] private int minionCount = 6;
    [SerializeField] private float minionStagger = 0.02f;

    public override void Initialize(SplineContainer spline, int enemyNumber, float speed)
    {
        base.Initialize(spline, enemyNumber, speed);
        maxHP = enemyNumber;
        damage = bossDamage;

        if (coreRenderer != null && coreMaterialIndex < coreRenderer.materials.Length)
        {
            // .materials (plural) creates an instance of the material so we don't edit the asset file
            coreMaterial = coreRenderer.materials[coreMaterialIndex];

            if (coreMaterial.HasProperty(EmissionColorProp))
            {
                originalCoreColor = coreMaterial.GetColor(EmissionColorProp);
            }
            else
            {
                Debug.LogWarning($"Material at index {coreMaterialIndex} on {coreRenderer.name} does not have an _EmissionColor property!");
            }
        }
        else if (coreRenderer == null)
        {
            Debug.LogError("BossController: Core Renderer is not assigned in the Inspector!");
        }        
    }

    protected override void Update()
    {
        base.Update();
        RotateOrbitals();
        LookAtPlayer();
    }
    private void RotateOrbitals()
    {
        if (ring1 != null) ring1.Rotate(Vector3.right* ring1Speed * Time.deltaTime, Space.Self);
        if (ring2 != null) ring2.Rotate(Vector3.right * ring2Speed * Time.deltaTime, Space.Self);
    }

    public void TakeBossDamage(int damageValue)
    {
        int newHP = Mathf.Max(0, number - damageValue);
        SetNumber(newHP);

        if (coreMaterial != null)
        {
            StopAllCoroutines();
            StartCoroutine(FlashCore());
        }

        if (newHP <= 0)
        {
            TriggerClusterSpawn();
            Destroy(gameObject);
            GameManager.Instance.setBossDefeatedStatus(true);
        }
    }

    private IEnumerator FlashCore()
    {
        if (coreMaterial == null) yield break;

        // Set to Red
        coreMaterial.SetColor(EmissionColorProp, hitColor);

        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            // Lerp back to white/original color
            Color lerpedColor = Color.Lerp(hitColor, originalCoreColor, elapsed / flashDuration);
            coreMaterial.SetColor(EmissionColorProp, lerpedColor);
            yield return null;
        }

        coreMaterial.SetColor(EmissionColorProp, originalCoreColor);
    }

    private void LookAtPlayer()
    {
        if (playerTransform == null) //try to find it manually if reference lost
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }
        if (playerTransform != null)
        {
            Vector3 direction = playerTransform.position - transform.position;

            direction.y = 0;

            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = targetRotation;
            }
        }
    }

    private void TriggerClusterSpawn()
    {
        for (int i = 0; i < minionCount; i++)
        {
            if (minionPrefab != null)
            {
                GameObject minion = Instantiate(minionPrefab);
                EnemyController ec = minion.GetComponent<EnemyController>();
                if (ec != null)
                {
                    ec.Initialize(splineContainer, maxHP / 10, 2f);
                    float offset = (i - (minionCount / 2f)) * minionStagger;
                    ec.SetProgress(splineProgress + offset);
                }
            }
        }
    }

}