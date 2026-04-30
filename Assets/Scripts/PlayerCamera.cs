using UnityEngine;
using FishNet.Object;

// Отвечает за управление камерой локального игрока (вращение и следование за персонажем)
public class PlayerCamera : NetworkBehaviour
{
    [SerializeField] private float _distance = 6f;     // расстояние камеры от игрока
    [SerializeField] private float _sensitivity = 2f;  // чувствительность мыши
    [SerializeField] private float _minY = -30f;       // минимальный угол по вертикали
    [SerializeField] private float _maxY = 60f;        // максимальный угол по вертикали

    private float _yaw;    // поворот по горизонтали (вокруг Y)
    private float _pitch;  // поворот по вертикали

    private Camera _cam;   // ссылка на основную камеру


    // Инициализация камеры при спавне сетевого объекта
    public override void OnStartNetwork()
    {
        if (!base.Owner.IsLocalClient)
        {
            enabled = false;
            return;
        }

        _cam = Camera.main;

        if (_cam == null)
        {
            Debug.LogError("Camera not found!");
            return;
        }

        // ПРИВЯЗКА КАМЕРЫ К ИГРОКУ
        _cam.transform.SetParent(transform);
        _cam.transform.localPosition = new Vector3(0, 2, -6);
        _cam.transform.localRotation = Quaternion.identity;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Обновление позиции и вращения камеры после всех перемещений (чтобы не дёргалась)
    private void LateUpdate()
    {
        if (_cam == null) return;

        // получаем ввод мыши
        float mouseX = Input.GetAxis("Mouse X") * _sensitivity * 100f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * _sensitivity * 100f * Time.deltaTime;

        // обновляем углы поворота
        _yaw += mouseX;
        _pitch -= mouseY;

        // ограничиваем вертикальный угол
        _pitch = Mathf.Clamp(_pitch, _minY, _maxY);

        // вычисляем вращение камеры
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);

        // смещение камеры относительно игрока
        Vector3 offset = rotation * new Vector3(0, 0, -_distance);

        // устанавливаем позицию камеры
        _cam.transform.position = transform.position + offset;

        // камера смотрит на игрока (чуть выше центра)
        _cam.transform.LookAt(transform.position + Vector3.up * 1.5f);
    }
}