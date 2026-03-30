using Unity.Netcode;
using UnityEngine;

public class PlayerCamera : NetworkBehaviour
{
    [SerializeField] private float _distance = 6f;
    [SerializeField] private float _sensitivity = 2f;
    [SerializeField] private float _minY = -30f;
    [SerializeField] private float _maxY = 60f;

    private float _yaw;
    private float _pitch;

    private Camera _cam;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }

        _cam = Camera.main;

        // блокируем курсор
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (_cam == null) return;

        float mouseX = Input.GetAxis("Mouse X") * _sensitivity * 100f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * _sensitivity * 100f * Time.deltaTime;

        _yaw += mouseX;
        _pitch -= mouseY;

        _pitch = Mathf.Clamp(_pitch, _minY, _maxY);

        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -_distance);

        _cam.transform.position = transform.position + offset;
        _cam.transform.LookAt(transform.position + Vector3.up * 1.5f);
    }
}