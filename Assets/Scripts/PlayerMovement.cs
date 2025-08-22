using System;
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] private float jumpSpeed = 6;
    Rigidbody2D rb;
    [SerializeField] bool isGrounded = true;
    float direction_input;


   
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D is null");
        }
    }

    enum Movement
    {
        Horizontal,
        Vertical

    }
    // Update is called once per frame
    void Update()
    {
        direction_input = Input.GetAxis(nameof(Movement.Horizontal));
        HandleJump();

    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new(direction_input * speed, rb.linearVelocity.y);


    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            isGrounded = false;
            rb.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
        }
    }


    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }
}
