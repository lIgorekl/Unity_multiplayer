using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using System.Collections;
using Unity.Netcode.Components;

public class PlayerNetwork : NetworkBehaviour
{
    [SerializeField] private GameObject _model;

    private Unity.Netcode.Components.NetworkTransform _networkTransform;

    private void Awake()
    {
        _networkTransform = GetComponent<Unity.Netcode.Components.NetworkTransform>();
    }

    public NetworkVariable<FixedString32Bytes> Nickname = new(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public NetworkVariable<int> HP = new(
        100,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public NetworkVariable<bool> IsAlive = new(
        true,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public NetworkVariable<float> RespawnTime = new(
        0f,
        NetworkVariableReadPermission.Owner,
        NetworkVariableWritePermission.Server
    );

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            transform.position = PlayerSpawnManager.Instance.GetSpawnPosition();
        }

        if (IsOwner)
        {
            SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
        }

        HP.OnValueChanged += OnHpChanged;
        IsAlive.OnValueChanged += OnIsAliveChanged;
    }

    [ServerRpc(RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string nickname)
    {
        string safeValue = string.IsNullOrWhiteSpace(nickname)
            ? $"Player_{OwnerClientId}"
            : nickname.Trim();

        Nickname.Value = safeValue;
    }

    private void OnHpChanged(int oldValue, int newValue)
    {
        if (!IsServer) return;

        if (newValue <= 0 && IsAlive.Value)
        {
            IsAlive.Value = false;
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        float timer = 3f;

        while (timer > 0f)
        {
            RespawnTime.Value = timer;
            timer -= Time.deltaTime;
            yield return null;
        }

        RespawnTime.Value = 0f;

        Vector3 spawnPos = PlayerSpawnManager.Instance.GetSpawnPosition();

        transform.position = spawnPos;
        TeleportClientRpc(spawnPos);

        HP.Value = 100;
        IsAlive.Value = true;
    }

    public override void OnNetworkDespawn()
    {
        HP.OnValueChanged -= OnHpChanged;
        IsAlive.OnValueChanged -= OnIsAliveChanged;
    }

    private void OnIsAliveChanged(bool oldValue, bool newValue)
    {
        if (_model == null)
        {
            Debug.LogError("Model not assigned!");
            return;
        }

        _model.SetActive(newValue);
    }

    [ClientRpc]
    private void TeleportClientRpc(Vector3 pos)
    {
        transform.position = pos;

        var cc = GetComponent<CharacterController>();
        if (cc != null)
        {
            cc.enabled = false;
            cc.enabled = true;
        }
    }
}