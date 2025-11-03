using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Incremento : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision) //Aumenta os pontos quando a zona do prefab é atingida
    {
        Pontuação.pontos++;
    }
}
