using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    public static PlayerSpawnManager Instance;

    [SerializeField] private Transform[] _spawnPoints;

    private int _lastIndex = -1;

    private void Awake()
    {
        Instance = this;
    }

    public Vector3 GetSpawnPosition()
    {
        if (_spawnPoints == null || _spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points set!");
            return Vector3.zero;
        }

        int index;

        do
        {
            index = Random.Range(0, _spawnPoints.Length);
        }
        while (_spawnPoints.Length > 1 && index == _lastIndex);

        _lastIndex = index;

        Debug.Log("Spawn index: " + index);

        return _spawnPoints[index].position;
    }
}