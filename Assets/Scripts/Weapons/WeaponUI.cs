using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup weaponUI;
    [SerializeField] private Image weaponIcon;
    [SerializeField] private TMP_Text weaponAmmo;

    private PlayerEvents events;

    public void Initialize(PlayerEvents events)
    {
        this.events = events;
        this.events.OnWeaponPickUp += OnWeaponPickUp;
        this.events.OnAmmoChanged += OnAmmoChanged;
    }

    public void ShowWeapon(WeaponState weapon)
    {
        weaponUI.gameObject.SetActive(true);

        weaponIcon.sprite = weapon.source.icon;
        weaponAmmo.text = weapon.source.ammoCount.ToString();
    }

    private void OnAmmoChanged(WeaponState weapon, int ammoCount) 
        => weaponAmmo.text = ammoCount.ToString();

    private void OnWeaponPickUp(WeaponState weapon) 
        => ShowWeapon(weapon);
}
