using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallControler : MonoBehaviour
{
    private Rigidbody2D rb;
    public Vector2 startingVelocity = new Vector2(3f, 3f);
    public float speedUp = 1.1f;

    public GameManager gameManager;


    public void ResetBall()
    {
        transform.position = Vector3.zero;
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
            rb.velocity = startingVelocity;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // se entrar em colisao com um objeto com a tag "Wall"
        if (collision.gameObject.CompareTag("Wall"))
        {
            Vector2 newVelocity = rb.velocity;

            //inverte a direcao y da bola
            newVelocity.y = -newVelocity.y;
            rb.velocity = newVelocity;
        }

        if(collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Enemy"))
        {
            //vai inverter a velocity do x da bola
            rb.velocity = new Vector2(-rb.velocity.x, rb.velocity.y);
            rb.velocity *= speedUp;
        }

        if(collision.gameObject.CompareTag("WallEnemy"))
        {
            gameManager.ScorePlayer();
            ResetBall();
        }

        if(collision.gameObject.CompareTag("WallPlayer"))
        {
            gameManager.ScoreEnemy();
            ResetBall();
        }
    }
   
    
}
