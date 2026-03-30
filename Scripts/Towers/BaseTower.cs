using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BaseTower : MonoBehaviour
{
    private bool _isBuilt = false;

    private float _moveSpeed = 35f;

    [SerializeField]
    private Slider _buildSlider; //
    [SerializeField]
    private Slider _healthSlider; //

    [SerializeField]
    private GameObject[] _firstLevelTowerPrefabs;
    private GameObject _currentTower; //varialbe to instantiate prefab
    private Tower _currentTowerScript;

    [SerializeField]
    private GameObject _radiusRange; //Show Radius range


    [SerializeField]
    private AudioClip[] _audioClip; //Sounds for tower install
    [SerializeField]
    private AudioSource _audioSource; //

    private bool _canPlace = false;
    private Transform _armorPoint; //Point to install armor Tower on Scene
    private ArmorPoints _points; //Get all points for tower install

    [SerializeField]
    private GameObject _installPrefab; //Get all points for tower install

    void Awake()
    {
        //Get Script with armor points
        _points = FindObjectOfType<ArmorPoints>();
    }

    //Get ID from UIManager script and check Tower prefabs
    public void CheckArmorTower(int towerID)
    {
        //Check if ID and Prefabs exist
        if (_firstLevelTowerPrefabs == null || towerID < 0 || towerID >= _firstLevelTowerPrefabs.Length || _firstLevelTowerPrefabs[towerID] == null)
        {
            Debug.LogWarning($"Tower ID {towerID} is invalid!");
            Destroy(this.gameObject);
            return;
        }

        //Check if old tower prefab exist
        if (_currentTower != null)
        {
            Destroy(_currentTower);
            _currentTower = null;
            _currentTowerScript = null;
        }

        //Then Instantiate new Tower by ID and set local pos
        _currentTower = Instantiate(_firstLevelTowerPrefabs[towerID], this.transform);
        _currentTower.transform.localPosition = Vector3.zero;

        // Get Tower script from created tower prefab
        _currentTowerScript = _currentTower.GetComponent<Tower>();

        //Change material to tower from Tower script
        _currentTowerScript.SetTransparentMaterial();

        //Show free points on Scene from ArmorPoints script
        _points.ShowFreePoints();


        ShowRangeRadius(true);
        StartArmorPosition(); //Set start pos for base tower after Instantiate
    }

    private void Update()
    {
        HandlePlacementInput();
        UpdateArmorPosition();

        if (_isBuilt)
        {
            CheckTowerHealth();
        }
    }

    public void HandlePlacementInput()
    {
        if (_currentTower == null)
        return;

        if (Input.GetMouseButtonDown(0) && _canPlace == true && _armorPoint != null)
        {
            //Place Tower on free point
            PlaceTower();
        }

        if (Input.GetMouseButtonDown(1) && _currentTower != null)
        {
            CancelPlacement();
        }
    }

    public void PlaceTower()
    {
        transform.SetParent(_armorPoint);//Place Tower in point via Hierarchy

        Vector3 pointPos = _armorPoint.position;
        pointPos.y -= 0.03f;
        transform.position = pointPos; //Set new position for armoryTower

        Build();
        _points.HidePoints(); //Hide Idle in Armor Tower script

        Instantiate(_installPrefab, transform.position, Quaternion.identity);//Call place effect

        UIManager.Instance.BaseTowerInstalled();//Send message to UImanager script

        _audioSource.PlayOneShot(_audioClip[Random.Range(0, 2)]);//Place sound

        _canPlace = false;
        _armorPoint = null;
        _currentTower = null;
    }

    public void CancelPlacement()
    {
        _canPlace = false;
        _armorPoint = null;
        _currentTower = null;
        _currentTowerScript = null;

        ShowRangeRadius(false);
        Destroy(this.gameObject);
    }


    public void StartArmorPosition()
    {
        if (_currentTower == null)
        return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        //Check Ground Layer
        if (Physics.Raycast(ray, out RaycastHit hit, 50f, LayerMask.GetMask("Ground")))
        {
            if (hit.collider != null)
            {
                Vector3 startPos = hit.point + Vector3.up * 1f;
                //Set start position to BaseTower
                transform.position = startPos;
            }
        }
    }

    public void UpdateArmorPosition()
    {
        if (_currentTower == null)
        return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 50f, LayerMask.GetMask("Ground")))
        {
            //Check if this hit has tag Point
            if (hit.collider != null && hit.collider.CompareTag("TowerPoint"))
            {
                //Check if current point free or not in ArmorPoints script
                if (_points.CheckArmorInPoint(hit.collider.transform))
                {
                    //Get point postion
                    _armorPoint = hit.collider.transform;
                    _canPlace = true;
                }
                else
                {
                    _armorPoint = null;
                    _canPlace = false;
                }

                _currentTowerScript.SetPlacementColor(_canPlace);//Change Tower material color in Tower script from red to green
            }
            else
            {
                _armorPoint = null;
                _canPlace = false;

                _currentTowerScript.SetPlacementColor(_canPlace);
            }

            //Move armorTower on map Scene
            Vector3 newPos = hit.point + Vector3.up * 1f;
            transform.position = Vector3.Lerp(transform.transform.position, newPos, Time.deltaTime * _moveSpeed);
        }
    }

    //Show Tower Range radius
    public void ShowRangeRadius(bool active)
    {
        //Check if GameObject and Script exist
        if (_radiusRange == null || _currentTowerScript == null)
        return;

        _radiusRange.gameObject.SetActive(active);
        _radiusRange.transform.localPosition = new Vector3(0, -0.25f, 0);
        float radius = _currentTowerScript.RadiusRange(); //Assign radius range from Tower script
        _radiusRange.transform.localScale = new Vector3(radius * 2f, 0.05f, radius * 2f);
    }

    //Start build Tower
    public void Build()
    {
        if (_currentTowerScript == null)
        return;

        _buildSlider.value = 0;
        _buildSlider.gameObject.SetActive(true);
        _currentTowerScript.SetPlacementColorWhite();

        UIManager.Instance.BuyArmor(_currentTowerScript.BuyTower()); //Get price for buyinf from Tower script

        ShowRangeRadius(false);
        
        StartCoroutine(StartBuildTower()); //Coroutine in abstract class
    }

    public IEnumerator StartBuildTower()
    {
        yield return new WaitForSeconds(0.5f);

        while (_buildSlider.value < 10)
        {
            _buildSlider.value += _currentTowerScript.BuildTime() * Time.deltaTime;
            yield return null;
        }

        _audioSource.PlayOneShot(_audioClip[3]);

        _buildSlider.gameObject.SetActive(false);

        _currentTowerScript.SetOriginalMaterial();//Set tower original material in Tower script

        yield return new WaitForSeconds(0.5f);

        _isBuilt = true;

        _healthSlider.value = _currentTowerScript.TowerHealth(); //Get health from Tower script
        _healthSlider.gameObject.SetActive(true);//Show health slider

        _currentTowerScript.Builded();//Send place status to Tower script
    }

    //Check in Player script if tower finished build
    public bool CheckBuild()
    {
        return _isBuilt;
    }

    //Then select current tower in Player script
    public void Selected()
    {
        ShowRangeRadius(true);
        UIManager.Instance.ShowUpgradeTower(_currentTowerScript);//Show Upgrade Images in UI
    }

    //Update _currentTowerScript after Tower upgrade
    public void SetNewTowerScript(Tower newTower)
    {
        if (newTower == null)
        return;

        _isBuilt = false;

        _currentTowerScript = newTower;//Set new Tower script
        _healthSlider.gameObject.SetActive(false);

        _currentTowerScript.SetTransparentMaterial();//Change material from original to transparent
        Build();
    }

    public void CheckTowerHealth()
    {
        _healthSlider.value = _currentTowerScript.TowerHealth();
    }
}