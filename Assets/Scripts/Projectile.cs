using FishNet.Object;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _speed = 18f;
    [SerializeField] private int _damage = 20;

    private Vector3 _dir;
    private PlayerNetwork _owner;

    public void Initialize(Vector3 dir, PlayerNetwork owner)
    {
        _dir = dir;
        _owner = owner;
    }

    private void Update()
    {
        if (!base.IsServerInitialized) return;

        transform.position += _dir * _speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!base.IsServerInitialized) return;

        var target = other.GetComponent<PlayerNetwork>();
        if (target == null) return;

        target.HP.Value = Mathf.Max(0, target.HP.Value - _damage);

        if (_owner != null)
        {
            _owner.Score.Value += 10;
        }

        base.Despawn(gameObject);
    }
}