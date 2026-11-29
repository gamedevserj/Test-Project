using TMPro;
using UnityEditor;
using UnityEngine;

public partial class PlayerController : MonoBehaviour, IPlayerController
{
    public delegate void PlayerPassedObstacle();
    public static event PlayerPassedObstacle OnPlayerPassedObstacle;

    public delegate void PlayerDied();
    public static event PlayerDied OnPlayerDied;

    [SerializeField] private float jumpHeight= 5;
    [SerializeField] private GameObject restartMenu;
    [SerializeField] private Animator animator;
    [SerializeField] private Animator animator2;
    [SerializeField] private float minVelocityY = -2;

    private Transform tr;
    private Rigidbody2D rb;
    private float jumpForce;

    private void Awake()
    {
        tr = GetComponent<Transform>();
        rb = GetComponent<Rigidbody2D>();
        jumpForce = Mathf.Sqrt(2 * Mathf.Abs(Physics2D.gravity.y) * jumpHeight) + Mathf.Abs(Physics2D.gravity.y) * Time.fixedDeltaTime * 0.5f;
    }

    private void Update()
    {
        var velocityY = rb.linearVelocityY;
        animator.SetFloat("VelocityY", velocityY);

        var clampedVelocity = Mathf.InverseLerp(minVelocityY, jumpHeight, velocityY);
        clampedVelocity *= 2;
        clampedVelocity -= 1;

        animator2.SetFloat("Blend", clampedVelocity);
    }

    private void FixedUpdate()
    {
        var velocityY = rb.linearVelocityY;
        if (velocityY < minVelocityY)
        {
            velocityY = minVelocityY;
        }
        rb.linearVelocityY = velocityY;

    }

    public void Move(Vector2 movement)
    {
        //tr.Translate(movement * Time.deltaTime, Space.World);
    }

    public void Jump()
    {
        rb.linearVelocityY = 0;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        AudioManager.Instance.PlaySfx(SfxType.WingsFlap);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TimeManager.Pause();
        AudioManager.Instance.PlaySfx(SfxType.Death);
        OnPlayerDied?.Invoke();
        //restartMenu.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnPlayerPassedObstacle?.Invoke();
        AudioManager.Instance.PlaySfx(SfxType.CoinCollected);
    }
}
