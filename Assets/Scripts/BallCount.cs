using UnityEngine;

public class BallCount : MonoBehaviour
{
    float count = 0;
    [SerializeField] private GameObject BallSpawnObject;
    Ballspawner bs;
    void Start()
    {
        bs = BallSpawnObject.GetComponent<Ballspawner>();
        
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ball"))
        {
            count++;
            if (count >= bs.spawnAmount / 2)
            {
                Time.timeScale = 0;
                Debug.Log("Game won !!");
            }
        }
        if (other.gameObject.CompareTag("Player"))
        {
            Time.timeScale = 0;
            Debug.LogError("Player trapped , you softlocked the game...");
        }
    }
    
}
