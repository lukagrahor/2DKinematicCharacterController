using UnityEngine;
[RequireComponent (typeof(Rigidbody2D))]
public class SimpleMove : MonoBehaviour
{
    Rigidbody2D rigidBody;
    float moveSpeed = 1.0f;
    void Start()
    {
        //Application.targetFrameRate = 10;
        rigidBody = GetComponent<Rigidbody2D> ();
    }

    void FixedUpdate()
    {
        Vector2 displacement = new(moveSpeed * Time.fixedDeltaTime, 0);
        rigidBody.MovePosition(rigidBody.position + displacement);
    }
}
