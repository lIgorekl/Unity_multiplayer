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
        if (!base.Owner.IsLocalClient) return;
        _camera = Camera.main;
    }

    private void Update()
    {
        if (!_player.IsAlive.Value) return;
        if (!base.Owner.IsLocalClient) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = _camera.transform.forward;
        Vector3 right = _camera.transform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 move = (forward * v + right * h).normalized * _speed;

        _verticalVelocity += _gravity * Time.deltaTime;
        move.y = _verticalVelocity;

        _cc.Move(move * Time.deltaTime);

        if (_cc.isGrounded)
            _verticalVelocity = 0f;
    }
}