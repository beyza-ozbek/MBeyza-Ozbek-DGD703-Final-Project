
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;
    public ScoreManager scoreManager;

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector3.right * horizontal * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Star"))
        {
            scoreManager.AddScore();
            Destroy(other.gameObject);
            Debug.Log("Star Collected!");
        }
    }
}
