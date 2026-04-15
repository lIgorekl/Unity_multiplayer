using UnityEngine;

// Отвечает за выбор точки спавна игроков на сцене
public class PlayerSpawnManager : MonoBehaviour
{
    public static PlayerSpawnManager Instance; // глобальный доступ к менеджеру

    [SerializeField] private Transform[] _spawnPoints; // массив точек спавна

    private int _lastIndex = -1; // индекс последней использованной точки


    private void Awake()
    {
        // сохраняем ссылку на единственный экземпляр
        Instance = this;
    }

    // Возвращает случайную позицию для спавна игрока
    public Vector3 GetSpawnPosition()
    {
        // проверка, что точки заданы
        if (_spawnPoints == null || _spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points set!");
            return Vector3.zero;
        }

        int index;

        // выбираем случайную точку, отличную от предыдущей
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