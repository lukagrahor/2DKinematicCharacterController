using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class SimpleGravity : MonoBehaviour
{
    Rigidbody2D rigidBody;
    float gravity = -10f;
    Vector2 velocity = Vector2.zero;
    void Start()
    {
        Application.targetFrameRate = 1;
        rigidBody = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        velocity.y += gravity * Time.fixedDeltaTime;

        Vector2 displacement = velocity * Time.fixedDeltaTime;
        rigidBody.MovePosition(rigidBody.position + displacement);
    }
}
