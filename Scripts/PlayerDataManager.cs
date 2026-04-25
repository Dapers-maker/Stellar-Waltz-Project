using UnityEngine;

/// <summary>
/// Управляет сохранением данных игрока между сценами.
/// </summary>
/// <remarks>
/// Реализует паттерн Singleton для глобального доступа к данным игрока.
/// Компонент:
/// <list type="bullet">
/// <item><description>Не уничтожается при загрузке новых сцен (DontDestroyOnLoad)</description></item>
/// <item><description>Хранит здоровье игрока между уровнями</description></item>
/// <item><description>Предотвращает создание дубликатов через проверку Instance</description></item>
/// </list>
/// </remarks>
/// <example>
/// Пример использования в других скриптах:
/// <code>
/// // Сохранение здоровья
/// PlayerDataManager.Instance.playerHealth = currentHealth;
/// 
/// // Получение сохранённого здоровья
/// int savedHealth = PlayerDataManager.Instance.playerHealth;
/// </code>
/// </example>
public class PlayerDataManager : MonoBehaviour
{
    /// <summary>
    /// Глобальный Singleton-экземпляр менеджера данных игрока.
    /// </summary>
    /// <value>Единственный экземпляр класса PlayerDataManager.</value>
    /// <remarks>
    /// Доступен только для чтения из других скриптов (public get, private set).
    /// Используется для глобального доступа к данным игрока.
    /// </remarks>
    public static PlayerDataManager Instance { get; private set; }

    /// <summary>
    /// Текущее здоровье игрока, сохраняемое между сценами.
    /// </summary>
    /// <value>Целое число, представляющее текущее здоровье.</value>
    /// <remarks>
    /// Auto-property с публичным геттером и сеттером.
    /// Инициализируется значением maxHealth в Awake().
    /// </remarks>
    public int playerHealth { get; set; }

    /// <summary>
    /// Максимальное здоровье игрока.
    /// </summary>
    /// <value>Целое положительное число. По умолчанию: 3.</value>
    /// <remarks>
    /// Используется для инициализации playerHealth при старте.
    /// Должно совпадать с maxHealth в классе Player.
    /// </remarks>
    public int maxHealth = 3;

    /// <summary>
    /// Вызывается при инициализации объекта (даже раньше Start).
    /// </summary>
    /// <remarks>
    /// Логика Singleton:
    /// <list type="number">
    /// <item><description>Проверяет, существует ли уже экземпляр PlayerDataManager</description></item>
    /// <item><description>Если нет — сохраняет текущий как Instance и помечает DontDestroyOnLoad</description></item>
    /// <item><description>Устанавливает начальное здоровье игрока равным maxHealth</description></item>
    /// <item><description>Если экземпляр уже существует — уничтожает дубликат объекта</description></item>
    /// </list>
    /// </remarks>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            playerHealth = maxHealth;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
