using System.Collections;
using UnityEngine;
using TMPro;

public class WaveClearPopup : MonoBehaviour
{
    [Header("Aviso")]
    public GameObject popup;
    public TMP_Text titleText;
    public TMP_Text killsText;
    public TMP_Text timeText;

    [Tooltip("Segundos que se muestra el aviso")]
    public float showTime = 2.5f;

    private WaveManager waveManager;
    private GameStats gameStats;
    private int killsAtStart;
    private float timeAtStart;

    private void Start()
    {
        waveManager = FindObjectOfType<WaveManager>();
        gameStats = FindObjectOfType<GameStats>();

        if (waveManager != null)
        {
            waveManager.OnWaveStarted.AddListener(OnWaveStarted);
            waveManager.OnWaveCompleted.AddListener(OnWaveCompleted);
        }

        if (popup != null) popup.SetActive(false);
    }

    private void OnDestroy()
    {
        if (waveManager != null)
        {
            waveManager.OnWaveStarted.RemoveListener(OnWaveStarted);
            waveManager.OnWaveCompleted.RemoveListener(OnWaveCompleted);
        }
    }

    // Al volver de la pausa o la victoria, el aviso empieza oculto
    private void OnEnable()
    {
        if (popup != null) popup.SetActive(false);
    }

    // Guardar cómo empezó la oleada
    private void OnWaveStarted(int wave)
    {
        if (gameStats == null) return;
        killsAtStart = gameStats.Kills;
        timeAtStart = gameStats.TimeSurvived;
    }

    // Mostrar bajas y tiempo de esa oleada
    private void OnWaveCompleted(int wave)
    {
        if (popup == null || !isActiveAndEnabled) return;

        int kills = gameStats != null ? gameStats.Kills - killsAtStart : 0;
        float t = gameStats != null ? gameStats.TimeSurvived - timeAtStart : 0f;

        if (titleText != null) titleText.text = $"WAVE {wave} CLEAR";
        if (killsText != null) killsText.text = kills.ToString();
        if (timeText != null) timeText.text = $"{(int)(t / 60f):00}:{(int)(t % 60f):00}";

        StopAllCoroutines();
        StartCoroutine(ShowPopup());
    }

    private IEnumerator ShowPopup()
    {
        popup.SetActive(true);
        yield return new WaitForSeconds(showTime);
        popup.SetActive(false);
    }
}