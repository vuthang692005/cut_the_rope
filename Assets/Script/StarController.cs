using UnityEngine;

public class StarControler : MonoBehaviour
{
    public AudioClip star1Sound;
    public AudioClip star2Sound;
    public AudioClip star3Sound;

    private AudioSource audioSource;
    private Animator animator;
    public static int CountStar = 0;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        CountStar = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CountStar++;
        animator.SetBool("remove", true);
        if(CountStar == 1) audioSource.PlayOneShot(star1Sound);
        else if(CountStar == 2) audioSource.PlayOneShot(star2Sound);
        else audioSource.PlayOneShot(star3Sound);
    }

    public void DestroyStar()
    {
        Destroy(gameObject);
    }
}
