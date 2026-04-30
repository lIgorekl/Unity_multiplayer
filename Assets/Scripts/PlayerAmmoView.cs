using TMPro;
using UnityEngine;
using FishNet.Object;

public class PlayerAmmoView : NetworkBehaviour
{
    [SerializeField] private PlayerShooting _shooting;
    [SerializeField] private TMP_Text _ammoText;

    private void Update()
    {
        if (!base.Owner.IsLocalClient) return;

        _ammoText.text = $"Ammo: {_shooting.GetAmmo()}";
    }
}