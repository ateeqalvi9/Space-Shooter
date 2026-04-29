using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public void LoadGame()
    {
        //GameManager gameManager = GameObject.Find("Game_Manager").GetComponent<GameManager>();
        //gameManager._isCoopMode = false;
        SceneManager.LoadScene(1);
    }
    public void CoOpMode()
    {
        //GameManager gameManager = GameObject.Find("Game_Manager").GetComponent<GameManager>();
        //gameManager._isCoopMode = true;
        SceneManager.LoadScene(2);
    }
}
