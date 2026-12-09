using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [Tooltip("Componente X minima della direzione: evita rimbalzi quasi verticali infiniti.")]
    [SerializeField] [Range(0.1f, 0.9f)] private float minHorizontalRatio = 0.3f;

    private Rigidbody2D rb;
    private Vector2 startPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
    }

    private void Start()
    {
        Launch();
    }

    public void ResetPosition()
    {
        rb.position = startPosition;
        transform.position = startPosition;
        rb.linearVelocity = Vector2.zero;
        Launch();
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void Launch()
    {
        float speedX = Random.value < 0.5f ? -1f : 1f;
        float speedY = Random.value < 0.5f ? -1f : 1f;
        rb.linearVelocity = new Vector2(speedX, speedY).normalized * speed;
    }

    private void FixedUpdate()
    {
        Vector2 v = rb.linearVelocity;
        if (v.sqrMagnitude < 0.0001f) return;

        Vector2 dir = v.normalized;

        if (Mathf.Abs(dir.x) < minHorizontalRatio)
        {
            float signX = dir.x < 0f ? -1f : 1f;
            float signY = dir.y < 0f ? -1f : 1f;
            dir.x = signX * minHorizontalRatio;
            dir.y = signY * Mathf.Sqrt(1f - dir.x * dir.x);
        }

        rb.linearVelocity = dir * speed;
    }
}
