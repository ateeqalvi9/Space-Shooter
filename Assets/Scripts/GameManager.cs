using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private bool _isGameOver;
    [SerializeField]
    public bool _isCoopMode = false;
    [SerializeField]
    private GameObject _PauseMenuPanel;
    private bool _isPaused = false;
    private Animator _PauseAnim;
    private void Start()
    {
        if (_PauseMenuPanel == null)
        {
            GameObject PanelObject = GameObject.Find("Pause_Menu_Panel");
            if (PanelObject != null)
            {
                _PauseMenuPanel = PanelObject;
            }
            else
            {
                Debug.Log("Pause Menu is NULL!");
            }
        }
        if (_PauseMenuPanel != null)
        {
            _PauseAnim = _PauseMenuPanel.GetComponent<Animator>();
            if (_PauseAnim != null)
            {
                _PauseAnim.updateMode = AnimatorUpdateMode.UnscaledTime;
            }
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && _isGameOver == true)
        {
            if (_isCoopMode == true)
            {
                SceneManager.LoadScene(2);
            }
            else
            {
                SceneManager.LoadScene(1);
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape) && !_isPaused)
        {
            SceneManager.LoadScene(0);
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (_isPaused != null)
            {
                _PauseAnim.SetBool("IsPaused", true);
            }
            TogglePause();
        }
    }
    public void GameOver()
    {
        _isGameOver = true;
    }
    private void TogglePause()
    {
        _isPaused = !_isPaused;
        if (_PauseMenuPanel != null)
        {
            _PauseMenuPanel.SetActive(_isPaused);
        }
        if (_isPaused)
        {
            Time.timeScale = 0.0f;
        }
        else
        {
            Time.timeScale += 1.0f;
        }
    }
    public void ResumeGame()
    {
        if (_PauseMenuPanel != null)
        {
            _PauseMenuPanel.SetActive(false);
        }
        _isPaused = false;
        Time.timeScale = 1.0f;
    }
}
