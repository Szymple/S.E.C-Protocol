using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimator : MonoBehaviour
{
    // Referencias
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;

    // Movimiento
    [SerializeField] private float speedDamp = 0.1f;

    private bool _isDead;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (agent == null) agent = GetComponent<NavMeshAgent>();
    }

    // Velocidad
    private void Update()
    {
        if (_isDead || animator == null || agent == null) return;

        animator.SetFloat("Speed", agent.velocity.magnitude, speedDamp, Time.deltaTime);
    }

    // Ataque
    public void PlayAttack()
    {
        if (_isDead || animator == null) return;

        animator.SetTrigger("Attack");
    }

    // Muerte
    public void PlayDeath()
    {
        if (_isDead || animator == null) return;

        _isDead = true;
        animator.SetFloat("Speed", 0f);
        animator.SetTrigger("Die");
    }
}