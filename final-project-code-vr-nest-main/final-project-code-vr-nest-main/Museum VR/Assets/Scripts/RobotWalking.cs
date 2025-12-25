using UnityEngine;

public class RobotWalking : MonoBehaviour
{
    public Animator animator;
    public bool isMoving;

    //updates animator when the npc walks
    void Update()
    {
        animator.SetBool("isMoving", isMoving);
    }
}
