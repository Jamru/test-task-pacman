using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidbody;
    [SerializeField] private FixedJoystick joystick;

    [SerializeField] private float playerSpeed;

    void Start()
    {
        
    }

    void FixedUpdate()
    {
        rigidbody.velocity = new Vector3 (joystick.Horizontal * playerSpeed, rigidbody.velocity.y, joystick.Vertical * playerSpeed);
        if(joystick.Horizontal != 0 || joystick.Vertical != 0)
        {
            transform.rotation = Quaternion.LookRotation(rigidbody.velocity);
        }
    }
}
