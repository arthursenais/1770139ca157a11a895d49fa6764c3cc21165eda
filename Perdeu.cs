using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; //Biblioteca para gerenciamento de cenas

public class Perdeu : MonoBehaviour
{
    public GameObject derrota;

    public void Lose() //Para o jogo ao jogador perder e ativa a derrota
    {
        derrota.SetActive(true);
        Time.timeScale = 0;
    }

    public void Carregar() //Carrega a cena
    {
        SceneManager.LoadScene("SampleScene");
    }
    void Start() //Garante que o jogo seja iniciado corretamente
    {
        Time.timeScale = 1;
    }
}
