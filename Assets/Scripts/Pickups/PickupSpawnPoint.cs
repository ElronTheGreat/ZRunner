using UnityEngine;

public class PickupSpawnPoint : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float pickupValueWeight = 0.5f;

    private void Start() => RequestPickupSpawn();

    private void RequestPickupSpawn()
    {
        LevelServices.PickupManager.RequestSpawn(this.transform);
    }

    //Pickup Spawn Point
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector2(0.75f, 0.75f));
    }
}
