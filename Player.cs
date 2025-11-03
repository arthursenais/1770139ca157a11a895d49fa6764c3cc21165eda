using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float pulo;
    private Rigidbody2D rb2D;
    public Perdeu jogo;

    void Pular() //Faz o player pular com o espaço
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb2D.velocity = Vector2.up * pulo;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision) //Se encostar em alguma Box Collider 2D, chama a função de derrota
    {
        jogo.Lose();
    }

    void Start() 
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    void Update() 
    {
        Pular();
    }
}