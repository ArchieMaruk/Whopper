using UnityEngine;

public class RunnerController : MonoBehaviour
{
    [Header("Lanes")]
    public float laneWidth = 2f;
    public float laneChangeSpeed = 10f;
    private int currentLane = 1; // 0 = left, 1 = middle, 2 = right

    [Header("Jump")]
    public float jumpForce = 8f;
    public float gravity = -15f;
    private float verticalVelocity;
    private bool isGrounded = true;
    private float groundY;
    [Tooltip("A swipe up this long before landing still jumps")]
    public float jumpBufferTime = 0.15f;
    private float jumpBufferTimer;

    [Header("Slide")]
    public float slideDuration = 0.6f;
    private bool isSliding;
    private float slideTimer;
    private bool slideQueued;   // slide as soon as we land
    private CapsuleCollider col;
    private float colHeight;
    private Vector3 colCenter;

    // read by SlideSquash (visuals)
    public bool IsSliding => isSliding;
    public bool IsGrounded => isGrounded;

    void Awake()
    {
        groundY = transform.position.y;
        col = GetComponent<CapsuleCollider>();
        if (col != null) { colHeight = col.height; colCenter = col.center; }
    }

    void Update()
    {
        Vector3 pos = transform.position;

        // Smoothly move toward the target lane
        float targetX = (currentLane - 1) * laneWidth;
        pos.x = Mathf.Lerp(pos.x, targetX, laneChangeSpeed * Time.deltaTime);

        // Gravity and landing
        float floor = groundY;
        if (!isGrounded) verticalVelocity += gravity * Time.deltaTime;
        pos.y += verticalVelocity * Time.deltaTime;
        if (pos.y <= floor)
        {
            pos.y = floor;
            verticalVelocity = 0f;

            // just landed from a slam-down: start the slide now
            if (!isGrounded && slideQueued)
            {
                slideQueued = false;
                StartSlide();
            }
            isGrounded = true;

            // jump buffer: swiped up just before landing, so jump now
            if (jumpBufferTimer > 0f)
            {
                jumpBufferTimer = 0f;
                DoJump();
            }
        }
        if (jumpBufferTimer > 0f) jumpBufferTimer -= Time.deltaTime;

        // Slide timer
        if (isSliding)
        {
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0f) EndSlide();
        }

        transform.position = pos;
    }

    public void MoveLeft()
    {
        if (currentLane > 0)
        {
            currentLane--;
            MissionManager.Instance?.Report(MissionType.LaneChanges);
        }
    }

    public void MoveRight()
    {
        if (currentLane < 2)
        {
            currentLane++;
            MissionManager.Instance?.Report(MissionType.LaneChanges);
        }
    }

    public void Jump()
    {
        if (!isGrounded)
        {
            // in the air: remember the swipe for a moment (latest input wins)
            jumpBufferTimer = jumpBufferTime;
            slideQueued = false;
            return;
        }
        DoJump();
    }

    void DoJump()
    {
        if (isSliding) EndSlide();
        slideQueued = false;
        isGrounded = false;
        verticalVelocity = jumpForce;
        Sfx.Play("jump");
        MissionManager.Instance?.Report(MissionType.Jumps);
    }

    public void Slide()
    {
        if (isSliding) return;

        if (!isGrounded)
        {
            // in the air: drop fast, then slide on landing
            verticalVelocity = -jumpForce * 2f;
            slideQueued = true;
            jumpBufferTimer = 0f;   // latest input wins
            return;
        }
        StartSlide();
    }

    void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;
        // hitbox: half height, bottom stays on the floor
        if (col != null)
        {
            col.height = colHeight * 0.5f;
            col.center = colCenter + Vector3.down * colHeight * 0.25f;
        }
        Sfx.Play("slide");
        MissionManager.Instance?.Report(MissionType.Slides);
    }

    void EndSlide()
    {
        isSliding = false;
        if (col != null) { col.height = colHeight; col.center = colCenter; }
    }
}