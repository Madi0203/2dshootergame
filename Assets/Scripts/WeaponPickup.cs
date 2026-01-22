using UnityEngine;

public class WeaponPickup : MonoBehaviour, ICollectableBehaviour
{
    [SerializeField] private WeaponData weaponData;

    public void OnCollected(GameObject player)
    {
        var weaponController = player.GetComponent<WeaponController>();
        if (weaponController != null)
        {
            weaponController.SetWeapon(weaponData);
        }
    }
}
