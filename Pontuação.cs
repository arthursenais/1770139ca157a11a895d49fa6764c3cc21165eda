using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; //Biblioteca específica para UI

public class Pontuação : MonoBehaviour
{
    public Text texto; //Referêcia para a UI Text
    public static float pontos; //Static permite que outros scripts acessem a variável, nesse caso, "Incremento"
    void Start() //Inicializa os pontos em 0;
    {
        pontos = 0;
        texto.text = pontos.ToString();
    }

    void Update() //Atualiza os pontos
    {
        texto.text = pontos.ToString();
    }
}
