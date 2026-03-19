using UnityEngine;
using UnityEngine.AI;

public class NPC_Wanderer : MonoBehaviour
{
    public float wanderRadius = 20f; // Как далеко он может уйти от текущей точки
    public float waitTime = 3f;      // Сколько секунд он стоит на месте перед новой прогулкой

    private NavMeshAgent agent;
    private float timer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        timer = waitTime;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Если пришло время идти или мы дошли до старой цели
        if (timer >= waitTime && (!agent.hasPath || agent.remainingDistance < 0.5f))
        {
            Vector3 newPos = RandomNavMeshLocation(wanderRadius);
            agent.SetDestination(newPos);
            timer = 0;
        }
    }

    // Эта функция ищет случайную точку именно на СИНЕМ полу (NavMesh)
    public Vector3 RandomNavMeshLocation(float radius)
    {
        Vector3 randomDirection = Random.insideUnitSphere * radius;
        randomDirection += transform.position;
        NavMeshHit hit;
        Vector3 finalPosition = Vector3.zero;

        // Пытаемся найти ближайшую точку на NavMesh в радиусе
        if (NavMesh.SamplePosition(randomDirection, out hit, radius, 1))
        {
            finalPosition = hit.position;
        }
        return finalPosition;
    }
}