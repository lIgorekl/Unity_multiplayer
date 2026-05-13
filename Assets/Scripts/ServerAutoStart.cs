using FishNet;
using UnityEngine;

public class ServerAutoStart : MonoBehaviour
{
    private void Start()
    {
        // Dedicated/headless режим
        if (Application.isBatchMode)
        {
            Debug.Log("[Server] Headless mode detected.");

            // Запускаем только сервер
            InstanceFinder.ServerManager.StartConnection();
        }
    }
}