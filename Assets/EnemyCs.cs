using UnityEngine;
using UnityEngine.AI;
public class EnemyCs:
MonoBehaviour
{
    public Transform player;
    NavMeshAgent agent;

    public float attackRange = 2f;
    public float detectionRange = 20f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer <= detectionRange)
        {
            agent.SetDestination(player.position);
        }
        else if (distanceToPlayer <= attackRange)
        {
            AttackPlayer();
        }
    }

    void AttackPlayer()
    {
        // Implement attack logic here (e.g., reduce player health)
        Debug.Log("Attacking player!");
    }
}
