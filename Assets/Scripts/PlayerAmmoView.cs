using TMPro;
using Unity.Netcode;
using UnityEngine;

// Отвечает за отображение количества патронов у локального игрока
public class PlayerAmmoView : NetworkBehaviour
{
    [SerializeField] private PlayerShooting _shooting; // ссылка на скрипт стрельбы (где хранится Ammo)
    [SerializeField] private TMP_Text _ammoText;       // текст UI для отображения патронов

    // Вызывается при появлении сетевого объекта
    public override void OnNetworkSpawn()
    {
        // только владелец должен видеть свой UI
        if (!IsOwner) return;

        // проверка ссылок
        if (_shooting == null || _ammoText == null)
        {
            Debug.LogError("AmmoView references missing!");
            return;
        }

        // подписываемся на изменение количества патронов
        _shooting.Ammo.OnValueChanged += OnAmmoChanged;

        // сразу обновляем UI текущим значением
        OnAmmoChanged(0, _shooting.Ammo.Value);
    }

    // Обновляет текст при изменении патронов
    private void OnAmmoChanged(int oldValue, int newValue)
    {
        _ammoText.text = $"Ammo: {newValue}";
    }
}