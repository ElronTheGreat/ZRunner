using UnityEngine;

public class HealthPickup : MonoBehaviour, IPickup
{
    public void Pickup(Player player)
    {
        player.health.Heal();

        Destroy(this.gameObject);
    }
}
