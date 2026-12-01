using UnityEngine;

public class StartCameraPosition : MonoBehaviour
{
    private static StartCameraPosition current;

    void Awake()
    {
        current = this;        
    }
    

    public static Vector3 GetStartingPoint()
    {
        return current.transform.position;
    }
}
