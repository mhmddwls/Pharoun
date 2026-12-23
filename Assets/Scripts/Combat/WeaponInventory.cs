
using UnityEngine;

public class WeaponInventory : MonoBehaviour
{
    [System.Serializable]
    public class WeaponData
    {
        public string weaponName;
        public float damage;
        public float range;
        public float fireRate;
        public int magazineSize;
        public int ammo;
        public int reserveAmmo;
    }

    public WeaponData[] weapons =
    {
        new WeaponData {
            weaponName = "Pistol",
            damage = 25,
            range = 30,
            fireRate = 0.35f,
            magazineSize = 12,
            ammo = 12,
            reserveAmmo = 60
        },
        new WeaponData {
            weaponName = "Rifle",
            damage = 35,
            range = 70,
            fireRate = 0.12f,
            magazineSize = 30,
            ammo = 30,
            reserveAmmo = 120
        },
        new WeaponData {
            weaponName = "Bow",
            damage = 50,
            range = 40,
            fireRate = 0.8f,
            magazineSize = 1,
            ammo = 1,
            reserveAmmo = 20
        }
    };

    public int selectedWeapon;
    public bool IsReloading { get; private set; }

    float nextFire;
    WeaponData Current => weapons[selectedWeapon];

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
        if (index >= 0 && index < weapons.Length)
            selectedWeapon = index;
    }

    public void Fire()
    {
        if (IsReloading || Time.time < nextFire)
            return;

        if (Current.ammo <= 0)
        {
            Reload();
            return;
        }

        nextFire = Time.time + Current.fireRate;
        Current.ammo--;

        Camera cam = Camera.main;
        if (cam == null) return;

        RaycastHit hit;

        if (Physics.Raycast(
            cam.transform.position,
            cam.transform.forward,
            out hit,
            Current.range))
        {
            Enemy enemy =
                hit.collider.GetComponentInParent<Enemy>();

            if (enemy != null)
                enemy.TakeDamage(Mathf.RoundToInt(Current.damage));
        }

        Debug.Log(Current.weaponName + " fired");
    }

    public void Reload()
    {
        if (IsReloading || Current.ammo >= Current.magazineSize ||
            Current.reserveAmmo <= 0)
            return;

        StartCoroutine(ReloadRoutine());
    }

    System.Collections.IEnumerator ReloadRoutine()
    {
        IsReloading = true;
        yield return new WaitForSeconds(1.5f);

        int needed = Current.magazineSize - Current.ammo;
        int amount = Mathf.Min(needed, Current.reserveAmmo);

        Current.ammo += amount;
        Current.reserveAmmo -= amount;

        IsReloading = false;
    }

    public void NextWeapon()
    {
        SelectWeapon((selectedWeapon + 1) % weapons.Length);
    }

    public string GetWeaponInfo()
    {
        return Current.weaponName + "  " +
            Current.ammo + "/" + Current.reserveAmmo;
    }
}
