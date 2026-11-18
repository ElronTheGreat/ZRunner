using UnityEngine;

//Initial ScriptableObject data for every zombie
[CreateAssetMenu(menuName = "Zombie/ZombieConfig")]
public class ZombieConfig : ScriptableObject
{
    public Zombie zombiePrefab;
    public float BaseHealth;
    public float BaseSpeed;

    //public EnemyTags Tags; tags for enemy classification
    //difficulty values
    //etc...
}
