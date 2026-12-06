using System;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField] private Rigidbody2D Player;
    [SerializeField] private Camera MainCamera;
    private Checkpoint _currentCheckpoint;
    
    public static event Action<Action> StartTransition;

    void Awake()
    {
        Checkpoint.NotifyCheckpointManager += UpdateCurrentCheckpoint;
    }


    private void OnDisable()
    {
        Checkpoint.NotifyCheckpointManager -= UpdateCurrentCheckpoint;
    }


    void Update()
    {
        if(Input.GetKeyUp(KeyCode.R))
        {
            CanResetPosition();
        }
    }


    private void CanResetPosition()
    {
        if(_currentCheckpoint == null) return;
        StartTransition?.Invoke(SetPosition);
    }


    private void UpdateCurrentCheckpoint(Checkpoint checkpoint)
    {
        // basically first checkpoint
        if(_currentCheckpoint == null)
        {
            _currentCheckpoint = checkpoint;
        }
        // update the checkpoint if new checkpoint is better
        if(checkpoint.CheckpointID > _currentCheckpoint.CheckpointID)
        {
            _currentCheckpoint = checkpoint;
        }
    }


    private void SetPosition()
    {
        Player.freezeRotation = true;
        // stop player
        Player.velocity = Vector2.zero;
        // place them at checkpoint position
        Player.position = _currentCheckpoint.GetPosition();
        // place the camera at the checkpoint position
        MainCamera.transform.position = new Vector3(0, _currentCheckpoint.GetPositionY(), -20);
        Player.freezeRotation = false;
    }


}
