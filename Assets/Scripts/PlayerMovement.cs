using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
// Отвечает за движение игрока, гравитацию и поворот в сторону движения/камеры
public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private float _speed = 5f;      // скорость передвижения
    [SerializeField] private float _gravity = -9.81f; // сила гравитации

    private CharacterController _cc;   // компонент движения
    private float _verticalVelocity;   // вертикальная скорость (гравитация)
    private Camera _camera;            // камера игрока


    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
    }

    // Обрабатывает ввод, движение, гравитацию и поворот игрока
    private void Update()
    {
        // получаем сетевые данные игрока
        var playerNet = GetComponent<PlayerNetwork>();

        // мёртвый игрок не двигается
        if (!playerNet.IsAlive.Value) return;

        // движение только у владельца
        if (!IsOwner) return;

        // ввод WASD
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // направления относительно камеры
        Vector3 forward = _camera.transform.forward;
        Vector3 right = _camera.transform.right;

        // убираем вертикальную составляющую
        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        // итоговое направление движения
        Vector3 move = (forward * v + right * h).normalized * _speed;

        // применяем гравитацию
        _verticalVelocity += _gravity * Time.deltaTime;
        move.y = _verticalVelocity;

        // двигаем персонажа
        _cc.Move(move * Time.deltaTime);

        // направление взгляда камеры
        Vector3 cameraForward = _camera.transform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        // горизонтальное движение (без Y)
        Vector3 horizontalMove = new Vector3(move.x, 0f, move.z);

        Vector3 lookDirection = horizontalMove;

        // если стоим — смотрим туда, куда камера
        if (lookDirection.sqrMagnitude < 0.01f)
        {
            lookDirection = cameraForward;
        }

        // плавный поворот игрока
        if (lookDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                10f * Time.deltaTime
            );
        }

        // сбрасываем вертикальную скорость на земле
        if (_cc.isGrounded)
            _verticalVelocity = 0f;
    }

    // Инициализация камеры для локального игрока
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        _camera = Camera.main;
    }
}