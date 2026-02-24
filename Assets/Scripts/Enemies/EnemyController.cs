using UnityEngine;
using System.Collections;
using UnityEngine.Splines;
using TMPro;

public class EnemyController : MonoBehaviour
{
    [Header("Enemy Data")]
    [SerializeField] protected int number;
    [SerializeField] private float baseSpeed = 2f;

    [Header("Spline Reference")]
    [SerializeField] protected SplineContainer splineContainer;
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private Texture2D[] enemyTextures;

    private float currentSpeed;
    protected float splineProgress = 0f;
    private Renderer enemyRenderer;
    [SerializeField] protected int damage;
    private EnemyFactory factory;

    private int timesHit = 0; //number of hits the enemy survived

    [Header("Effects")]
    [SerializeField] private GameObject deathEffectPrefab;

    [Header("Freeze Visuals")]
    [SerializeField] private GameObject freezeOverlay; // The ice block/glow child object
    [SerializeField] private float fadeDuration = 0.5f; // Duration of the fade in/out
    [Range(0f, 1f)][SerializeField] private float maxIceAlpha = 0.7f; // Maximum opacity

    private Renderer iceRenderer;
    private Material iceMaterial;    
    private void Awake()
    {
        // get reference to the ice overlay and set opacity to 0 (and disabled).
        if (freezeOverlay != null) 
        {
            iceRenderer = freezeOverlay.GetComponent<Renderer>();
            if (iceRenderer != null)
            {
                iceMaterial = iceRenderer.material; 
                SetIceAlpha(0f);
            }
            freezeOverlay.SetActive(false);
        }
    }
    void Start()
    {
        currentSpeed = baseSpeed;
        enemyRenderer = GetComponent<Renderer>();
        //if (!(this is BossController))
        //{
        //    SetColorByNumber(number);
        //}
        if (numberText != null)
        {
            numberText.text = number.ToString();
        }
    }

    protected virtual void Update()
    {
        if (splineContainer == null)
            return;

        MoveAlongSpline();
    }

    private void MoveAlongSpline()
    {
        Spline spline = splineContainer.Spline;
        float splineLength = spline.GetLength();

        splineProgress += (currentSpeed) / splineLength * Time.deltaTime;

        if (splineProgress >= 1f)
        {
            OnReachedEnd();
            return;
        }

        // Get position and rotation on the spline
        Vector3 position = splineContainer.EvaluatePosition(splineProgress);
        Vector3 tangent = splineContainer.EvaluateTangent(splineProgress);
        transform.position = position;
        if (tangent != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(tangent);
        }
    }

    private void OnReachedEnd()
    {
        NotifyFactory();
        Destroy(gameObject);
    }

    public void SetFactory(EnemyFactory enemyFactory)
    {
        factory = enemyFactory;
    }

    private void NotifyFactory()
    {
        if (factory != null)
        {
            factory.RegisterEnemyDestroyed();
            factory = null; // Prevent double notification
        }
    }

    public virtual void Initialize(SplineContainer spline, int enemyNumber, float speed)
    {
        splineContainer = spline;
        number = enemyNumber;
        baseSpeed = speed;
        currentSpeed = speed;
        splineProgress = 0f;

        if (splineContainer != null)
        {
            transform.position = splineContainer.EvaluatePosition(0f);
        }
        if (!(this is BossController))
        {
            enemyRenderer = GetComponent<Renderer>();
            SetColorByNumber(number);
            SetTextureByNumber(number);
        }
    }

    public int GetNumber() => number;
    public float GetProgress() => splineProgress;

    // Used for setting enemy number after collision in efficiency mode 
    public void SetNumber(int newNumber)
    {
        number = newNumber;
        if (numberText != null)
        {
            numberText.text = number.ToString();
        }
    }
    public void addHitCount()
    {
        timesHit++;
    }
    
    public int RewardCredits() //Reward function
    {
        // 0 hits -> 3 credits, 1 hit -> 2 credits, 2 hits -> 1 credit, 3+ hits -> no reward.
        return Mathf.Max(0, 3 - timesHit);
    }

    private void SetColorByNumber(int num)
    {
        if (enemyRenderer == null) return;
        // Calculate color based on number (0.07f is a constant, can be adjusted for more spacing between colors)
        float hue = num * 0.07f % 1f;
        Color color = Color.HSVToRGB(hue, 0.85f, 1f);
        enemyRenderer.material.color = color;
    }

    private void SetTextureByNumber(int num)
    {
        if (enemyRenderer == null || enemyTextures.Length == 0) return;
        int textureIndex = num % enemyTextures.Length;
        enemyRenderer.material.mainTexture = enemyTextures[textureIndex];
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Base"))
        {
            GameManager.Instance.TakeBaseDamage(damage);
            NotifyFactory();
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        // Safety net in case NotifyFactory wasn't called - prevents inconsistencies in enemy count
        if (factory != null && gameObject.scene.isLoaded)
        {
            NotifyFactory();
        }
    }
    public void SetSpeed(float setSpeedVal)
    {
        currentSpeed = setSpeedVal;
    }
    public void RestoreSpeed()
    {
        currentSpeed = baseSpeed;
    }

    public void SetProgress(float progress)
    {
        splineProgress = Mathf.Clamp01(progress);
    }
    public void PlayDirectionalDeathEffect(Vector3 impactDirection)
    {
        if (deathEffectPrefab != null)
        {
            // Impact direction is the direction of the projectile (that hit this enemy)
            Quaternion sprayRotation = Quaternion.LookRotation(impactDirection);
            Instantiate(deathEffectPrefab, transform.position, sprayRotation);
        }
    }

    // --- Visual Freeze Animation ---

    /// <summary>
    /// Triggers the smooth fade-in or fade-out of the ice overlay.
    /// </summary>
    public void ToggleFreezeVisual(bool isActive)
    {
        if (freezeOverlay == null || iceMaterial == null) return;

        // Stop any currently running fade to prevent flickering
        //if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);

        float targetAlpha = isActive ? maxIceAlpha : 0f;
        StartCoroutine(FadeIce(targetAlpha, isActive));
    }

    private IEnumerator FadeIce(float targetAlpha, bool activating)
    {
        //if turning, enable overlay
        if (activating) freezeOverlay.SetActive(true);

        float startAlpha = iceMaterial.color.a;
        float elapsed = 0f;

        //interpolate alpha value from 0 to maxAlpha value (or vice verca) in fade duration time
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float currentAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            SetIceAlpha(currentAlpha);
            yield return null;
        }

        SetIceAlpha(targetAlpha);

        // If we were turning it off, disable overlay
        if (!activating) freezeOverlay.SetActive(false);
    }

    private void SetIceAlpha(float alpha)
    {
        if (iceMaterial != null)
        {
            Color color = iceMaterial.color;
            color.a = alpha;
            iceMaterial.color = color;
        }
    }
}
