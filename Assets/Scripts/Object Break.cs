using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class ObjectBreak : MonoBehaviour
{
    [SerializeField] private GameObject debrisPrefab;
    [SerializeField] private AudioClip debrisSound;
    private BallFormManager formMan;

    void OnCollisionEnter2D(Collision2D collision)
    {
        formMan = collision.gameObject.GetComponent<BallFormManager>();
        if(formMan.currentScriptObjBallForm.canBreakObjects)
        {
            AudioSource.PlayClipAtPoint(debrisSound, this.transform.position);
            GameObject debris = Instantiate(debrisPrefab, transform.position, Quaternion.identity);
            Destroy(debris, 1f);
            Destroy(this.gameObject);
        }
    }
}
