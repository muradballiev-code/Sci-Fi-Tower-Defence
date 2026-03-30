using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMainCamera : MonoBehaviour
{
    private Camera _mainCamera;
    private bool _canSelect = false;

    [SerializeField]
    private float _moveSpeed = 15f;
    [SerializeField]
    private float _zoomSpeed = 200f;

    [SerializeField]
    private float minX, maxX;//Border limit by X
    [SerializeField]
    private float minZ, maxZ; //Border limit by Z

    [SerializeField]
    private float minFOV = 40f;//Min zoom distance
    [SerializeField]
    private float maxFOV = 80f;//Max zoom distance


    private BaseTower _currentBaseTower;
    private BaseTower _previousBaseTower;

    [SerializeField]
    private AudioSource _audioSource;

    private void Start()
    {
        _mainCamera = Camera.main;
        //Starting postion for camera
        transform.position = new Vector3(-26f, 11f, -15f);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            CheckBaseTower();

            if (_canSelect && _currentBaseTower != null)
            {
                if (_previousBaseTower != null && _previousBaseTower != _currentBaseTower)
                {
                    _previousBaseTower.ShowRangeRadius(false);//Method in BaseTower script
                }

                _currentBaseTower.Selected();//Method in BaseTower script
                _previousBaseTower = _currentBaseTower;
                _audioSource.Play();
            }
            else
            {
                if (_previousBaseTower != null)
                {
                    _previousBaseTower.ShowRangeRadius(false);
                    _previousBaseTower = null;
                }

                _currentBaseTower = null;
                UIManager.Instance.CloseTowerImages();
            }

            /*
            if (_currentBaseTower == null) return;

            if (_canSelect)
            {
            _currentBaseTower.Selected();
            }
            else
            {
            _currentBaseTower.ShowRangeRadius(false);
            _currentBaseTower = null;
            }
            */
        }

        CameraMove();
        CameraZoom();
    }

    public void CheckBaseTower()
    {
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 50f, LayerMask.GetMask("BaseTower")))
        {
            if (hit.collider != null)
            {
                _currentBaseTower = hit.collider.GetComponent<BaseTower>();

                //Check if Tower builded
                if (_currentBaseTower != null && _currentBaseTower.CheckBuild())
                {
                    _canSelect = true;
                }
            }
        }
        else
        {
            _canSelect = false;
        }
    }

    public void CameraMove()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        //Create local moving direction
        Vector3 localMove = new Vector3(horizontal, 0f, vertical);

        //Transform in world coordinate via camera rotation
        Vector3 worldMove = transform.TransformDirection(localMove);

        //Set Y to 0 for moving only by XZ
        worldMove.y = 0f;
        transform.Translate(worldMove * _moveSpeed * Time.deltaTime, Space.World);

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        float clampedZ = Mathf.Clamp(transform.position.z, minZ, maxZ);
        transform.position = new Vector3(clampedX, transform.position.y, clampedZ);
    }

    public void CameraZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            _mainCamera.fieldOfView -= scroll * _zoomSpeed * Time.deltaTime;
            _mainCamera.fieldOfView = Mathf.Clamp(_mainCamera.fieldOfView, minFOV, maxFOV);
        }
    }

    public void CameraTurn()
    {
        float rotation = 0f;

        if (Input.GetKey(KeyCode.Q))
        {
            rotation = -1f;
        }

        if (Input.GetKey(KeyCode.E))
        {
            rotation = 1f;
        }

        transform.Rotate(Vector3.up, rotation * _moveSpeed * Time.deltaTime, Space.World);
    }
}
