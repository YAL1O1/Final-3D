using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _torqueForce;
    [SerializeField] private Rigidbody _ballRigidbody;
    [SerializeField] private Rigidbody _playerRigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jump;
    [SerializeField] private float _mouseSensitivity;

    private Transform _cameraArmTrans;
    private float _rotationX;
    private float _rotationY;
    private bool _isGrounded;
    float lastMoveTime = -1f;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _cameraArmTrans = Camera.main.transform.parent;
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        // Rotates the player based on where the mouse is pointed.
        // You don't need to change this code.
        float mouseY = Input.GetAxis("Mouse Y");
        _rotationY += mouseY * _mouseSensitivity;
        _rotationY = Mathf.Clamp(_rotationY, -60.0f, 60.0f);

        float mouseX = Input.GetAxis("Mouse X");
        _rotationX += mouseX * _mouseSensitivity;

        _cameraArmTrans.localEulerAngles = new Vector3(-_rotationY, 0, 0);
        transform.localEulerAngles = new Vector3(0, _rotationX, 0);

        // Code the player's left/right movement and jump using the veritcal
        //      and horizontal input.
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        transform.Translate(_moveSpeed * Time.deltaTime * new Vector3(horizontal, 0, vertical));

        if (_isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            _playerRigidbody.linearVelocity = new(_playerRigidbody.linearVelocity.x, _jump, _playerRigidbody.linearVelocity.z);
            _isGrounded = false;
        }

        // This rotates the ball as you move.
        // You don't need to change this code.
        _ballRigidbody.AddTorque((
            ((horizontal + mouseX * _mouseSensitivity) * transform.forward) +
            (vertical * transform.right))
            * _torqueForce
        );

        // Animators
        if (Mathf.Abs(mouseX * _mouseSensitivity) > 0.1f || Mathf.Abs(vertical) > 0.1f || Mathf.Abs(horizontal) > 0.1f)
            lastMoveTime = Time.time;
        _animator.SetBool("walking", Time.time - lastMoveTime < 0.1f);
        _animator.SetBool("flying", !_isGrounded);
    }

    // ------------------------------------------------------------------------
    // Utilize a COLLISION method to prevent the player from double jumping.
    // The player should only be able to jump after making contact with the ground.
    private void OnCollisionStay(Collision collision)
    {
        if (_playerRigidbody.linearVelocity.y > 0.05f)
            return;

        foreach (ContactPoint contact in collision.contacts)
            if (contact.normal.y > 0.7f)
                _isGrounded = true;
    }
}
