//Runtime instance for weapon
public class WeaponState
{
    public WeaponConfig source;
    public float damage;
    public float fireDelay;
    public int ammo;
    public int initialAmmo;
    public WeaponTags tags;

    public static WeaponState From(WeaponConfig cfg)
    {
        return new WeaponState
        {
            source = cfg,
            damage = cfg.baseDamage,
            ammo = cfg.ammoCount,
            initialAmmo = cfg.ammoCount,
            fireDelay = cfg.fireDelay,
            tags = cfg.tags,
        };
    }
}
