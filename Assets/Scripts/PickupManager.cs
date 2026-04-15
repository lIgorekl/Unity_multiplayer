using Unity.Netcode;
using UnityEngine;
using System.Collections;

// Отвечает за спавн аптечек, их респавн после подбора и управление точками появления
public class PickupManager : MonoBehaviour
{
    [SerializeField] private GameObject _pickupPrefab;   // префаб аптечки
    [SerializeField] private Transform[] _spawnPoints;   // точки спавна аптечек
    [SerializeField] private float _respawnDelay = 10f;  // задержка перед респавном

    // При старте сервера создаём все аптечки
    private void Start()
    {
        // выполняется только на сервере
        if (NetworkManager.Singleton != null &&
            NetworkManager.Singleton.IsServer)
        {
            SpawnAll();
        }
    }

    // Вызывается аптечкой при подборе — запускает респавн
    public void OnPickedUp(Vector3 position)
    {
        StartCoroutine(Respawn(position));
    }

    // Ждёт время и заново создаёт аптечку
    private IEnumerator Respawn(Vector3 pos)
    {
        yield return new WaitForSeconds(_respawnDelay);
        SpawnPickup(pos);
    }

    // Создаёт одну аптечку в указанной позиции
    private void SpawnPickup(Vector3 pos)
    {
        if (_pickupPrefab == null)
        {
            Debug.LogError("Pickup prefab not assigned!");
            return;
        }

        // создаём объект аптечки
        var go = Instantiate(_pickupPrefab, pos, Quaternion.identity);

        // передаём ссылку на менеджер
        go.GetComponent<HealthPickup>().Init(this);

        // спавним в сеть (важно: только сервер)
        go.GetComponent<NetworkObject>().Spawn();
    }

    // Спавнит аптечки во всех точках
    private void SpawnAll()
    {
        foreach (var point in _spawnPoints)
        {
            SpawnPickup(point.position);
        }

        Debug.Log("SpawnAll called, points: " + _spawnPoints.Length);
    }

    // Принудительный запуск спавна (например, после старта Host)
    public void ForceSpawn()
    {
        SpawnAll();
    }
}