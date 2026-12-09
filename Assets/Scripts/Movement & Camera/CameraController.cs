using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour, Controls.IPlayerActions
{
    [SerializeField] private float sensitivity = 0.001f;
    [SerializeField] private float smoothing = 2.0f;

    private GameObject character;
    private Controls _controls;
    private Vector2 _lookInput;

    private Vector2 mouseLook;
    private Vector2 smoothV;
    private bool wasLocked;
    
    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.localPosition;
        _controls = new Controls();
        _controls.Player.SetCallbacks(this);
    }

    private void OnEnable()
    {
        if (_controls != null)
        {
            _controls.Player.Enable();
        }
    }

    private void OnDisable()
    {
        if (_controls != null)
        {
            _controls.Player.Disable();
        }
    }

    private void Start()
    {
        if (transform.parent != null)
        {
            character = transform.parent.gameObject;
        }
  

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (GameplayLock.IsLocked)
        {
            wasLocked = true;
            _lookInput = Vector2.zero;
            smoothV = Vector2.zero;
            if (GameplayLock.GoalCamPosition != null)
            {
                float toFocus = Quaternion.Angle(GameplayLock.GoalCamPosition.rotation, transform.rotation);
                if (toFocus > 0.0001f)
                {
                    Quaternion target = GameplayLock.GoalCamPosition.rotation;
                    transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * 1.5f);
                }
            }
            
            Transform goalPos = GameplayLock.GoalCamPosition;
            if (goalPos != null)
            {
                Vector3 toGoal = goalPos.position - transform.position;
                if (toGoal.sqrMagnitude > 0.0001f)
                {
                    transform.position = Vector3.Lerp(transform.position, goalPos.position, Time.deltaTime*1.5f);
                }
            }
            return;
        }

        if (wasLocked)
        {
            wasLocked = false;
            transform.localPosition = startPos;
            Vector3 forward = transform.forward;
            mouseLook.x = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            mouseLook.y = Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            smoothV = Vector2.zero;
            _lookInput = Vector2.zero;
        }

        if (character == null) return;

        Vector2 md = _lookInput * (sensitivity / 10);

        float smoothFactor = Mathf.Max(1f, smoothing);
        smoothV.x = Mathf.Lerp(smoothV.x, md.x, 1f / smoothFactor);
        smoothV.y = Mathf.Lerp(smoothV.y, md.y, 1f / smoothFactor);

        mouseLook += smoothV;

        mouseLook.y = Mathf.Clamp(mouseLook.y, -90f, 90f);

        transform.localRotation = Quaternion.AngleAxis(-mouseLook.y, Vector3.right);
        character.transform.localRotation = Quaternion.AngleAxis(mouseLook.x, Vector3.up);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (GameplayLock.IsLocked)
        {
            _lookInput = Vector2.zero;
            return;
        }

        _lookInput = context.ReadValue<Vector2>();
    }

    public void OnMove(InputAction.CallbackContext context) { }
    public void OnInteract(InputAction.CallbackContext context) { }
    public void OnSprint(InputAction.CallbackContext context) { }
}
