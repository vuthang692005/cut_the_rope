using UnityEngine;
using System.Collections.Generic;

public class VerletRopeDebris : MonoBehaviour
{
    private List<Vector2> positions = new List<Vector2>();
    private List<Vector2> oldPositions = new List<Vector2>();
    private LineRenderer lr;
    private float segmentLength;
    private Transform targetCandy; // Viên kẹo để bám theo

    public void Setup(List<Vector2> startNodes, Color color, float segLen, Transform candy)
    {
        lr = GetComponent<LineRenderer>();
        positions = startNodes;
        oldPositions = new List<Vector2>(startNodes);
        segmentLength = segLen;
        targetCandy = candy;

        lr.startColor = color;
        lr.endColor = color;

        StartCoroutine(FadeAndDestroy());
    }

    void FixedUpdate()
    {
        // 1. Mô phỏng vật lý Verlet cho từng node
        for (int i = 0; i < positions.Count; i++)
        {
            if (i == positions.Count - 1 && targetCandy != null)
            {
                // Node cuối cùng dính chặt vào viên kẹo đang rơi
                positions[i] = targetCandy.position;
            }
            else
            {
                Vector2 vel = positions[i] - oldPositions[i];
                oldPositions[i] = positions[i];
                positions[i] += vel + new Vector2(0, -9.81f) * Time.fixedDeltaTime * Time.fixedDeltaTime;
            }
        }

        // 2. Áp dụng Constraint để dây không bị giãn khi rơi
        for (int j = 0; j < 5; j++) // Chạy 5 lần cho chắc chắn
        {
            for (int i = 0; i < positions.Count - 1; i++)
            {
                Vector2 n1 = positions[i];
                Vector2 n2 = positions[i + 1];
                float d = Vector2.Distance(n1, n2);
                float error = d - segmentLength;
                Vector2 dir = (n1 - n2).normalized;

                // Nếu là node cuối dính vào kẹo, nó không di chuyển, node trước nó phải chạy lại gần
                if (i + 1 == positions.Count - 1 && targetCandy != null)
                {
                    positions[i] -= dir * error;
                }
                else
                {
                    positions[i] -= dir * error * 0.5f;
                    positions[i + 1] += dir * error * 0.5f;
                }
            }
        }
    }

    void Update()
    {
        lr.positionCount = positions.Count;
        for (int i = 0; i < positions.Count; i++) lr.SetPosition(i, positions[i]);
    }

    System.Collections.IEnumerator FadeAndDestroy()
    {
        float el = 0;
        Color c = lr.startColor;
        while (el < 1.5f) // Cho dây rơi lâu hơn chút (1.5s)
        {
            el += Time.deltaTime;
            c.a = Mathf.Lerp(1, 0, el / 1.5f);
            lr.startColor = c;
            lr.endColor = c;
            yield return null;
        }
        Destroy(gameObject);
    }
}