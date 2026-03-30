using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerAmmoView : NetworkBehaviour
{
    [SerializeField] private PlayerShooting _shooting;
    [SerializeField] private TMP_Text _ammoText;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        if (_shooting == null || _ammoText == null)
        {
            Debug.LogError("AmmoView references missing!");
            return;
        }

        _shooting.Ammo.OnValueChanged += OnAmmoChanged;
        OnAmmoChanged(0, _shooting.Ammo.Value);
    }

    private void OnAmmoChanged(int oldValue, int newValue)
    {
        _ammoText.text = $"Ammo: {newValue}";
    }
}