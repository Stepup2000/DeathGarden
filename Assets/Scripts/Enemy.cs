
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour, IDamagable
{
    [Header("Health")]
    [SerializeField] private int health = 100;

    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform player;
    [SerializeField] private Animator animator;

    [Header("Movement")]
    [SerializeField] private float stoppingDistance = 1.5f;
    [SerializeField] private float sampleDistance = 10f;
    [SerializeField] private float maxDistance = 10f;

    [Header("Speed")]
    [SerializeField] private float normalSpeed = 1f;
    [SerializeField] private float sprintMultiplier = 10f;
    [SerializeField] private float normalAngularSpeed = 360f;
    [SerializeField] private float sprintingAngularSpeed = 120f;

    [Header("Collision")]
    [SerializeField] private LayerMask sprintCollisionLayers;

    [Header("Recovery")]
    [SerializeField] private float fallDuration = 1f;
    [SerializeField] private float getUpDuration = 1.5f;

    private HitFlash hitFlash;

    private bool isSprinting;
    private bool isRecovering;
    private bool sprintLocked;
    private bool isDead;

    private void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (hitFlash == null)
            hitFlash = GetComponent<HitFlash>();
    }

    private void Start()
    {
        if (agent == null)
        {
            Debug.LogError("Enemy requires a NavMeshAgent!", this);
            enabled = false;
            return;
        }

        agent.stoppingDistance = stoppingDistance;
        agent.speed = normalSpeed;
    }

    private void Update()
    {
        if (isDead || isRecovering)
            return;

        if (player == null || agent == null || !agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        UpdateSprint(distance);
        UpdateMovement();
        UpdateAnimation();
    }

    private void UpdateSprint(float distance)
    {
        // Unlock sprint after getting close enough to the player.
        if (distance <= maxDistance)
            sprintLocked = false;

        // Sprint when the player is far away.
        if (!isSprinting && !sprintLocked && distance > maxDistance)
        {
            agent.angularSpeed = sprintingAngularSpeed;
            isSprinting = true;
        }

        else
            agent.angularSpeed = normalAngularSpeed;

        // Update movement speed.
        agent.speed = isSprinting
                ? normalSpeed * sprintMultiplier
                : normalSpeed;
    }

    private void UpdateMovement()
    {
        if (!NavMesh.SamplePosition(
            player.position,
            out NavMeshHit hit,
            sampleDistance,
            NavMesh.AllAreas))
        {
            return;
        }

        // Only update destination when necessary.
        if (!agent.hasPath ||
            Vector3.Distance(agent.destination, hit.position) > 0.5f)
        {
            agent.SetDestination(hit.position);
        }
    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        animator.SetFloat("Speed", agent.velocity.magnitude);
        animator.SetBool("IsSprinting", isSprinting);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead || isRecovering || !isSprinting)
            return;

        int layerMask = 1 << collision.gameObject.layer;

        if ((sprintCollisionLayers.value & layerMask) == 0)
            return;
        if (collision.gameObject.GetComponent<ThirdPersonController>())
        {
            HealthController.Instance.TakeDamage(1);
        }

        StartCoroutine(Recover());
    }


    private IEnumerator Recover()
    {
        if (isRecovering || isDead)
            yield break;

        isRecovering = true;
        isSprinting = false;
        sprintLocked = true;

        // Completely stop NavMesh movement.
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.velocity = Vector3.zero;
            agent.speed = normalSpeed;
        }

        // Completely stop Rigidbody momentum.
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Play fall animation.
        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
            animator.SetBool("IsSprinting", false);
        }

        yield return new WaitForSeconds(fallDuration);

        if (isDead)
            yield break;

        yield return new WaitForSeconds(getUpDuration);

        if (isDead)
            yield break;

        // Resume NavMesh movement.
        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = false;

        isRecovering = false;
    }


    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        health -= damage;
        TriggerFlashEffect();

        if (health <= 0)
            Die();
    }

    private void TriggerFlashEffect()
    {
        if (hitFlash != null)
            hitFlash.TriggerHitEffect();
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isSprinting = false;
        isRecovering = false;

        StopAllCoroutines();

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        Destroy(gameObject);
    }
}
