using UnityEngine;
using UnityEngine.Rendering;

public class DayNightRandomizer : MonoBehaviour
{
    [Header("Probabilidad")]
    [Tooltip("Probabilidad de que sea de día (0.5 = 50/50)")]
    [Range(0f, 1f)] public float dayChance = 0.5f;

    [Header("Luz principal (Directional Light)")]
    public Light sunLight;

    [Header("Día")]
    public Material daySkybox;
    public Color dayLightColor = new Color(1f, 0.96f, 0.88f);
    public float dayLightIntensity = 1.2f;
    public Vector3 dayLightRotation = new Vector3(50f, -30f, 0f);
    [Range(0f, 2f)] public float dayAmbientIntensity = 1f;

    [Header("Noche")]
    public Material nightSkybox;
    public Color nightLightColor = new Color(0.55f, 0.65f, 1f);
    public float nightLightIntensity = 0.35f;
    public Vector3 nightLightRotation = new Vector3(30f, 150f, 0f);
    [Range(0f, 2f)] public float nightAmbientIntensity = 0.45f;

    [Header("Debug (solo para ver)")]
    [SerializeField] private bool isDay;

    // Por si otro script quiere saber si es de día
    public bool IsDay => isDay;

    private void Awake()
    {
        // Al iniciar la partida: 50/50 día o noche
        Apply(Random.value < dayChance);
    }

    // Poner el cielo y la luz
    public void Apply(bool day)
    {
        isDay = day;

        // Cielo (Unity Technologies, RenderSettings.skybox)
        RenderSettings.skybox = day ? daySkybox : nightSkybox;
        RenderSettings.ambientMode = AmbientMode.Skybox;
        RenderSettings.ambientIntensity = day ? dayAmbientIntensity : nightAmbientIntensity;

        // Sol o luna
        if (sunLight != null)
        {
            sunLight.color = day ? dayLightColor : nightLightColor;
            sunLight.intensity = day ? dayLightIntensity : nightLightIntensity;
            sunLight.transform.rotation = Quaternion.Euler(day ? dayLightRotation : nightLightRotation);
            RenderSettings.sun = sunLight;
        }

        // Actualizar la luz ambiental con el cielo nuevo
        DynamicGI.UpdateEnvironment();
    }

    // Botones de prueba: menú ⋮ del componente (en Play)
    [ContextMenu("Prueba: poner día")]
    private void DebugDay() { Apply(true); }

    [ContextMenu("Prueba: poner noche")]
    private void DebugNight() { Apply(false); }
}