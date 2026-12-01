using UnityEngine;

public class StartPlayerPosition : MonoBehaviour
{
    private static StartPlayerPosition current;
    // Start is called before the first frame update
    void Awake()
    {
        current = this;
    }


    public static Vector3 GetStartingPoint()
    {
        Debug.Log($"Player Script ID {current.GetInstanceID()}: {current.transform.position}");
        return current.transform.position;
    }
}
