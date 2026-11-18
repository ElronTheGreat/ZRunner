using UnityEngine;

public class ZombieHitTargetArea : MonoBehaviour
{
    [SerializeField] private ZombieHealth health;
    public ZombieHealth GetZombieHealth() => health;
}
