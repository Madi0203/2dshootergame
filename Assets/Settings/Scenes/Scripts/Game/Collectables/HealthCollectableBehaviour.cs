using UnityEngine;

public class HealthCollectableBehaviour : MonoBehaviour, ICollectableBehaviour
{
    [SerializeField] private float healthAmount = 10f;

    public void OnCollected(GameObject player)
    {
        HealthController health = player.GetComponent<HealthController>();
        if (health != null)
        {
            health.AddHealth(healthAmount);
        }
    }
}
