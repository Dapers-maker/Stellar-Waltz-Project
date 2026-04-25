using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Управляет паузой игры и отображением меню паузы.
/// </summary>
/// <remarks>
/// Компонент обрабатывает:
/// <list type="bullet">
/// <item><description>Открытие меню паузы по нажатию клавиши Escape</description></item>
/// <item><description>Остановку игрового времени при открытии паузы</description></item>
/// <item><description>Возобновление игры через кнопку Resume</description></item>
/// </list>
/// </remarks>
/// <seealso cref="Keyboard"/>
public class PauseMenu : MonoBehaviour
{
    /// <summary>
    /// Контейнер (GameObject) с UI элементами меню паузы.
    /// </summary>
    /// <remarks>
    /// Должен быть назначен в инспекторе.
    /// При открытии паузы активируется, при возобновлении - деактивируется.
    /// </remarks>
    public GameObject container;

    /// <summary>
    /// Вызывается каждый кадр. Проверяет нажатие клавиши Escape.
    /// </summary>
    /// <remarks>
    /// При нажатии клавиши Escape:
    /// <list type="number">
    /// <item><description>Активирует контейнер меню паузы (container.SetActive(true))</description></item>
    /// <item><description>Останавливает игровое время (Time.timeScale = 0)</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="Keyboard.escapeKey"/>
    /// <seealso cref="Time.timeScale"/>
    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard.escapeKey.isPressed)
        {
            container.SetActive(true);
            Time.timeScale = 0;
        }
    }

    /// <summary>
    /// Возобновляет игру и скрывает меню паузы.
    /// </summary>
    /// <remarks>
    /// Вызывается при нажатии кнопки "Resume" в UI меню паузы.
    /// Выполняет следующие действия:
    /// <list type="number">
    /// <item><description>Деактивирует контейнер меню паузы (container.SetActive(false))</description></item>
    /// <item><description>Возобновляет нормальное течение времени (Time.timeScale = 1)</description></item>
    /// </list>
    /// </remarks>
    /// <example>
    /// Пример использования в Unity:
    /// <code>
    /// 1. Создайте UI Button с текстом "Resume"
    /// 2. Добавьте компонент PauseMenu кнопке (или к объекту с меню)
    /// 3. Назначьте container в инспекторе (панель с UI меню паузы)
    /// 4. В OnClick() кнопки выберите PauseMenu.ResumeButton
    /// </code>
    /// </example>
    /// <seealso cref="Time.timeScale"/>
    public void ResumeButton()
    {
        container.SetActive(false);
        Time.timeScale = 1;
    }
}
