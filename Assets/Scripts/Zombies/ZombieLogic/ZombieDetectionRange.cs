using System;
using UnityEngine;

public class ZombieDetectionRange : MonoBehaviour
{
    public event Action<Player> playerDetectionChanged;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Player>(out Player player))
            playerDetectionChanged?.Invoke(player);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Player>(out Player player))
            playerDetectionChanged?.Invoke(null);
    }
}
