using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float highAttackJumpForce = 4f;
    public int health = 3;
    public Vector2 startPosition;
    public string deathSceneName = "DeathScreen";

    public float idleDelay = 5f;

    public bool isAttackingRegular = false;
    public bool isAttackingHigh = false;
    public bool isGrounded = false;
    public ParticleSystem lowAttackParticles;
    public ParticleSystem highAttackParticles;
    private Rigidbody2D rb;
    private Animator anim;
    private float idleTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        startPosition = transform.position;
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (moveInput > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (moveInput < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded == true)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        if (Input.GetKeyDown(KeyCode.J) && lowAttackParticles != null)
        {
            lowAttackParticles.Play();
        }
        isAttackingRegular = Input.GetKey(KeyCode.J);

        if (Input.GetKeyDown(KeyCode.K))
        {
            if (isGrounded == true)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, highAttackJumpForce);
                isGrounded = false;
            }
            if (highAttackParticles != null)
            {
                highAttackParticles.Play();
            }
        }
        isAttackingHigh = Input.GetKey(KeyCode.K);

        bool isMoving = Mathf.Abs(moveInput) > 0.01f;
        if (!isMoving && isGrounded && !isAttackingRegular && !isAttackingHigh)
        {
            idleTimer += Time.deltaTime;
        }
        else
        {
            idleTimer = 0f;
        }

        if (anim != null)
        {
            anim.SetBool("isWalking", isMoving && isGrounded);
            anim.SetBool("isKicking", isAttackingRegular);
            anim.SetBool("isPunching", isAttackingHigh);
            anim.SetBool("isIdle", idleTimer >= idleDelay);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = false;
        }
    }

    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;

        if (health <= 0)
        {
            SceneManager.LoadScene(deathSceneName);
        }
        else
        {
            transform.position = startPosition;
        }
    }
}