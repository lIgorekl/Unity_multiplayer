using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using System.Collections;

public class PlayerNetwork : NetworkBehaviour
{
    [SerializeField] private GameObject _model;

    // ===== SyncTypes =====

    public readonly SyncVar<string> Nickname = new();
    public readonly SyncVar<int> HP = new();
    public readonly SyncVar<int> Score = new();
    public readonly SyncVar<bool> IsAlive = new();
    public readonly SyncVar<float> RespawnTime = new();

    public override void OnStartNetwork()
    {
        if (base.IsServerInitialized)
        {
            HP.Value = 100;
            IsAlive.Value = true;
            Score.Value = 0;

            StartCoroutine(SetSpawnPositionDelayed());
        }

        if (base.Owner.IsLocalClient)
        {
            StartCoroutine(SendNicknameDelayed());
        }

        // подписки
        HP.OnChange += OnHpChanged;
        IsAlive.OnChange += OnIsAliveChanged;
    }

    public override void OnStopNetwork()
    {
        HP.OnChange -= OnHpChanged;
        IsAlive.OnChange -= OnIsAliveChanged;
    }

    [ServerRpc(RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string nickname)
    {
        string safe = string.IsNullOrWhiteSpace(nickname)
            ? $"Player_{OwnerId}"
            : nickname.Trim();

        Nickname.Value = safe;
    }

    private void OnHpChanged(int prev, int next, bool asServer)
    {
        if (!asServer) return;

        if (next <= 0 && IsAlive.Value)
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

        Vector3 pos = PlayerSpawnManager.Instance.GetSpawnPosition();

        transform.position = pos;
        
        // уведомляем клиентов
        TeleportObserversRpc(pos);

        HP.Value = 100;
        IsAlive.Value = true;
    }

    private void OnIsAliveChanged(bool prev, bool next, bool asServer)
    {
        if (_model != null)
            _model.SetActive(next);
    }

    [ObserversRpc]
    public void TeleportObserversRpc(Vector3 pos)
    {
        var cc = GetComponent<CharacterController>();

        if (cc != null)
            cc.enabled = false;

        transform.position = pos;

        if (cc != null)
            cc.enabled = true;
    }

    private IEnumerator SendNicknameDelayed()
    {
        yield return new WaitForSeconds(0.2f);

        SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
    }

    private IEnumerator SetSpawnPositionDelayed()
    {
        yield return null;

        if (PlayerSpawnManager.Instance == null)
        {
            Debug.LogError("SpawnManager not found!");
            yield break;
        }

        Vector3 pos = PlayerSpawnManager.Instance.GetSpawnPosition();

        transform.position = pos;

        TeleportObserversRpc(pos);
    }

    public void SendTeleport(Vector3 pos)
    {
        TeleportObserversRpc(pos);
    }
}