using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private Player player;
    [SerializeField] private LevelGeneration levelGeneration;
    [SerializeField] private ZombieManager zombieManager;
    [SerializeField] private PickupManager pickupManager;

    private LevelContext ctx;

    private void Start() => initializeLevel();

    public void initializeLevel()
    {
        ctx = new LevelContext
        {
            player = player,
            levelGeneration = levelGeneration,
            zombieManager = zombieManager,
            pickupManager = pickupManager
            //...
        };

        LevelServices.Initialize(ctx);
        zombieManager.Initialize(ctx);
        pickupManager.Initialize(ctx);

        //perk manager initailization...
        //...
    }
}