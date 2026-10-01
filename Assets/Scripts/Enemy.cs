using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public bool isFlyingEnemy = false;

    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float moveDir = (player.position.x > transform.position.x) ? 1f : -1f;
        transform.Translate(Vector2.right * speed * moveDir * Time.deltaTime);

        transform.localScale = new Vector3(moveDir, 1, 1);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            PlayerMovement playerScript = collision.gameObject.GetComponent<PlayerMovement>();
            GameManager manager = FindObjectOfType<GameManager>();

            if (playerScript != null)
            {
                if (isFlyingEnemy == true && playerScript.isAttackingHigh == true)
                {
                    if (manager != null) manager.AddScore(100);
                    Destroy(gameObject);
                }
                else if (isFlyingEnemy == false && playerScript.isAttackingRegular == true)
                {
                    if (manager != null) manager.AddScore(50);
                    Destroy(gameObject);
                }
                else
                {
                    playerScript.TakeDamage(1);
                    Destroy(gameObject);
                }
            }
        }
    }
}