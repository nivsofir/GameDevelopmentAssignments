using UnityEngine;

// Utility class from class (lecturer's code) - unchanged.
public class UtilityFunctions : MonoBehaviour
{
   public static bool IsAnimationFinished(Animator animator, string animationName)
   {
      if (animator ==  null) return true;

      // get current state
      AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

      if (stateInfo.IsName(animationName))
      {
         // check if state finished
         return stateInfo.normalizedTime >= 1.0f;
      }

      return true;
   }
}
