using UnityEngine;

public class MouthOpenZone : MonoBehaviour
{

    private Animator animator;

    private void Awake()
    {
        animator = GetComponentInParent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        animator.SetBool("open_mouth", true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {   
        animator.SetBool("open_mouth", false);
    }
}