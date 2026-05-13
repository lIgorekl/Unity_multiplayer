using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using FishNet;

public class PlayerShooting : NetworkBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _cooldown = 0.4f;
    [SerializeField] private int _maxAmmo = 10;

    public readonly SyncVar<int> Ammo = new();

    private float _lastShotTime;
    private PlayerNetwork _player;

    public override void OnStartNetwork()
    {
        _player = GetComponent<PlayerNetwork>();

        if (base.IsServerInitialized)
            Ammo.Value = _maxAmmo;
    }

    private void Update()
    {
        if (_player == null) return;
        if (!_player.IsAlive.Value) return;
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsMatchRunning())
        {
            return;
        }
        if (!base.IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Vector3 dir = Camera.main.transform.forward;
            dir.y = 0;
            dir.Normalize();

            ShootServerRpc(_firePoint.position, dir);
        }
    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 pos, Vector3 dir)
    {
        if (!_player.IsAlive.Value) return;
        if (Ammo.Value <= 0) return;
        if (Time.time < _lastShotTime + _cooldown) return;

        _lastShotTime = Time.time;
        Ammo.Value--;

        var go = Instantiate(_projectilePrefab, pos + dir, Quaternion.LookRotation(dir));
        go.GetComponent<Projectile>().Initialize(dir, _player);

        InstanceFinder.ServerManager.Spawn(go);
    }

    public int GetAmmo()
    {
        return Ammo.Value;
    }

    public void ResetAmmo()
    {
        Ammo.Value = _maxAmmo;
    }
}