using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject panel;

    public void ContinueGame(){
        panel.SetActive(false);
    }

    public void PauseGame(){
        panel.SetActive(true);
    }
}
