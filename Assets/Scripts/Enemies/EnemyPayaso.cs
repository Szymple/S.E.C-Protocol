using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class EnemyPayaso : MonoBehaviour
{
    [Header("Movimiento")]
    [Tooltip("Velocidad huyendo (GDD: alta velocidad). El jugador corre a 5.3")]
    public float fleeSpeed = 7f;

    [Tooltip("Si el jugador entra a esta distancia, empieza a huir")]
    public float activationRadius = 15f;

    [Tooltip("Si el jugador está a esta distancia o más, deja de huir y se queda quieto")]
    public float safeDistance = 25f;

    [Tooltip("Qué tan lejos busca cada punto de huida")]
    public float fleeDistance = 10f;

    [Tooltip("Cada cuántos segundos recalcula hacia dónde huir")]
    public float repathTime = 0.3f;

    [Header("Muerte")]
    [Tooltip("Segundos antes de desaparecer al morir")]
    public float deathDelay = 0.3f;

    // ESTADO de la IA
    [Header("Debug (solo para ver)")]
    [SerializeField] private State _state = State.Idle;

    private enum State { Idle, Flee, Dead }

    // Para el script de efectos: true mientras el jugador está cerca
    public bool IsActive => _state == State.Flee;

    // Ángulos que prueba si la dirección directa está bloqueada
    private static readonly float[] FleeAngles = { 0f, 45f, -45f, 90f, -90f, 135f, -135f };

    // componentes propios
    private NavMeshAgent _agent;
    private Health _health;

    // jugador
    private Transform _player;
    private Health _playerHealth;

    // temporizadores
    private float _repathTimer;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _health = GetComponent<Health>();

        // Escuchar el "timbre" de muerte de mi propia vida
        _health.OnDeath.AddListener(HandleDeath);
    }

    private void Start()
    {
        _agent.speed = fleeSpeed;
        _agent.stoppingDistance = 0f;

        // Encontrar al jugador UNA vez y guardar la referencia
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            _player = playerObj.transform;
            _playerHealth = playerObj.GetComponent<Health>();
        }
        else
        {
            Debug.LogWarning("EnemyPayaso: no encontré al jugador (tag Player).");
        }
    }

    private void Update()
    {
        if (_state == State.Dead) return;

        // Sin jugador, o jugador muerto: quedarse quieto
        if (_player == null || (_playerHealth != null && _playerHealth.IsDead))
        {
            _state = State.Idle;
            StopMoving();
            return;
        }

        float distance = Vector3.Distance(transform.position, _player.position);

        // ENTRADAS: cambiar de estado según la distancia
        if (_state == State.Idle && distance <= activationRadius)
            _state = State.Flee;
        else if (_state == State.Flee && distance >= safeDistance)
            _state = State.Idle;

        // ACCIONES
        if (_state == State.Flee)
            Flee();
        else
            StopMoving();
    }

    // HUIR

    private void Flee()
    {
        if (!_agent.isOnNavMesh) return;
        _agent.isStopped = false;

        // recalcular cada cierto tiempo (no en cada frame, para ahorrar)
        _repathTimer -= Time.deltaTime;
        if (_repathTimer > 0f) return;
        _repathTimer = repathTime;

        // Dirección contraria al jugador
        Vector3 awayDir = transform.position - _player.position;
        awayDir.y = 0f;
        if (awayDir.sqrMagnitude < 0.01f) awayDir = transform.forward;
        awayDir.Normalize();

        // Probar la dirección directa y, si está bloqueada, girarla
        foreach (float angle in FleeAngles)
        {
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * awayDir;
            Vector3 target = transform.position + dir * fleeDistance;

            // Buscar el punto válido del NavMesh más cercano a ese destino
            if (NavMesh.SamplePosition(target, out NavMeshHit hit, fleeDistance * 0.5f, NavMesh.AllAreas))
            {
                // Solo sirve si de verdad lo aleja del jugador
                float currentDist = Vector3.Distance(transform.position, _player.position);
                float newDist = Vector3.Distance(hit.position, _player.position);

                if (newDist > currentDist)
                {
                    _agent.SetDestination(hit.position);
                    return;
                }
            }
        }
    }

    private void StopMoving()
    {
        if (_agent.isOnNavMesh) _agent.isStopped = true;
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

    // Círculos en la ventana Scene al seleccionar el payaso:
    // amarillo = radio de activación, verde = distancia segura
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activationRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, safeDistance);
    }
}