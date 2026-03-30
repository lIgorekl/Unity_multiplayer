using Unity.Netcode;
using UnityEngine;

public class PlayerCombat : NetworkBehaviour
{
    [SerializeField] private PlayerNetwork _playerNetwork;
    [SerializeField] private int _damage = 10;

    private void Update()
    {
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            // TryAttack();
        }
    }

    private void TryAttack()
    {
        PlayerNetwork target = FindTarget();

        if (target == null)
        {
            Debug.Log("No target found");
            return;
        }

        DealDamageServerRpc(target.NetworkObjectId, _damage);
    }

    private PlayerNetwork FindTarget()
    {
        PlayerNetwork[] players = FindObjectsOfType<PlayerNetwork>();

        foreach (var p in players)
        {
            if (p != _playerNetwork)
                return p;
        }

        return null;
    }

    [ServerRpc]
    private void DealDamageServerRpc(ulong targetObjectId, int damage)
    {
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetObjectId, out NetworkObject targetObject))
            return;

        PlayerNetwork targetPlayer = targetObject.GetComponent<PlayerNetwork>();

        if (targetPlayer == null || targetPlayer == _playerNetwork)
            return;

        int newHp = Mathf.Max(0, targetPlayer.HP.Value - damage);
        targetPlayer.HP.Value = newHp;
    }
}