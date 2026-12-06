using System.Collections;
using UnityEngine;

public class MovingPlatforms : MonoBehaviour
{
    [SerializeField] Rigidbody2D platformBody;
    [SerializeField] Vector2 moveDirection;
    [Range(1,10)]
    [SerializeField] int moveDuration;

    // Update is called once per frame
    private IEnumerator Start()
    {
        while(true)
        {
            yield return MovePlatform(1);
            yield return new WaitForSeconds(5);

            yield return MovePlatform(-1);
            yield return new WaitForSeconds(4);
        }
    }

    IEnumerator MovePlatform(int signValue)
    {
        float timer = 0;
        Vector2 origin = platformBody.position;
        while(timer < moveDuration)
        {
            // .03 ~ equates to 30fps
            timer += .008f;
            platformBody.MovePosition(platformBody.position + signValue * moveDirection * Time.fixedDeltaTime);
            yield return null;
        }  
    }
}
