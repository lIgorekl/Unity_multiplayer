using TMPro;
using Unity.Netcode;
using UnityEngine;

public class ConnectionUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField _nicknameInput;

    public static string PlayerNickname { get; private set; } = "Player";

    [SerializeField] private GameObject _menuRoot;

    public void StartAsHost()
    {
        if (NetworkManager.Singleton.IsListening)
            return;

        SaveNickname();
        NetworkManager.Singleton.StartHost();

        Invoke(nameof(InitServerSystems), 0.1f);

        _menuRoot.SetActive(false);
    }

    public void StartAsClient()
    {
        if (NetworkManager.Singleton.IsListening)
            return;

        SaveNickname();
        NetworkManager.Singleton.StartClient();
        _menuRoot.SetActive(false);
    }

    private void SaveNickname()
    {
        string rawValue = _nicknameInput != null ? _nicknameInput.text : string.Empty;

        PlayerNickname = string.IsNullOrWhiteSpace(rawValue)
            ? "Player"
            : rawValue.Trim();

        Debug.Log($"Nickname saved: {PlayerNickname}");
    }

    private void InitServerSystems()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        var manager = FindObjectOfType<PickupManager>();

        if (manager == null)
        {
            Debug.LogError("PickupManager not found!");
            return;
        }

        manager.ForceSpawn();
    }
}