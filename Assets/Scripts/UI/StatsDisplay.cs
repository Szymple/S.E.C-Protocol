using UnityEngine;
using TMPro;

public class StatsDisplay : MonoBehaviour
{
    [Header("Textos (los que no se usen pueden quedar vacíos)")]
    public TMP_Text subtitleText;
    public TMP_Text timeText;
    public TMP_Text killsText;
    public TMP_Text waveText;
    public TMP_Text accuracyText;
    public TMP_Text damageText;

    [Tooltip("Subtítulo. {0} = número de oleada")]
    public string subtitleFormat = "YOU FELL ON WAVE {0}";

    // Se llena cada vez que el panel aparece
    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        GameStats stats = FindObjectOfType<GameStats>();
        if (stats == null) return;

        float t = stats.TimeSurvived;
        if (timeText != null) timeText.text = $"{(int)(t / 60f):00}:{(int)(t % 60f):00}";
        if (killsText != null) killsText.text = stats.Kills.ToString();
        if (waveText != null) waveText.text = stats.WaveReached.ToString();
        if (accuracyText != null) accuracyText.text = $"{stats.Accuracy:0}%";
        if (damageText != null) damageText.text = $"{stats.DamageTaken:0}";

        if (subtitleText != null && !string.IsNullOrEmpty(subtitleFormat))
            subtitleText.text = string.Format(subtitleFormat, stats.WaveReached);
    }
}