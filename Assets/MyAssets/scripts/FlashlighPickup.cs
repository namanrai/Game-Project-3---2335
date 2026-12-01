using UnityEngine;

public class FlashlightPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other){
        if (!other.CompareTag("Player")) return;
        ProgressTracker.hasFlashlight = true;
        Destroy(gameObject);
    }
}
