using TMPro;
using UnityEngine;

public class LobbyUI : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _text;

    private void Update()
    {
        // Пока клиент не подключен —
        // lobby UI вообще не показываем.
        if (!FishNet.InstanceFinder.ClientManager.Started)
        {
            _panel.SetActive(false);
            return;
        }

        if (GameManager.Instance == null)
        {
            _panel.SetActive(false);
            return;
        }

        int connected =
            GameManager.Instance.ConnectedPlayers.Value;

        int required =
            GameManager.Instance.GetRequiredPlayers();

        GameManager.GameState state =
            GameManager.Instance.CurrentState.Value;

        if (state == GameManager.GameState.WaitingForPlayers &&
            connected < required)
        {
            _panel.SetActive(true);

            _text.text =
                $"Waiting for players: {connected}/{required}";
        }
        else
        {
            _panel.SetActive(false);
        }
    }
}