using UnityEngine;

public class PickupManager : MonoBehaviour
{
    private LevelContext levelContext;

    [SerializeField] private GameObject[] testWeaponPickups; // -> list of available weapon configs
    [SerializeField] private GameObject testHealthPickup;

    public void Initialize(LevelContext ctx) => levelContext = ctx;

    public IPickup RequestSpawn(Transform sender) //add pickup request
    {
        //logic

        if (Random.Range(0, 2) == 1) //TEST
            return null;

        var pickupToSpawn = Random.Range(0, 2) == 1 ? testWeaponPickups[Random.Range(0, testWeaponPickups.Length)] : testHealthPickup; //TEST
        return SpawnPickup(pickupToSpawn, sender);
    }

    private IPickup SpawnPickup(GameObject pickupToSpawn, Transform sender)
    {
        var pickup = Instantiate(pickupToSpawn, sender);

        return pickup.GetComponent<IPickup>(); //TEST
    }
}
