using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementController : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private Joystick joystick;
    [SerializeField] private Animator animator;
    [Tooltip("Assign the model pivot under Player, never a skeleton bone.")]
    [SerializeField] private Transform characterVisual;
    [SerializeField] private float modelYawOffset;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField, Range(0f, 0.79f)] private float deadZone = 0.15f;
    private const float RunThreshold = 0.8f;

    [Header("Play Mode diagnostics")]
    [SerializeField] private float inputStrength;
    [SerializeField] private bool wantsToRun;

    private float verticalSpeed;
    private bool isGrounded;
    private Quaternion facing;
    private Quaternion initialYaw;

    public float Heading { get; private set; }

    public void Turn(float degrees)
    {
        Quaternion turn = Quaternion.AngleAxis(degrees, Vector3.up);
        if (characterVisual == transform)
            initialYaw = turn * initialYaw;
        else
            transform.rotation = turn * transform.rotation;
        facing = turn * facing;
        Heading = Mathf.Repeat(Heading + degrees, 360f);
    }

    private void Awake()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = false;
            if (characterVisual == null) characterVisual = animator.transform;
        }
        if (characterVisual == null) characterVisual = transform;
        initialYaw = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        facing = characterVisual.rotation;
        Heading = transform.eulerAngles.y;
    }

    private void Update()
    {
        Vector2 input = joystick != null
            ? new Vector2(joystick.Horizontal, joystick.Vertical)
            : Vector2.zero;
        inputStrength = Mathf.Clamp01(input.magnitude);
        wantsToRun = inputStrength > RunThreshold;
        bool moving = wantsToRun || inputStrength > deadZone;

        Vector3 velocity = Vector3.zero;
        if (moving)
        {
            // Turning the controller itself must not rotate the next input.
            Quaternion basis = characterVisual == transform
                ? initialYaw : Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            Vector3 direction = basis * new Vector3(input.x, 0f, input.y).normalized;
            velocity = direction * (wantsToRun ? runSpeed : walkSpeed);
            Heading = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            facing = Quaternion.LookRotation(direction, Vector3.up)
                     * Quaternion.Euler(0f, modelYawOffset, 0f);
        }

        if (isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        verticalSpeed += gravity * Time.deltaTime;
        velocity.y = verticalSpeed;
        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);
        isGrounded = (flags & CollisionFlags.Below) != 0 && verticalSpeed <= 0f;
        if ((flags & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;
        UpdateAnimator(moving);
    }

    private void LateUpdate()
    {
        characterVisual.rotation = facing;
    }

    public void Jump()
    {
        if (!isGrounded) return;
        isGrounded = false;
        verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
        UpdateAnimator(false);
    }

    private void UpdateAnimator(bool moving)
    {
        if (animator == null) return;
        animator.SetBool(AnimatorParameters.IsIdle, isGrounded && !moving);
        animator.SetBool(AnimatorParameters.IsWalking, isGrounded && moving && !wantsToRun);
        animator.SetBool(AnimatorParameters.IsRunning, isGrounded && wantsToRun);
        animator.SetBool(AnimatorParameters.IsJumping, !isGrounded);
    }
}

