using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _scoreText;
    [SerializeField]
    private Image _livesImage;
    [SerializeField]
    private Sprite[] _liveSprite;
    [SerializeField]
    private TextMeshProUGUI _GameOverText;
    [SerializeField]
    private TextMeshProUGUI _RestartText;
    private GameManager _gameManager;
    // Start is called before the first frame update
    void Start()
    {
        _scoreText.text = "Score: " + 0;
        _GameOverText.gameObject.SetActive(false);
        _gameManager = GameObject.Find("Game_Manager").GetComponent<GameManager>();
        if (_gameManager == null)
        {
            Debug.Log("Game Manager is NULL!");
        }
    }
    public void UpdateScore(int PlayerScore)
    {
        _scoreText.text = "Score: " + PlayerScore.ToString();
    }
    public void UpdateLives(int CurrentLives)
    {
        if (_livesImage != null && _liveSprite.Length > CurrentLives)
        {
            _livesImage.sprite = _liveSprite[CurrentLives];
        }
        if (CurrentLives == 0)
        {
            GameOverSequence();
        }
    }
    void GameOverSequence()
    {
        if ( _gameManager != null)
        {
            _gameManager.GameOver();
        }
        if (_GameOverText != null)
        {
            _GameOverText.gameObject.SetActive(true);
        }
        if ( _RestartText != null)
        {
            _RestartText.gameObject.SetActive(true);
        }
        StartCoroutine(GameOverFlickerRoutine());
    }
    IEnumerator GameOverFlickerRoutine()
    {
        while (true)
        {
            if (_GameOverText != null)
            {
                _GameOverText.text = "GAME OVER";
            }
            yield return new WaitForSeconds(0.5f);
            if (_GameOverText != null)
            {
                _GameOverText.text = "";
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
    public void ResumePlay()
    {
        if (_gameManager != null)
        {
            _gameManager.ResumeGame();
        }
    }
    public void BackToMainMenu()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(0);
    }
}
