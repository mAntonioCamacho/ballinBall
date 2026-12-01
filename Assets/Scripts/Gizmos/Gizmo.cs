using UnityEngine;

public class Gizmo : MonoBehaviour
{
    [SerializeField] private float _drawLineLength;
    [SerializeField] private Vector3 _boxSize;
    [SerializeField] private Vector3 _position;
    void OnDrawGizmos()
    {
        //Gizmos.DrawLine(transform.position, transform.position + Vector3.down * _drawLineLength);
        Gizmos.DrawWireCube(transform.position - _position, _boxSize);
    }
}
