using System.Timers;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private CharacterController controller;
    private Vector2 velocity;
    public float speed = 3f;
    public bool grounded;
    public float jumpHeight = 3f;
    public float gravity = -9.8f;
   
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }


    void Update()
    {
        grounded = controller.isGrounded;
    }
    //read player inputs and output the action
    public void walkMove(Vector2 input)
    {
        Vector2 direct = Vector2.zero;
        direct.x = input.x;
        controller.Move(transform.TransformDirection(direct) * speed * Time.deltaTime);
        velocity.y += gravity * Time.deltaTime;
        if(grounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        controller.Move(velocity * Time.deltaTime);
    }

    public void Jump()
    {
        if (grounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }
    }
}
