using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class ClownEffects : MonoBehaviour
{
    [Header("Efectos del Payaso")]
    [Tooltip("Segundos mínimos entre un efecto y el siguiente")]
    public float minTimeBetweenEffects = 5f;

    [Tooltip("Segundos máximos entre un efecto y el siguiente")]
    public float maxTimeBetweenEffects = 15f;

    [Tooltip("Segundos antes del primer efecto, al aparecer")]
    public float firstEffectDelay = 3f;

    [Header("Debug (solo para ver)")]
    [SerializeField] private float timer;
    [SerializeField] private List<ScreenEffects.Effect> myEffects = new List<ScreenEffects.Effect>();

    private Health health;
    private bool isDead;

    private void Awake()
    {
        health = GetComponent<Health>();

        // Al morir, se apagan sus efectos
        health.OnDeath.AddListener(HandleDeath);
    }

    private void Start()
    {
        timer = firstEffectDelay;
    }

    private void Update()
    {
        if (isDead || ScreenEffects.Instance == null) return;

        // Quitar de la lista los efectos que ya terminaron sus 10 s
        myEffects.RemoveAll(effect => !ScreenEffects.Instance.IsActive(effect));

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        // Lanzar un efecto que no esté activo (cada uno con su propio temporizador)
        if (ScreenEffects.Instance.PlayRandomAvailable(out ScreenEffects.Effect chosen))
            myEffects.Add(chosen);

        timer = Random.Range(minTimeBetweenEffects, maxTimeBetweenEffects);
    }

    // Muerte: la pantalla vuelve a la normalidad

    private void HandleDeath()
    {
        isDead = true;
        StopMyEffects();
    }

    // Por si se destruye sin morir (reiniciar o volver al menú)
    private void OnDestroy()
    {
        StopMyEffects();
    }

    private void StopMyEffects()
    {
        if (ScreenEffects.Instance != null)
        {
            foreach (ScreenEffects.Effect effect in myEffects)
                ScreenEffects.Instance.Stop(effect);
        }
        myEffects.Clear();
    }
}