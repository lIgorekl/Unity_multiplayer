using TMPro;
using Unity.Netcode;
using UnityEngine;

// Отвечает за отображение таймера респавна у локального игрока
public class RespawnUI : NetworkBehaviour
{
    [SerializeField] private PlayerNetwork _player; // ссылка на PlayerNetwork
    [SerializeField] private TMP_Text _text;        // текст для отображения таймера


    // Подписка на изменение таймера респавна
    public override void OnNetworkSpawn()
    {
        // UI нужен только владельцу
        if (!IsOwner) return;

        // проверка ссылок
        if (_player == null || _text == null)
        {
            Debug.LogError("RespawnUI references missing!");
            return;
        }

        // подписываемся на изменение времени респавна
        _player.RespawnTime.OnValueChanged += OnChanged;

        // сразу обновляем UI текущим значением
        OnChanged(0f, _player.RespawnTime.Value);
    }

    // Обновляет текст при изменении таймера
    private void OnChanged(float oldValue, float newValue)
    {
        if (newValue > 0f)
            _text.text = $"Respawn in: {newValue:F1}";
        else
            _text.text = "";
    }

    // Отписка от события при удалении объекта
    public override void OnNetworkDespawn()
    {
        if (!IsOwner || _player == null) return;

        _player.RespawnTime.OnValueChanged -= OnChanged;
    }
}