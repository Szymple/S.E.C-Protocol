using UnityEngine;

public class PlayerStatusEffects : MonoBehaviour
{
    [Header("Debug (solo para ver)")]
    [SerializeField] private float slowMultiplier = 1f;
    [SerializeField] private float slowTimer;
    [SerializeField] private float stunTimer;
    [SerializeField] private float invertTimer; // NUEVO (Payaso)

    // Datos para el PlayerController y el HUD
    public bool IsSlowed => slowTimer > 0f;
    public bool IsStunned => stunTimer > 0f;
    public bool IsInverted => invertTimer > 0f; // NUEVO (Payaso)

    // 1 = normal, 0.5 = mitad de velocidad, 0 = no se mueve
    public float SpeedMultiplier
    {
        get
        {
            if (IsStunned) return 0f;
            if (IsSlowed) return slowMultiplier;
            return 1f;
        }
    }

    private void Update()
    {
        if (slowTimer > 0f) slowTimer -= Time.deltaTime;
        if (stunTimer > 0f) stunTimer -= Time.deltaTime;
        if (invertTimer > 0f) invertTimer -= Time.deltaTime; // NUEVO (Payaso)
    }

    // Hielo: multiplier 0.5 = camina a la mitad de velocidad
    public void ApplySlow(float multiplier, float duration)
    {
        slowMultiplier = Mathf.Clamp01(multiplier);
        slowTimer = Mathf.Max(slowTimer, duration);
    }

    // Paralización: no se puede mover ni saltar, pero sí disparar
    public void ApplyStun(float duration)
    {
        stunTimer = Mathf.Max(stunTimer, duration);
    }

    // NUEVO (Payaso): movimientos invertidos (W hacia atrás, A hacia la derecha...)
    public void ApplyInvert(float duration)
    {
        invertTimer = Mathf.Max(invertTimer, duration);
    }

    // NUEVO (Payaso): quitar solo los movimientos invertidos
    public void ClearInvert()
    {
        invertTimer = 0f;
    }

    // Quitar todos los efectos
    public void ClearEffects()
    {
        slowTimer = 0f;
        stunTimer = 0f;
        invertTimer = 0f; // NUEVO (Payaso)
    }
}