using System;
using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    
    [SerializeField] private float velocity;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private KeyCode jumpKeyCode = KeyCode.Space;

  [Header("Jump Verification")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private float raycastDistance;
    [SerializeField] private bool canJump = false;
    [SerializeField] private int jumps = 2;

    private float _direction;
    private Rigidbody Rigidbody;

    private void Awake()
    {
        Rigidbody = GetComponent<Rigidbody>();
    }
    void Update()
    {
        _direction = Input.GetAxis("Horizontal");
        Rigidbody.linearVelocity= new Vector3(_direction * velocity, Rigidbody.linearVelocity.y,0);
        if (Input.GetKeyDown(jumpKeyCode) && jumps > 0)
        {
            Rigidbody.AddForce(Vector2.up * jumpForce, ForceMode.Impulse);
            jumps--;
        }
    }

    private void FixedUpdate()
    {

        RaycastHit raycastHit;
        Physics.Raycast(Vector3.left,Vector3.right);

        if (Physics.Raycast(transform.position,transform.TransformDirection(Vector3.down),out raycastHit))
        {
            canJump = true;
            jumps = 1;

            Debug.DrawRay(transform.position, Vector3.down * raycastDistance, Color.green);
        }
       
        else
        {
            canJump = false;

            Debug.DrawRay(transform.position, Vector3.down * raycastDistance, Color.red);
        }
    }

}

