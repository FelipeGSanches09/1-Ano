using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menu: MonoBehaviour
{
    public GameObject painelsettings;
    public Slider sliderVolume;

    public void start()
    {
        

        SceneManager.LoadScene("1 Fase");
    }

    public void settings()
    {
        painelsettings.SetActive(true);

    }

    public void quit()
    {
        // Application.Quit(); esse seria o comando para sair porem ele não funciona no unity, entao teria que colocar o jogo dentro do computador para quando ele apertar o botao de quit ele sair
        
        SceneManager.LoadScene("End");
    }

}
