using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]

public class CarController : MonoBehaviour
{
    [SerializeField] private CarData carData;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Controller controls;

    private Vector2 moveInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb =  GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = carData.CarSprite;
        controls = new Controller();
    }

    private void OnEnable()
    {
        controls.Enable();
        controls.Player.Movement.performed += MovePlayer;
        controls.Player.Movement.canceled += MovePlayer;
    }

    private void OnDisable()
    {
        controls.Disable();
        controls.Player.Movement.performed -= MovePlayer;
        controls.Player.Movement.canceled -= MovePlayer;
    }

    public void MovePlayer(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        rb.MoveRotation(rb.rotation - carData.TurnSpeed * moveInput.x * Time.fixedDeltaTime);
        rb.MovePosition(rb.position + (Vector2)transform.up * carData.MoveSpeed * moveInput.y * Time.fixedDeltaTime);
    }
}
