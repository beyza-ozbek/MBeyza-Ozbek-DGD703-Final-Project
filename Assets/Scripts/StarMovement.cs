
using UnityEngine;

public class StarMovement : MonoBehaviour
{
    public float fallSpeed = 3f;

    private ScoreManager scoreManager;

    void Start()
    {
        scoreManager = FindObjectOfType<ScoreManager>();
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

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
