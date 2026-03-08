using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2f;
    private int direction = 1;

    void Update() {
        transform.Translate(Vector2.right * speed * direction * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        // Reverse direction if hitting a pipe or wall
        if (collision.gameObject.CompareTag("Obstacle")) {
            direction *= -1;
        }
    }
}