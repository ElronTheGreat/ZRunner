using System;

[Flags]
public enum WeaponTags
{
    None = 0,
    Pistol = 1 << 0,
    Shotgun = 1 << 1,
    Rifle = 1 << 2,
    Ricochet = 1 << 3,
    Piercing = 1 << 4,
    Explosive = 1 << 5,
}