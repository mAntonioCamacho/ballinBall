using System;
using UnityEngine;

public class StartupLevelManager : MonoBehaviour
{
    [SerializeField] private Rigidbody2D Player;
    [SerializeField] private Camera MainCamera;

    public void SetBeginningPosition()
    {
        Player.velocity = Vector2.zero;
        Player.transform.position = StartPlayerPosition.GetStartingPoint();
        MainCamera.transform.position = StartCameraPosition.GetStartingPoint();
    }
}
