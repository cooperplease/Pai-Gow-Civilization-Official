using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, Controls.IPlayerActions
{
    [SerializeField] public float speed = 10.0f;

    private Controls _controls;
    private Vector2 _moveInput;
    private bool wasLocked;
    private bool dialogueLock = false;

    [SerializeField] private Rigidbody _rb;

    private void Awake()
    {
        _controls = new Controls();
        _controls.Player.SetCallbacks(this);
    }

    private void OnEnable()
    {
        _controls.Player.Enable();
        DialogueEvents.OnDialogueStart += LockMovement;
        DialogueEvents.OnDialogueEnd += UnlockMovement;
    }
    
    private void LockMovement() => dialogueLock = true;
    private void UnlockMovement() => dialogueLock = false;

    private void OnDisable()
    {
        _controls.Player.Disable();
    }

    void Update()
    {
        if (GameplayLock.IsLocked)
        {
            _moveInput = Vector2.zero;

            if (!wasLocked)
            {
                wasLocked = true;
            }

            return;
        }

        wasLocked = false;

        Vector3 movement = new Vector3(_moveInput.x, 0f, _moveInput.y);
        if(movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }
        
        if(dialogueLock) StopMovement();

        transform.Translate(movement * (speed * Time.deltaTime));
        //_rb.AddForce(movement*speed);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (GameplayLock.IsLocked)
        {
            _moveInput = Vector2.zero;
            return;
        }

        _moveInput = context.ReadValue<Vector2>();
    }

    public void StopMovement()
    {
        _moveInput = Vector2.zero;
    }

    public void OnLook(InputAction.CallbackContext context) { }
    public void OnInteract(InputAction.CallbackContext context) { }
    public void OnSprint(InputAction.CallbackContext context) { }
}
