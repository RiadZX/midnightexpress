using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// 2D top-down player controller that stops naturally on physics collisions.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private float acceleration = 40f;
    [SerializeField] private float deceleration = 50f;
    [SerializeField, Range(0f, 1f)] private float inputDeadZone = 0.15f;
    [SerializeField] private bool normalizeDiagonalMovement = true;
    [SerializeField] private bool allowSprint = true;

    [Header("Rotation")]
    [SerializeField] private bool lockRotation = true;
    [SerializeField] private bool faceMovementDirection = false;
    [SerializeField] private float rotationSpeed = 720f;

#if ENABLE_INPUT_SYSTEM
    [Header("Input System")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string actionMapName = "Player";
    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string sprintActionName = "Sprint";
#endif

    private Rigidbody2D body;
    private Vector2 moveInput;
    private Vector2 facingDirection = Vector2.down;

#if ENABLE_INPUT_SYSTEM
    private InputAction moveAction;
    private InputAction sprintAction;
#endif

    public Vector2 MoveInput => moveInput;
    public Vector2 FacingDirection => facingDirection;

    private int inputLockCount;

    public bool IsInputLocked => inputLockCount > 0;

    public void HaltMovement()
    {
        inputLockCount++;
        moveInput = Vector2.zero;
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
        }
    }

    public void RestoreMovement()
    {
        inputLockCount = Mathf.Max(0, inputLockCount - 1);
    }

    public void ClearAllInputLocks()
    {
        inputLockCount = 0;
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        if (lockRotation)
        {
            body.freezeRotation = true;
        }
    }

    private void OnEnable()
    {
#if ENABLE_INPUT_SYSTEM
        CacheInputActions();
        if (moveAction != null)
        {
            moveAction.Enable();
        }

        if (sprintAction != null)
        {
            sprintAction.Enable();
        }
#endif
    }

    private void OnDisable()
    {
#if ENABLE_INPUT_SYSTEM
        if (moveAction != null)
        {
            moveAction.Disable();
        }

        if (sprintAction != null)
        {
            sprintAction.Disable();
        }
#endif
    }

    private void Update()
    {
        if (IsInputLocked)
        {
            return;
        }

        moveInput = ReadMovementInput();

        if (faceMovementDirection && moveInput.sqrMagnitude > 0.0001f)
        {
            facingDirection = moveInput.normalized;
        }
    }

    private void FixedUpdate()
    {
        float speedMultiplier = IsSprinting() ? sprintMultiplier : 1f;
        Vector2 targetVelocity = moveInput * (walkSpeed * speedMultiplier);
        float rate = moveInput.sqrMagnitude > 0.0001f ? acceleration : deceleration;

        body.linearVelocity = Vector2.MoveTowards(
            body.linearVelocity,
            targetVelocity,
            rate * Time.fixedDeltaTime);

        if (faceMovementDirection && facingDirection.sqrMagnitude > 0.0001f)
        {
            float targetAngle = Mathf.Atan2(facingDirection.y, facingDirection.x) * Mathf.Rad2Deg - 90f;
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime);
        }
    }

    private Vector2 ReadMovementInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (moveAction != null)
        {
            Vector2 input = moveAction.ReadValue<Vector2>();
            input = ApplyDeadZone(input);

            if (normalizeDiagonalMovement)
            {
                input = Vector2.ClampMagnitude(input, 1f);
            }

            return input;
        }
#endif

        Vector2 legacyInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        legacyInput = ApplyDeadZone(legacyInput);

        if (normalizeDiagonalMovement)
        {
            legacyInput = Vector2.ClampMagnitude(legacyInput, 1f);
        }

        return legacyInput;
    }

    private bool IsSprinting()
    {
        if (!allowSprint)
        {
            return false;
        }

#if ENABLE_INPUT_SYSTEM
        if (sprintAction != null)
        {
            return sprintAction.IsPressed();
        }
#endif

        return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    }

    private Vector2 ApplyDeadZone(Vector2 input)
    {
        return input.magnitude < inputDeadZone ? Vector2.zero : input;
    }

#if ENABLE_INPUT_SYSTEM
    private void CacheInputActions()
    {
        if (inputActions == null)
        {
            moveAction = null;
            sprintAction = null;
            return;
        }

        InputActionMap actionMap = inputActions.FindActionMap(actionMapName, false);
        if (actionMap == null)
        {
            moveAction = null;
            sprintAction = null;
            return;
        }

        moveAction = actionMap.FindAction(moveActionName, false);
        sprintAction = actionMap.FindAction(sprintActionName, false);
    }
#endif

    private void OnValidate()
    {
        walkSpeed = Mathf.Max(0f, walkSpeed);
        sprintMultiplier = Mathf.Max(1f, sprintMultiplier);
        acceleration = Mathf.Max(0f, acceleration);
        deceleration = Mathf.Max(0f, deceleration);
        inputDeadZone = Mathf.Clamp01(inputDeadZone);
        rotationSpeed = Mathf.Max(0f, rotationSpeed);
    }
}