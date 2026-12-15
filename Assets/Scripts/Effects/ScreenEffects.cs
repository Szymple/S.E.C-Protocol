using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

[RequireComponent(typeof(Volume))]
public class ScreenEffects : MonoBehaviour
{
    public enum Effect { Blur, Rainbow, Wave, UpsideDown, InvertedControls }

    [Header("Duración")]
    [Tooltip("Segundos que dura cada efecto (cada uno con su propio temporizador)")]
    public float effectDuration = 10f;

    [Tooltip("Segundos que tarda en aparecer y en irse cada efecto")]
    public float fadeTime = 1f;

    [Header("Visión borrosa (modo Bokeh)")]
    [Tooltip("Distancia de enfoque. Más bajo = todo más borroso")]
    [Range(0.1f, 5f)] public float blurFocusDistance = 0.1f;

    [Tooltip("Apertura. Más bajo = más borroso (1 = máximo)")]
    [Range(1f, 32f)] public float blurAperture = 5.5f;

    [Tooltip("Lente. Más alto = más borroso (300 = máximo)")]
    [Range(1f, 300f)] public float blurFocalLength = 300f;

    [Header("Pantalla arcoíris")]
    [Tooltip("Grados por segundo que gira el color")]
    public float rainbowSpeed = 240f;

    [Tooltip("Saturación extra (0 a 100)")]
    [Range(0f, 100f)] public float rainbowSaturation = 100f;

    [Tooltip("Contraste extra (0 a 100)")]
    [Range(0f, 100f)] public float rainbowContrast = 40f;

    [Tooltip("Imagen encima de todo, incluido el HUD (RawImage)")]
    public RawImage rainbowOverlay;

    [Tooltip("Qué tan visible es la capa arcoíris (0 a 1)")]
    [Range(0f, 1f)] public float overlayAlpha = 0.35f;

    [Tooltip("Velocidad con la que se mueven las franjas")]
    public float overlayScrollSpeed = 0.6f;

    [Tooltip("Cuántas franjas arcoíris caben en la pantalla")]
    public float overlayStripes = 2f;

    [Header("Movimiento de ola")]
    [Tooltip("Fuerza de la distorsión (0 a 1)")]
    [Range(0f, 1f)] public float waveStrength = 0.7f;

    [Tooltip("Qué tan rápido cambia la forma de la ola")]
    public float waveChaos = 1.2f;

    [Tooltip("Cuánto se mueve el centro de la ola por la pantalla (0 a 0.5)")]
    [Range(0f, 0.5f)] public float waveCenterMove = 0.35f;

    [Header("Cámara al revés")]
    [Tooltip("Cámara de Cinemachine del jugador (PlayerFollowCamera). Si está vacío, la busca sola")]
    public CinemachineVirtualCamera playerCamera;

    [Tooltip("Grados que gira la cámara (180 = de cabeza)")]
    [Range(0f, 180f)] public float upsideDownAngle = 180f;

    [Tooltip("Contenedor del HUD (HUDContent) que gira junto con la cámara")]
    public RectTransform hudContent;

    [Tooltip("Marcar si el HUD gira hacia el lado contrario que la cámara")]
    public bool invertHudRotation = false;

    // Acceso directo para el Payaso
    public static ScreenEffects Instance { get; private set; }

    // Efectos del Volume
    private DepthOfField depthOfField;
    private ColorAdjustments colorAdjustments;
    private LensDistortion lensDistortion;

    // Jugador (controles invertidos)
    private PlayerStatusEffects playerStatus;

    // Una corrutina por efecto: cada uno con su propio temporizador
    private readonly Coroutine[] running = new Coroutine[5];

    private void Awake()
    {
        Instance = this;

        // Tomar los efectos del perfil del Volume (Talbert, 2021)
        VolumeProfile profile = GetComponent<Volume>().profile;
        profile.TryGet(out depthOfField);
        profile.TryGet(out colorAdjustments);
        profile.TryGet(out lensDistortion);

        if (depthOfField == null || colorAdjustments == null || lensDistortion == null)
            Debug.LogWarning("ScreenEffects: al perfil le falta Depth of Field, Color Adjustments o Lens Distortion.");

        // Activar las propiedades que se cambian por código
        if (depthOfField != null)
        {
            depthOfField.mode.overrideState = true;
            depthOfField.focusDistance.Override(blurFocusDistance);
            depthOfField.aperture.Override(blurAperture);
            depthOfField.focalLength.Override(blurFocalLength);
        }
        if (colorAdjustments != null)
        {
            colorAdjustments.hueShift.overrideState = true;
            colorAdjustments.saturation.overrideState = true;
            colorAdjustments.contrast.overrideState = true;
        }
        if (lensDistortion != null)
        {
            lensDistortion.intensity.overrideState = true;
            lensDistortion.xMultiplier.overrideState = true;
            lensDistortion.yMultiplier.overrideState = true;
            lensDistortion.center.overrideState = true;
        }

        // Crear la textura arcoíris de la capa
        if (rainbowOverlay != null)
        {
            rainbowOverlay.texture = CreateRainbowTexture();
            rainbowOverlay.raycastTarget = false;
        }

        // Buscar la cámara del jugador si no se asignó
        if (playerCamera == null) playerCamera = FindObjectOfType<CinemachineVirtualCamera>();

        ResetAll();
    }

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerStatus = player.GetComponent<PlayerStatusEffects>();

            // Si el jugador muere, la pantalla vuelve a la normalidad
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null) playerHealth.OnDeath.AddListener(StopAll);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Lanzar efectos

    public bool IsActive(Effect effect)
    {
        return running[(int)effect] != null;
    }

    // Elige al azar un efecto que no esté activo. Devuelve false si todos están activos
    public bool PlayRandomAvailable(out Effect chosen)
    {
        List<Effect> available = new List<Effect>();
        for (int i = 0; i < running.Length; i++)
            if (running[i] == null) available.Add((Effect)i);

        chosen = Effect.Blur;
        if (available.Count == 0) return false;

        chosen = available[Random.Range(0, available.Count)];
        return Play(chosen);
    }

    public bool Play(Effect effect)
    {
        // El mismo efecto no se repite mientras está activo
        if (IsActive(effect)) return false;

        running[(int)effect] = StartCoroutine(RunEffect(effect));
        return true;
    }

    private IEnumerator RunEffect(Effect effect)
    {
        // Preparar el efecto
        if (effect == Effect.Blur && depthOfField != null)
            depthOfField.mode.value = DepthOfFieldMode.Bokeh;

        if (effect == Effect.Rainbow && rainbowOverlay != null)
            rainbowOverlay.enabled = true;

        if (effect == Effect.InvertedControls && playerStatus != null)
            playerStatus.ApplyInvert(effectDuration);

        // Semilla al azar para que cada ola sea distinta
        float seed = Random.value * 100f;

        float time = 0f;
        while (time < effectDuration)
        {
            time += Time.deltaTime;

            // Sube de 0 a 1 en fadeTime, se mantiene, y baja a 0 al final
            float fade = Mathf.Clamp01(Mathf.Min(time, effectDuration - time) / fadeTime);

            if (effect == Effect.Rainbow) UpdateRainbow(time, fade);
            else if (effect == Effect.Wave) UpdateWave(time, fade, seed);
            else if (effect == Effect.UpsideDown) UpdateUpsideDown(fade);

            yield return null;
        }

        ResetEffect(effect);
        running[(int)effect] = null;
    }

    // Arcoíris

    private void UpdateRainbow(float time, float fade)
    {
        if (colorAdjustments != null)
        {
            // Hue Shift va de -180 a 180 (Unity Technologies, 2026)
            float hue = Mathf.Repeat(time * rainbowSpeed + 180f, 360f) - 180f;
            colorAdjustments.hueShift.value = hue * fade;
            colorAdjustments.saturation.value = rainbowSaturation * fade;
            colorAdjustments.contrast.value = rainbowContrast * fade;
        }

        // Capa encima del HUD: franjas que se mueven
        if (rainbowOverlay != null)
        {
            rainbowOverlay.uvRect = new Rect(time * overlayScrollSpeed, 0f, overlayStripes, 1f);
            rainbowOverlay.color = new Color(1f, 1f, 1f, overlayAlpha * fade);
        }
    }

    // Textura de 256 colores del arcoíris (rojo → violeta → rojo)
    private Texture2D CreateRainbowTexture()
    {
        Texture2D texture = new Texture2D(256, 1);
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;

        for (int x = 0; x < texture.width; x++)
            texture.SetPixel(x, 0, Color.HSVToRGB((float)x / texture.width, 1f, 1f));

        texture.Apply();
        return texture;
    }

    // Ola caótica

    private void UpdateWave(float time, float fade, float seed)
    {
        if (lensDistortion == null) return;

        // Ruido Perlin: valores al azar pero suaves (sin saltos)
        float bulge = Noise(seed, time);            // se infla y se encoge
        float stretchX = Noise(seed + 10f, time);   // estira en horizontal
        float stretchY = Noise(seed + 20f, time);   // estira en vertical
        float moveX = Noise(seed + 30f, time);      // centro se mueve en X
        float moveY = Noise(seed + 40f, time);      // centro se mueve en Y

        lensDistortion.intensity.value = bulge * waveStrength * fade;
        lensDistortion.xMultiplier.value = Mathf.Lerp(0.2f, 1f, Mathf.Abs(stretchX));
        lensDistortion.yMultiplier.value = Mathf.Lerp(0.2f, 1f, Mathf.Abs(stretchY));
        lensDistortion.center.value = new Vector2(0.5f + moveX * waveCenterMove,
                                                  0.5f + moveY * waveCenterMove);
    }

    // Ruido Perlin pasado a un rango de -1 a 1
    private float Noise(float offset, float time)
    {
        float value = Mathf.PerlinNoise(offset, time * waveChaos);
        return Mathf.Clamp((value - 0.5f) * 2.5f, -1f, 1f);
    }

    // Cámara al revés

    private void UpdateUpsideDown(float fade)
    {
        // Dutch = giro de la cámara en grados (Unity Technologies, Cinemachine LensSettings)
        if (playerCamera != null)
            playerCamera.m_Lens.Dutch = upsideDownAngle * fade;

        // El HUD gira igual que la cámara
        if (hudContent != null)
        {
            float hudAngle = upsideDownAngle * fade;
            if (invertHudRotation) hudAngle = -hudAngle;
            hudContent.localEulerAngles = new Vector3(0f, 0f, hudAngle);
        }
    }

    // Apagar efectos

    public void Stop(Effect effect)
    {
        int i = (int)effect;
        if (running[i] != null) StopCoroutine(running[i]);
        running[i] = null;
        ResetEffect(effect);
    }

    public void StopAll()
    {
        for (int i = 0; i < running.Length; i++)
            Stop((Effect)i);
    }

    private void ResetAll()
    {
        for (int i = 0; i < running.Length; i++)
            ResetEffect((Effect)i);
    }

    // Dejar un efecto como si nunca hubiera pasado
    private void ResetEffect(Effect effect)
    {
        switch (effect)
        {
            case Effect.Blur:
                if (depthOfField != null) depthOfField.mode.value = DepthOfFieldMode.Off;
                break;

            case Effect.Rainbow:
                if (colorAdjustments != null)
                {
                    colorAdjustments.hueShift.value = 0f;
                    colorAdjustments.saturation.value = 0f;
                    colorAdjustments.contrast.value = 0f;
                }
                if (rainbowOverlay != null) rainbowOverlay.enabled = false;
                break;

            case Effect.Wave:
                if (lensDistortion != null)
                {
                    lensDistortion.intensity.value = 0f;
                    lensDistortion.xMultiplier.value = 1f;
                    lensDistortion.yMultiplier.value = 1f;
                    lensDistortion.center.value = new Vector2(0.5f, 0.5f);
                }
                break;

            case Effect.UpsideDown:
                if (playerCamera != null) playerCamera.m_Lens.Dutch = 0f;

                // HUD derecho otra vez
                if (hudContent != null) hudContent.localEulerAngles = Vector3.zero;
                break;

            case Effect.InvertedControls:
                if (playerStatus != null) playerStatus.ClearInvert();
                break;
        }
    }

    // Botones de prueba: menú ⋮ del componente (en Play)
    [ContextMenu("Prueba: visión borrosa")]
    private void DebugBlur() { Play(Effect.Blur); }

    [ContextMenu("Prueba: pantalla arcoíris")]
    private void DebugRainbow() { Play(Effect.Rainbow); }

    [ContextMenu("Prueba: movimiento de ola")]
    private void DebugWave() { Play(Effect.Wave); }

    [ContextMenu("Prueba: cámara al revés")]
    private void DebugUpsideDown() { Play(Effect.UpsideDown); }

    [ContextMenu("Prueba: controles invertidos")]
    private void DebugInverted() { Play(Effect.InvertedControls); }

    [ContextMenu("Prueba: todos los efectos juntos")]
    private void DebugAll()
    {
        for (int i = 0; i < running.Length; i++)
            Play((Effect)i);
    }

    [ContextMenu("Prueba: apagar todo")]
    private void DebugStopAll() { StopAll(); }
}