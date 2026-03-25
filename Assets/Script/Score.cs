using Unity.VisualScripting;
using UnityEngine;

public class Score : MonoBehaviour
{
    public int ScoreNeed;
    public Sprite newSprite;

    private int score;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        score = StarControler.CountStar;
        if(score == ScoreNeed)
        {
            ChangePrefab();
        }

    }

    private void ChangePrefab()
    {
        spriteRenderer.sprite = newSprite;
    }


}
