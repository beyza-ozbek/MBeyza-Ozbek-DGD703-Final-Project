
using UnityEngine;

public class StarMovement : MonoBehaviour
{
    public float fallSpeed = 3f;

    private ScoreManager scoreManager;

    void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    void Update()
    {
        // World space so the star's wobble rotation doesn't bend its fall
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);

        if (transform.position.y < -6f)
        {
            if (scoreManager != null)
            {
                scoreManager.LoseLife();
            }

            Destroy(gameObject);
        }
    }
}
