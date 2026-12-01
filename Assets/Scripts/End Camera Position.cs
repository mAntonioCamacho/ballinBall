using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndCameraPosition : MonoBehaviour
{
    private static EndCameraPosition current;

    void Awake()
    {
        current = this;        
    }


    public static Vector3 GetStartingPoint()
    {
        return current.transform.position;
    }
}
