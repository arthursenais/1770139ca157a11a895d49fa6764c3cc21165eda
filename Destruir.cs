using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destruir : MonoBehaviour
{
    public float limite = -25f;

    void Update() //Quando os canos chegam na respectiva posição, são destruídos
    {
        if (transform.position.x < limite)
        {
            Destroy(gameObject);
        }
    }
}