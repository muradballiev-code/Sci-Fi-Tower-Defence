using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    public static UIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.Log("UIManager instance not found");
            }

            return _instance;
        }
    }

    public void Awake()
    {
        _instance = this;
    }

    private bool _gameStart = false;//Let start build towers


    [Header("Player Lives")]
    private int _playerLives = 20;
    [SerializeField]
    private Text _playerLivesCountText;
    
    [Header("Player Funds")]
    private int _warFunds = 350; //Player reward for Enemy killing
    [SerializeField]
    private Text _warFundsText; //Text with count of player funds on screen

    [SerializeField]
    private Image _upgradeTurretImage; //Get image from CanvasUI
    [SerializeField]
    private Image _upgradeMissileImage; //Get image from CanvasUI

    //Enemy count
    private int _enemyMaxSpawn = 10;
    private int _enemyCheckCount = 0;
    private int _enemyDestroyed = 0;
    private int _enemyEscaped = 0;

    [Header("Wave Level System")]
    private int _level = 1;
    private int _maxLevel = 10;
    [SerializeField]
    private Image _levelStatusImage;
    [SerializeField]
    private Text _levelStatusText;
    [SerializeField]
    private Text _waveLevelCountText;

    [Header("Level Start Timer")]
    private float _totalTime = 2f;
    private float _startTime;
    private bool _timerIsRunning = false;
    [SerializeField]
    private Text _timerText;

    [Header("Spawn Enemy Timer")]
    private float _nextSpawnTime;
    [SerializeField]
    private float _firstSpawnDelay = 2f;  //Set how many seconds the first enemy should appear
    [SerializeField]
    private float _spawnInterval = 5f; //Set interval between spawn

    [SerializeField]
    private Text _dismantleWeaponFundsText;
    [SerializeField]
    private Image _dismantleWeaponImage; //Get Dismantle image from CanvasUI

    [SerializeField]
    private int[] _towerPrice; //Set price for armory in UI
    [SerializeField]
    private Button[] _armoryBuyButton; //Armory buttons to switch

    private Tower _currentTowerScript;//Set selected armor Tower script
    private GameObject _currentBaseTower;
    [SerializeField]
    private GameObject _baseTowerPrefab;//Set armor object

    private void OnEnable()
    {
        SpawnManager.Instance.GetLevel(_level); //Send current level to SpawnManager script
        SpawnManager.Instance.StartGenerateEnemyList(_enemyMaxSpawn); //Send enemy count to SpawnManager script
    }

    private void Start()
    {
        _warFundsText.text = _warFunds.ToString();
        _playerLivesCountText.text = _playerLives.ToString();

        WaveSystem();//Start wave
    }

    private void Update()
    {
        CheckPrice();

        if (_gameStart == true)
        {
            //Call Start Spawn Method From SpawnManager script
            if (Time.time >= _nextSpawnTime)
            {
                //Start spawn enemies
                SpawnManager.Instance.StartEnemySpawn();
                //Set different enemy spawn interval
                _nextSpawnTime = Time.time + Random.Range(_firstSpawnDelay, _spawnInterval);
            }
        }

        if (!_timerIsRunning)
            return;

        float elapsed = Time.time - _startTime;
        float timeRemaining = _totalTime - elapsed;

        if (timeRemaining > 0)
        {
            DisplayTime(timeRemaining);
        }
        else
        {
            DisplayTime(0);
            _timerIsRunning = false;

            _gameStart = true;

            _waveLevelCountText.text = _level.ToString() + " / " + _maxLevel;

            _nextSpawnTime = Time.time + _firstSpawnDelay; //Set timing to start spawn Enemy

            _timerText.gameObject.SetActive(false);
            _levelStatusImage.gameObject.SetActive(false);
        }

    }

    //Check funds with armory price
    public void CheckPrice()
    {
        for (int i = 0; i < _towerPrice.Length; i++)
        {
            if (_warFunds < _towerPrice[i])
            {
                _armoryBuyButton[i].interactable = false;
            }
            else
            {
                _armoryBuyButton[i].interactable = true;
            }
        }
    }

    //Buy Armor Tower from BaseTower script
    public void BuyArmor(int price)
    {
        _warFunds -= price;
        _warFundsText.text = _warFunds.ToString();
    }

    //Get funds when enemy destroyed
    public void UpdatePlayerFunds(int funds)
    {
        _warFunds += funds;
        _warFundsText.text = _warFunds.ToString();
    }


    //Release First Wave
    public void WaveSystem()
    {
        if (_level > _maxLevel)
        {
            GameComplete(); //When levels ended
            return;
        }

        _levelStatusText.text = "LEVEL\r\n" + _level;
        _levelStatusText.gameObject.SetActive(true);
        _levelStatusImage.gameObject.SetActive(true);

        StartCoroutine(ShowingTimer());
    }

    IEnumerator ShowingTimer()
    {
        yield return new WaitForSeconds(1.5f);
        _levelStatusText.gameObject.SetActive(false);

        yield return new WaitForSeconds(0.5f);
        _timerText.gameObject.SetActive(true);
        StartTimer();
    }

    //Next Wave
    public void NextWave()
    {
        _gameStart = false;

        _level++;
        _enemyMaxSpawn += 5;
        _enemyDestroyed = 0;
        _enemyEscaped = 0;
        _enemyCheckCount = 0;

        _levelStatusText.text = "LEVEL\r\nCOMPLETE";
        _levelStatusText.gameObject.SetActive(true);
        _levelStatusImage.gameObject.SetActive(true);

        SpawnManager.Instance.ClearAllEnemies(); //Delete all enemys and clear list if exist
        SpawnManager.Instance.GetLevel(_level); //Set next level to SpawnManager script
        SpawnManager.Instance.StartGenerateEnemyList(_enemyMaxSpawn); //Set next enemy count to SpawnManager script

        StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        yield return new WaitForSeconds(1.5f);

        _levelStatusText.gameObject.SetActive(false);
        _levelStatusImage.gameObject.SetActive(false);

        yield return new WaitForSeconds(1f);
        WaveSystem();
    }

    //Start Timer
    public void StartTimer()
    {
        _startTime = Time.time;
        _timerIsRunning = true;
    }
    public void StopTimer()
    {
        _timerIsRunning = false;
    }
    private void DisplayTime(float timeToDisplay)
    {
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        _timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }


    public void EnemyDestroyed()
    {
        _enemyDestroyed++;
        EnemyLeft();
    }

    public void EnemyEscaped()
    {
        _enemyEscaped++;

        EnemyLeft();
        CheckPlayerLives();
    }

    //Check how much Enemy left
    public void EnemyLeft()
    {
        _enemyCheckCount = (_enemyDestroyed + _enemyEscaped);

        if (_enemyCheckCount == _enemyMaxSpawn)
        {
            NextWave(); //Start new wave
        }
    }

    //Check Player lives
    public void CheckPlayerLives()
    {
        _playerLives--;

        if (_playerLives <= 0)
        {
            GameOver();
            return;
        }

        _playerLivesCountText.text = _playerLives.ToString();
    }

    public void GameOver()
    {
        _gameStart = false;

        SpawnManager.Instance.StopSpawning(); //Stop spawning enemys

        _levelStatusText.text = "GAME\r\nOVER";
        _levelStatusText.gameObject.SetActive(true);
        _levelStatusImage.gameObject.SetActive(true);

        Time.timeScale = 0;
    }

    //Finish Game when wave over
    public void GameComplete()
    {
        _gameStart = false;
        SpawnManager.Instance.StopSpawning(); //Stop spawning enemys

        _levelStatusText.text = "GAME\r\nCOMPLETE";
        _levelStatusText.gameObject.SetActive(true);
        _levelStatusImage.gameObject.SetActive(true);
    }



    /*
    UI BUTTONS AND IMAGES
    */

    //Click on armor image in UI and get ID
    public void OnClickArmor(int ID)
    {
        if (!_gameStart)
        return;

        if (_currentBaseTower == null)
        {
            _currentBaseTower = Instantiate(_baseTowerPrefab); //Instantiate BaseTower
        }

        BaseTower tower = _currentBaseTower.GetComponent<BaseTower>();
        if (tower != null)
        {
            tower.CheckArmorTower(ID);
        }
    }

    public void BaseTowerInstalled()
    {
        _currentBaseTower = null;
    }

    //Show Upgrade UI Image in Scene
    public void ShowUpgradeTower(Tower tower)
    {
        if (!_gameStart)
        return;

        if (tower.CompareTag("TurretTower") && tower.Level() < 1)
        {
            _upgradeTurretImage.gameObject.SetActive(true);
            _upgradeMissileImage.gameObject.SetActive(false);
        }
        else if (tower.CompareTag("MissileTower") && tower.Level() < 1)
        {
            _upgradeMissileImage.gameObject.SetActive(true);
            _upgradeTurretImage.gameObject.SetActive(false);
        }

        _dismantleWeaponFundsText.text = tower.SellTower().ToString();
        _dismantleWeaponImage.gameObject.SetActive(true);

        _currentTowerScript = tower;
    }

    //Upgrade tower
    public void OnClickUpgradeTower()
    {
        if (!_gameStart)
        return;

        _currentTowerScript.UpgrateTower(); //Call method from Tower script
        _currentTowerScript = null;

        CloseTowerImages();
    }

    //Sell Tower
    public void OnClickTowerSell()
    {
        if (!_gameStart)
        return;

        _warFunds += _currentTowerScript.SellTower();
        _warFundsText.text = _warFunds.ToString();

        _dismantleWeaponImage.gameObject.SetActive(false);

        _currentTowerScript.TowerSelled(); //Send it to Tower script
        _currentTowerScript = null;
    }

    //Close All Upgrade Image on Scene
    public void CloseTowerImages()
    {
        if (!_gameStart)
        return;

        _upgradeTurretImage.gameObject.SetActive(false);
        _upgradeMissileImage.gameObject.SetActive(false);
        _dismantleWeaponImage.gameObject.SetActive(false);

        _currentTowerScript = null;
    }

    /*
    UI MENU BUTTONS
    */

    public void PauseButton()
    {
        Time.timeScale = 0;
    }

    public void PlayButton()
    {
        Time.timeScale = 1;
    }

    public void FastPlayButton()
    {
        Time.timeScale += 2;

        if (Time.timeScale > 6)
        {
            Time.timeScale = 1;
        }
    }

    //Rest Game
    public void RestartButton()
    {
        SceneManager.LoadScene(0);
    }


    /*
    if (EventSystem.current.IsPointerOverGameObject())
    {

    }
    */
}
