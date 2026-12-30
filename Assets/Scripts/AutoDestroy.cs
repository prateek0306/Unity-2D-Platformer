using UnityEngine;

/// <summary>
/// Automatically destroys the GameObject after a short delay.
/// Used for temporary visual effects such as dust particles.
/// </summary>
public class AutoDestroy : MonoBehaviour
{
    private void Start()
    {
        // Destroy this GameObject after 0.3 seconds
        Destroy(gameObject, 0.3f);
    }
}
