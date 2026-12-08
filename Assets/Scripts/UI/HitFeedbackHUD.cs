using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class HitFeedbackHUD : MonoBehaviour
{
    [Header("Destello de daño (bordes rojos)")]
    [Tooltip("Global Volume con un Vignette rojo (DamageVolume)")]
    public Volume damageVolume;

    [Tooltip("Intensidad máxima del borde rojo. 0.45 = más o menos un quinto de la pantalla")]
    [Range(0f, 1f)] public float maxIntensity = 0.45f;

    [Tooltip("Qué tan rápido se desvanece")]
    public float flashSpeed = 4f;

    [Tooltip("Con este daño o más, el destello sale al máximo")]
    public float strongHitDamage = 15f;

    [Tooltip("Fuerza mínima del destello con golpes pequeños (0 a 1)")]
    [Range(0f, 1f)] public float minFlashStrength = 0.4f;

    [Header("Hit marker")]
    [Tooltip("El objeto HitMarker con su Canvas Group")]
    public CanvasGroup hitMarker;

    [Tooltip("Qué tan rápido se desvanece la X")]
    public float hitMarkerFadeSpeed = 8f;

    [Tooltip("Qué tan grande aparece la X al acertar (1 = normal)")]
    public float hitMarkerPunchScale = 1.4f;

    private Health playerHealth;
    private RectTransform hitMarkerRect;
    private Vignette vignette;

    private void Start()
    {
        // Escuchar el daño del jugador
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
            if (playerHealth != null) playerHealth.OnDamaged.AddListener(OnPlayerDamaged);
        }

        // Tomar el Vignette del Volume (Talbert, 2021)
        if (damageVolume != null && damageVolume.profile.TryGet(out vignette))
        {
            vignette.intensity.overrideState = true;
            vignette.intensity.value = 0f;
        }
        else
        {
            Debug.LogWarning("HitFeedbackHUD: falta el DamageVolume o su Vignette.");
        }

        // Hit marker invisible al empezar
        if (hitMarker != null)
        {
            hitMarker.alpha = 0f;
            hitMarkerRect = hitMarker.transform as RectTransform;
        }
    }

    // Evento static de las armas: suscribirse y desuscribirse
    private void OnEnable()
    {
        Gun.OnShotHit += ShowHitMarker;
    }

    private void OnDisable()
    {
        Gun.OnShotHit -= ShowHitMarker;
    }

    private void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnDamaged.RemoveListener(OnPlayerDamaged);
    }

    private void Update()
    {
        // Destello: el borde rojo se desvanece poco a poco (Chang, 2017)
        if (vignette != null && vignette.intensity.value > 0f)
        {
            float value = Mathf.Lerp(vignette.intensity.value, 0f, flashSpeed * Time.deltaTime);
            if (value < 0.01f) value = 0f;
            vignette.intensity.value = value;
        }

        // Hit marker: se desvanece y vuelve a su tamaño
        if (hitMarker != null && hitMarker.alpha > 0f)
        {
            hitMarker.alpha = Mathf.Lerp(hitMarker.alpha, 0f, hitMarkerFadeSpeed * Time.deltaTime);
            if (hitMarker.alpha < 0.01f) hitMarker.alpha = 0f;

            if (hitMarkerRect != null)
                hitMarkerRect.localScale = Vector3.Lerp(hitMarkerRect.localScale, Vector3.one, hitMarkerFadeSpeed * Time.deltaTime);
        }
    }

    // Daño al jugador

    private void OnPlayerDamaged(float amount)
    {
        if (vignette == null) return;

        // Golpe chico = borde suave, golpe grande = borde fuerte
        float strength = Mathf.Lerp(minFlashStrength, 1f, Mathf.Clamp01(amount / strongHitDamage));
        vignette.intensity.value = maxIntensity * strength;
    }

    // Acierto del jugador

    private void ShowHitMarker()
    {
        if (hitMarker == null) return;

        hitMarker.alpha = 1f;
        if (hitMarkerRect != null) hitMarkerRect.localScale = Vector3.one * hitMarkerPunchScale;
    }
}