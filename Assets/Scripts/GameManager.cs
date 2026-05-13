using FishNet;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Transporting;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    [Header("Match Settings")]
    [SerializeField] private int _requiredPlayers = 2;
    [SerializeField] private float _matchDuration = 60f;
    [SerializeField] private float _resultsDuration = 5f;

    public enum GameState
    {
        WaitingForPlayers,
        InProgress,
        ShowingResults
    }

    public readonly SyncVar<GameState> CurrentState = new();
    public readonly SyncVar<int> ConnectedPlayers = new();
    public readonly SyncVar<float> MatchTimer = new();

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (!base.IsServerInitialized)
            return;

        if (CurrentState.Value != GameState.InProgress)
            return;

        MatchTimer.Value -= Time.deltaTime;

        if (MatchTimer.Value <= 0f)
        {
            MatchTimer.Value = 0f;
            EndMatch();
        }
    }

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();

        CurrentState.OnChange += OnGameStateChanged;
        ConnectedPlayers.OnChange += OnPlayersChanged;

        if (base.IsServerInitialized)
        {
            CurrentState.Value = GameState.WaitingForPlayers;

            InstanceFinder.ServerManager.OnRemoteConnectionState +=
                OnRemoteConnectionState;
        }
    }

    public override void OnStopNetwork()
    {
        base.OnStopNetwork();

        CurrentState.OnChange -= OnGameStateChanged;
        ConnectedPlayers.OnChange -= OnPlayersChanged;

        if (InstanceFinder.ServerManager != null)
        {
            InstanceFinder.ServerManager.OnRemoteConnectionState -=
                OnRemoteConnectionState;
        }
    }

    private void OnRemoteConnectionState(
        NetworkConnection conn,
        RemoteConnectionStateArgs args)
    {
        if (!base.IsServerInitialized)
            return;

        ConnectedPlayers.Value =
            InstanceFinder.ServerManager.Clients.Count;

        Debug.Log($"[GameManager] Players: {ConnectedPlayers.Value}");

        // Если игроков стало меньше нужного —
        // возвращаемся в lobby.
        if (ConnectedPlayers.Value < _requiredPlayers)
        {
            CurrentState.Value = GameState.WaitingForPlayers;

            Debug.Log("[GameManager] Waiting for players...");
            return;
        }

        // Если игроков достаточно —
        // запускаем матч.
        if (CurrentState.Value == GameState.WaitingForPlayers &&
            ConnectedPlayers.Value >= _requiredPlayers)
        {
            StartMatch();
        }
    }

    private void StartMatch()
    {
        MatchTimer.Value = _matchDuration;

        CurrentState.Value = GameState.InProgress;

        Debug.Log("[GameManager] Match Started!");
    }

    private void OnGameStateChanged(
        GameState prev,
        GameState next,
        bool asServer)
    {
        Debug.Log($"[GameManager] State: {prev} -> {next}");
    }

    private void OnPlayersChanged(
        int prev,
        int next,
        bool asServer)
    {
        Debug.Log($"[GameManager] Connected Players: {next}");
    }

    public bool IsMatchRunning()
    {
        return CurrentState.Value == GameState.InProgress;
    }

    public int GetRequiredPlayers()
    {
        return _requiredPlayers;
    }

    private void EndMatch()
    {
        CurrentState.Value = GameState.ShowingResults;

        Debug.Log("[GameManager] Match Ended!");

        Invoke(nameof(ResetLobby), _resultsDuration);
    }
    
    private void ResetLobby()
    {
        foreach (var conn in InstanceFinder.ServerManager.Clients.Values)
        {
            foreach (var nob in conn.Objects)
            {
                PlayerNetwork pn = nob.GetComponent<PlayerNetwork>();

                if (pn == null)
                    continue;

                pn.Score.Value = 0;
                pn.HP.Value = 100;
                pn.IsAlive.Value = true;

                PlayerShooting shooting =
                    pn.GetComponent<PlayerShooting>();

                if (shooting != null)
                {
                    shooting.ResetAmmo();
                }

                Vector3 pos =
                    PlayerSpawnManager.Instance.GetSpawnPosition();

                // корректный teleport
                pn.transform.position = pos;

                // sync clients
                pn.SendTeleport(pos);
            }
        }

        MatchTimer.Value = _matchDuration;

        // если игроков достаточно —
        // сразу новый матч
        if (ConnectedPlayers.Value >= _requiredPlayers)
        {
            StartMatch();
        }
        else
        {
            CurrentState.Value = GameState.WaitingForPlayers;
        }

        Debug.Log("[GameManager] Lobby Reset!");
    }
}