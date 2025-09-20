using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private InputActions inputActions;
    private Vector2 moveInput;
    private float speed = 5f;
    private Rigidbody2D rb;

    void Awake()
    {
        inputActions = new InputActions();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 move = new Vector3(moveInput.x, moveInput.y, 0);
        transform.Translate(move * speed * Time.deltaTime);
    }

    private void OnEnable()
    {
        // Enable action map "Player"
        inputActions.Player.Enable();

        // Đăng ký lắng nghe Move
        inputActions.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => moveInput = Vector2.zero;
    }
}
