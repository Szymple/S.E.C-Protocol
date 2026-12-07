using System.Text;
using TMPro;
using UnityEngine;

public class ActiveEffectsHUD : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("Panel que se muestra solo si hay efectos activos")]
    public GameObject panel;

    [Tooltip("Texto con la lista de efectos")]
    public TMP_Text effectsText;

    // Nombres y colores de cada efecto (mismo orden que ScreenEffects.Effect)
    private static readonly string[] EffectNames = { "BLUR", "RAINBOW", "WAVE", "UPSIDE DOWN", "INVERTED" };
    private static readonly string[] EffectColors = { "#9FB3C8", "#FF3DB8", "#00C8FF", "#FFC83D", "#FF7A1A" };

    private readonly float[] startTimes = new float[5];
    private readonly bool[] wasActive = new bool[5];
    private readonly StringBuilder builder = new StringBuilder();

    private void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    private void Update()
    {
        ScreenEffects effects = ScreenEffects.Instance;
        if (effects == null)
        {
            if (panel != null) panel.SetActive(false);
            return;
        }

        builder.Clear();
        int activeCount = 0;

        for (int i = 0; i < EffectNames.Length; i++)
        {
            bool active = effects.IsActive((ScreenEffects.Effect)i);

            // Guardar cuándo empezó cada efecto
            if (active && !wasActive[i]) startTimes[i] = Time.time;
            wasActive[i] = active;

            if (!active) continue;

            // Segundos que le faltan
            float timeLeft = Mathf.Max(0f, effects.effectDuration - (Time.time - startTimes[i]));
            builder.Append($"<color={EffectColors[i]}>- {EffectNames[i]}</color>  {Mathf.CeilToInt(timeLeft)}s\n");
            activeCount++;
        }

        // Mostrar el panel solo si hay efectos
        if (panel != null) panel.SetActive(activeCount > 0);

        if (activeCount > 0 && effectsText != null)
            effectsText.text = "<size=70%><color=#99B3C7>ACTIVE EFFECTS</color></size>\n" + builder;
    }
}