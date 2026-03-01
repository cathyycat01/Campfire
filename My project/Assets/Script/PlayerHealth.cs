using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int hearts = 5;

    public Image[] heartImages;   // Drag your 5 hearts here

    private void Start()
    {
        UpdateHeartsUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Spike"))
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        if (hearts > 0)
        {
            hearts--;
            UpdateHeartsUI();

            if (hearts <= 0)
            {
                Debug.Log("Player Died");
                Destroy(gameObject);
            }
        }
    }

    void UpdateHeartsUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < hearts)
                heartImages[i].enabled = true;
            else
                heartImages[i].enabled = false;
        }
    }
}