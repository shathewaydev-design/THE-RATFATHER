using UnityEngine;
using UnityEngine.AI;

public class NPCRoaming : MonoBehaviour
{

    [SerializeField] private NavMeshAgent agent;

    [SerializeField] private float roamRadius = 0f;
    [SerializeField] private float minWaitTime = 2f;
    [SerializeField] private float maxWaitTime = 5f;

    private float waitTimer;

    private Vector3 startingPosition;

    private bool canMove;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get the NavMeshAgent if one wasn't assigned.
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }

        startingPosition = transform.position;

        canMove = true;

        // Wait a little before choosing the first destination.
        ChooseRandomDestination();

        
    }

    // Update is called once per frame
    void Update()
    {
        // Don't choose another destination until the NPC
        // has finished walking to its current destination.
        
        if (DialogueManager.Instance.GetIsDialogueActive() == true)
        {
            agent.isStopped = true;
            return;
        }

        CanNPCMove();

        // don't continue roaming if movement is disabled.
        if (!canMove)
        {
            return;
        }

        // now move npc
        agent.isStopped = false;
        if (!agent.pathPending && agent.remainingDistance
            <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;

            // Wait a random amount of time before moving again.
            if (waitTimer >= Random.Range(minWaitTime, maxWaitTime))
            {
                ChooseRandomDestination();
            }
        }
    }


    private void CanNPCMove()
    {

        // if (DialogueManager.Instance.inDialogue)
        //     canMove = false;

        // if (!DialogueManager.Instance.inDialogue)
        //     canMove = true;

        // Debug.Log(DialogueManager.Instance.inDialogue);

        //return false;
        // check whether dialogue is active.
        //canMove = !DialogueManager.Instance.inDialogue;

        // stop the NavMeshAgent if movement isn't allowed.
        //agent.isStopped = !canMove;
    }


    private void ChooseRandomDestination()
    {

        waitTimer = 0f;

        // Choose a random point within the radius
        // of the NPC's original starting position.
        Vector2 randomCircle = Random.insideUnitCircle * roamRadius;

        Vector3 randomPosition = new Vector3(
            startingPosition.x + randomCircle.x,
            startingPosition.y,
            startingPosition.z + randomCircle.y
        );

        // Find a valid point on the NavMesh near that position.
        if (NavMesh.SamplePosition(
            randomPosition,
            out NavMeshHit hit,
            2f,
            NavMesh.AllAreas))
        {
            // Make sure the destination is still within
            // the allowed radius of the starting position.
            Vector3 destinationOffset = hit.position - startingPosition;
            destinationOffset.y = 0f;

            if (destinationOffset.magnitude <= roamRadius)
            {
                agent.SetDestination(hit.position);
            }
        }


    }

}
