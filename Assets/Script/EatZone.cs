using UnityEngine;
using System.Collections;

public class EatZone : MonoBehaviour
{
    public AudioClip eat;

    private AudioSource audioSource;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponentInParent<Animator>();
        audioSource = GetComponentInParent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
    animator.SetBool("is_eat", true);

    Collider2D col = other.GetComponent<Collider2D>();
    if(col != null) col.enabled = false;

    StartCoroutine(EatCandy(other.gameObject));
    }

    IEnumerator EatCandy(GameObject candy)
    {
        Vector3 start = candy.transform.position;
        Vector3 end = transform.position;

        float t = 0;

        while (t < 0.05f)
        {
            candy.transform.position = Vector3.Lerp(start, end, t / 0.2f);
            candy.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, t / 0.2f);
            t += Time.deltaTime;
            yield return null;
        }

        Destroy(candy);
        audioSource.PlayOneShot(eat);
    }

}
