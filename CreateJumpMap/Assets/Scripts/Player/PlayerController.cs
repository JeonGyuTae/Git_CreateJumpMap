// using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1;
    public float jumpPower = 0;
    private Vector2 curMovementInput;   // 이동 방향을 감지하기 위한 Player 입력 값 정보
    public LayerMask groundLayerMask;   // 점프 상태를 감지하기 위한 Ray_LayerMask

    [Header("Look")]
    public Transform cameraContainer;   // Player 리소스가 없으니 카메라만 돌리는 것으로 처리
    public float minXLook = -50;
    public float maxXLook = 50;
    private float camCurXRot;   // Mouse의 Delta 값을 받아오는 것
    public float lookSensitivity = 1;
    private Vector2 mouseDelta;
    public bool canLook = true;

    public delegate void Inventory();
    public event Inventory inventory;
    // = public Action inventory;
    public Collider _collider;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;    // 게임 시작 시 마우스 커서를 숨겨주는 기능
    }

    void FixedUpdate()
    {
        Move();     // 물리 연산을 하는 함수들은 FixedUpdate에서 처리하는 것이 좋음
    }

    private void LateUpdate()
    {
        if (canLook)
        {
            CameraLook();
        }
    }

    void Move()
    {
        Vector3 dir = transform.forward * curMovementInput.y + transform.right * curMovementInput.x;    // 방향 값을 정해주고
        dir *= moveSpeed;   // 힘을 곱해주고

        dir.y = _rigidbody.velocity.y;  // 점프하지 않았을 경우에는 y값을 유지시켜야 함

        _rigidbody.velocity = dir;
    }

    void CameraLook()
    {
        camCurXRot += mouseDelta.y * lookSensitivity;   // 'y' => Player의 시점_X 값을 변경하려면 Y축으로 회전시켜야 함
        camCurXRot = Mathf.Clamp(camCurXRot, minXLook, maxXLook);
        cameraContainer.localEulerAngles = new Vector3(-camCurXRot, 0, 0);  // '-' => Mouse를 상하로 움직였을 때 회전축이 반대인 현상을 수정하고자 함

        transform.eulerAngles += new Vector3(0, mouseDelta.x * lookSensitivity, 0);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
        {
            curMovementInput = context.ReadValue<Vector2>();
        }
        else if (context.phase == InputActionPhase.Canceled)
        {
            curMovementInput = Vector2.zero;
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        mouseDelta = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started && IsGrounded())
        {
            _rigidbody.AddForce(Vector2.up * jumpPower, ForceMode.Impulse);
        }
    }

    bool IsGrounded()
    {
        Ray[] rays = new Ray[4]     // 바닥과 맞닿은 상태인지 체크하기 위한 Ray 생성 (전후좌우 총 4개)
        {
            new Ray(transform.position + (transform.forward * 0.2f) + (transform.up * 0.01f), Vector3.down),
            new Ray(transform.position + (-transform.forward * 0.2f) + (transform.up * 0.01f), Vector3.down),
            new Ray(transform.position + (transform.right * 0.2f) + (transform.up * 0.01f), Vector3.down),
            new Ray(transform.position + (-transform.right * 0.2f) + (transform.up * 0.01f), Vector3.down)
        };

        for (int i = 0; i < rays.Length; i++)
        {
            if (Physics.Raycast(rays[i], 0.1f, groundLayerMask))
            {
                return true;
            }
        }

        return false;
    }

    public void OnInventory(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started)
        {
            inventory?.Invoke();

            ToggleCursor();
        }
    }

    void ToggleCursor()
    {
        bool toggle = Cursor.lockState == CursorLockMode.Locked;
        Cursor.lockState = toggle ? CursorLockMode.None : CursorLockMode.Locked;
        canLook = !toggle;
    }
}
