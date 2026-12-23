
using System.Collections;
using UnityEngine;

[System.Serializable]
public class WeaponData
{
    public string weaponName;
    public int damage;
    public float range;
    public float fireRate;
    public int magazineSize;
    public int ammo;
    public int reserveAmmo;

    public WeaponData(
        string name, int dmg, float weaponRange,
        float rate, int magazine, int reserve)
    {
        weaponName = name;
        damage = dmg;
        range = weaponRange;
        fireRate = rate;
        magazineSize = magazine;
        ammo = magazine;
        reserveAmmo = reserve;
    }
}

public class WeaponInventory : MonoBehaviour
{
    public WeaponData[] weapons;
    public int selectedWeapon;

    private float nextFireTime;
    private bool reloading;

    public WeaponData CurrentWeapon
    {
        get
        {
            if (weapons == null || weapons.Length == 0)
                return null;

            selectedWeapon = Mathf.Clamp(
                selectedWeapon, 0, weapons.Length - 1
            );

            return weapons[selectedWeapon];
        }
    }

    void Awake()
    {
        weapons = new WeaponData[]
        {
            new WeaponData("Ancient Sword", 35, 3f, 0.8f, 1, 0),
            new WeaponData("Pharaoh Bow", 45, 35f, 1.2f, 5, 25),
            new WeaponData("Royal Spear", 60, 12f, 1.5f, 3, 15)
        };
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectWeapon(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectWeapon(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectWeapon(2);

        if (Input.GetKeyDown(KeyCode.R))
            Reload();

        if (Input.GetKeyDown(KeyCode.F))
            Fire();
    }

    public void SelectWeapon(int index)
    {
        if (weapons == null || index < 0 ||
            index >= weapons.Length)
            return;

        selectedWeapon = index;
        reloading = false;

        StopAllCoroutines();

        Debug.Log("Selected: " + CurrentWeapon.weaponName);
    }

    public void NextWeapon()
    {
        if (weapons == null || weapons.Length == 0) return;

        SelectWeapon((selectedWeapon + 1) % weapons.Length);
    }

    public void Fire()
    {
        WeaponData weapon = CurrentWeapon;

        if (weapon == null || reloading) return;
        if (Time.time < nextFireTime) return;

        if (weapon.ammo <= 0)
        {
            Debug.Log("No ammunition! Reload.");
            return;
        }

        nextFireTime = Time.time + weapon.fireRate;
        weapon.ammo--;

        Camera cam = Camera.main;

        if (cam == null) return;

        RaycastHit hit;

        if (Physics.Raycast(
            cam.transform.position,
            cam.transform.forward,
            out hit,
            weapon.range))
        {
            Enemy enemy =
                hit.collider.GetComponentInParent<Enemy>();

            if (enemy != null)
                enemy.TakeDamage(weapon.damage);
        }
    }

    public void Reload()
    {
        if (!reloading && CurrentWeapon != null)
            StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        WeaponData weapon = CurrentWeapon;

        if (weapon == null ||
            weapon.ammo >= weapon.magazineSize ||
            weapon.reserveAmmo <= 0)
            yield break;

        reloading = true;

        Debug.Log("Reloading...");

        yield return new WaitForSeconds(1.5f);

        int needed = weapon.magazineSize - weapon.ammo;
        int amount = Mathf.Min(needed, weapon.reserveAmmo);

        weapon.ammo += amount;
        weapon.reserveAmmo -= amount;

        reloading = false;

        Debug.Log("Reload complete!");
    }

    public string GetWeaponInfo()
    {
        WeaponData weapon = CurrentWeapon;

        if (weapon == null) return "NO WEAPON";

        return weapon.weaponName +
            "\nAMMO: " + weapon.ammo +
            " / " + weapon.reserveAmmo +
            "\nDAMAGE: " + weapon.damage;
    }
}
