using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    public void ReLoad()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Menu()
    {
        SceneManager.LoadScene("menu");
    }

    public void Home()
    {
        SceneManager.LoadScene("Home");
    }

    public void NextLevel()
    {
        int thisLevel = int.Parse(gameObject.scene.name);
        int nextLevel = thisLevel + 1;
        string sceneName = nextLevel.ToString();

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene("menu");
        }
    }
}
