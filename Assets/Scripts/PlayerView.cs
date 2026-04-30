using TMPro;
using UnityEngine;
using FishNet.Object;

public class PlayerView : NetworkBehaviour
{
    [SerializeField] private PlayerNetwork _player;
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private TMP_Text _hpText;

    private void Update()
    {
        _nicknameText.text = _player.Nickname.Value;
        _hpText.text = $"HP: {_player.HP.Value}";
    }
}