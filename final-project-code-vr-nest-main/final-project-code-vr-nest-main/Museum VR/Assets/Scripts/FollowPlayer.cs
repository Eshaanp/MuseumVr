using UnityEngine;
using UnityEngine.AI;

public class FollowPlayer : MonoBehaviour
{

    //control logic for robot following player via Nash Mesh AI

    public Transform player;
    private NavMeshAgent agent;
    public RobotWalking robotAnimation;

    public bool followEnabled = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.isStopped = true;  
    }

    void Update()
    {
        //check is robot can follow, set the destination to player with certain disatance
        if (!followEnabled)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, player.transform.position);
        if (followEnabled && agent.stoppingDistance >= distance)
        {
            followEnabled = !followEnabled;
            robotAnimation.isMoving = !robotAnimation.isMoving;
        }


        agent.SetDestination(player.position);
    }

    public void ToggleFollow()
    {
        followEnabled = !followEnabled;
        agent.isStopped = !followEnabled;

        Debug.Log("NPC follow: " + followEnabled);
    }
}
