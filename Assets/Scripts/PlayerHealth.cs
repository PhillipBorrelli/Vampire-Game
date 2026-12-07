using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHealth = 3;
    [SerializeField] float knockbackForce = 5f;
    [SerializeField] float invulnerabilityTime = 1f;

    int currentHealth;
    Rigidbody2D rb;
    bool isInvulnerable;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int damage, Transform enemy)
    {
        if (isInvulnerable)
        {
            return;
        }

        currentHealth -= damage;

        Debug.Log("Player Health: " + currentHealth);

        float knockbackDirection = Mathf.Sign(transform.position.x - enemy.position.x);

        rb.linearVelocity = new Vector2(
            knockbackDirection * knockbackForce,
            knockbackForce
        );

        GetComponent<PlayerMovement>().StartKnockback();

        StartCoroutine(DamageCooldown());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator DamageCooldown()
    {
        isInvulnerable = true;

        yield return new WaitForSeconds(invulnerabilityTime);

        isInvulnerable = false;
    }

    public void TakeHazardDamage(int damage, Transform hazard)
    {
        if (isInvulnerable)
        {
            return;
        }

        currentHealth -= damage;

        Debug.Log("Player Health: " + currentHealth);

        float knockbackDirection = Mathf.Sign(
            transform.position.x - hazard.position.x
        );

        rb.linearVelocity = new Vector2(
            knockbackDirection * 3f,
            4f
        );

        GetComponent<PlayerMovement>().StartKnockback();

        StartCoroutine(DamageCooldown());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        SceneManager.LoadScene("GameOver");
    }
}