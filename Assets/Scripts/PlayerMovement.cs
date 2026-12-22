using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    private InputAction _moveAction;
    private Vector2 _moveValues;
    private InputAction _jumpAction;
    private Rigidbody2D _rb2D;
    private Animator _ani;
    private SpriteRenderer _sr;
    [SerializeField] private float _maxSpeed = 5.0f;
    [SerializeField] private float _deceleration = 50.0f;
    [SerializeField] private float _acceleration = 50.0f;
    [SerializeField] private float _jumpSpeed = 2.0f;
    private float _playerRadius = 0.5f;
    private bool _isGrounded = false;
    private bool _isDead = false;
    private bool temp = false;
    private Vector3 _playerOffset = new Vector3(0.0f, -0.5f, 0.0f);



    void Start()
    {
        _rb2D = GetComponent<Rigidbody2D>();
        _ani = GetComponent<Animator>();
        _sr = GetComponent<SpriteRenderer>();

        _jumpAction = InputSystem.actions.FindAction("Jump");
        _moveAction = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        _moveValues = _moveAction.ReadValue<Vector2>();

        //_isGrounded = IsGrounded();
    }

    void FixedUpdate()
    {
        if (_moveValues != Vector2.zero)
        {
            _rb2D.AddForce(new Vector2(_moveValues.x * _acceleration, 0.0f), ForceMode2D.Force);

            if (_rb2D.linearVelocity.magnitude > _maxSpeed)
            {
                _rb2D.linearVelocity = _rb2D.linearVelocity.normalized * _maxSpeed;
            }
        }
        else
        {
            _rb2D.AddForce(_rb2D.linearVelocity * -_deceleration, ForceMode2D.Force);
        }
    }

    /*private bool IsGrounded()
    {
        bool temp = false;
        LayerMask mask = LayerMask.GetMask("Ground");

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position + _playerOffset, _playerRadius, mask);

        foreach(Collider2D col in hits)
        {
            if (col.transform.position.y < transform.position.y)
            {
                temp = true;
                break;
            }
        }
    }*/

    public void Jump()
    {
        if (_jumpAction.IsPressed() && _isGrounded)
        {
            _rb2D.AddForce(Vector3.up * _jumpSpeed, ForceMode2D.Force);
        }
    }
}