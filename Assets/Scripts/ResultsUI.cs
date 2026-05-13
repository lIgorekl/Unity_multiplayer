using TMPro;
using UnityEngine;

public class ResultsUI : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _text;

    private void Update()
    {
        if (GameManager.Instance == null)
        {
            _panel.SetActive(false);
            return;
        }

        if (GameManager.Instance.CurrentState.Value !=
            GameManager.GameState.ShowingResults)
        {
            _panel.SetActive(false);
            return;
        }

        _panel.SetActive(true);

        PlayerNetwork[] players =
            FindObjectsOfType<PlayerNetwork>();

        string result = "MATCH RESULTS\n\n";

        foreach (var p in players)
        {
            result +=
                $"{p.Nickname.Value}: {p.Score.Value}\n";
        }

        _text.text = result;
    }
}