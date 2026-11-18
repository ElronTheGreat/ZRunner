using System;
using System.Collections.Generic;
using UnityEngine;

public class ZombieManager : MonoBehaviour
{
    public event Action<ZombieSpawnParams, ZombieSpawnRequest> OnConfigBuilding;
    public event Action<Zombie> OnZombieSpawned;
    public event Action<Zombie> OnZombieDespawned;

    [SerializeField] private ZombieConfig[] zombieConfigPool;
    private readonly List<Zombie> aliveZombies = new();

    public int AliveZombiesCount => aliveZombies.Count;
    public IReadOnlyList<Zombie> AliveZombies => aliveZombies;
    private LevelContext levelContext;

    public void Initialize(LevelContext ctx) => levelContext = ctx;

    public Zombie RequestSpawn(ZombieSpawnRequest req)
    {
        return SpawnZombie(req);
    }

    private Zombie SpawnZombie(ZombieSpawnRequest req)
    {
        var cfg = PickConfig(req);
        if (cfg == null) return null;

        var params_ = new ZombieSpawnParams(cfg);

        OnConfigBuilding?.Invoke(params_, req);

        var zombie = Instantiate(params_.prefab, req.spawnPoint);

        var ctx = new ZombieContext
        {
            zombieParams = params_,
            playerTransform = levelContext.player.transform,
            manager = this,
        };

        zombie.Initialize(ctx);
        OnZombieSpawned?.Invoke(zombie);
        return zombie;
    }

    public void Despawn(Zombie root)
    {
        if (root == null || !aliveZombies.Contains(root)) return;
        HandleDeath(root);
    }

    public void DespawnAll()
    {
        foreach (var root in aliveZombies.ToArray()) HandleDeath(root);
    }

    private ZombieConfig PickConfig(ZombieSpawnRequest req)
    {
        return zombieConfigPool.Length > 0 ? zombieConfigPool[0] : null; //TEST -> picking logic
    }

    private void HandleDeath(Zombie root)
    {
        if (!aliveZombies.Remove(root)) return;

        OnZombieDespawned?.Invoke(root);

        if (root != null) Destroy(root.gameObject);
    }
}
