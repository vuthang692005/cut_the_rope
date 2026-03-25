using UnityEngine;
using System.Collections;

public class Win : MonoBehaviour
{
    public GameObject Object;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void win()
    {
        StartCoroutine(ShowWin());

        int score = StarControler.CountStar;
        int thisLevel = int.Parse(gameObject.scene.name);
        int nextLevel = thisLevel + 1;

        // kiểm tra level cao nhất đã unlock
        int currentUnlocked = PlayerPrefs.GetInt("LevelUnlocked", 1);
        if (nextLevel > currentUnlocked)
        {
            PlayerPrefs.SetInt("LevelUnlocked", nextLevel);
        }

        // kiểm tra điểm cao nhất
        int bestScore = PlayerPrefs.GetInt("ScoreLevel_" + thisLevel, 0);
        if (score > bestScore)
        {
            PlayerPrefs.SetInt("ScoreLevel_" + thisLevel, score);
        }

        PlayerPrefs.Save();
    }

    IEnumerator ShowWin()
    {
        yield return new WaitForSeconds(2f); // delay 2 giây
        Object.SetActive(true);
        animator.SetBool("win", true);
    }
}
