using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class PlayerController2D : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float deadzone = 0.2f;            // 手把微飄門檻
    [HideInInspector] public bool inputEnabled = true;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;               // 重要：平面移動避免被重力拉走
        _rb.freezeRotation = true;
        _rb.velocity = Vector2.zero;         // 啟動即歸零
    }

    // PlayerInput: Behavior = Send Messages 時會呼叫這個
    public void OnMove(InputValue value)
    {
        if (!inputEnabled) { _moveInput = Vector2.zero; return; }

        Vector2 v = value.Get<Vector2>();

        // Deadzone（防止手把微飄）
        if (v.sqrMagnitude < deadzone * deadzone)
            v = Vector2.zero;

        _moveInput = v;
    }

    private void FixedUpdate()
    {
        _rb.velocity = _moveInput * moveSpeed;
    }

    private void OnDisable()
    {
        // 元件關閉/切場景時，確保不留殘速
        _moveInput = Vector2.zero;
        if (_rb) _rb.velocity = Vector2.zero;
    }
}