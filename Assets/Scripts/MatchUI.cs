using TMPro;
using UnityEngine;

public class MatchUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _timerText;

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.CurrentState.Value !=
            GameManager.GameState.InProgress)
        {
            _timerText.text = "";
            return;
        }

        float t = GameManager.Instance.MatchTimer.Value;

        _timerText.text =
            $"Time: {Mathf.CeilToInt(t)}";
    }
}