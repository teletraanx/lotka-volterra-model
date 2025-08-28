using UnityEngine;
using UnityEngine.AI;

public class WanderingAI : MonoBehaviour
{
    [Header("Wander Settings")]
    public float wanderRadius = 15f;
    public float wanderTimer = 3f;

    private NavMeshAgent agent;
    private float timer;

    private void OnEnable()
    {
        agent = GetComponent<NavMeshAgent>();
        timer = wanderTimer;

        PickNewDestination(); // start moving immediately
    }

    private void Update()
    {
        timer += Time.deltaTime;

        bool reached =
            !agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance;

        if (timer >= wanderTimer || reached)
        {
            PickNewDestination();
            timer = 0f;
        }
    }

    private void PickNewDestination()
    {
        Vector3 newPos = RandomNavSphere(transform.position, wanderRadius, NavMesh.AllAreas);
        agent.SetDestination(newPos);
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int areaMask)
    {
        // Random on XZ plane (good for flat levels)
        Vector2 r = Random.insideUnitCircle * dist;
        Vector3 candidate = new Vector3(origin.x + r.x, origin.y, origin.z + r.y);

        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, dist, areaMask))
            return hit.position;

        return origin; // fallback if nothing nearby
    }
}
