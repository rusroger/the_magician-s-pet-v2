using UnityEngine;

public class appleController : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    public float visionRange = 5f;
    public Transform target;

    private Vector3 currentTarget;
    private Rigidbody2D rb;
    private Animator anim;
    private bool isFacingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentTarget = pointB.position;
    }

    void Update()
    {
        if (target == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, target.position);

        if (distanceToPlayer <= visionRange)
        {
            MoveTowards(target.position);
        }
        else
        {
            Patrol();
        }

        Debug.DrawLine(transform.position, currentTarget, Color.red);
    }

    void MoveTowards(Vector3 destination)
    {
        float direction = destination.x - transform.position.x;
        rb.linearVelocity = new Vector2(Mathf.Sign(direction) * speed, rb.linearVelocity.y);

        // Animación
        anim.SetBool("isWalking", true);

        // Flip visual
        if (direction > 0 && !isFacingRight)
            Flip();
        else if (direction < 0 && isFacingRight)
            Flip();
    }

    void Patrol()
    {
        float distanceX = Mathf.Abs(transform.position.x - currentTarget.x);

        if (distanceX < 0.1f)
        {
            currentTarget = currentTarget == pointA.position ? pointB.position : pointA.position;
        }

        MoveTowards(currentTarget);
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerMovement player = other.GetComponent<playerMovement>();
            if (player != null)
            {
                player.StartCoroutine("RespawnCoroutine");
            }
        }
    }
}