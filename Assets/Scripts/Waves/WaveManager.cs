using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// S.E.C. Protocol - WaveManager (sistema de oleadas)
//   - Oleadas infinitas con la fórmula E(n) = 10 + (n-1) + piso((n-1)/2) + R
//   - Máximo 10 enemigos vivos a la vez (el resto espera en la cola)
//   - +2 HP a los enemigos cada 2 oleadas (Health.SetMaxHealth)
//   - Victoria al completar la oleada 10 (evento OnVictory)
//   - Cuenta muertes escuchando Health.OnDeath (en vez de buscar por tag)

public class WaveManager : MonoBehaviour
{
    public enum SpawnState { SPAWNING, WAITING, COUNTING, STOPPED }

    [Header("Enemigos")]
    [Tooltip("Prefab del enemigo (Soldado)")]
    public GameObject enemyPrefab;

    [Tooltip("Puntos de aparición (deben estar sobre el NavMesh azul)")]
    public Transform[] spawnPoints;

    [Tooltip("Enemigos por segundo al aparecer")]
    public float spawnRate = 1f;

    [Tooltip("Máximo de enemigos vivos a la vez (GDD: 10)")]
    public int maxAlive = 10;

    // NUEVO: Mago en la Cola 1 (junto al Soldado)
    [Header("Mago (Cola 1)")]
    [Tooltip("Prefab del Mago")]
    public GameObject magePrefab;

    [Tooltip("Probabilidad de que cada enemigo de la Cola 1 sea Mago (0.3 = 30%)")]
    [Range(0f, 1f)] public float mageChance = 0.3f;

    [Tooltip("Oleada desde la que aparecen Magos")]
    public int mageStartWave = 2;

    // NUEVO: Payaso en la Cola 2 (1 activo a la vez)
    [Header("Payaso (Cola 2)")]
    [Tooltip("Prefab del Payaso. Si está vacío, no aparecen payasos")]
    public GameObject clownPrefab;

    [Tooltip("Oleada desde la que aparecen payasos (GDD: 5)")]
    public int clownStartWave = 5;

    [Tooltip("Cada cuántas oleadas se suma 1 payaso (GDD: 3)")]
    public int clownWavesPerExtra = 3;

    [Header("Oleadas (GDD)")]
    [Tooltip("Descanso entre oleadas en segundos (GDD: 5)")]
    public float timeBetweenWaves = 5f;

    [Tooltip("Al completar esta oleada se gana")]
    public int victoryWave = 10;

    [Tooltip("Vida extra de los enemigos cada 2 oleadas (GDD: 2)")]
    public float healthIncrease = 2f;

    [Header("Avisos (eventos)")]
    public UnityEvent<int> OnWaveStarted;    // manda el número de oleada
    public UnityEvent<int> OnWaveCompleted;  // manda el número de oleada
    public UnityEvent OnVictory;
    public UnityEvent OnEnemyKilled;          // NUEVO (stats): cada vez que muere un enemigo

    [Header("Debug (solo para ver)")]
    [SerializeField] private SpawnState state = SpawnState.COUNTING;
    [SerializeField] private int currentWave = 0;
    [SerializeField] private int enemiesInWave;
    [SerializeField] private int spawnedThisWave;
    [SerializeField] private int killedThisWave;
    [SerializeField] private float healthBonus;        // NUEVO: vida extra que se suma a cada prefab
    [SerializeField] private int clownsInWave;          // NUEVO
    [SerializeField] private int clownsSpawnedThisWave; // NUEVO
    [SerializeField] private bool hasWon;

    private float waveCountdown;
    private int nextWave = 1;
    private int enemiesInNextWave;
    private readonly List<Health> aliveEnemies = new List<Health>();
    private readonly List<Health> aliveClowns = new List<Health>(); // NUEVO

    // Datos para el HUD y el GameManager
    public SpawnState State => state;
    public int CurrentWave => currentWave;
    public int NextWave => nextWave;
    public int EnemiesRemaining => enemiesInWave - killedThisWave;
    public float WaveCountdown => waveCountdown;
    public bool HasWon => hasWon;

    private void Start()
    {
        // NUEVO: la vida base ahora es la de cada prefab (Soldado 50, Mago 120); aquí solo se guarda el bono
        healthBonus = 0f;

        // Preparar la primera oleada
        nextWave = 1;
        enemiesInNextWave = CalculateEnemyCount(nextWave);
        waveCountdown = timeBetweenWaves;

        // Si el jugador muere, se detienen las oleadas
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null) playerHealth.OnDeath.AddListener(StopWaves);
        }
    }

    // Máquina de estados
    private void Update()
    {
        if (state == SpawnState.STOPPED) return;

        if (state == SpawnState.WAITING)
        {
            // ¿Ya mataron a todos los de esta oleada?
            if (killedThisWave >= enemiesInWave)
                WaveCompleted();
            else
                return;
        }

        if (waveCountdown <= 0f)
        {
            if (state != SpawnState.SPAWNING)
                StartCoroutine(SpawnWave());
        }
        else
        {
            waveCountdown -= Time.deltaTime;
        }
    }

    // E(n) = 10 + (n-1) + piso((n-1)/2) + R,  R al azar entre 0 y 2 (GDD)
    private int CalculateEnemyCount(int n)
    {
        int r = Random.Range(0, 3);
        return 10 + (n - 1) + (n - 1) / 2 + r;
    }

    // NUEVO: payasos de la oleada. Desde la 5: oleadas 5-7 = 1, 8-10 = 2, 11-13 = 3...
    private int CalculateClownCount(int n)
    {
        if (clownPrefab == null || n < clownStartWave) return 0;
        return 1 + (n - clownStartWave) / clownWavesPerExtra;
    }

    // Hacer aparecer la oleada de a uno (Brackeys) con máximo de vivos (GDD)
    private IEnumerator SpawnWave()
    {
        state = SpawnState.SPAWNING;

        currentWave = nextWave;
        clownsInWave = CalculateClownCount(currentWave);   // NUEVO
        enemiesInWave = enemiesInNextWave + clownsInWave;   // NUEVO: el total incluye payasos
        spawnedThisWave = 0;
        clownsSpawnedThisWave = 0;                          // NUEVO
        killedThisWave = 0;
        OnWaveStarted.Invoke(currentWave);
        Debug.Log($"Oleada {currentWave}: {enemiesInNextWave} enemigos + {clownsInWave} payasos, bono de vida +{healthBonus}"); // NUEVO

        // NUEVO: la Cola 2 (payasos) corre al mismo tiempo que la Cola 1
        if (clownsInWave > 0) StartCoroutine(SpawnClowns());

        // Cola 1: Soldados y Magos
        while (spawnedThisWave < enemiesInNextWave)
        {
            // Si ya hay el máximo vivo, esperar a que muera alguno
            while (aliveEnemies.Count >= maxAlive)
                yield return null;

            SpawnEnemy();
            yield return new WaitForSeconds(1f / spawnRate);
        }

        // NUEVO: esperar a que salgan todos los payasos
        while (clownsSpawnedThisWave < clownsInWave)
            yield return null;

        state = SpawnState.WAITING;
    }

    // NUEVO: Cola 2, solo 1 payaso activo; cuando muere aparece el siguiente (GDD)
    private IEnumerator SpawnClowns()
    {
        while (clownsSpawnedThisWave < clownsInWave)
        {
            while (aliveClowns.Count > 0)
                yield return null;

            SpawnClown();
            yield return new WaitForSeconds(1f);
        }
    }

    private void SpawnEnemy()
    {
        // NUEVO: elegir Soldado o Mago
        GameObject prefab = enemyPrefab;
        if (magePrefab != null && currentWave >= mageStartWave && Random.value < mageChance)
            prefab = magePrefab;

        // Vida de esta oleada y escuchar su muerte
        Health health = SpawnAtRandomPoint(prefab);
        health.OnDeath.AddListener(() => OnEnemyDied(health));

        aliveEnemies.Add(health);
        spawnedThisWave++;
    }

    // NUEVO
    private void SpawnClown()
    {
        Health health = SpawnAtRandomPoint(clownPrefab);
        health.OnDeath.AddListener(() => OnClownDied(health));

        aliveClowns.Add(health);
        clownsSpawnedThisWave++;
    }

    // NUEVO: crear el enemigo en un punto al azar con la vida de esta oleada
    private Health SpawnAtRandomPoint(GameObject prefab)
    {
        // Punto de aparición al azar
        Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(prefab, sp.position, sp.rotation);

        // Vida del prefab + el bono de esta oleada
        Health health = enemy.GetComponent<Health>();
        health.SetMaxHealth(health.MaxHealth + healthBonus);
        return health;
    }

    private void OnEnemyDied(Health enemy)
    {
        aliveEnemies.Remove(enemy);
        killedThisWave++;
        OnEnemyKilled.Invoke(); // NUEVO (stats): avisar que murió un enemigo
    }

    // NUEVO
    private void OnClownDied(Health clown)
    {
        aliveClowns.Remove(clown);
        killedThisWave++;
        OnEnemyKilled.Invoke();
    }

    // Fin de la oleada: aquí sube la dificultad
    private void WaveCompleted()
    {
        Debug.Log($"Oleada {currentWave} completada");
        OnWaveCompleted.Invoke(currentWave);

        state = SpawnState.COUNTING;
        waveCountdown = timeBetweenWaves;

        // Dificultad: +2 HP cada 2 oleadas (GDD)
        if (currentWave % 2 == 0)
            healthBonus += healthIncrease; // NUEVO: se suma al bono

        // Preparar la siguiente oleada con la fórmula
        nextWave = currentWave + 1;
        enemiesInNextWave = CalculateEnemyCount(nextWave);

        // Victoria al completar la oleada 10
        if (currentWave == victoryWave && !hasWon)
        {
            hasWon = true;
            state = SpawnState.STOPPED;
            OnVictory.Invoke();
            Debug.Log("¡VICTORIA!");
        }
    }

    // Para el botón "Seguir jugando" de la pantalla de victoria
    public void ContinueEndless()
    {
        if (!hasWon) return;
        state = SpawnState.COUNTING;
        waveCountdown = timeBetweenWaves;
    }

    private void StopWaves()
    {
        state = SpawnState.STOPPED;
        StopAllCoroutines();
    }

    // NUEVO: matar a todos (Cola 1 y Cola 2), para los botones de prueba
    private void KillAllAlive()
    {
        foreach (Health enemy in aliveEnemies.ToArray())
            enemy.TakeDamage(enemy.CurrentHealth);

        foreach (Health clown in aliveClowns.ToArray())
            clown.TakeDamage(clown.CurrentHealth);
    }

    // Botones de prueba: menú ⋮ del componente (en Play)
    [ContextMenu("Prueba: matar a todos los enemigos vivos")]
    private void DebugKillAll()
    {
        KillAllAlive();
    }

    [ContextMenu("Prueba: saltar a la oleada 9")]
    private void DebugJumpToWave9()
    {
        nextWave = 9;
        enemiesInNextWave = CalculateEnemyCount(nextWave);
    }

    // NUEVO: para probar el Payaso sin jugar 4 oleadas
    [ContextMenu("Prueba: saltar a la oleada 5")]
    private void DebugJumpToWave5()
    {
        nextWave = 5;
        enemiesInNextWave = CalculateEnemyCount(nextWave);
    }

    [ContextMenu("Prueba: seguir jugando después de ganar")]
    private void DebugContinue()
    {
        ContinueEndless();
    }

    [ContextMenu("Prueba: ganar ya")]
    private void DebugWinNow()
    {
        StopAllCoroutines();

        KillAllAlive();

        currentWave = victoryWave;
        WaveCompleted();
    }
}