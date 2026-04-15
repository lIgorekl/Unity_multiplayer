using Unity.Netcode;
using UnityEngine;

// Отвечает за стрельбу игрока: проверку условий, создание снаряда и расход патронов
public class PlayerShooting : NetworkBehaviour
{
    [SerializeField] private GameObject _projectilePrefab; // префаб снаряда
    [SerializeField] private Transform _firePoint;         // точка, откуда происходит выстрел

    [SerializeField] private float _cooldown = 0.4f; // задержка между выстрелами
    [SerializeField] private int _maxAmmo = 10;      // максимальное количество патронов

    private float _lastShotTime; // время последнего выстрела

    // количество патронов (видит только владелец, изменяет сервер)
    public NetworkVariable<int> Ammo = new(
        10,
        NetworkVariableReadPermission.Owner,
        NetworkVariableWritePermission.Server
    );

    private PlayerNetwork _playerNetwork; // ссылка на сетевые данные игрока


    // Инициализация при появлении в сети
    public override void OnNetworkSpawn()
    {
        // сервер задаёт стартовое количество патронов
        if (IsServer)
        {
            Ammo.Value = _maxAmmo;
        }

        _playerNetwork = GetComponent<PlayerNetwork>();
    }

    // Обработка ввода стрельбы
    private void Update()
    {
        // не даём стрелять мёртвому игроку
        if (_playerNetwork.HP.Value <= 0) return;

        // стрельба только у владельца
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Camera cam = Camera.main;

            // направление выстрела по камере
            Vector3 dir = cam.transform.forward;
            dir.y = 0f;
            dir.Normalize();

            // отправляем запрос на сервер
            ShootServerRpc(_firePoint.position, dir);
        }
    }

    // Сервер обрабатывает выстрел и создаёт снаряд
    [ServerRpc]
    private void ShootServerRpc(Vector3 pos, Vector3 dir, ServerRpcParams rpc = default)
    {
        // 1. Проверка: жив ли игрок
        if (_playerNetwork.HP.Value <= 0) return;

        // 2. Проверка: есть ли патроны
        if (Ammo.Value <= 0) return;

        // 3. Проверка: прошёл ли кулдаун
        if (Time.time < _lastShotTime + _cooldown) return;

        _lastShotTime = Time.time;

        // уменьшаем количество патронов
        Ammo.Value--;

        // создаём снаряд
        var go = Instantiate(
            _projectilePrefab,
            pos + dir * 1.2f,
            Quaternion.LookRotation(dir)
        );

        // инициализация направления
        go.GetComponent<Projectile>().Initialize(dir);

        // спавн в сеть с указанием владельца
        var no = go.GetComponent<NetworkObject>();
        no.SpawnWithOwnership(rpc.Receive.SenderClientId);
    }
}