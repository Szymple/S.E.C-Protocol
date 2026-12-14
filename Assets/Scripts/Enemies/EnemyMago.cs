using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class EnemyMago : MonoBehaviour
{
    [Header("Movimiento")]
    [Tooltip("Velocidad caminando (GDD: estático / movimiento bajo)")]
    public float moveSpeed = 1f;

    [Tooltip("Si ve al jugador a esta distancia o menos, se detiene")]
    public float stopDistance = 14f;

    [Tooltip("Qué tan rápido gira hacia el jugador cuando está quieto")]
    public float turnSpeed = 6f;

    [Header("Hechizos")]
    [Tooltip("Prefabs de hechizos: fuego, hielo y paralización. Elige uno al azar")]
    public MagicProjectile[] spellPrefabs;

    [Tooltip("Distancia máxima a la que lanza hechizos")]
    public float attackRange = 18f;

    [Tooltip("Segundos entre hechizo y hechizo")]
    public float castCooldown = 2.5f;

    [Tooltip("Desde dónde salen los hechizos (el hijo FirePoint)")]
    public Transform firePoint;

    [Tooltip("Con qué capas revisa si ve al jugador. Quitar la capa Enemy")]
    public LayerMask hitMask = ~0;

    [Header("Muerte")]
    [Tooltip("Segundos antes de desaparecer al morir")]
    public float deathDelay = 0.3f;

    // ESTADO de la IA
    [Header("Debug (solo para ver)")]
    [SerializeField] private State _state = State.Chase;

    private enum State { Chase, Attack, Dead }

    // componentes propios
    private NavMeshAgent _agent;
    private Health _health;
    private EnemyAnimator _enemyAnimator; // animaciones del modelo

    // jugador
    private Transform _player;
    private Collider _playerCollider;
    private Health _playerHealth;

    // temporizadores
    private float _castTimer;
    private float _repathTimer;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _health = GetComponent<Health>();

        // tomar el script de animaciones
        _enemyAnimator = GetComponent<EnemyAnimator>();

        // Escuchar el "timbre" de muerte de mi propia vida
        _health.OnDeath.AddListener(HandleDeath);
    }

    private void Start()
    {
        _agent.speed = moveSpeed;
        _agent.stoppingDistance = 0f;

        // Primer hechizo un poco después de aparecer
        _castTimer = castCooldown;

        // Encontrar al jugador UNA vez y guardar la referencia
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            _player = playerObj.transform;
            _playerCollider = playerObj.GetComponent<Collider>();
            _playerHealth = playerObj.GetComponent<Health>();
        }
        else
        {
            Debug.LogWarning("EnemyMago: no encontré al jugador (tag Player).");
        }
    }

    private void Update()
    {
        if (_state == State.Dead) return;

        // Sin jugador, o jugador muerto: quedarse quieto
        if (_player == null || (_playerHealth != null && _playerHealth.IsDead))
        {
            StopMoving();
            return;
        }

        // ENTRADAS
        float distance = Vector3.Distance(transform.position, _player.position);
        bool canSeePlayer = distance <= attackRange && HasLineOfSight();

        // ACCIONES
        UpdateMovement(distance, canSeePlayer);
        UpdateCasting(canSeePlayer);
    }

    // MOVIMIENTO

    private void UpdateMovement(float distance, bool canSeePlayer)
    {
        if (canSeePlayer && distance <= stopDistance)
        {
            _state = State.Attack;
            StopMoving();
            FacePlayer();
        }
        else
        {
            _state = State.Chase;
            ChasePlayer();
        }
    }

    private void ChasePlayer()
    {
        if (!_agent.isOnNavMesh) return;
        _agent.isStopped = false;

        // recalcular el camino cada 0.2 s (no en cada frame, para ahorrar)
        _repathTimer -= Time.deltaTime;
        if (_repathTimer <= 0f)
        {
            _agent.SetDestination(_player.position);
            _repathTimer = 0.2f;
        }
    }

    private void StopMoving()
    {
        if (_agent.isOnNavMesh) _agent.isStopped = true;
    }

    private void FacePlayer()
    {
        Vector3 dir = _player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) return;

        Quaternion target = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * turnSpeed);
    }

    // HECHIZOS

    private void UpdateCasting(bool canSeePlayer)
    {
        if (_castTimer > 0f) _castTimer -= Time.deltaTime;

        if (canSeePlayer && _castTimer <= 0f)
        {
            CastSpell();
            _castTimer = castCooldown;
        }
    }

    private void CastSpell()
    {
        if (spellPrefabs == null || spellPrefabs.Length == 0) return;

        // Elegir un hechizo al azar
        MagicProjectile prefab = spellPrefabs[Random.Range(0, spellPrefabs.Length)];
        if (prefab == null) return;

        // animación de lanzar hechizo
        if (_enemyAnimator != null) _enemyAnimator.PlayAttack();

        Vector3 origin = GetFireOrigin();
        Vector3 direction = GetPlayerAimPoint() - origin;

        // Crear el hechizo y lanzarlo hacia el jugador
        MagicProjectile spell = Instantiate(prefab, origin, Quaternion.identity);
        spell.Launch(direction);
    }

    // ¿Hay línea directa hacia el jugador (nada en medio)?
    private bool HasLineOfSight()
    {
        Vector3 origin = GetFireOrigin();
        Vector3 toPlayer = GetPlayerAimPoint() - origin;

        if (Physics.Raycast(origin, toPlayer.normalized, out RaycastHit hit, toPlayer.magnitude + 0.5f, hitMask, QueryTriggerInteraction.Ignore))
        {
            return IsPlayer(hit.transform);
        }
        return false;
    }

    private bool IsPlayer(Transform t)
    {
        return t == _player || t.IsChildOf(_player);
    }

    private Vector3 GetFireOrigin()
    {
        return firePoint != null ? firePoint.position : transform.position + Vector3.up * 1.4f;
    }

    private Vector3 GetPlayerAimPoint()
    {
        // centro de la hitbox del jugador (no sus pies)
        if (_playerCollider != null) return _playerCollider.bounds.center;
        return _player.position + Vector3.up;
    }

    // MUERTE (escucha el OnDeath de Health)

    private void HandleDeath()
    {
        _state = State.Dead;
        StopMoving();
        _agent.enabled = false;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, deathDelay);
    }

    // Círculos en la ventana Scene al seleccionar el mago:
    // amarillo = dónde se detiene, rojo = hasta dónde ataca
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}