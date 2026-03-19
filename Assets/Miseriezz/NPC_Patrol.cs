using UnityEngine;
using UnityEngine.AI;

public class NPC_Patrol : MonoBehaviour
{
    public Transform[] waypoints; // “очки, по которым будем ходить
    private int currentPoint = 0;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GoToNextPoint();
    }

    void Update()
    {
        // ≈сли NPC дошел до точки (осталось меньше 0.5 метра)
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNextPoint();
        }
    }

    void GoToNextPoint()
    {
        if (waypoints.Length == 0) return;

        // ƒаем команду автопилоту идти к следующей точке
        agent.destination = waypoints[currentPoint].position;

        // ѕереходим к следующей точке в списке (и по кругу)
        currentPoint = (currentPoint + 1) % waypoints.Length;
    }
}