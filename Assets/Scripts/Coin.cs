using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            // Here you can trigger a score increase later!
            Destroy(gameObject); 
        }
    }
}