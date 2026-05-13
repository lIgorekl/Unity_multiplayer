using UnityEngine;
using System.Collections;
using FishNet;
using FishNet.Object;

public class PickupManager : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Transform[] _points;
    [SerializeField] private float _delay = 10f;

    private void OnEnable()
    {
        InstanceFinder.ServerManager.OnServerConnectionState += OnServerState;
    }

    private void OnDisable()
    {
        if (InstanceFinder.ServerManager != null)
            InstanceFinder.ServerManager.OnServerConnectionState -= OnServerState;
    }

    private void OnServerState(FishNet.Transporting.ServerConnectionStateArgs args)
    {
        if (args.ConnectionState != FishNet.Transporting.LocalConnectionState.Started)
            return;

        SpawnAll();

        Debug.Log("[PickupManager] Spawned all pickups.");
    }

    public void OnPickedUp(Vector3 pos)
    {
        StartCoroutine(Respawn(pos));
    }

    private IEnumerator Respawn(Vector3 pos)
    {
        yield return new WaitForSeconds(_delay);
        Spawn(pos);
    }

    private void Spawn(Vector3 pos)
    {
        var go = Instantiate(_prefab, pos, Quaternion.identity);
        go.GetComponent<HealthPickup>().Init(this);
        InstanceFinder.ServerManager.Spawn(go);
    }

    private void SpawnAll()
    {
        foreach (var p in _points)
            Spawn(p.position);
    }

    public void ForceSpawn()
    {
        SpawnAll();
    }
}