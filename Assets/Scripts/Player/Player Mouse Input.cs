using System;
using UnityEngine;

public class PlayerMouseInput : MonoBehaviour
{
    [SerializeField] private float arrowMaxLength = 1f;
    private Vector2 mouseStartWorldPos;
    private Camera _mainCam;
    private bool _canUpdateLaunchValues => PlayerMovement.CanLaunch;
    public Vector2 FinalDragVector { get; set; } = Vector2.zero;
    public static event Action<Vector3> onDrawArrow;
    public static event Action<bool> onShowArrow;
    private bool _launchDragStarted;

    void Awake()
    {
        PlayerInput.onMouseDown += OnMouseButtonDown;
        PlayerInput.onMouseDrag += OnDragMouse;
        PlayerInput.onMouseUp += OnMouseButtonUp;
    }


    private void OnDisable()
    {
        PlayerInput.onMouseDown -= OnMouseButtonDown;
        PlayerInput.onMouseDrag -= OnDragMouse;
        PlayerInput.onMouseUp -= OnMouseButtonUp;
    }


    void Start()
    {
        // make sure the arrow object is turned off and not showing
        onShowArrow?.Invoke(false);
        _mainCam = Camera.main;
    }


    private void OnMouseButtonDown()
    {
        if(!_canUpdateLaunchValues) 
        {
            _launchDragStarted = false;
            return;
        }
        _launchDragStarted = true;
        mouseStartWorldPos = GetMouseWorldPosition();
        // player pressed mouse button so turn on arrow object
        onShowArrow?.Invoke(true);
    }


    private void OnDragMouse()
    {
        if(!_launchDragStarted) return;
        // these values are calculating while the player holds button down and drags the mouse around
        // this is updating the arrow
        Vector2 currentMousePos = GetMouseWorldPosition();
        Vector2 dragVector = currentMousePos - mouseStartWorldPos;
        
        // update the arrow 
        onDrawArrow?.Invoke(dragVector); 
    }


    private void OnMouseButtonUp()
    {
        if(!_launchDragStarted) return;
        FinalDragVector = Vector2.zero;
        // these values are used for the launch
        Vector2 currentMousePos = GetMouseWorldPosition();
        // -1 because we want the vector to shoot in the opposite direction of where the player drags the mouse
        Vector2 dragVector = (currentMousePos - mouseStartWorldPos) * -1;
        float currentDistance = dragVector.magnitude;

        float maxAllowedLength = GetMaxArrowLength();
        float finalLength = Mathf.Min(currentDistance, maxAllowedLength);

        // small little values are ignored - player MUST drag at least that much... however much that it is world space?
        if(currentDistance > .25f)
        {
            Vector2 direction = dragVector.normalized;
            FinalDragVector = direction * finalLength;
        }

        onShowArrow?.Invoke(false);
    }


    private float GetMaxArrowLength()
    {
        return arrowMaxLength;
    }


    private Vector2 GetMouseWorldPosition()
    {
        // screen to world point returns the input of the screen space where the player clicked, but in the form of world space coordinates
        // this allows for small increments of power - the vector that is produced isn't just a massive value.
        // IE where the player clicked on screen to where the player dragged, that "vector" (dragVector) is what is made and used in later calculations
        return _mainCam.ScreenToWorldPoint(Input.mousePosition);
    }
}
