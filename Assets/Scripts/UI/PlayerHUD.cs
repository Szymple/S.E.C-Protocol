using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PlayerHUD : MonoBehaviour
{
    [Header("Vida y stamina")]
    public Slider healthBar;
    public Image healthFill;
    public TMP_Text healthText;
    public Slider staminaBar;
    public Image staminaFill;

    [Header("Parte superior")]
    public TMP_Text timeText;
    public TMP_Text nextWaveText;
    public TMP_Text waveText;
    public TMP_Text killsText;

    [Header("Armas y munición")]
    public Image[] weaponSlots;
    public TMP_Text[] weaponSlotLabels;
    public TMP_Text weaponNameText;
    public TMP_Text ammoText;
    public GameObject reloadingText;

    [Header("Colores")]
    public Color healthColor = new Color(0.17f, 0.84f, 0.48f);   // verde
    public Color lowHealthColor = new Color(0.95f, 0.25f, 0.25f); // rojo
    public Color staminaColor = new Color(0f, 0.78f, 1f);         // cian
    public Color exhaustedColor = new Color(0.4f, 0.4f, 0.45f);   // gris
    public Color slotActiveColor = new Color(0f, 0.78f, 1f, 0.35f);
    public Color slotInactiveColor = new Color(0.05f, 0.1f, 0.15f, 0.6f);

    [Tooltip("Por debajo de este porcentaje la vida se pone roja")]
    [Range(0f, 1f)] public float lowHealthThreshold = 0.3f;

    private Health playerHealth;
    private PlayerController playerController;
    private WeaponSwitching weapons;
    private PlayerAmmo playerAmmo;
    private WaveManager waveManager;
    private GameStats gameStats;

    private void Start()
    {
        // Buscar al jugador y sus componentes
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
            playerController = player.GetComponent<PlayerController>();
            weapons = player.GetComponentInChildren<WeaponSwitching>();
            playerAmmo = player.GetComponent<PlayerAmmo>();
        }

        waveManager = FindObjectOfType<WaveManager>();
        gameStats = FindObjectOfType<GameStats>();

        // Vida: escuchar timbre y mostrar el valor inicial
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.AddListener(UpdateHealth);
            UpdateHealth(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        }

        SetupWeaponSlots();
    }

    private void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnHealthChanged.RemoveListener(UpdateHealth);
    }

    private void Update()
    {
        UpdateStamina();
        UpdateWeapons();
        UpdateTopBar();
    }

    // Vida
    private void UpdateHealth(float current, float max)
    {
        float percent = max > 0f ? current / max : 0f;
        Color color = percent <= lowHealthThreshold ? lowHealthColor : healthColor;

        if (healthBar != null) healthBar.value = percent;
        if (healthFill != null) healthFill.color = color;
        if (healthText != null)
        {
            healthText.text = $"{Mathf.CeilToInt(percent * 100f)}%";
            healthText.color = color;
        }
    }

    // Stamina
    private void UpdateStamina()
    {
        if (playerController == null || staminaBar == null) return;

        staminaBar.value = playerController.StaminaNormalized;
        if (staminaFill != null)
            staminaFill.color = playerController.IsExhausted ? exhaustedColor : staminaColor;
    }

    // Casillas de armas (una por cada arma del WeaponHolder)
    private void SetupWeaponSlots()
    {
        if (weaponSlots == null) return;

        for (int i = 0; i < weaponSlots.Length; i++)
        {
            bool exists = weapons != null && i < weapons.transform.childCount;
            weaponSlots[i].gameObject.SetActive(exists);

            if (exists && weaponSlotLabels != null && i < weaponSlotLabels.Length)
            {
                Gun gun = weapons.transform.GetChild(i).GetComponent<Gun>();
                string name = gun != null ? gun.weaponName.ToUpper() : "?";
                weaponSlotLabels[i].text = $"{i + 1}  {name}";
            }
        }
    }

    // Arma actual y munición
    private void UpdateWeapons()
    {
        if (weapons == null || weapons.CurrentGun == null) return;

        Gun gun = weapons.CurrentGun;

        if (weaponNameText != null) weaponNameText.text = gun.weaponName.ToUpper();

        if (ammoText != null)
        {
            string reserve = gun.infiniteReserve ? "∞" :
                             (playerAmmo != null ? playerAmmo.Reserve.ToString() : "0");
            ammoText.text = $"{gun.CurrentAmmo} / {reserve}";
        }

        if (reloadingText != null) reloadingText.SetActive(gun.IsReloading);

        // Resaltar la casilla del arma en uso
        int current = gun.transform.GetSiblingIndex();
        for (int i = 0; i < weaponSlots.Length; i++)
            weaponSlots[i].color = (i == current) ? slotActiveColor : slotInactiveColor;
    }

    // Tiempo, oleada y bajas
    private void UpdateTopBar()
    {
        if (gameStats != null)
        {
            float t = gameStats.TimeSurvived;
            if (timeText != null) timeText.text = $"{(int)(t / 60f):00}:{(int)(t % 60f):00}";
            if (killsText != null) killsText.text = gameStats.Kills.ToString();
        }

        if (waveManager != null)
        {
            if (waveText != null)
                waveText.text = waveManager.CurrentWave > 0 ? waveManager.CurrentWave.ToString() : "-";

            if (nextWaveText != null)
            {
                bool counting = waveManager.State == WaveManager.SpawnState.COUNTING;
                nextWaveText.gameObject.SetActive(counting);
                if (counting)
                    nextWaveText.text = $"SIGUIENTE OLEADA EN {Mathf.CeilToInt(waveManager.WaveCountdown)}";
            }
        }
    }
}