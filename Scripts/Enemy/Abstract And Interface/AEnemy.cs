using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public abstract class AEnemy : MonoBehaviour
{
    [SerializeField]
    protected int _health;
    protected int _reward = 150;
    [SerializeField]
    protected float _speed = 1.5f;

    protected bool _escaped = false;

    [SerializeField]
    protected float _damageResistance = 0.5f;

    [SerializeField]
    protected float _damageTower = 1f;

    [SerializeField]
    protected float _radius; //Tower search radius

    [SerializeField]
    protected Transform _enemyHead;//
    [SerializeField]
    protected Transform _firePoint;//

    private Transform[] _pointsPos; //set variable for positions of the movement points

    [SerializeField]
    protected NavMeshAgent _agent;

    protected int _currentPos = 0; //first movement point

    protected float _stoppingDistance = 0.2f; //stop distance near moving points

    [SerializeField]
    protected Slider _healthSlider;

    [SerializeField]
    protected GameObject _enemyExplosion; //explosion prefab

    [SerializeField]
    protected Transform _closestTower;
    [SerializeField]
    protected LayerMask _towerLayer;

    private float _nextFindTowerTime = 0f;
    private float _findTowerInterval = 0.3f;

    private void Start()
    {
        _healthSlider.value = _health;

        if (_agent == null)
        {
            Debug.LogError("NavMeshAgent not found!", this);
        }

        _agent.autoBraking = false;
        _agent.speed = _speed;

        WayPoints points = FindFirstObjectByType<WayPoints>();

        if (points != null && points.wayPoints.Count > 0)
        {
            _pointsPos = points.wayPoints.ToArray();

            if (_pointsPos.Length > 0)
            {
                _agent.SetDestination(_pointsPos[_currentPos].position);
            }
        }

        FindHead();
    }

    void LateUpdate()
    {
        _healthSlider.transform.LookAt(_healthSlider.transform.position + Camera.main.transform.forward);
    }

    protected virtual void Update()
    {
        if (_escaped || _agent == null)
        return;

        if (!_agent.pathPending && _agent.remainingDistance < _stoppingDistance)
        {
            GoToNextPoint();
        }

        /*
        if (_closestTower == null)
        {
            FindTower();
        }
        */

        if (_closestTower != null)
        {
            if (!_closestTower.gameObject.activeInHierarchy || Vector3.Distance(transform.position, _closestTower.transform.position) > _radius)
            {
                _closestTower = null;
            }
        }

        if (Time.time >= _nextFindTowerTime)
        {
            _nextFindTowerTime = Time.time + _findTowerInterval;

            if (_closestTower == null)
            {
                FindTower();
            }
        }
    }

    public void FindTower()
    {
        float minDist = Mathf.Infinity;

        Collider[] hitCollider = Physics.OverlapSphere(transform.position, _radius, _towerLayer);

        _closestTower = null;

        foreach (Collider hit in hitCollider)
        {
            if (hit != null)
            {
                Tower tower = hit.GetComponent<Tower>();

                if (tower.IsBuilded())
                {
                    float distance = Vector3.Distance(transform.position, hit.transform.position);

                    if (distance < minDist)
                    {
                        minDist = distance;
                        _closestTower = hit.transform;
                    }
                }
            }
        }
    }

    public void GoToNextPoint()
    {
        _currentPos++;

        if (_currentPos >= _pointsPos.Length)
        {
            EnemyEscaped();
            return;
        }

        _agent.SetDestination(_pointsPos[_currentPos].position);
    }

    public void EnemyEscaped()
    {
        _escaped = true;

        if (_agent != null)
        {
            _agent.isStopped = true;
            _agent.velocity = Vector3.zero;
            _agent.enabled = false;
        }

        UIManager.Instance.EnemyEscaped();
    }

    public void FindHead()
    {
        if (_enemyHead == null)
        { _enemyHead = transform.Find("Head"); }

        if (_enemyHead != null)
        { _firePoint = _enemyHead.Find("FirePoint"); }
    }
}
