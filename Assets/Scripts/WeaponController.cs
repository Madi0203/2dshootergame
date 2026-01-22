using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponData currentWeapon;

    [Header("Shooting")]
    [SerializeField] private Transform firePoint;

    private float fireTimer;

    void Update()
    {
        if (currentWeapon == null) return;

        fireTimer -= Time.deltaTime;

        if (Input.GetButton("Fire1") && fireTimer <= 0f)
        {
            Shoot();
            fireTimer = 1f / currentWeapon.fireRate;
        }
    }

    void Shoot()
    {
        Instantiate(
            currentWeapon.bulletPrefab,
            firePoint.position,
            firePoint.rotation
        );
    }

    public void SetWeapon(WeaponData newWeapon)
    {
        currentWeapon = newWeapon;
    }
}
