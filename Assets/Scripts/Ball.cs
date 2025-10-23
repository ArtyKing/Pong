using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Renderer))]
public class Ball : MonoBehaviour
{
    [Header("Speed")]
    public float initialSpeed = 8f;
    public float speedUpOnPaddleHit = 1.05f;
    public float maxSpeed = 20f;
    public float minHorizSpeed = 3.5f;

    [Header("Spin/Jitter")]
    public float tweakAngleRangeDeg = 6f; // small random angle change on paddle hits
    public float speedJitterPct = 0.05f;  // +/-5% extra speed on paddle hits

    private Rigidbody rb;
    private Renderer rend;
    private Vector3 startPos;
    private Color baseColor;
    private GameManager gm;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
        startPos = transform.position;
        gm = FindFirstObjectByType<GameManager>();
    }

    void Start() => LaunchNow(Random.value < 0.5f ? -1 : +1);

    public void LaunchAfterDelay(float delay, int dirX)
    {
        CancelInvoke();
        transform.position = startPos;
        rb.linearVelocity = Vector3.zero;
        Invoke(nameof(_launchCached), delay);
        cachedDirX = dirX;
    }

    int cachedDirX = 1;
    void _launchCached() => LaunchNow(cachedDirX);

    void LaunchNow(int dirX)
    {
        transform.position = startPos;
        rb.linearVelocity = Vector3.zero;

        float dirZ = Random.Range(-0.4f, 0.4f);
        Vector3 dir = new Vector3(Mathf.Sign(dirX), 0f, dirZ).normalized;

        rb.AddForce(dir * initialSpeed, ForceMode.VelocityChange);
        EnsureMinHoriz();
    }

    void OnCollisionEnter(Collision c)
    {
        Flash();

        // Score walls
        if (c.collider.CompareTag("LeftGoal"))
        {
            gm?.ScoreRight();
            return;
        }
        if (c.collider.CompareTag("RightGoal"))
        {
            gm?.ScoreLeft();
            return;
        }

        // Paddle hit: add jitter & small speed-up
        if (c.collider.name.Contains("Paddle"))
        {
            Vector3 v = rb.linearVelocity;

            // tiny random angle tweak around Y axis (affects X/Z plane)
            float ang = Random.Range(-tweakAngleRangeDeg, tweakAngleRangeDeg);
            Quaternion q = Quaternion.AngleAxis(ang, Vector3.up);
            v = q * v;

            // speed up + jitter
            float jitter = 1f + Random.Range(-speedJitterPct, speedJitterPct);
            float newSpeed = Mathf.Min(v.magnitude * speedUpOnPaddleHit * jitter, maxSpeed);
            v = v.normalized * newSpeed;

            rb.linearVelocity = v;
            EnsureMinHoriz();
        }
    }

    void EnsureMinHoriz()
    {
        Vector3 v = rb.linearVelocity;
        if (Mathf.Abs(v.x) < minHorizSpeed)
        {
            float sign = Mathf.Sign(v.x); if (sign == 0f) sign = Random.value < 0.5f ? -1f : 1f;
            v.x = sign * minHorizSpeed;
            rb.linearVelocity = v;
        }
    }

    void Flash()
    {
        rend.material.color = Color.red;
        CancelInvoke(nameof(ResetColor));
        Invoke(nameof(ResetColor), 0.08f);
    }

    void ResetColor() => rend.material.color = baseColor;
}
