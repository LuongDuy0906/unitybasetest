using UnityEngine;

public class InteractionAnimationExit : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PlayerMovement movement = animator.GetComponentInParent<PlayerMovement>();
        if (movement != null)
        {
            movement.FinishInteraction();
        }
    }
}
