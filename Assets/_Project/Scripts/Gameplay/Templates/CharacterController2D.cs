using UnityEngine;

namespace UnityEcosystem.Gameplay.Templates
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class CharacterController2D : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 8f;
        [SerializeField] private float jumpForce = 12f;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private Transform groundCheck;

        private Rigidbody2D _rb;
        private bool _isGrounded;
        private float _horizontalInput;
        private const float GroundCheckRadius = 0.2f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        private void Update()
        {
            // Gather standard inputs
            _horizontalInput = Input.GetAxisRaw("Horizontal");

            if (Input.GetButtonDown("Jump") && _isGrounded)
            {
                Jump();
            }
        }

        private void FixedUpdate()
        {
            CheckGround();
            Move();
        }

        private void Move()
        {
            _rb.velocity = new Vector2(_horizontalInput * moveSpeed, _rb.velocity.y);

            // Flip character sprite direction
            if (_horizontalInput > 0)
                transform.localScale = new Vector3(1, 1, 1);
            else if (_horizontalInput < 0)
                transform.localScale = new Vector3(-1, 1, 1);
        }

        private void Jump()
        {
            _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
        }

        private void CheckGround()
        {
            if (groundCheck != null)
            {
                _isGrounded = Physics2D.OverlapCircle(groundCheck.position, GroundCheckRadius, groundLayer);
            }
            else
            {
                _isGrounded = true; // Fallback if check transform not set
            }
        }
    }
}
