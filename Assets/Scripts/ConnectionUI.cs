using TMPro;
using UnityEngine;
using FishNet;

public class ConnectionUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField _nicknameInput;
    [SerializeField] private GameObject _menuRoot;

    public static string PlayerNickname { get; private set; } = "Player";

    public void StartAsHost()
    {
        SaveNickname();

        InstanceFinder.ServerManager.StartConnection();
        InstanceFinder.ClientManager.StartConnection();

        InstanceFinder.ServerManager.OnServerConnectionState += OnServerStarted;

        _menuRoot.SetActive(false);
    }

    public void StartAsClient()
    {
        SaveNickname();

        InstanceFinder.ClientManager.StartConnection();

        _menuRoot.SetActive(false);
    }

    private void SaveNickname()
    {
        string raw = _nicknameInput != null ? _nicknameInput.text : "";
        PlayerNickname = string.IsNullOrWhiteSpace(raw) ? "Player" : raw.Trim();
    }

    private void InitServerSystems()
    {
        if (!InstanceFinder.IsServer) return;

        var manager = FindObjectOfType<PickupManager>();
        if (manager != null)
            manager.ForceSpawn();
    }

    private void OnServerStarted(FishNet.Transporting.ServerConnectionStateArgs args)
    {
        if (args.ConnectionState != FishNet.Transporting.LocalConnectionState.Started)
            return;

        InitServerSystems();
    }
}