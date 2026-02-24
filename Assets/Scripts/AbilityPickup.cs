using UnityEngine;

public class AbilityPickup : MonoBehaviour
{
    [SerializeField] private AbilityID abilityType;
    [SerializeField] private float min_life_time = 1f;
    [SerializeField] private float max_life_time = 4f;


    [Header("Visual Animation")]
    [SerializeField] private Transform visualChild; // child with mesh renderer on it
    [SerializeField] private float pulseSpeed = 2f; // how quickly the pulse will pass
    [SerializeField] private float pulseMagnitude = 0.1f; // how strong the scaling will be, 90%-110% in this case
    private Vector3 initialScale;
    private Renderer meshRenderer;
    private Color originalEmission;    

    [Header("Glow Settings")]
    [SerializeField] private Color glowColor = Color.cyan; //default glow color
    [SerializeField] private float maxGlowIntensity = 2f;
    void Start()
    {
        float lifetime = Random.Range(min_life_time, max_life_time);
        Destroy(gameObject, lifetime); //destroy after 'x' time.


        if (visualChild != null) //set up the default attributes to animate the glow
        {
            initialScale = visualChild.localScale;
            meshRenderer = visualChild.GetComponent<Renderer>();

            if (meshRenderer != null)
            {
                Material mat = meshRenderer.material; //get initial material

                if (mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION"); //enable emission if disabled
                    
                    originalEmission = mat.GetColor("_EmissionColor");

                    // if black glow -> set default color of glow to our choosing.
                    if (originalEmission.r < 0.01f && originalEmission.g < 0.01f && originalEmission.b < 0.01f)
                    {
                        originalEmission = glowColor;
                    }
                }
                else
                {
                    Debug.LogWarning($"Shader on {visualChild.name} does not have a _EmissionColor property. Glow animation will not play.");
                }
            }
        }
    }
    void Update()
    {
        AnimateSpawnEffect();
    }

    private void AnimateSpawnEffect()
    {
        if (visualChild == null) return;

        // get a number in [-1,1] in order to adjust the scale of the object, pulseSpeed just adjusts how fast the effect is.
        float timeToSinWithSpeed = Mathf.Sin(Time.time * pulseSpeed);
        // pulse magnitude is < 1 (0.1 default) -> the scale of the object will vary between 90% and 110%.
        float scaleOffset = timeToSinWithSpeed* pulseMagnitude; 
        visualChild.localScale = initialScale + (Vector3.one * scaleOffset);

        if (meshRenderer != null)
        {
            float t = (timeToSinWithSpeed + 1f) * 0.5f; // map the number to [0,1].

            Color finalColor = originalEmission * (t * maxGlowIntensity); // vary the glow intensity.
            meshRenderer.material.SetColor("_EmissionColor", finalColor);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.CompareTag("PlayerProjectile"))
        {
            Destroy(gameObject);
            Destroy(other.transform.root.gameObject);                                   
            GameManager.Instance.GetAbilityToHud(abilityType); //update ability hud
        }
    }
}