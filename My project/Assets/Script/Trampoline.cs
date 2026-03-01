using UnityEngine;

public class Trampoline : MonoBehaviour
{
    public float trampolineForce = 15f;
    public AudioSource audioSource;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(Vector2.up * trampolineForce, ForceMode2D.Impulse);

                audioSource.Play(); // 🔊 PLAY SOUND
            }
        }
    }
}