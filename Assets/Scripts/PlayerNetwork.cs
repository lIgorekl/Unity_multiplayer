using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using System.Collections;
using Unity.Netcode.Components;

// Отвечает за сетевое состояние игрока: HP, ник, смерть, респавн и синхронизацию
public class PlayerNetwork : NetworkBehaviour
{
    [SerializeField] private GameObject _model; // модель игрока (включается/выключается при смерти)

    private NetworkTransform _networkTransform; // компонент синхронизации позиции


    private void Awake()
    {
        _networkTransform = GetComponent<NetworkTransform>();
    }


    // ник игрока (виден всем, меняется только сервером)
    public NetworkVariable<FixedString32Bytes> Nickname = new(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    // здоровье игрока
    public NetworkVariable<int> HP = new(
        100,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    // жив ли игрок
    public NetworkVariable<bool> IsAlive = new(
        true,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    // таймер респавна (виден только владельцу)
    public NetworkVariable<float> RespawnTime = new(
        0f,
        NetworkVariableReadPermission.Owner,
        NetworkVariableWritePermission.Server
    );


    // Вызывается при появлении игрока в сети
    public override void OnNetworkSpawn()
    {
        // сервер задаёт стартовую позицию
        if (IsServer)
        {
            transform.position = PlayerSpawnManager.Instance.GetSpawnPosition();
        }

        // владелец отправляет свой ник на сервер
        if (IsOwner)
        {
            SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
        }

        // подписка на изменения сетевых переменных
        HP.OnValueChanged += OnHpChanged;
        IsAlive.OnValueChanged += OnIsAliveChanged;
    }


    // Отправка ника на сервер
    [ServerRpc(RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string nickname)
    {
        // нормализация ника
        string safeValue = string.IsNullOrWhiteSpace(nickname)
            ? $"Player_{OwnerClientId}"
            : nickname.Trim();

        Nickname.Value = safeValue;
    }


    // Обработка изменения HP (сервер запускает смерть)
    private void OnHpChanged(int oldValue, int newValue)
    {
        // только сервер управляет логикой смерти
        if (!IsServer) return;

        if (newValue <= 0 && IsAlive.Value)
        {
            IsAlive.Value = false;
            StartCoroutine(RespawnRoutine());
        }
    }


    // Корутина респавна игрока
    private IEnumerator RespawnRoutine()
    {
        float timer = 3f;

        // обратный отсчёт до респавна
        while (timer > 0f)
        {
            RespawnTime.Value = timer;
            timer -= Time.deltaTime;
            yield return null;
        }

        RespawnTime.Value = 0f;

        // получаем точку респавна
        Vector3 spawnPos = PlayerSpawnManager.Instance.GetSpawnPosition();

        // перемещаем игрока
        transform.position = spawnPos;
        TeleportClientRpc(spawnPos);

        // восстанавливаем состояние
        HP.Value = 100;
        IsAlive.Value = true;
    }


    // Отписка от событий при удалении объекта
    public override void OnNetworkDespawn()
    {
        HP.OnValueChanged -= OnHpChanged;
        IsAlive.OnValueChanged -= OnIsAliveChanged;
    }


    // Включает/выключает модель при смерти/возрождении
    private void OnIsAliveChanged(bool oldValue, bool newValue)
    {
        if (_model == null)
        {
            Debug.LogError("Model not assigned!");
            return;
        }

        _model.SetActive(newValue);
    }


    // Принудительная синхронизация позиции на клиентах (фикс телепорта)
    [ClientRpc]
    private void TeleportClientRpc(Vector3 pos)
    {
        transform.position = pos;

        // перезапуск CharacterController, чтобы избежать багов с коллизией
        var cc = GetComponent<CharacterController>();
        if (cc != null)
        {
            cc.enabled = false;
            cc.enabled = true;
        }
    }
}