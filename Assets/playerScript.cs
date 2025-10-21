using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float moveSpeed;
    public float jumpHeight;
    public SpriteRenderer mySprite;

    public Transform groundCheck;
    public float circleRadius;

    public LayerMask whatIsGround;
    private bool grounded;

    private Animator anime;


    // Start is called before the first frame update
    void Start()
    {
        anime = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKey(KeyCode.Space) && grounded)
        {
            jump();
        }

        if (Input.GetKey(KeyCode.J) == true)
        {
            myRigidBody.velocity = Vector2.right * moveSpeed;
            if (mySprite != null)
            {
                mySprite.flipX = false;
            }
        }

        if (Input.GetKey(KeyCode.L))
        {
            myRigidBody.velocity = Vector2.left * moveSpeed;
            if (mySprite != null)
            {
                mySprite.flipX = true;
            }
        }
        anime.SetFloat("Speed", Mathf.Abs(myRigidBody.velocity.x));
        anime.SetFloat("Height", myRigidBody.velocity.y);
        anime.SetBool("Grounded", grounded);
    }

    void FixedUpdate()
    {
        grounded = Physics2D.OverlapCircle(groundCheck.position, circleRadius, whatIsGround);
    }

    void jump()
    {
        myRigidBody.velocity = new Vector2(myRigidBody.velocity.x, jumpHeight);

    }
}
