using UnityEngine;

/// <summary>
/// Управляет состоянием игры: победа, поражение, UI панели.
/// </summary>
/// <remarks>
/// Компонент отвечает за:
/// <list type="bullet">
/// <item><description>Отслеживание количества врагов на сцене</description></item>
/// <item><description>Показ UI панелей при победе или поражении</description></item>
/// <item><description>Остановку времени при завершении игры</description></item>
/// <item><description>Реакцию на смерть игрока через событие Player.OnPlayerDied</description></item>
/// </list>
/// </remarks>
/// <seealso cref="Player.OnPlayerDied"/>
public class LevelManager : MonoBehaviour
{
    [Header("UI Panels")]

    /// <summary>
    /// Панель победы, показываемая при уничтожении всех врагов.
    /// </summary>
    /// <remarks>Автоматически скрывается в Start и показывается в Win().</remarks>
    [SerializeField] private GameObject winUI;

    /// <summary>
    /// Панель поражения, показываемая при смерти игрока.
    /// </summary>
    /// <remarks>Автоматически скрывается в Start и показывается в Lose().</remarks>
    [SerializeField] private GameObject loseUI;

    [Header("Enemies Settings")]

    /// <summary>
    /// Тег, используемый для поиска врагов на сцене.
    /// </summary>
    /// <value>Строка с тегом. По умолчанию: "Enemy".</value>
    /// <remarks>
    /// Все объекты врагов должны иметь этот тег для корректного подсчёта.
    /// </remarks>
    [SerializeField] private string enemyTag = "Enemy";

    /// <summary>
    /// Флаг, указывающий, что игра окончена (победа или поражение).
    /// </summary>
    /// <remarks>Используется для предотвращения повторных вызовов Win() или Lose().</remarks>
    private bool isGameOver = false;

    /// <summary>
    /// Вызывается при первом кадре перед Start.
    /// </summary>
    /// <remarks>
    /// Инициализация:
    /// <list type="number">
    /// <item><description>Проверка назначения UI (вывод предупреждений в консоль)</description></item>
    /// <item><description>Скрытие UI панелей победы и поражения</description></item>
    /// <item><description>Подписка на событие Player.OnPlayerDied</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="Player.OnPlayerDied"/>
    private void Start()
    {
        // Проверяем, что UI назначены
        if (winUI == null)
            Debug.LogWarning("WinUI не назначен в LevelManager!");
        if (loseUI == null)
            Debug.LogWarning("LoseUI не назначен в LevelManager!");

        // Скрываем UI в начале
        if (winUI != null) winUI.SetActive(false);
        if (loseUI != null) loseUI.SetActive(false);

        // ПОДПИСЫВАЕМСЯ НА СОБЫТИЕ СМЕРТИ ИГРОКА
        Player.OnPlayerDied += HandlePlayerDied;
    }

    /// <summary>
    /// Вызывается при уничтожении объекта LevelManager.
    /// </summary>
    /// <remarks>
    /// Отписывается от события Player.OnPlayerDied для предотвращения утечек памяти.
    /// </remarks>
    /// <seealso cref="Player.OnPlayerDied"/>
    private void OnDestroy()
    {
        // ОТПИСЫВАЕМСЯ, ЧТОБЫ ИЗБЕЖАТЬ УТЕЧЕК ПАМЯТИ
        Player.OnPlayerDied -= HandlePlayerDied;
    }

    /// <summary>
    /// Вызывается каждый кадр.
    /// </summary>
    /// <remarks>
    /// Проверяет количество врагов на сцене, если игра ещё не окончена.
    /// При отсутствии врагов вызывает Win().
    /// </remarks>
    /// <seealso cref="CheckAllEnemiesDefeated"/>
    private void Update()
    {
        // Если игра уже окончена, не проверяем врагов
        if (isGameOver) return;

        // Проверяем количество врагов
        CheckAllEnemiesDefeated();
    }

    /// <summary>
    /// Проверяет, уничтожены ли все враги на сцене.
    /// </summary>
    /// <remarks>
    /// Находит все объекты с тегом enemyTag.
    /// Если количество найденных врагов равно 0, вызывает Win().
    /// </remarks>
    /// <seealso cref="Win"/>
    private void CheckAllEnemiesDefeated()
    {
        // Находим всех врагов по тегу
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        // Если врагов нет - победа
        if (enemies.Length == 0)
        {
            Win();
        }
    }

    /// <summary>
    /// Обработчик события смерти игрока.
    /// </summary>
    /// <remarks>
    /// Вызывается при срабатывании Player.OnPlayerDied.
    /// Если игра ещё не окончена, вызывает Lose().
    /// </remarks>
    /// <seealso cref="Lose"/>
    /// <seealso cref="Player.OnPlayerDied"/>
    private void HandlePlayerDied()
    {
        if (isGameOver) return;
        Lose();
    }

    /// <summary>
    /// Обрабатывает состояние победы.
    /// </summary>
    /// <remarks>
    /// Действия при победе:
    /// <list type="number">
    /// <item><description>Останавливает игровое время (Time.timeScale = 0)</description></item>
    /// <item><description>Устанавливает флаг isGameOver = true</description></item>
    /// <item><description>Выводит сообщение в консоль</description></item>
    /// <item><description>Показывает панель победы winUI</description></item>
    /// </list>
    /// </remarks>
    private void Win()
    {
        Time.timeScale = 0f;

        isGameOver = true;
        Debug.Log("Победа! Все враги уничтожены.");
        winUI.SetActive(true);
    }

    /// <summary>
    /// Обрабатывает состояние поражения.
    /// </summary>
    /// <remarks>
    /// Действия при поражении:
    /// <list type="number">
    /// <item><description>Останавливает игровое время (Time.timeScale = 0)</description></item>
    /// <item><description>Устанавливает флаг isGameOver = true</description></item>
    /// <item><description>Выводит сообщение в консоль</description></item>
    /// <item><description>Показывает панель поражения loseUI</description></item>
    /// </list>
    /// </remarks>
    private void Lose()
    {
        Time.timeScale = 0f;

        isGameOver = true;
        Debug.Log("Поражение! Игрок умер.");
        loseUI.SetActive(true);
    }
}