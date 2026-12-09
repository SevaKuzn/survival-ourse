using UnityEngine;


public class PlayerController : MonoBehaviour
    {
        public float movingSpeed;
        public float jumpForce;
        private float moveInput;

        private bool isGrounded;
        public Transform groundCheck;
        private Vector2 direction;

        private Rigidbody2D rb;
        private Animator animator;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
        }

        void Update()
        {
            moveInput = Input.GetAxis("Horizontal");
            direction = transform.right * moveInput;

            if (moveInput != 0)
            {
                animator.SetInteger("playerState", 1);
            }
            else
            {
                if (isGrounded) animator.SetInteger("playerState", 0);
            }

            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                rb.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
            }
            if (!isGrounded) animator.SetInteger("playerState", 2);

            CheckGround();
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = new Vector2(direction.x * movingSpeed, rb.linearVelocity.y);
        }

        private void CheckGround()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(groundCheck.transform.position, 0.6f);
            isGrounded = colliders.Length > 1;
        }
    }
