using UnityEngine;

public class GameOver : MonoBehaviour
{
    float count = 0;
    [SerializeField] private GameObject BallSpawnObject;
    Ballspawner bs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bs = BallSpawnObject.GetComponent<Ballspawner>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Time.timeScale = 0;
            Debug.Log("Game over , you fell into the lava!");
        }
        if (other.gameObject.CompareTag("Ball"))
        {
            count++;
            if (count > bs.spawnAmount / 2)
            {
                Time.timeScale = 0;
                Debug.Log("Game over , too many balls got burned ! ");
            }
        }
    }
}
