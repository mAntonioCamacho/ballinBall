using UnityEngine;

public class GoToNextLevel : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player"))
            return;
        ScenesManager.Instance.ChangeToNextLevel();
    }
}
