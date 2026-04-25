using UnityEngine;

/// <summary>
/// Управляет переходом на следующий уровень.
/// </summary>
/// <remarks>
/// Компонент предназначен для прикрепления к UI кнопке перехода на следующий уровень.
/// Загружает указанную сцену, возобновляет игровое время и скрывает UI победы.
/// </remarks>
/// <seealso cref="UnityEngine.SceneManagement.SceneManager"/>
public class NextLevel : MonoBehaviour
{
    /// <summary>
    /// Имя следующей сцены для загрузки.
    /// </summary>
    /// <value>Строка с именем сцены, добавленной в Build Settings.</value>
    /// <remarks>
    /// Должно быть настроено в инспекторе Unity.
    /// Имя сцены должно совпадать с именем в Build Settings.
    /// </remarks>
    public string nextLevelName;

    /// <summary>
    /// Ссылка на панель победы, которая должна быть скрыта при переходе.
    /// </summary>
    /// <remarks>
    /// Опциональный параметр. Если не назначен, переход всё равно выполнится.
    /// </remarks>
    [SerializeField] private GameObject winUI;

    /// <summary>
    /// Загружает следующий уровень и возобновляет игровое время.
    /// </summary>
    /// <remarks>
    /// Выполняет следующие действия:
    /// <list type="number">
    /// <item><description>Загружает сцену с именем, указанным в nextLevelName</description></item>
    /// <item><description>Восстанавливает нормальное течение времени (Time.timeScale = 1)</description></item>
    /// <item><description>Скрывает панель победы winUI (если назначена)</description></item>
    /// </list>
    /// </remarks>
    /// <example>
    /// Пример использования в Unity:
    /// <code>
    /// 1. Создайте UI Button на панели победы
    /// 2. Добавьте компонент NextLevel кнопке
    /// 3. Назначьте nextLevelName в инспекторе (например, "Level2")
    /// 4. В OnClick() кнопки выберите NextLevel.LoadNextLevel
    /// </code>
    /// </example>
    /// <seealso cref="UnityEngine.SceneManagement.SceneManager.LoadScene"/>
    /// <seealso cref="Time.timeScale"/>
    public void LoadNextLevel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextLevelName);
        Time.timeScale = 1;
        if (winUI != null) winUI.SetActive(false);
    }
}
