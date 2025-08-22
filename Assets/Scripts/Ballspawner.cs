using UnityEngine;
using System.Collections;


public class Ballspawner : MonoBehaviour
{
    [SerializeField] GameObject collectablePrefab;
    [SerializeField] public int spawnAmount = 10;
    [SerializeField] Transform minBound;
    [SerializeField] Transform maxBound; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnBallsOverTime());
    }

    IEnumerator SpawnBallsOverTime()
    {
        for (int i = 0; i < spawnAmount; i++)
        {
            yield return new WaitForSeconds(3);
            //yield return new WaitForSeconds(Random.Range(spawnDelayMin, spawnDelayMax));
            Instantiate(collectablePrefab, GetRandomSpawnPoint() , Quaternion.identity);

        }
    }
    private Vector2 GetRandomSpawnPoint()
    {
        return new Vector2(Random.Range(minBound.position.x, maxBound.position.x), minBound.position.y);
    }

}
