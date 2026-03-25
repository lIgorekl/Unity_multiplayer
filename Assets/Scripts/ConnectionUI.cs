using TMPro;
using Unity.Netcode;
using UnityEngine;

public class ConnectionUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField _nicknameInput;

    public static string PlayerNickname { get; private set; } = "Player";

    public void StartAsHost()
    {
        SaveNickname();
        Debug.Log("Starting as HOST");
        NetworkManager.Singleton.StartHost();
    }

    public void StartAsClient()
    {
        SaveNickname();
        Debug.Log("Starting as CLIENT");
        NetworkManager.Singleton.StartClient();
    }

    private void SaveNickname()
    {
        string rawValue = _nicknameInput != null ? _nicknameInput.text : string.Empty;

        PlayerNickname = string.IsNullOrWhiteSpace(rawValue)
            ? "Player"
            : rawValue.Trim();

        Debug.Log($"Nickname saved: {PlayerNickname}");
    }
}