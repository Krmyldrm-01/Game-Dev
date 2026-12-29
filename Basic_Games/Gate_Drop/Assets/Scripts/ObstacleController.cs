using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    public void RemoveObstacle()
    {
        // Scriptin bağlı olduğu GameObject'i yok eder.
        Destroy(gameObject);
    }
}