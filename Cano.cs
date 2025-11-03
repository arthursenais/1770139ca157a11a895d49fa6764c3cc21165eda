using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cano : MonoBehaviour
{
    public float velocidade;

    void Mover() //Move os canos para a esquerda, atualizando suas posições a cada frame
    {
        transform.position += Vector3.left * velocidade * Time.deltaTime;
    }

    void Update() 
    {
        Mover();       
    }
}
