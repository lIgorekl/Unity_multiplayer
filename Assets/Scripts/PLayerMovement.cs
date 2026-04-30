using FishNet.Object;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _gravity = -9.81f;

    private CharacterController _cc;
    private float _verticalVelocity;
    private Camera _camera;

    private PlayerNetwork _player;

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _player = GetComponent<PlayerNetwork>();
    }

    public override void OnStartNetwork()
    {
        if (base.Owner.IsLocalClient)
            _camera = Camera.main;
    }

    private void Update()
    {
        if (_player == null) return;
        if (!_player.IsAlive.Value) return;
        if (!base.Owner.IsLocalClient) return;
        if (_camera == null) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 input = new Vector3(h, 0, v);

        // получаем направление камеры
        Vector3 forward = _camera.transform.forward;
        forward.y = 0f;
        forward.Normalize();

        // отправляем на сервер
        MoveServerRpc(input, forward);
    }

    [ServerRpc(RequireOwnership = false)]
    private void MoveServerRpc(Vector3 input, Vector3 forward)
    {
        if (_cc == null || !_cc.enabled)
            return;

        if (!_player.IsAlive.Value) return;

        if (forward.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(forward);

        Vector3 right = transform.right;

        Vector3 move = (forward * input.z + right * input.x).normalized * _speed;

        _verticalVelocity += _gravity * Time.deltaTime;
        move.y = _verticalVelocity;

        _cc.Move(move * Time.deltaTime);

        if (_cc.isGrounded)
            _verticalVelocity = 0f;
    }
}