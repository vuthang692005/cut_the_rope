using UnityEngine;

public class SadZone : MonoBehaviour
{
    public Animator animator;

    private void OnTriggerEnter2D(Collider2D other)
    {
        animator.SetBool("is_sad", true);
    }
}
