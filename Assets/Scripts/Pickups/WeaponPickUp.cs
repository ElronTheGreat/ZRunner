using UnityEngine;

public class WeaponPickup : MonoBehaviour, IPickup
{
    [SerializeField] private WeaponConfig testConfig;

    public void Pickup(Player player)
    {
        player.weaponHandler.EquipWeapon(testConfig);

        Destroy(this.gameObject);
    }
}
