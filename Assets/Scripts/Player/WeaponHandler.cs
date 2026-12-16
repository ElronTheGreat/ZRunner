using System.Collections;
using System.Net;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class WeaponHandler : MonoBehaviour
{
    [SerializeField] private LayerMask zombieHitTargetLayer;
    [SerializeField] private GameObject shotLineVisual; //TEST

    private WeaponState currentWeapon;
    private PlayerInput input;
    private PlayerState state;
    private PlayerEvents events;
    private bool inFireDelay = false;

    public void Initialize(PlayerInput inputSystem, PlayerState playerState, PlayerEvents playerEvents)
    {
        input = inputSystem;
        state = playerState;
        events = playerEvents;

        input.OnShootIntent += HandleFireIntent;
    }

    public void EquipWeapon(WeaponConfig newWeapon)
    {
        var state = WeaponState.From(newWeapon);

        //Future code for perks
        //var req = new WeaponEquipRequest { Weapon = state, Config = newWeapon };
        //events.RaiseWeaponEquipped(req);

        currentWeapon = state;

        events.RaiseOnWeaponPickUp(currentWeapon);
    }

    private void HandleFireIntent(Vector2 screenPos)
    {
        if (!TryGetZombie(screenPos, out var zombie))
            return;

        if (zombie.IsDead())
            return;

        if (currentWeapon == null || currentWeapon.ammo <= 0 || inFireDelay)
            return;

        Shoot(zombie);
    }

    private void Shoot(ZombieHealth zombie)
    {
        currentWeapon.ammo--;
        events.RaiseOnAmmoChanged(currentWeapon, currentWeapon.ammo);

        zombie.ReceiveDamage(currentWeapon.damage, Vector2.zero, 0f);

        VisualizeShot(zombie);

        FireDelay(currentWeapon.fireDelay);
    }

    private void VisualizeShot(ZombieHealth zombie) //TEST
    {
        LineRenderer newLineRenderer = Instantiate(shotLineVisual, transform.position, Quaternion.identity).GetComponent<LineRenderer>();

        newLineRenderer.SetPosition(0, transform.position);
        newLineRenderer.SetPosition(1, zombie.transform.position);

        Destroy(newLineRenderer, 0.05f);
    }

    public bool TryGetZombie(Vector2 screenPos, out ZombieHealth zombie)
    {
        var world = Camera.main.ScreenToWorldPoint(screenPos);
        var hit = Physics2D.OverlapPoint(world, zombieHitTargetLayer);
        if (hit != null && hit.TryGetComponent<ZombieHitTargetArea>(out var t))
        {
            zombie = t.GetZombieHealth();
            return zombie != null;
        }
        zombie = null;
        return false;
    }

    IEnumerator FireDelay(float delay)
    {
        inFireDelay = true;
        yield return new WaitForSeconds(delay);
        inFireDelay = false;
    }

    private void OnDisable() => input.OnShootIntent -= HandleFireIntent;
}
