using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform slidingWall;
    public List<Transform> waypoints;

    [Header("Detection")]
    public float detectionRadius = 7f;
    public float catchRadius = 1.5f;

    [Header("Patrol")]
    public float waypointTolerance = 0.5f;

    private NavMeshAgent agent;
    private int currentWaypoint = 0;
    private bool isChasing = false;
    private bool gameOver = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GoToWaypoint();
    }

    void Update()
    {
        if (gameOver) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);
        bool blocked = IsPlayerBehindWall();

        if (distToPlayer <= detectionRadius && !blocked)
        {
            isChasing = true;
        }

        if (blocked || distToPlayer > detectionRadius)
        {
            isChasing = false;
        }

        if (isChasing)
        {
            agent.SetDestination(player.position);

            Vector3 dir = (player.position - transform.position);
            dir.y = 0;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(dir),
                    Time.deltaTime * 8f);

            if (distToPlayer <= catchRadius)
                StartCoroutine(CatchPlayer());
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (waypoints.Count == 0) return;

        agent.SetDestination(waypoints[currentWaypoint].position);

        if (agent.remainingDistance < waypointTolerance && !agent.pathPending)
            currentWaypoint = (currentWaypoint + 1) % waypoints.Count;
    }

    void GoToWaypoint()
    {
        if (waypoints.Count == 0) return;
        agent.SetDestination(waypoints[currentWaypoint].position);
    }

    bool IsPlayerBehindWall()
    {
        if (slidingWall == null) return false;

        Vector3 enemyPos = transform.position;
        Vector3 playerPos = player.position;
        Vector3 wallPos = slidingWall.position;

        float minZ = Mathf.Min(enemyPos.z, playerPos.z);
        float maxZ = Mathf.Max(enemyPos.z, playerPos.z);

        bool wallBetween = wallPos.z > minZ && wallPos.z < maxZ;

        if (!wallBetween) return false;

        Vector3 dir = playerPos - enemyPos;
        if (Physics.Raycast(enemyPos + Vector3.up * 0.5f, dir.normalized, out RaycastHit hit, dir.magnitude))
        {
            if (hit.collider.gameObject.name == "SlidingWall")
                return true;
        }

        return false;
    }

    IEnumerator CatchPlayer()
    {
        gameOver = true;
        agent.SetDestination(transform.position); 
        Debug.Log("Player caught!");

        yield return new WaitForSeconds(0.5f);

        GameManager.Instance.ShowGameOver();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, catchRadius);
    }
}