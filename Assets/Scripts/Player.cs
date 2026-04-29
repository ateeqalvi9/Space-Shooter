using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private int _playerID = 1;
    [SerializeField]
    private float _speed = 3.5f;
    private float _speedMultiplier = 2.0f;
    [SerializeField]
    private GameObject _laserPrefab;
    [SerializeField]
    private float _fireRate = 0.3f;
    private float _nextFire = -1f;
    [SerializeField]
    private int _Lives = 3;
    private SpawnManager _spawnManager;
    [SerializeField]
    private GameObject _tripleShot;
    private bool _isTripleShotActivated = false;
    private bool _isSpeedBoostActivated = false;
    private bool _isShieldActived = false;
    [SerializeField]
    private GameObject _shieldVisulizer;
    [SerializeField]
    private GameObject _leftEngine, _rightEngine;
    [SerializeField]
    private int _score;
    private UIManager _uiManager;
    private GameManager _gameManager;
    [SerializeField]
    private AudioClip _LaseraudioClip;
    private AudioSource _audioSource;
    public bool isPlayerOne = false;
    public bool isPlayerTwo = false;
    // Start is called before the first frame update
    void Start()
    {
        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();
        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();
        _audioSource =GetComponent<AudioSource>();
        _gameManager = GameObject.Find("Game_Manager").GetComponent<GameManager>();
        if (_spawnManager == null)
        {
            Debug.LogError("Spawn Manager is NULL!");
        }
        if (_uiManager == null)
        {
            Debug.Log("UI Manager is NULL!");
        }
        if ( _audioSource == null)
        {
            Debug.Log("Audio Source on the player is NULL!");
        }
        else
        {
            _audioSource.clip = _LaseraudioClip;
        }
        //if (_gameManager._isCoopMode == false && _playerID == 1)
        //{
        //    //take the current position = new position (0, 0, 0)
        //    transform.position = new Vector3(0, 0, 0);
        //}
        //else if (_gameManager._isCoopMode == true)
        //{
        //    if (_playerID == 1)
        //    {
        //        transform.position = new Vector3(-2f, 0, 0);
        //    }
        //    else if (_playerID == 2)
        //    {
        //        transform.position = new Vector3(2f, 0, 0);
        //    }
        //}
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlayerOne == true)
        {
            CalculateMovement();
            if (Input.GetKeyDown(KeyCode.Space) && Time.time > _nextFire)
            {
                FireLaser();
            }
        }
        if (isPlayerTwo == true)
        {
            CalculateMovementTwo();
            if (Input.GetKeyDown(KeyCode.KeypadEnter) && Time.time > _nextFire)
            {
                FireLaser();
            }
        }
    }
    void CalculateMovement()
    {
        float HorizontalInput = Input.GetAxis("Horizontal");
        float VerticalInput = Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(HorizontalInput, VerticalInput, 0);
        transform.Translate(direction * _speed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -2.5f, 3.8f), 0);
        if (transform.position.x >= 11f)
        {
            transform.position = new Vector3(-11f, transform.position.y, 0);
        }
        else if (transform.position.x <= -11f)
        {
            transform.position = new Vector3(11f, transform.position.y, 0);
        }
    }
    void CalculateMovementTwo()
    {
        if (Input.GetKey(KeyCode.Keypad8))
        {
            transform.Translate(Vector3.up * _speed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.Keypad6))
        {
            transform.Translate(Vector3.right * _speed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.Keypad4))
        {
            transform.Translate(Vector3.left * _speed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.Keypad5))
        {
            transform.Translate(Vector3.down * _speed * Time.deltaTime);
        }
        //Vector3 direction = new Vector3(HorizontalInput, VerticalInput, 0);
        //transform.Translate(direction * _speed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -3.8f, 0), 0);
        if (transform.position.x >= 11f)
        {
            transform.position = new Vector3(-11f, transform.position.y, 0);
        }
        else if (transform.position.x <= -11f)
        {
            transform.position = new Vector3(11f, transform.position.y, 0);
        }
    }
    void FireLaser()
    {
        _nextFire = Time.time + _fireRate;
        if (_isTripleShotActivated == true)
        {
            Instantiate(_tripleShot, transform.position, Quaternion.identity);
        }
        else
        {
            Instantiate(_laserPrefab, transform.position + new Vector3(0, 1.05f, 0), Quaternion.identity);
        }
        _audioSource.Play();
    }
    public void Damage()
    {
        if (_isShieldActived == true)
        {
            _isShieldActived = false;
            _shieldVisulizer.SetActive(false);
            return;
        }
        _Lives -= 1;
        if (_Lives == 2)
        {
            _leftEngine.SetActive(true);
        }
        else if (_Lives == 1)
        {
            _rightEngine.SetActive(true);
        }
            _uiManager.UpdateLives(_Lives);
        if (_Lives < 1)
        {
            _spawnManager.OnPlayerDeath(_playerID);
            Destroy(this.gameObject);
        }
    }
    public void TripleShotActive()
    {
        _isTripleShotActivated = true;
        StartCoroutine(TripleShotPowerDown());
    }
    IEnumerator TripleShotPowerDown()
    {
        yield return new WaitForSeconds(5.0f);
        _isTripleShotActivated = false;
    }
    public void SpeedBoostActive()
    {
        _isSpeedBoostActivated = true;
        _speed *= _speedMultiplier;
        StartCoroutine(SpeedBoostPowerDownRoutine());
    }
    IEnumerator SpeedBoostPowerDownRoutine()
    {
        yield return new WaitForSeconds(5.0f);
        _isSpeedBoostActivated = false;
        _speed /= _speedMultiplier;
    }
    public void ShieldActive()
    {
        _isShieldActived = true;
        _shieldVisulizer.SetActive(true);
    }
    public void AddScore(int points)
    {
        _score += points;
        _uiManager.UpdateScore(_score);
    }
}
