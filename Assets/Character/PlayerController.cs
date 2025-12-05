using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public CharacterController2D controller;
    public Animator  animator;

    private float horizontalMove = 0f;
    public float runSpeed = 50f;
    bool jump = false;

    private void Awake()
    {
        // Try to auto-assign if not set in Inspector
        controller = GetComponent<CharacterController2D>();
        animator = GetComponent<Animator>();
        
    }

    void Update()
    {
        horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
        animator.SetFloat("Speed", Mathf.Abs(horizontalMove));
        //Debug.Log("Horizontal: " + horizontalMove);

        if (Input.GetButtonDown("Jump"))
        {
            jump = true;
            Debug.Log("jump");
        }
    }

    void FixedUpdate()
    {
        
            controller.Move(horizontalMove * Time.fixedDeltaTime, false, jump);
            jump = false;
        
    }
}