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

    public enum GameState
    {
        WaitingForPlayers,
        InProgress,
        ShowingResults
    }

    public readonly SyncVar<GameState> CurrentState = new();
    public readonly SyncVar<int> ConnectedPlayers = new();

    private void Awake()
    {
        Instance = this;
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
}