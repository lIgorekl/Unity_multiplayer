using Unity.Netcode;
using UnityEngine;

// Отвечает за поведение снаряда: движение и нанесение урона при столкновении
public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _speed = 18f; // скорость полёта снаряда
    [SerializeField] private int _damage = 20;   // урон при попадании

    private Vector3 _direction; // направление движения


    // Двигает снаряд вперёд
    private void Update()
    {
        // движение рассчитывается только на сервере
        if (!IsServer) return;

        transform.position += _direction * _speed * Time.deltaTime;
    }

    public override void OnNetworkSpawn()
    {
        // можно использовать для инициализации при необходимости
    }

    // Устанавливает направление полёта снаряда
    public void Initialize(Vector3 dir)
    {
        _direction = dir;
    }

    // Обработка столкновения с объектами
    private void OnTriggerEnter(Collider other)
    {
        // вся логика только на сервере
        if (!IsServer) return;

        // проверяем, попали ли в игрока
        var target = other.GetComponent<PlayerNetwork>();
        if (target == null) return;

        // не наносим урон самому себе
        if (target.OwnerClientId == OwnerClientId) return;

        // уменьшаем HP, но не ниже 0
        int newHp = Mathf.Max(0, target.HP.Value - _damage);
        target.HP.Value = newHp;

        // удаляем снаряд из сети
        NetworkObject.Despawn(true);
    }
}