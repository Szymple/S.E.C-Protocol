using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MagicProjectile : MonoBehaviour
{
    public enum SpellType { Fire, Ice, Paralyze }

    [Header("Hechizo")]
    public SpellType type = SpellType.Fire;

    [Tooltip("Daño al tocar al jugador")]
    public float damage = 15f;

    [Tooltip("Velocidad del proyectil (m/s)")]
    public float speed = 12f;

    [Tooltip("Segundos antes de desaparecer si no choca con nada")]
    public float lifeTime = 5f;

    [Header("Hielo")]
    [Tooltip("Velocidad del jugador mientras está congelado (0.5 = mitad)")]
    [Range(0f, 1f)] public float slowMultiplier = 0.5f;
    public float slowDuration = 3f;

    [Header("Paralización")]
    [Tooltip("Segundos que el jugador no se puede mover")]
    public float stunDuration = 1f;

    [Header("Colisiones")]
    [Tooltip("Capas que el hechizo atraviesa (poner la capa Enemy)")]
    public LayerMask ignoreLayers;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    private void Start()
    {
        // Se destruye solo si no choca con nada
        Destroy(gameObject, lifeTime);
    }

    // Lo llama el Mago al lanzarlo
    public void Launch(Vector3 direction)
    {
        transform.rotation = Quaternion.LookRotation(direction);
        rb.velocity = direction.normalized * speed;
    }

    // Choque
    private void OnTriggerEnter(Collider other)
    {
        // Ignorar orbes y otros triggers
        if (other.isTrigger) return;

        // Ignorar al Mago y a los demás enemigos
        if ((ignoreLayers.value & (1 << other.gameObject.layer)) != 0) return;

        if (other.CompareTag("Player"))
        {
            HitPlayer(other.gameObject);
        }

        // Pegó al jugador o a una pared: desaparece
        Destroy(gameObject);
    }

    // Daño y efecto del hechizo
    private void HitPlayer(GameObject player)
    {
        Health health = player.GetComponent<Health>();
        if (health != null) health.TakeDamage(damage);

        PlayerStatusEffects status = player.GetComponent<PlayerStatusEffects>();
        if (status == null) return;

        if (type == SpellType.Ice)
            status.ApplySlow(slowMultiplier, slowDuration);
        else if (type == SpellType.Paralyze)
            status.ApplyStun(stunDuration);
    }
}