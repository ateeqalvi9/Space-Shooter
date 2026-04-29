using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _EnemyPrefab;
    [SerializeField] 
    private GameObject _EnemyContainer;
    [SerializeField]
    private float _SpawnIntervalEnemy = 5.0f;
    private bool _StopSpawning = false;
    [SerializeField]
    private GameObject[] Powerups;
    private int _PlayerAlive = 0;
    private GameManager _GameManager;
    [SerializeField]
    private GameObject _Player;
    [SerializeField]
    private GameObject _Player2;
    // Start is called before the first frame update
    void Start()
    {
        //_GameManager = GameObject.Find("Game_Component").GetComponent<GameManager>();
        if (_GameManager == null)
        {
            Debug.Log("Game Manager is NULL!");
        }
        if (_GameManager._isCoopMode == true)
        {
            Instantiate(_Player, new Vector3(-2f, 0, 0), Quaternion.identity);
            Instantiate(_Player2, new Vector3(2f, 0, 0), Quaternion.identity);
            _PlayerAlive = 2;
        }
        else
        {
            Instantiate(_Player, new Vector3(0, 0, 0), Quaternion.identity);
            _PlayerAlive = 1;
        }
    }
    public void StartSpawning()
    {
        StartCoroutine(SpawnEnemyRoutine());
        StartCoroutine(SpawnPowerupRoutine());
    }
    IEnumerator SpawnEnemyRoutine()
    {
        yield return new WaitForSeconds(3.0f);
        while (!_StopSpawning)
        {
            Vector3 SpawnPosition = new Vector3 (Random.Range(-8f, 8f), 7f, 0f);
            GameObject newEnemy = Instantiate(_EnemyPrefab, SpawnPosition, Quaternion.identity);
            newEnemy.transform.parent = _EnemyContainer.transform;
            newEnemy.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            yield return new WaitForSeconds(_SpawnIntervalEnemy);
        }
    }
    IEnumerator SpawnPowerupRoutine()
    {
        yield return new WaitForSeconds(3.0f);
        while (!_StopSpawning)
        {
            Vector3 SpawnPosition = new Vector3(Random.Range(-8f, 8f), 7f, 0);
            int RandomPowerup = Random.Range(0, 3);
            Instantiate(Powerups[RandomPowerup], SpawnPosition, Quaternion.identity);
            yield return new WaitForSeconds (Random.Range(3, 8));
        }
    }
    public void OnPlayerDeath(int playerID)
    {
        _PlayerAlive -= 1;
        if (_PlayerAlive <= 0)
        {
            _StopSpawning = true;
        }
    }
}
