using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class PickupManager : MonoBehaviour
{
    [SerializeField] private GameObject _pickupPrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private float _respawnDelay = 10f;

    private void Start()
    {
        if (NetworkManager.Singleton != null &&
            NetworkManager.Singleton.IsServer)
        {
            SpawnAll();
        }
    }

    public void OnPickedUp(Vector3 position)
    {
        StartCoroutine(Respawn(position));
    }

    private IEnumerator Respawn(Vector3 pos)
    {
        yield return new WaitForSeconds(_respawnDelay);
        SpawnPickup(pos);
    }

    private void SpawnPickup(Vector3 pos)
    {
        if (_pickupPrefab == null)
        {
            Debug.LogError("Pickup prefab not assigned!");
            return;
        }

        var go = Instantiate(_pickupPrefab, pos, Quaternion.identity);

        go.GetComponent<HealthPickup>().Init(this);
        go.GetComponent<NetworkObject>().Spawn();
    }

    private void SpawnAll()
    {
        foreach (var point in _spawnPoints)
        {
            SpawnPickup(point.position);
            Debug.Log("SpawnAll called, points: " + _spawnPoints.Length);
        }
    }

    public void ForceSpawn()
    {
        SpawnAll();
    }
}