using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody _rb; //Player Property Variable
    private WirelessMotionController _controller;
    //Forward Speed Variables
    private float _currentSpeed = 0f;
    [Tooltip("The maximum forward speed the kart can reach.")]
    public float maxSpeed;
    [Tooltip("The maxiwan backward speed the kart can reach.")]
    public float minSpeed = -5;
    [SerializeField, Tooltip("The acceleration.")]
    private float acceleration;

    private Vector3 _turnAngle;
    [SerializeField, Tooltip("Max angular speed for rotations.")]
    private float maxRotationAngle;
    [SerializeField, Tooltip("Rotation Speed.")]
    private float rotationSpeed;
    [SerializeField, Tooltip("Hand use to show rotations.")]
    private Transform hands;
    [SerializeField, Tooltip("Front left wheel.")]
    private Transform frontLeftWheel;
    [SerializeField, Tooltip("Front right wheel.")]
    private Transform frontRightWheel;


    // Start is called before the first frame update
    void Start()
    {
        
    }
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _controller = GetComponent<WirelessMotionController>();
    }


    // Update is called once per frame
    // void Update()
    // {
    //     if (Input.GetKey(KeyCode.W)) //Move forward when press W
    //     {
    //         _currentSpeed = Mathf.Lerp(_currentSpeed, maxSpeed, Time.deltaTime * acceleration * 1f);
    //         Debug.Log("Move forward");
    //     }
    //     else if (Input.GetKey(KeyCode.S)) //Move backward when press S
    //     {
    //         _currentSpeed = Mathf.Lerp(_currentSpeed, minSpeed, Time.deltaTime * acceleration * 2f);
    //         Debug.Log("Move backward");
    //     }
    //     else //Slow down when no key's pressed
    //     {
    //         _currentSpeed = Mathf.Lerp(_currentSpeed, 0, Time.deltaTime * acceleration * 6f);
    //     }

    //     if (Input.GetKey(KeyCode.A)) //Rotate left when press A
    //     {
    //         RotateVisual(maxRotationAngle, rotationSpeed * 1f);
    //     }
    //     else if (Input.GetKey(KeyCode.D)) //Rotate right when press D
    //     {
    //         RotateVisual(-maxRotationAngle, rotationSpeed * 1f);
    //     }
    //     else //Rotate back when no key's pressed
    //     {
    //         RotateVisual(0, rotationSpeed * 3f);
    //     }


    // }
    // void FixedUpdate()
    // {
    //     Move();
    // }

    void Update()
    {
        // 移除原本的 Input.GetKey(KeyCode.W/A/S/D)
        // 改為直接使用你寫好的遙控器轉向邏輯
        ControllerSteer();
    }

    void FixedUpdate()
    {
        // 移除原本的 Move();
        // 改為直接使用你寫好的遙控器移動邏輯
        ControllerMove();
    }

    // Move the player forward
    void Move()
    {
        RotateRigidbody();
        // Calculate current speed
        Vector3 velocity = _currentSpeed * transform.forward;
        velocity.y = _rb.velocity.y; // Keep the gravity
        _rb.velocity = velocity; // Apply the speed to the rigidbody
    }

    //Regularize angle between -180~180 
    private float RegularizeAngle(float angle)
    {
        //equivalent to angle = (angle + 540) % 360 - 180;
        angle = (angle > 180) ? angle - 360 : angle;
        angle = (angle < -180) ? angle + 360 : angle;
        return angle;
    }

    //Rotate the kart's visual to target angle
    private void RotateVisual(float targetAngle, float rotateSpeed)
    {
        float handAngle = RegularizeAngle(hands.localRotation.eulerAngles.z);
        float wheelAngle = RegularizeAngle(frontLeftWheel.localRotation.eulerAngles.y);
        hands.Rotate(0, 0, (targetAngle - handAngle) * Time.deltaTime * rotateSpeed, Space.Self);
        frontLeftWheel.Rotate(0, (-targetAngle - wheelAngle) * Time.deltaTime * rotateSpeed, 0, Space.Self);
        frontRightWheel.Rotate(0, (-targetAngle - wheelAngle) * Time.deltaTime * rotateSpeed, 0, Space.Self);
    }

    //Turn the kart's rigidbody's direction according to frontwheel
    private void RotateRigidbody()
    {
        // 如果速度幾乎為 0（沒按板機），就不允許原地轉向
        if (Mathf.Abs(_currentSpeed) < 0.1f) return;
        _turnAngle = frontLeftWheel.eulerAngles - transform.eulerAngles;
        _turnAngle.y = RegularizeAngle(_turnAngle.y);
        Quaternion deltaRotation = Quaternion.Euler(Mathf.Sign(_currentSpeed) * Time.fixedDeltaTime * _turnAngle);
        _rb.MoveRotation(_rb.rotation * deltaRotation);
    }

    void ControllerSteer()
    {
        RotateVisual(_controller.yaw, rotationSpeed * 1f);
    }

    void ControllerMove()
    {
        if(_controller.isTriggered)
        {
            _currentSpeed = Mathf.Lerp(_currentSpeed, maxSpeed, Time.fixedDeltaTime * acceleration * 1f);
        }
        else
        {
            _currentSpeed = Mathf.Lerp(_currentSpeed, 0, Time.fixedDeltaTime * acceleration * 6f);
        }

        RotateRigidbody();

        Vector3 velocity = _currentSpeed * transform.forward;
        velocity.y = _rb.velocity.y;
        _rb.velocity = velocity;
    }


}
