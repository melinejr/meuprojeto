using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPaddleControler : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 2f;

    public Vector2 limits = new Vector2(-4.5f, 4.5f);

    private GameObject ball;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ball = GameObject.Find("Ball"); //encontra a bola na cena
    }


    private void Update()
    {
        if (ball != null)
        {
            float targetY = Mathf.Clamp(ball.transform.position.y, limits.x, limits.y); //Limita a posicao e define o Y
            Vector2 targetPosition = new Vector2(transform.position.x, targetY); //define a posicao da bola
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, Time.deltaTime * speed);
        }
    }
}
