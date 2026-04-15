using Unity.Netcode;
using UnityEngine;

// Отвечает за поведение аптечки: лечение игрока и её удаление/респавн
public class HealthPickup : NetworkBehaviour
{
    [SerializeField] private int _healAmount = 40; // количество HP, которое восстанавливает аптечка

    private PickupManager _manager;        // ссылка на менеджер аптечек (для респавна)
    private Vector3 _spawnPosition;        // позиция, где была заспавнена аптечка


    // Инициализация аптечки (передаётся менеджер и запоминается позиция)
    public void Init(PickupManager manager)
    {
        _manager = manager;
        _spawnPosition = transform.position;
    }

    // Срабатывает при входе другого объекта в триггер аптечки
    private void OnTriggerEnter(Collider other)
    {
        // вся логика только на сервере
        if (!IsServer) return;

        // проверяем, что это игрок
        var player = other.GetComponent<PlayerNetwork>();
        if (player == null) return;

        // мёртвый игрок не может подбирать аптечки
        if (!player.IsAlive.Value) return;

        // если HP уже полный — не лечим
        if (player.HP.Value >= 100) return;

        // увеличиваем HP, но не выше 100
        player.HP.Value = Mathf.Min(100, player.HP.Value + _healAmount);

        // уведомляем менеджер, чтобы он позже заспавнил аптечку снова
        _manager.OnPickedUp(_spawnPosition);

        // удаляем аптечку из сети
        NetworkObject.Despawn(true);
    }
}