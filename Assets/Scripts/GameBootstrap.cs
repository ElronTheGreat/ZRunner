using System.Collections.Generic;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private Player player;
    [SerializeField] private LevelGeneration levelGeneration;
    [SerializeField] private ZombieManager zombieManager;

    private LevelContext ctx;

    private void Start() => initializeLevel();

    public void initializeLevel()
    {
        ctx = new LevelContext
        {
            player = player,
            levelGeneration = levelGeneration,
            zombieManager = zombieManager
            //...
        };

        LevelServices.Initialize(ctx);
        zombieManager.Initialize(ctx);

        //perk manager initailization...
        //...
    }
}