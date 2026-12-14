using UnityEngine;

public class Orb : MonoBehaviour
{
    public enum OrbType { Ammo, Health }

    [Header("Tipo y efecto")]
    public OrbType type = OrbType.Ammo;

    [Tooltip("Balas que da el orbe de munición")]
    public int ammoAmount = 25;

    [Tooltip("Porcentaje de vida que cura (0.2 = 20%)")]
    [Range(0f, 1f)] public float healPercent = 0.2f;

    [Header("Duración")]
    [Tooltip("Segundos antes de desaparecer si nadie lo recoge")]
    public float lifeTime = 20f;

    [Header("Animación")]
    public float rotateSpeed = 90f;
    public float bobHeight = 0.15f;
    public float bobSpeed = 2f;

    // Cuántos orbes hay en el mapa (compartido por todos los orbes)
    public static int ActiveCount { get; private set; }

    private Vector3 startPosition;

    private void OnEnable()
    {
        ActiveCount++;
    }

    // También se llama cuando el orbe se destruye
    private void OnDisable()
    {
        ActiveCount--;
    }

    private void Start()
    {
        startPosition = transform.position;

        // Se destruye solo si nadie lo recoge
        Destroy(gameObject, lifeTime);
    }

    // Girar y flotar para que se note
    private void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    // Recoger el orbe
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (type == OrbType.Ammo)
        {
            PlayerAmmo ammo = other.GetComponent<PlayerAmmo>();
            if (ammo == null) return;
            ammo.AddAmmo(ammoAmount);
        }
        else
        {
            Health health = other.GetComponent<Health>();
            if (health == null || health.IsDead) return;
            health.HealPercent(healPercent);
        }

        // Sonido de recoger
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPickup();

        Destroy(gameObject);
    }
}