using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Collectible Settings")]
    [SerializeField] private CollectibleType type;
    [SerializeField] private int value = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerInventory inventory = other.GetComponent<PlayerInventory>();

        if (inventory == null) return;
        Debug.Log("Collected: " + type);

        inventory.AddCollectible(type, value);

        // Destroy this collectible instance
        Destroy(gameObject);
    }
}
