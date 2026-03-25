using UnityEngine;

public class RopeConstraint : MonoBehaviour
{
    [System.Serializable]
    public class Rope
    {
        public Transform anchor;
        public float ropeLength = 3f;
    }

    public Rope[] ropes;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float stiffness = 12f;
        float damping = 8f;
        float deadZone = 0.05f;

        Vector2 totalForce = Vector2.zero;

        foreach (var rope in ropes)
        {
            Vector2 dir = rb.position - (Vector2)rope.anchor.position;
            float dist = dir.magnitude;

            // chỉ khi dây căng
            if (dist <= rope.ropeLength)
                continue;

            float stretch = dist - rope.ropeLength;

            // nếu gần đúng chiều dài dây thì bỏ qua
            if (stretch < deadZone)
                continue;

            Vector2 dirNorm = dir.normalized;

            float velAlongRope = Vector2.Dot(rb.linearVelocity, dirNorm);

            float forceMag = -stiffness * stretch - damping * velAlongRope;

            totalForce += dirNorm * forceMag;
        }

        totalForce = Vector2.ClampMagnitude(totalForce, 15f);

        rb.AddForce(totalForce);        
    }
}