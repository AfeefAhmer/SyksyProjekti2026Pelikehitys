using UnityEngine;
using TMPro;

public class End : MonoBehaviour
{
    [SerializeField] private GameObject winText;

    private void Start()
    {
        if (winText != null)
            winText.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (winText != null)
                winText.SetActive(true);
        }
    }
}