public static class LevelServices
{
    public static Player Player { get; private set; }
    public static LevelGeneration LevelGeneration { get; private set; }
    public static ZombieManager ZombieManager { get; private set; }
    public static PickupManager PickupManager { get; private set; }
    public static bool IsInitialized { get; private set; }

    public static void Initialize(LevelContext ctx)
    {
        Player = ctx.player;
        LevelGeneration = ctx.levelGeneration;
        ZombieManager = ctx.zombieManager;
        PickupManager = ctx.pickupManager;

        IsInitialized = true;
    }
}