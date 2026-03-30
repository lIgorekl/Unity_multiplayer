using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _gravity = -9.81f;

    private CharacterController _cc;
    private float _verticalVelocity;
    private Camera _camera;

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
    }

    private void Update()
    {
        var playerNet = GetComponent<PlayerNetwork>();
        if (!playerNet.IsAlive.Value) return;

        if (!IsOwner) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = _camera.transform.forward;
        Vector3 right = _camera.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 move = (forward * v + right * h).normalized * _speed;

        _verticalVelocity += _gravity * Time.deltaTime;
        move.y = _verticalVelocity;

        _cc.Move(move * Time.deltaTime);

        Vector3 cameraForward = _camera.transform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        Vector3 horizontalMove = new Vector3(move.x, 0f, move.z);

        Vector3 lookDirection = horizontalMove;

        if (lookDirection.sqrMagnitude < 0.01f)
        {
            // если не двигаемся — смотрим туда, куда камера
            lookDirection = cameraForward;
        }

        if (lookDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                10f * Time.deltaTime
            );
        }

        if (_cc.isGrounded)
            _verticalVelocity = 0f;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        _camera = Camera.main;
    }
}