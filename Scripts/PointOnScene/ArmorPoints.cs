using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class ArmorPoints : MonoBehaviour
{
    [SerializeField]
    private List<Transform> _towerPoints = new List<Transform>();

    [SerializeField]
    private List<Transform> _towerIdlePoints = new List<Transform>();

    [SerializeField]
    private bool _isFree;

    // Start is called before the first frame update
    void Start()
    {
        _towerPoints.Clear();
        _towerIdlePoints.Clear();

        GetPointList(transform);
    }


    //Get all point in scene and add them in List
    public void GetPointList(Transform parent)
    {
        if (transform.childCount > 0)
        {
            foreach (Transform point in parent)
            {
                if (point.CompareTag("TowerPoint"))
                {
                    _towerPoints.Add(point);
                    point.GetComponent<MeshRenderer>().enabled = false;
                }
                else if (point.CompareTag("FreePoint"))
                {
                    _towerIdlePoints.Add(point);
                    point.gameObject.SetActive(false);
                }
                GetPointList(point);
            }
        }
    }


    //Check if this point free or not from Armory script
    public bool CheckArmorInPoint(Transform currentPoint)
    {
        if (_towerPoints.Contains(currentPoint))
        {
            if (currentPoint.childCount > 0)
            {
                _isFree = false;
            }
            else
            {
                _isFree = true;
            }
        }

        return _isFree;
    }

    public void ShowFreePoints()
    {
        for (int i = 0; i < _towerPoints.Count; i++)
        {
            if (_towerPoints[i].childCount > 0)
            {
                _towerIdlePoints[i].gameObject.SetActive(false);
            }
            else 
            {
                _towerIdlePoints[i].gameObject.SetActive(true);
            }
        }
    }

    public void HidePoints()
    {
        foreach (var point in _towerIdlePoints)
        {
            point.gameObject.SetActive(false);
        }
    }
}
