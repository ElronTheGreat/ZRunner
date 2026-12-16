using UnityEngine;

public class PlayerPickupCollector : MonoBehaviour
{
    private Player player;

    public void Initialize(Player player)
    {
        this.player = player;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<IPickup>(out var pickup)) return;

        pickup.Pickup(player);
    }
}
