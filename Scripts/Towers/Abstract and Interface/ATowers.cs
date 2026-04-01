using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ATowers : MonoBehaviour
{
    protected bool _isDestroyed = false;

    protected float _health;
    [SerializeField]
    protected float _maxHealth = 10;

    [SerializeField]
    protected int _buyPrice;
    [SerializeField]
    protected int _sellPrice;

    [SerializeField]
    protected bool _isBuilt = false;
    [SerializeField]
    protected float _buildTimer; //How long tower will be build

    [SerializeField]
    protected float _radiusRange;

    [SerializeField]
    protected Transform _turretHead; //
    [SerializeField]
    protected Transform _firePoint; //

    [SerializeField]
    private Material _originalMaterial;
    [SerializeField]
    private Material _transparentMaterial;

    private Renderer[] _towerRenderers;

    [SerializeField]
    protected GameObject _towerExplosion; //explosion prefab

    [SerializeField]
    protected Enemy _closestEnemy;
    [SerializeField]
    protected LayerMask _enemyLayer;

    private void Awake()
    {
        _towerRenderers = gameObject.GetComponentsInChildren<Renderer>();
    }

    private void Start()
    {
        _health = _maxHealth;

        FindFirePoints();
    }

    //Set tower health in BaseTower script
    public virtual float TowerHealth()
    {
        return _health;
    }

    //Set radius range to attack in BaseTower script
    public virtual float RadiusRange()
    {
        return _radiusRange;
    }

    //Set time to build tower in BaseTower script
    public virtual float BuildTime()
    {
        return _buildTimer;
    }

    //Check if tower builded from BaseTower script
    public void Builded()
    {
        _isBuilt = true;
    }

    //Check if tower builded from Enemy script
    public bool IsBuilded()
    {
        return _isBuilt;
    }

    //Buying tower in BaseTowert script
    public int BuyTower()
    {
        return _buyPrice;
    }

    //Selling tower
    public int SellTower()
    {
        return _sellPrice;
    }

    //Get Head and Fire points from Tower
    public virtual void FindFirePoints()
    {
        if (_turretHead == null)
        { _turretHead = transform.Find("Head"); }


        if (_turretHead != null)
        { _firePoint = _turretHead.Find("FirePoint"); }
    }

    public virtual void Update()
    {
        if (_isDestroyed)
        return;

        if (!_isBuilt)
        return;

        if (_closestEnemy == null)
        {
            FindTarget();
        }

        if (_closestEnemy != null)
        {
            if (!_closestEnemy.gameObject.activeInHierarchy || Vector3.Distance(transform.position, _closestEnemy.transform.position) > _radiusRange)
            {
                _closestEnemy = null;
                return;
            }
        }
    }

    public void FindTarget()
    {
        float minDist = Mathf.Infinity;
        _closestEnemy = null;
        
        Enemy closest = null;

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, _radiusRange, _enemyLayer);

        foreach (Collider hit in hitColliders)
        {
            if (hit != null)
            {
                Enemy enemyComp = hit.GetComponent<Enemy>();

                if (enemyComp == null)
                {
                    Debug.LogWarning("ATowers: Collider found but Enemy component missing on " + hit.name);
                    continue;
                }

                float distance = Vector3.Distance(transform.position, hit.transform.position);

                if (distance < minDist)
                {
                    minDist = distance;
                    closest = hit.GetComponent<Enemy>();
                }
            }
        }

        _closestEnemy = closest;
    }

    /*
    CHANGE MATERIAL AND COLOR TO TOWER
    */

    public void SetTransparentMaterial()
    {
        foreach (Renderer r in _towerRenderers)
        {
            if (r != null)
            {
                r.material = _transparentMaterial;
            }
        }
    }

    public void SetOriginalMaterial()
    {
        foreach (Renderer r in _towerRenderers)
        {
            if (r != null)
            {
                r.material = _originalMaterial;
            }
        }
    }

    public void SetPlacementColor(bool canPlace)
    {
        Color color = canPlace ? Color.green : Color.red;

        foreach (Renderer r in _towerRenderers)
        {
            if (r != null)
            {
                r.material.color = color;
            }
        }
    }

    public void SetPlacementColorWhite()
    {
        foreach (Renderer r in _towerRenderers)
        {
            if (r != null)
            {
                r.material.color = Color.white;
            }
        }
    }
}
