using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform target;
    public float chaseRange = 20f;
    public float attackRange = 2f;
    public float attackRate = 1f;
    private NavMeshAgent agent;
    private float nextAttack = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (target == null)
        {
            var p = GameObject.FindWithTag("Player");
            if (p) target = p.transform;
        }
    }

    void Update()
    {
        if (!target) return;

        if (!agent.isOnNavMesh) return;

        float dist = Vector3.Distance(transform.position, target.position);
        if (dist <= chaseRange)
        {
            agent.SetDestination(target.position);
            if (dist <= attackRange && Time.time >= nextAttack)
            {
                nextAttack = Time.time + 1f / attackRate;
                PlayerHealth ph = target.GetComponent<PlayerHealth>();
                if (ph != null) ph.TakeDamage(10);
            }
        }
        else
        {
            if (agent.remainingDistance < 0.5f)
            {
                Vector3 random = Random.insideUnitSphere * 8f + transform.position;
                NavMeshHit hit;
                if (NavMesh.SamplePosition(random, out hit, 2f, NavMesh.AllAreas))
                {
                    agent.SetDestination(hit.position);
                }
            }
        }
    }
}