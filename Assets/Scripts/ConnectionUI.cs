using TMPro;
using Unity.Netcode;
using UnityEngine;

// Отвечает за запуск Host/Client, сохранение ника и старт серверных систем
public class ConnectionUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField _nicknameInput; // поле ввода ника игрока
    [SerializeField] private GameObject _menuRoot;           // корневой объект меню (скрывается после старта)

    public static string PlayerNickname { get; private set; } = "Player"; // сохранённый ник игрока


    // Запускает игру в режиме Host (сервер + клиент)
    public void StartAsHost()
    {
        // защита от повторного запуска
        if (NetworkManager.Singleton.IsListening)
            return;

        SaveNickname();

        // стартуем как Host
        NetworkManager.Singleton.StartHost();

        // даём время серверу подняться перед запуском серверной логики
        Invoke(nameof(InitServerSystems), 0.1f);

        // скрываем меню
        _menuRoot.SetActive(false);
    }

    // Запускает игру в режиме Client (подключение к серверу)
    public void StartAsClient()
    {
        if (NetworkManager.Singleton.IsListening)
            return;

        SaveNickname();

        // подключаемся к серверу
        NetworkManager.Singleton.StartClient();

        // скрываем меню
        _menuRoot.SetActive(false);
    }

    // Сохраняет ник из UI и нормализует его
    private void SaveNickname()
    {
        // берём введённое значение или пустую строку
        string rawValue = _nicknameInput != null ? _nicknameInput.text : string.Empty;

        // если строка пустая — используем дефолт
        PlayerNickname = string.IsNullOrWhiteSpace(rawValue)
            ? "Player"
            : rawValue.Trim();

        Debug.Log($"Nickname saved: {PlayerNickname}");
    }

    // Инициализирует серверные системы (например, спавн аптечек)
    private void InitServerSystems()
    {
        // выполняется только на сервере
        if (!NetworkManager.Singleton.IsServer)
            return;

        // ищем менеджер аптечек на сцене
        var manager = FindObjectOfType<PickupManager>();

        if (manager == null)
        {
            Debug.LogError("PickupManager not found!");
            return;
        }

        // запускаем спавн аптечек
        manager.ForceSpawn();
    }
}