using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    private float tempo;
    public float tempoMax;
    public GameObject cano;
    GameObject clone;
    public float distancia;

    void Spawner() //Spawna os canos aleatoriamente de acordo com os parâmetros
    {
        clone = Instantiate(cano);
        clone.transform.position = transform.position + new Vector3(0, Random.Range(-distancia, distancia), 0); //Posiciona os clones na posição Y por um valor aleatório entre -distancia e distancia (Random.Range)
    }

    void Start() //Faz o jogo inciar com canos já sendo spawnados
    {
        Spawner();
    }

    void Update() //Spawna os canos de acordo com o tempo
    {
        if (tempo > tempoMax) //Quando o tempo entre o último spawn for mais do que tempoMax, chama Spawner e zera o tempo
        {
            Spawner();
            tempo = 0;
        }
        tempo += Time.deltaTime; //Incrementa o valor desde o último spawn a cada frame
    }
}
