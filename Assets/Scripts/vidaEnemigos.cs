using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 1;
    private int currentHealth;

    private Vector3 initialPosition;
    private Animator anim;
    private Rigidbody2D rb;

    private bool wasDead = false;

    void Start()
    {
        initialPosition = transform.position;
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

    }


    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0 && !wasDead)
        {
            wasDead = true;
            gameObject.SetActive(false);
        }
    }
}
