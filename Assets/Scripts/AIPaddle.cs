using UnityEngine;

public class AIPaddle : MonoBehaviour
{
    [Header("Refs")]
    public Transform ball;
    public Transform topWall;
    public Transform bottomWall;
    public BoxCollider myCollider;

    [Header("Movement")]
    public float maxSpeed = 6.5f;

    [Header("Humanize")]
    public float reactionDelay = 0.12f;   // seconds of lag
    public float aimNoiseStd = 0.25f;     // random Z offset (std dev)
    public float missEdgeThresh = 3.8f;   // if ball z beyond this, chance to "whiff"
    public float missChance = 0.20f;      // 20% chance to hold position briefly
    public float missHoldTime = 0.25f;

    private float minZ, maxZ;
    private float nextSampleTime = 0f;
    private float targetZ;
    private bool holdingMiss = false;
    private float missReleaseTime = 0f;

    void Start()
    {
        float half = myCollider ? myCollider.size.z * 0.5f * transform.lossyScale.z : 0.5f;
        float wallHalf = 0.5f;
        maxZ = (topWall ? topWall.position.z : 5f) - wallHalf - half;
        minZ = (bottomWall ? bottomWall.position.z : -5f) + wallHalf + half;
        targetZ = transform.position.z;
    }

    void FixedUpdate()
    {
        if (!ball) return;

        // Miss logic near edges
        float bz = ball.position.z;
        if (!holdingMiss && Mathf.Abs(bz) > missEdgeThresh && Random.value < missChance * Time.fixedDeltaTime * 60f)
        {
            holdingMiss = true;
            missReleaseTime = Time.time + missHoldTime;
        }
        if (holdingMiss && Time.time >= missReleaseTime) holdingMiss = false;

        // Reaction delay sampling
        if (Time.time >= nextSampleTime && !holdingMiss)
        {
            nextSampleTime = Time.time + reactionDelay;
            float noise = RandomGaussian(0f, aimNoiseStd);
            targetZ = Mathf.Clamp(bz + noise, minZ, maxZ);
        }

        // Move toward target
        Vector3 pos = transform.position;
        float dz = targetZ - pos.z;
        float step = Mathf.Clamp(dz, -maxSpeed * Time.fixedDeltaTime, maxSpeed * Time.fixedDeltaTime);
        pos.z = Mathf.Clamp(pos.z + step, minZ, maxZ);
        transform.position = pos;
    }

    // Gaussian noise
    float RandomGaussian(float mean, float stdDev)
    {
        float u1 = 1f - Random.value;
        float u2 = 1f - Random.value;
        float r = Mathf.Sqrt(-2f * Mathf.Log(u1));
        float theta = 2f * Mathf.PI * u2;
        return mean + stdDev * r * Mathf.Sin(theta);
    }
}
