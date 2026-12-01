using System;
using UnityEngine;

public class BallFormManager : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _playerSprite;
    [SerializeField] private Rigidbody2D _playerRb;
    [SerializeField] private BallForm[] _allBallForms;
    public BallForm currentScriptObjBallForm { get; private set; }
    public static event Action<float,float,float,float,float> changeValues;
    public enum BallType { BounceBall = 0, BowlBall = 1 }
    public static BallType currentBall;
    private int _firstBall = 0;

    void Awake()
    {
        PlayerInput.onPlayerSwapBall += SwapBall;
        NewBallAvailable.ballCollected += AddNewBall;
        currentScriptObjBallForm = _allBallForms[_firstBall];
        currentBall = (BallType)_firstBall;
    }


    private void OnDisable()
    {
        PlayerInput.onPlayerSwapBall -= SwapBall;
        NewBallAvailable.ballCollected -= AddNewBall;
    }


    void Start()
    {
        ChangeValues(currentScriptObjBallForm);
    }

    private void SwapBall(int ballSelect)
    {
        if(!_allBallForms[--ballSelect].isAvailable) return;
        if(_allBallForms[(int)currentBall] == _allBallForms[ballSelect]) return;

        currentScriptObjBallForm = _allBallForms[ballSelect];
        ChangeValues(currentScriptObjBallForm);
        currentBall = (BallType)ballSelect;
    }

    private void ChangeValues(BallForm newForm)
    {
        _playerSprite.sprite = newForm.sprite;
        _playerSprite.color = newForm.spriteColor;
        _playerRb.sharedMaterial = newForm.ballPhysics;
        _playerRb.gravityScale = newForm.playerGravity;
        _playerRb.transform.localScale = newForm.ballSize;
        changeValues?.Invoke(
            newForm.launchPower,
            newForm.moveSpeed,
            newForm.brakePower,
            newForm.inAirSpeed,
            newForm.fallSpeedCap
        );
    }

    private void AddNewBall(int newBall)
    {
        _allBallForms[--newBall].isAvailable = true;
    }

}
