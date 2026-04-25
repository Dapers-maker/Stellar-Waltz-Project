using UnityEngine;

/// <summary>
/// Управляет перезапуском игры.
/// </summary>
/// <remarks>
/// Компонент предназначен для прикрепления к UI кнопке перезапуска.
/// Вызывает метод LoadCurrentScene при нажатии на кнопку.
/// </remarks>
/// <seealso cref="UnityEngine.SceneManagement.SceneManager"/>
public class RestartGame : MonoBehaviour
{
    /// <summary>
    /// Загружает сцену "Level1" и возобновляет игровое время.
    /// </summary>
    /// <remarks>
    /// Выполняет следующие действия:
    /// <list type="number">
    /// <item><description>Загружает сцену с именем "Level1" через SceneManager.LoadScene</description></item>
    /// <item><description>Восстанавливает нормальное течение времени (Time.timeScale = 1)</description></item>
    /// </list>
    /// </remarks>
    /// <example>
    /// Пример использования в Unity:
    /// <code>
    /// 1. Создайте UI Button на панели победы/поражения
    /// 2. Добавьте компонент RestartGame кнопке
    /// 3. В OnClick() кнопки выберите RestartGame.LoadCurrentScene
    /// </code>
    /// </example>
    /// <seealso cref="UnityEngine.SceneManagement.SceneManager.LoadScene"/>
    /// <seealso cref="Time.timeScale"/>
    public void LoadCurrentScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level1");
        Time.timeScale = 1;
    }
}
