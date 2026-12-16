using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/WeaponConfig")]
public class WeaponConfig : ScriptableObject
{
    [Header("Identity")]
    public string id;
    public string displayName;
    public Sprite icon;
    public WeaponTags tags;

    [Header("Combat")]
    public float baseDamage = 10f;
    public float fireDelay = 0.3f;
    public int ammoCount = 10;

    [Header("Pickup")]
    public GameObject pickupPrefab;

    //Other settings...
}
