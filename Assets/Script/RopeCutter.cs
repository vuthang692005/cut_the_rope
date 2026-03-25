using UnityEngine;

public class RopeCutter : MonoBehaviour
{
    Vector2 lastMousePos;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        if (Input.GetMouseButton(0))
        {
            Vector2 currentMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Chỉ kiểm tra nếu chuột thực sự di chuyển một khoảng đáng kể
            if (Vector2.Distance(lastMousePos, currentMousePos) > 0.1f)
            {
                CheckCut(lastMousePos, currentMousePos);
                lastMousePos = currentMousePos;
            }
        }
    }

    void CheckCut(Vector2 start, Vector2 end)
    {
        // Tìm tất cả các sợi dây đang có trong màn hình
        VerletRope[] ropes = FindObjectsOfType<VerletRope>();

        foreach (var rope in ropes)
        {
            // Duyệt qua từng đoạn của sợi dây
            for (int i = 0; i < rope.segmentCount - 1; i++)
            {
                // Lấy vị trí 2 node của đoạn dây đó (cần sửa node trong VerletRope thành public hoặc dùng hàm)
                // Ở đây mình giả định bạn đã sửa List<RopeNode> thành public hoặc thêm getter
                Vector2 nodeA = rope.GetNodePosition(i);
                Vector2 nodeB = rope.GetNodePosition(i + 1);

                // Kiểm tra xem đường vuốt chuột có giao với đoạn dây không
                if (AreLinesIntersecting(start, end, nodeA, nodeB))
                {
                    rope.CutRope(i); // Truyền i vào đây thay vì gọi trống
                    break;
                }
            }
        }
    }

    // Thuật toán kiểm tra 2 đoạn thẳng giao nhau
    bool AreLinesIntersecting(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
    {
        float denominator = (p4.y - p3.y) * (p2.x - p1.x) - (p4.x - p3.x) * (p2.y - p1.y);
        if (denominator == 0) return false;

        float ua = ((p4.x - p3.x) * (p1.y - p3.y) - (p4.y - p3.y) * (p1.x - p3.x)) / denominator;
        float ub = ((p2.x - p1.x) * (p1.y - p3.y) - (p2.y - p1.y) * (p1.x - p3.x)) / denominator;

        return (ua >= 0 && ua <= 1) && (ub >= 0 && ub <= 1);
    }
}