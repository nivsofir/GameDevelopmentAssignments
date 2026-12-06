using UnityEngine;

// Shared values and helper functions for the combat scene.
public class CombatUtilities : MonoBehaviour
{
    public static string PlayerTag = "Player";
    public static string EnemyTag = "Enemy";

    // Flips a character to face left or right.
    // directionX: positive = right, negative = left.
    // deadZone: small values inside this range keep the current facing (avoids flickering).
    public static void FaceDirection(Transform target, float directionX, float originalScaleX, float deadZone)
    {
        if (target == null)
            return;

        Vector3 scale = target.localScale;

        if (directionX > deadZone)
            target.localScale = new Vector3(originalScaleX, scale.y, scale.z);
        else if (directionX < -deadZone)
            target.localScale = new Vector3(-originalScaleX, scale.y, scale.z);
    }
}
