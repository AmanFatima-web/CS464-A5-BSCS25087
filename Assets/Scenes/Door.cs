
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private bool isOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            SetOpen(!isOpen);
        }
    }

    public void SetOpen(bool value)
    {
        if (animator == null) return;

        isOpen = value;
        animator.SetBool("Open", isOpen);
    }
}
