using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class playerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;

    private float moveInput;
    public float speed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 10f;

    public int maxLives = 3;
    public int currentLives = 3;

    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    private bool onGround;
    private bool isFacingRight = true;

    private Vector3 respawnPoint;
    private bool isDead = false;

    public GameObject fireballPrefab;
    public Transform firePoint;

    private AudioSource audiosource;
    public AudioClip disparo;
    public AudioClip salto;
    public AudioClip golpe;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        respawnPoint = transform.position;
        currentLives = maxLives;

        audiosource = GetComponent<AudioSource>();  
    }

    void Update()
    {

        if (isDead) return;

        moveInput = Input.GetAxisRaw("Horizontal");
        float currentSpeed = Input.GetButton("Run") ? runSpeed : speed;
        rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);


        if (Input.GetButtonDown("Jump") && onGround)
        {
            PlaySound(salto);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // mejora de salto para caer con mas gravedad o al soltar la tecla de saltar
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }

        if (Input.GetButtonDown("Fire1"))
        {
            anim.SetTrigger("isShooting");
            Shoot();
            PlaySound(disparo);
        }

        anim.SetBool("isWalking", moveInput != 0 && onGround);
        anim.SetBool("isJumping", !onGround);

        if (!isFacingRight && moveInput > 0)
        {
            Flip();
        }
        else if (isFacingRight && moveInput < 0)
        {
            Flip();
        }
    }

    void Shoot()
    {
        Vector2 dir = isFacingRight ? Vector2.right : Vector2.left;
        GameObject fireball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
        fireball.GetComponent<Fireball>().SetDirection(dir);
    }
    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            onGround = true;
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            onGround = false;
        }
    }

    IEnumerator RespawnCoroutine()
    {
        isDead = true;
        currentLives--;
        //FindObjectOfType<uiController>().UpdateLives(currentLives);
        Object.FindFirstObjectByType<uiController>().UpdateLives(currentLives);

        if (currentLives <= 0)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Muerte");
            yield break;
        }

        PlaySound(golpe);
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(0.5f);
        transform.position = respawnPoint;
        isDead = false;

    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audiosource.PlayOneShot(clip);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("killzone") && !isDead)
        {
            StartCoroutine(RespawnCoroutine());
        }
    }
}