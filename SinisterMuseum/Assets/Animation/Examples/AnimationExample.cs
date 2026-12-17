using UnityEngine;

public class AnimationExample : MonoBehaviour
{
    [SerializeField] private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetTrigger("Trigger");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
