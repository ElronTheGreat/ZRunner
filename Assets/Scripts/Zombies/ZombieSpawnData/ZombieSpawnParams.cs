//final zombie params before spawn
public class ZombieSpawnParams
{
    public Zombie prefab;
    public float health;
    public float speed;
    //public EnemyTags Tags;

    public ZombieSpawnParams(ZombieConfig cfg)
    {
        prefab = cfg.zombiePrefab;
        health = cfg.BaseHealth;
        speed = cfg.BaseSpeed;
        //...
    }
}
