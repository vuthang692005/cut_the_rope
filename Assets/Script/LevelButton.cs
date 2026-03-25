using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    public GameObject panel;
    public Sprite unLock;
    public Sprite score1;
    public Sprite score2;
    public Sprite score3;

    private Image image;
    private Button button;
    private SpriteRenderer scoreRenderer;
    private TextMeshProUGUI level;

    private void Awake()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        scoreRenderer = transform.Find("score").GetComponent<SpriteRenderer>();
        level = transform.Find("level").GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        if (!PlayerPrefs.HasKey("LevelUnlocked"))
        {
            PlayerPrefs.SetInt("LevelUnlocked", 1);
            PlayerPrefs.Save();
        }

        int Score = PlayerPrefs.GetInt("ScoreLevel_" + gameObject.name, 0);
        int thisLevel = int.Parse(gameObject.name);

        if (thisLevel <= PlayerPrefs.GetInt("LevelUnlocked"))
        {
            image.sprite = unLock;
            scoreRenderer.gameObject.SetActive(true);
            level.gameObject.SetActive(true);
            level.text = gameObject.name;

            if (Score == 1)
            {
                scoreRenderer.sprite = score1;
            }
            else if (Score == 2) 
            {
                scoreRenderer.sprite = score2;
            }
            else if (Score == 3)
            {
                scoreRenderer.sprite = score3;
            }
        }
        else
        {
            button.interactable = false;
        }
    }

    public void Play()
    {
        panel.SetActive(true);
        SceneManager.LoadScene(gameObject.name);
    }
}
