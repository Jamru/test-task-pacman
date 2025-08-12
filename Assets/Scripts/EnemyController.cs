using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    private Transform currentPoint;
    [SerializeField] private enum State {patrol, walkToPlayer}
    State currentState = State.patrol;
    private GameObject player;
    private NavMeshAgent enemy;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        enemy = GetComponent<NavMeshAgent>();
        WalkToNewPoint();
    }


    void Update()
    {
        if((transform.position - currentPoint.position).magnitude < 5f)
        {
            WalkToNewPoint();
        }
    }

    private void FixedUpdate()
    {
        float d = Vector3.Dot((player.transform.position - transform.position).normalized, transform.forward);
        RaycastHit hit;
        if (d > 0.2f
            && Physics.Raycast(transform.position, (player.transform.position - transform.position), out hit, 100f)
            && hit.transform.gameObject == player
            && currentState == State.patrol)
        {
            Invoke("DisableWalkToPlayer", 5);
            currentState = State.walkToPlayer;
        }

        if(currentState == State.walkToPlayer)
        {
            enemy.SetDestination(player.transform.position);
        }
    }

    void DisableWalkToPlayer()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, (player.transform.position - transform.position), out hit, 100f))
        {
            if (hit.transform != player)
            {
                currentState = State.patrol;
                WalkToNewPoint();
            }
            else
            {
                Invoke("DiasableWalkToPlayer", 5);
            }
        }
    }
    void WalkToNewPoint()
    {
        currentPoint = points[Random.Range(0, points.Length)];
        enemy.SetDestination(currentPoint.transform.position);
    }
}
