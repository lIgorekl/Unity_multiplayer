using FishNet.Object;
using UnityEngine;

public class HealthPickup : NetworkBehaviour
{
    [SerializeField] private int _heal = 40;

    private PickupManager _manager;
    private Vector3 _pos;

    public void Init(PickupManager m)
    {
        _manager = m;
        _pos = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!base.IsServerInitialized) return;

        var player = other.GetComponent<PlayerNetwork>();
        if (player == null) return;

        if (!player.IsAlive.Value) return;
        if (player.HP.Value >= 100) return;

        player.HP.Value = Mathf.Min(100, player.HP.Value + _heal);

        _manager.OnPickedUp(_pos);
        base.Despawn(gameObject);
    }
}