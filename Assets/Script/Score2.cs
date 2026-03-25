using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Score2 : MonoBehaviour
{
    public int ScoreNeed;
    public Sprite newSprite;

    private StarControler starControler;
    private int score;
    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
    }
    void Update()
    {
        score = StarControler.CountStar;
        if (score >= ScoreNeed)
        {
            ChangePrefab();
        }

    }

    private void ChangePrefab()
    {
        image.sprite = newSprite;
    }


}
