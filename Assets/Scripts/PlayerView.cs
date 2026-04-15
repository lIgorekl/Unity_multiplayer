using TMPro;
using Unity.Netcode;
using UnityEngine;
using Unity.Collections;

// Отвечает за отображение ника и HP игрока в UI
public class PlayerView : NetworkBehaviour
{
    [SerializeField] private PlayerNetwork _playerNetwork; // ссылка на сетевые данные игрока
    [SerializeField] private TMP_Text _nicknameText;       // текст ника
    [SerializeField] private TMP_Text _hpText;             // текст HP


    // Подписка на изменения сетевых данных при спавне
    public override void OnNetworkSpawn()
    {
        // подписываемся на изменения
        _playerNetwork.Nickname.OnValueChanged += OnNicknameChanged;
        _playerNetwork.HP.OnValueChanged += OnHpChanged;

        // сразу обновляем UI текущими значениями
        OnNicknameChanged(default, _playerNetwork.Nickname.Value);
        OnHpChanged(0, _playerNetwork.HP.Value);
    }

    // Отписка от событий при удалении объекта
    public override void OnNetworkDespawn()
    {
        _playerNetwork.Nickname.OnValueChanged -= OnNicknameChanged;
        _playerNetwork.HP.OnValueChanged -= OnHpChanged;
    }

    // Обновляет ник в UI
    private void OnNicknameChanged(FixedString32Bytes oldValue, FixedString32Bytes newValue)
    {
        _nicknameText.text = newValue.ToString();
    }

    // Обновляет HP в UI
    private void OnHpChanged(int oldValue, int newValue)
    {
        _hpText.text = $"HP: {newValue}";
    }
}