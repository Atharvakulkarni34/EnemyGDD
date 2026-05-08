using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;
    public float speed = 1.5f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float direction = player.position.x - transform.position.x;

        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
    }
}