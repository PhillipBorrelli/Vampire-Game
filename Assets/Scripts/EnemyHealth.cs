using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] AudioClip deathSound;
    [SerializeField] GameObject deathEffect;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ContactPoint2D contact = collision.GetContact(0);

            if (contact.normal.y < -0.5f)
            {
                if (deathSound != null)
                {
                    AudioSource.PlayClipAtPoint(deathSound, transform.position);
                }

                if (deathEffect != null)
                {
                    Instantiate(deathEffect, transform.position, Quaternion.identity);
                }

                LevelManager levelManager = FindObjectOfType<LevelManager>();

                if (levelManager != null)
                {
                    levelManager.ZombieDefeated();
                }

                Destroy(gameObject);
            }
            else
            {
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(1, transform);
                }
            }
        }
    }
}