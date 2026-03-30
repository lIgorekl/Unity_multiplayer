using TMPro;
using Unity.Netcode;
using UnityEngine;

public class RespawnUI : NetworkBehaviour
{
    [SerializeField] private PlayerNetwork _player;
    [SerializeField] private TMP_Text _text;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        if (_player == null || _text == null)
        {
            Debug.LogError("RespawnUI references missing!");
            return;
        }

        _player.RespawnTime.OnValueChanged += OnChanged;
    }

    private void OnChanged(float oldValue, float newValue)
    {
        if (newValue > 0f)
            _text.text = $"Respawn in: {newValue:F1}";
        else
            _text.text = "";
    }
}