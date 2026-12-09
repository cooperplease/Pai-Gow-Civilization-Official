using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, Controls.IPlayerActions
{
    [SerializeField] public float speed = 10.0f;
    [SerializeField] private float groundCheckDistance = 1.2f;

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

    private void LockMovement()
    {
        dialogueLock = true;
        StopMovement();
    }
    private void UnlockMovement() => dialogueLock = false;

    private void OnDisable()
    {
        _controls.Player.Disable();
        DialogueEvents.OnDialogueStart -= LockMovement;
        DialogueEvents.OnDialogueEnd -= UnlockMovement;
        SoundManager.StopFootsteps();
    }

    void Update()
    {
        if (GameplayLock.IsLocked)
        {
            _moveInput = Vector2.zero;
            SoundManager.StopFootsteps();

            if (!wasLocked)
            {
                wasLocked = true;
            }

            return;
        }

        wasLocked = false;

        if (dialogueLock)
        {
            StopMovement();
            return;
        }

        Vector3 movement = new Vector3(_moveInput.x, 0f, _moveInput.y);
        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }

        transform.Translate(movement * (speed * Time.deltaTime));
        //_rb.AddForce(movement*speed);
        
        //footsteps sound stuff
        if (movement.sqrMagnitude > 0.01f && Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance))
        {
            AudioClip clip = hit.collider.CompareTag("Grass") ? SoundManager.Instance.walkGrass : SoundManager.Instance.walkFloor;
            SoundManager.StartFootsteps(clip);
        }
        else
        {
            SoundManager.StopFootsteps();
        }
        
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
        SoundManager.StopFootsteps();
    }

    public void OnLook(InputAction.CallbackContext context) { }
    public void OnInteract(InputAction.CallbackContext context) { }
    public void OnSprint(InputAction.CallbackContext context) { }
}
