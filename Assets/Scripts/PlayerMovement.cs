
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement = Vector2.zero;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float d = Keyboard.current.dKey.value;
        float a = Keyboard.current.aKey.value;
        float w = Keyboard.current.wKey.value;
        float s = Keyboard.current.sKey.value;

        movement = Vector2.zero;

        movement += d * Vector2.right;
        movement += a * Vector2.left;
        movement += w * Vector2.up;
        movement += s * Vector2.down;

        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(
            rb.position + movement * speed * Time.fixedDeltaTime
        );
    }
}
