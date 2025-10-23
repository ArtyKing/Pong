using UnityEngine;

public class PlayerPaddle : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;

    [Header("Bounds")]
    public Transform topWall;      // assign TopWall transform
    public Transform bottomWall;   // assign BottomWall transform
    public BoxCollider myCollider; // assign PlayerPaddle's BoxCollider

    private float minZ, maxZ;
    private Renderer rend; private Color baseColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        if (rend) baseColor = rend.material.color;

        float half = myCollider ? myCollider.size.z * 0.5f * transform.lossyScale.z : 0.5f;
        float wallHalf = 0.5f; // assumes wall cube thickness of 0.5 along Z
        maxZ = (topWall ? topWall.position.z : 5f) - wallHalf - half;
        minZ = (bottomWall ? bottomWall.position.z : -5f) + wallHalf + half;
    }

    void FixedUpdate()
    {
        float v = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;

        Vector3 pos = transform.position;
        pos.z += v * speed * Time.fixedDeltaTime;
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
    }

    void OnCollisionEnter(Collision c)
    {
        if (rend) { rend.material.color = Color.yellow; CancelInvoke(nameof(ResetColor)); Invoke(nameof(ResetColor), 0.12f); }
    }
    void ResetColor() { if (rend) rend.material.color = baseColor; }
}
