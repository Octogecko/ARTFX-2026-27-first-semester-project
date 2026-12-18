#define USE_LIGHT2D
using UnityEngine;
#if USE_LIGHT2D
using UnityEngine.Rendering.Universal;
#endif

public class FlameLight : MonoBehaviour
{
#if USE_LIGHT2D
    private Light2D flame;
#else
    private Light flame;
#endif

    [Header("Intensité")]
    [SerializeField] private float minIntensity = 0.8f;
    [SerializeField] private float maxIntensity = 1.4f;

    [Header("Couleur")]
    [SerializeField] private Color colorA = new Color(0.12f, 0.79f, 0.23f);
    [SerializeField] private Color colorB = new Color(0.66f, 1f, 0.37f); 

    [Header("Vitesse")]
    [Tooltip("Vitesse du scintillement (plus haut = plus nerveux)")]
    [SerializeField] private float flickerSpeed = 6f;
    [Tooltip("Vitesse du changement de couleur")]
    [SerializeField] private float colorSpeed = 2.5f;

    [Header("Mouvement (optionnel)")]
    [Tooltip("Fait trembler légèrement la position de la lumière")]
    [SerializeField] private float positionShake = 0.05f;

    [Header("Rayon (optionnel)")]
    [Tooltip("Fait aussi varier le rayon de la lumière (0 = désactivé)")]
    [SerializeField] private float rangeVariation = 0f;

    private Vector3 startPosition;
    private float baseRange;
    private float seed;

    private void Awake()
    {
        flame = GetComponent<
#if USE_LIGHT2D
            Light2D
#else
            Light
#endif
        >();

        if (flame == null)
        {
            Debug.LogError("FlameLight : aucune light trouvée sur " + name, this);
            enabled = false;
            return;
        }

        startPosition = transform.localPosition;
        seed = Random.value * 100f; 

#if USE_LIGHT2D
        baseRange = flame.pointLightOuterRadius;
#else
        baseRange = flame.range;
#endif
    }

    private void Update()
    {
        float t = Time.time;


        float slow = Mathf.PerlinNoise(seed, t * flickerSpeed * 0.4f);
        float fast = Mathf.PerlinNoise(seed + 10f, t * flickerSpeed * 1.7f);
        float n = Mathf.Clamp01(slow * 0.65f + fast * 0.35f);

        flame.intensity = Mathf.Lerp(minIntensity, maxIntensity, n);


        float c = Mathf.PerlinNoise(seed + 20f, t * colorSpeed);
        flame.color = Color.Lerp(colorA, colorB, c);


        if (rangeVariation > 0f)
        {
            float r = baseRange + (n - 0.5f) * 2f * rangeVariation;
#if USE_LIGHT2D
            flame.pointLightOuterRadius = r;
#else
            flame.range = r;
#endif
        }

        if (positionShake > 0f)
        {
            float x = Mathf.PerlinNoise(seed + 30f, t * flickerSpeed) - 0.5f;
            float y = Mathf.PerlinNoise(seed + 40f, t * flickerSpeed) - 0.5f;
            transform.localPosition = startPosition + new Vector3(x, y, 0f) * 2f * positionShake;
        }
    }
}