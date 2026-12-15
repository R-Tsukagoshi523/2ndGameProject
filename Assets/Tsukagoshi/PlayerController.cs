using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 左スティックでワールド座標の X/Z 平面を移動します。
/// Input Actions に Vector2 の Move アクションを作り、Gamepad Left Stick を割り当ててください。
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class GamepadStickMover : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField, Min(0f)] private float moveSpeed = 5f;

    private CharacterController characterController;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }
    private void OnEnable()
    {
        if (moveAction != null)
            moveAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.action.Disable();
    }

    private void Update()
    {
        if (moveAction == null)
            return;

        Vector2 stick = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);
        Vector3 move = new Vector3(stick.x, 0f, stick.y);
        characterController.Move(move * moveSpeed * Time.deltaTime);
    }
}