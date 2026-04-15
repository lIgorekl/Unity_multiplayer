using Unity.Netcode;
using UnityEngine;

// Отвечает за атаку игрока и нанесение урона через сервер
public class PlayerCombat : NetworkBehaviour
{
    [SerializeField] private PlayerNetwork _playerNetwork; // ссылка на сетевые данные текущего игрока
    [SerializeField] private int _damage = 10;             // урон, наносимый за одну атаку


    // Обрабатывает ввод игрока (атака по нажатию клавиши)
    private void Update()
    {
        // только владелец может инициировать атаку
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            // TryAttack();
        }
    }

    // Пытается найти цель и отправить запрос на сервер
    private void TryAttack()
    {
        PlayerNetwork target = FindTarget();

        if (target == null)
        {
            Debug.Log("No target found");
            return;
        }

        // отправляем запрос серверу на нанесение урона
        DealDamageServerRpc(target.NetworkObjectId, _damage);
    }

    // Ищет другого игрока на сцене (очень упрощённая логика)
    private PlayerNetwork FindTarget()
    {
        PlayerNetwork[] players = FindObjectsOfType<PlayerNetwork>();

        foreach (var p in players)
        {
            // не атакуем самого себя
            if (p != _playerNetwork)
                return p;
        }

        return null;
    }

    // Серверный метод, который применяет урон к цели
    [ServerRpc]
    private void DealDamageServerRpc(ulong targetObjectId, int damage)
    {
        // проверяем, существует ли объект с таким ID
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetObjectId, out NetworkObject targetObject))
            return;

        PlayerNetwork targetPlayer = targetObject.GetComponent<PlayerNetwork>();

        // защита от некорректной цели и удара по самому себе
        if (targetPlayer == null || targetPlayer == _playerNetwork)
            return;

        // уменьшаем HP, но не ниже 0
        int newHp = Mathf.Max(0, targetPlayer.HP.Value - damage);
        targetPlayer.HP.Value = newHp;
    }
}