using UnityEngine;
using UnityEngine.Audio;

public class OmNomSound : MonoBehaviour
{
    public AudioClip closeMouth;
    public AudioClip openMouth;
    public AudioClip eat;
    public AudioClip sad;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public void CloseMouth()
    {
        audioSource.PlayOneShot(closeMouth);

    }

    public void OpenMouth()
    {
        audioSource.PlayOneShot(openMouth);

    }

    public void Eat()
    {
        audioSource.PlayOneShot(eat);

    }

    public void Sad()
    {
        audioSource.PlayOneShot(sad);

    }

}
