using UnityEngine;
using System.Collections.Generic;

[ExecuteAlways]
[RequireComponent(typeof(LineRenderer))]
public class VerletRope : MonoBehaviour
{
    public Transform candy;       // Kéo viên kẹo vào đây
    public int segmentCount = 15; // Số đoạn dây
    [SerializeField] private float totalLength = 3f; // Độ dài tối đa của dây
    public int iterations = 50;   // Độ cứng (càng cao dây càng ít giãn)
    public Color ropeColor = Color.black;

    [SerializeField, HideInInspector]
    private List<RopeNode> nodes = new List<RopeNode>();
    private float segmentLength;
    private LineRenderer lr;
    private bool isCut = false;

    [System.Serializable]
    struct RopeNode
    {
        public Vector2 pos, oldPos;
    }

    void OnValidate()
    {
        if (candy != null && !Application.isPlaying)
        {
            // Đảm bảo dây không ngắn hơn khoảng cách thực tế
            float dist = Vector2.Distance(transform.position, candy.position);
            if (totalLength < dist) totalLength = dist;
        }
        InitializeRope();
    }

    void Start()
    {
        lr = GetComponent<LineRenderer>();

        // Nếu dây đã có node (từ Editor chuyển sang), ta giữ nguyên vị trí đó
        if (nodes == null || nodes.Count == 0)
        {
            InitializeRope();
        }
    }

    public void InitializeRope()
    {
        segmentLength = totalLength / segmentCount;

        // Chỉ khởi tạo mới hoàn toàn nếu danh sách trống hoặc sai số lượng
        if (nodes.Count != segmentCount)
        {
            nodes.Clear();
            Vector2 startPos = transform.position;
            for (int i = 0; i < segmentCount; i++)
            {
                float t = (float)i / (segmentCount - 1);
                Vector2 nodePos = candy != null
                    ? Vector2.Lerp(startPos, candy.position, t)
                    : (Vector2)startPos + Vector2.down * i * segmentLength;

                nodes.Add(new RopeNode { pos = nodePos, oldPos = nodePos });
            }
        }

        // Chạy nháp để làm võng dây nếu đang ở Editor
        if (!Application.isPlaying)
        {
            for (int i = 0; i < 100; i++)
            {
                Simulate();
                for (int j = 0; j < iterations; j++) ApplyConstraints();
            }
        }
        DrawRope();
    }

    void FixedUpdate()
    {
        if (!Application.isPlaying) return;
        Simulate();
        for (int i = 0; i < iterations; i++) ApplyConstraints();
    }

    void Update()
    {
        if (Application.isPlaying)
        {
            DrawRope();
        }
        else
        {
            if (nodes.Count != segmentCount) { InitializeRope(); return; }

            // Khóa điểm đầu và cuối
            var first = nodes[0];
            first.pos = transform.position;
            nodes[0] = first;

            if (candy != null)
            {
                var last = nodes[nodes.Count - 1];
                last.pos = candy.position;
                nodes[nodes.Count - 1] = last;
            }

            Simulate();
            for (int i = 0; i < iterations; i++) ApplyConstraints();
            DrawRope();
        }
        if(candy == null)
        {
            StartCoroutine(FadeOutAndDisable());
        }
    }

    void DrawRope()
    {
        if (lr == null) lr = GetComponent<LineRenderer>();

        // Đảm bảo Material không bị màu hồng trong Editor
        if (lr.sharedMaterial == null)
        {
            lr.material = new Material(Shader.Find("Sprites/Default"));
        }

        lr.startColor = ropeColor;
        lr.endColor = ropeColor;
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;

        lr.positionCount = nodes.Count;
        for (int i = 0; i < nodes.Count; i++)
        {
            lr.SetPosition(i, nodes[i].pos);
        }
    }

    void Simulate()
    {
        Vector2 gravity = new Vector2(0, -9.81f);
        float dt = Application.isPlaying ? Time.fixedDeltaTime : 0.02f;

        for (int i = 0; i < nodes.Count; i++)
        {
            var node = nodes[i];
            if (i == 0) node.pos = transform.position;
            else if (i == nodes.Count - 1 && candy != null && !isCut) node.pos = candy.position;
            else
            {
                Vector2 velocity = node.pos - node.oldPos;
                node.oldPos = node.pos;
                node.pos += velocity + gravity * dt * dt;
            }
            nodes[i] = node;
        }
    }

    void ApplyConstraints()
    {
        for (int i = 0; i < nodes.Count - 1; i++)
        {
            RopeNode n1 = nodes[i]; RopeNode n2 = nodes[i + 1];
            float dist = Vector2.Distance(n1.pos, n2.pos);
            float error = dist - segmentLength;
            Vector2 dir = (n1.pos - n2.pos).normalized;
            Vector2 change = dir * error;

            float m1 = (i == 0) ? 0f : 0.5f;
            float m2 = (i + 1 == nodes.Count - 1 && !isCut && candy != null) ? 0f : 0.5f;

            if (m1 == 0) m2 = 1f;
            if (m2 == 0) m1 = 1f;

            n1.pos -= change * m1;
            n2.pos += change * m2;
            nodes[i] = n1; nodes[i + 1] = n2;
        }
    }

    public void CutRope(int cutIndex)
    {
        if (isCut) return;
        isCut = true;

        // 1. Tách phần dây rơi ra một Object riêng
        GenerateFallingPiece(cutIndex);

        // 2. Thu gọn dây hiện tại (chỉ giữ từ Hook đến điểm cắt)
        nodes.RemoveRange(cutIndex + 1, nodes.Count - (cutIndex + 1));

        // 3. Giải phóng viên kẹo
        if (candy != null)
        {
            // 1. Lấy tất cả các thành phần RopeConstraint có trên candy
            var constraints = candy.GetComponents<RopeConstraint>();

            foreach (var constraint in constraints)
            {
                for (int i = constraint.ropes.Length - 1; i >= 0; i--)
                {
                    var rope = constraint.ropes[i];

                    if (rope.anchor != null && rope.anchor.gameObject == gameObject)
                    {
                        List<RopeConstraint.Rope> ropeList = new List<RopeConstraint.Rope>(constraint.ropes);
                        ropeList.RemoveAt(i);
                        constraint.ropes = ropeList.ToArray();
                    }
                }
            }

            // 3. Xử lý Rigidbody
            var rb = candy.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
            }
        }

        // 4. Hiệu ứng mờ dần cho phần dây còn dính trên Hook
        StartCoroutine(FadeOutAndDisable());
    }

    void GenerateFallingPiece(int cutIndex)
    {
        GameObject fallingRope = new GameObject("FallingRope");
        LineRenderer newLr = fallingRope.AddComponent<LineRenderer>();

        // Copy Material và thông số hiển thị
        newLr.material = lr.material;
        newLr.startWidth = lr.startWidth;
        newLr.endWidth = lr.endWidth;
        newLr.startColor = lr.startColor;
        newLr.endColor = lr.endColor;

        var fallingScript = fallingRope.AddComponent<VerletRopeDebris>();

        List<Vector2> fallingNodes = new List<Vector2>();
        for (int i = cutIndex; i < nodes.Count; i++)
        {
            fallingNodes.Add(nodes[i].pos);
        }

        // QUAN TRỌNG: Truyền thêm candy vào đây để dây dính vào kẹo
        fallingScript.Setup(fallingNodes, lr.startColor, segmentLength, candy);
    }

    private System.Collections.IEnumerator FadeOutAndDisable()
    {
        float duration = 1f; // Thời gian biến mất (1 giây)
        float elapsed = 0f;

        // Lấy màu hiện tại của LineRenderer
        Color startColor = lr.startColor;
        Color endColor = lr.endColor;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);

            // Cập nhật độ trong suốt cho cả 2 đầu dây
            lr.startColor = new Color(startColor.r, startColor.g, startColor.b, alpha);
            lr.endColor = new Color(endColor.r, endColor.g, endColor.b, alpha);

            yield return null; // Chờ đến khung hình tiếp theo
        }

        // 3. Sau khi mờ hết thì mới tắt script và ẩn dây
        lr.positionCount = 0;
        this.enabled = false;
    }

    // Thêm vào VerletRope.cs
    public Vector2 GetNodePosition(int index)
    {
        if (index >= 0 && index < nodes.Count)
            return nodes[index].pos;
        return Vector2.zero;
    }
}