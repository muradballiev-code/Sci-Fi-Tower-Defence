using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WayPoints : MonoBehaviour
{
    public List<Transform> wayPoints = new List<Transform>();

    void Start()
    {
        GetPointList();
    }

    //Get all Way points in scene and add them in List
    public void GetPointList()
    {
        wayPoints.Clear();

        if (transform.childCount > 0)
        {
            foreach (Transform point in transform)
            {
                wayPoints.Add(point);
            }
        }
    }
}
