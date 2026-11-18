using UnityEngine;

public class ZombieSpawnPoint : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float spawnChangeWeight = 0.5f;
    [SerializeField, Range(0f, 1f)] private float zombieDifficultyWeight = 0.5f;

    private void Start() => RequestZombieSpawn();

    private void RequestZombieSpawn()
    {
        ZombieSpawnRequest spawnRequest = new ZombieSpawnRequest()
        {
            spawnPoint = this.transform,
            spawnChangeWeight = this.spawnChangeWeight,
            zombieDifficultyWeight = this.zombieDifficultyWeight
        };

        LevelServices.ZombieManager.RequestSpawn(spawnRequest);
    }

    //Zombie Spawn Point
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector2(1f, 1f));
    }
}
