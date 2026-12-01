using System;
using UnityEngine;

public class NewBallAvailable : MonoBehaviour
{
    [Range(2,1000)]
    [SerializeField] private int ballNumber;
    public static event Action<int> ballCollected;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player")) return;
        ballCollected?.Invoke(ballNumber);
        Destroy(this.gameObject);
    }
}
