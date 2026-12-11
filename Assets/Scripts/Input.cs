using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Controller : MonoBehaviour
{
    private Volt_Actions playerInput;
    public Volt_Actions.OnFootActions onFoot;
    private PlayerMove move;
    
    

    void Awake()
    {
        playerInput = new Volt_Actions();
        onFoot = playerInput.onFoot;
        move = GetComponent<PlayerMove>();
        onFoot.Jump.performed += ctx => move.Jump();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        move.walkMove(onFoot.move.ReadValue<Vector2>());
    }
    private void OnEnable()
    {
        onFoot.Enable();
    } 
    
    private void OnDisable()
    {
        onFoot.Disable();
    }
}
