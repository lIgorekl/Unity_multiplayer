using TMPro;
using UnityEngine;
using FishNet.Object;

public class RespawnUI : NetworkBehaviour
{
    [SerializeField] private PlayerNetwork _player;
    [SerializeField] private TMP_Text _text;

    private void Update()
    {
        if (!base.IsOwner) return;

        float t = _player.RespawnTime.Value;

        if (t > 0f)
            _text.text = $"Respawn in: {t:F1}";
        else
            _text.text = "";
    }
}