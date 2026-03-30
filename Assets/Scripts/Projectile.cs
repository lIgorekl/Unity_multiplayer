using Unity.Netcode;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _speed = 18f;
    [SerializeField] private int _damage = 20;

    private Vector3 _direction;

    private void Update()
    {
        if (!IsServer) return;

        transform.position += _direction * _speed * Time.deltaTime;
    }

    public override void OnNetworkSpawn()
    {
    
    }

    public void Initialize(Vector3 dir)
    {
        _direction = dir;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        var target = other.GetComponent<PlayerNetwork>();
        if (target == null) return;

        // ❗ не бьём себя
        if (target.OwnerClientId == OwnerClientId) return;

        int newHp = Mathf.Max(0, target.HP.Value - _damage);
        target.HP.Value = newHp;

        NetworkObject.Despawn(true);
    }
}