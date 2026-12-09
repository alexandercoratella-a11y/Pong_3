using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Paddle : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float speed = 10f;
    [Tooltip("Limite massimo (in valore assoluto) raggiungibile sull'asse Y, sopra e sotto.")]
    [SerializeField] private float limitY = 4f;

    [Header("Input (binding New Input System)")]
    [SerializeField] private string upBinding = "<Keyboard>/w";
    [SerializeField] private string downBinding = "<Keyboard>/s";

    private Rigidbody2D rb;
    private InputAction upAction;
    private InputAction downAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        upAction = new InputAction("Up", InputActionType.Button, upBinding);
        downAction = new InputAction("Down", InputActionType.Button, downBinding);
    }

    private void OnEnable()
    {
        upAction.Enable();
        downAction.Enable();
    }

    private void OnDisable()
    {
        upAction.Disable();
        downAction.Disable();
    }

    private void OnDestroy()
    {
        upAction.Dispose();
        downAction.Dispose();
    }

    private void FixedUpdate()
    {
        float dir = 0f;
        if (upAction.IsPressed()) dir += 1f;
        if (downAction.IsPressed()) dir -= 1f;

        float nextY = rb.position.y + dir * speed * Time.fixedDeltaTime;
        if (nextY > limitY)
        {
            rb.position = new Vector2(rb.position.x, limitY);
            dir = 0f;
        }
        else if (nextY < -limitY)
        {
            rb.position = new Vector2(rb.position.x, -limitY);
            dir = 0f;
        }

        rb.linearVelocityX = 0f;
        rb.linearVelocityY = dir * speed;
    }
}
