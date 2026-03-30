using Unity.Netcode;
using UnityEngine;

public class PlayerShooting : NetworkBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;

    [SerializeField] private float _cooldown = 0.4f;
    [SerializeField] private int _maxAmmo = 10;

    private float _lastShotTime;
    
    public NetworkVariable<int> Ammo = new(
        10,
        NetworkVariableReadPermission.Owner,
        NetworkVariableWritePermission.Server
    );

    private PlayerNetwork _playerNetwork;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            Ammo.Value = _maxAmmo;
        }
        
        _playerNetwork = GetComponent<PlayerNetwork>();
    }

    private void Update()
    {
        if (_playerNetwork.HP.Value <= 0) return;

        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Camera cam = Camera.main;

            Vector3 dir = cam.transform.forward;
            dir.y = 0f;
            dir.Normalize();

            ShootServerRpc(_firePoint.position, dir);
        }
    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 pos, Vector3 dir, ServerRpcParams rpc = default)
    {
        // 1. Жив ли игрок
        if (_playerNetwork.HP.Value <= 0) return;

        // 2. Патроны
        if (Ammo.Value <= 0) return;

        // 3. Кулдаун
        if (Time.time < _lastShotTime + _cooldown) return;

        _lastShotTime = Time.time;
        Ammo.Value--;

        var go = Instantiate(
            _projectilePrefab,
            pos + dir * 1.2f,
            Quaternion.LookRotation(dir)
        );

        go.GetComponent<Projectile>().Initialize(dir);

        var no = go.GetComponent<NetworkObject>();
        no.SpawnWithOwnership(rpc.Receive.SenderClientId);
    }
}