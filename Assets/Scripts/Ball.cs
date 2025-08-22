using UnityEngine;
using System.Collections;


public class Ball : MonoBehaviour
{
    [SerializeField] float delayForDestroy = 1f;
    SpriteRenderer sprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Death"))
        {
            Debug.Log("Ball touched Lava");
            
            sprite.color = Color.gray;
            Destroy(gameObject, delayForDestroy);

        }
        if (other.gameObject.CompareTag("Win_pad"))
        {
            Debug.Log("Ball reached basket !");

            sprite.color = Color.green;
            Destroy(gameObject, delayForDestroy);

        }
    }
    
        
    
    
}
