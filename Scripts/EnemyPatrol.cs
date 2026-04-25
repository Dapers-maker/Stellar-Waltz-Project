using UnityEngine;

/// <summary>
/// Управляет патрулированием врага между заданными точками.
/// </summary>
/// <remarks>
/// Этот компонент заставляет врага циклически перемещаться между указанными трансформами.
/// Особенности реализации:
/// <list type="bullet">
/// <item><description>Движение происходит с постоянной скоростью через MoveTowards</description></item>
/// <item><description>Автоматический переход к следующей точке при достижении текущей</description></item>
/// <item><description>Автоматическое отражение спрайта по горизонтали в зависимости от направления движения</description></item>
/// <item><description>Защита от null-ссылок при уничтожении объекта</description></item>
/// </list>
/// </remarks>
/// <example>
/// Пример настройки в Unity:
/// <code>
/// 1. Создайте пустые GameObject как точки патрулирования
/// 2. Разместите их в нужных позициях на сцене
/// 3. Назначьте все точки в массив points в инспекторе
/// 4. Настройте скорость движения врага
/// </code>
/// </example>
/// <seealso cref="SpriteRenderer.flipX"/>
public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement Settings")]
    /// <summary>
    /// Скорость перемещения врага в единицах в секунду.
    /// </summary>
    /// <value>Положительное число. По умолчанию: 10.</value>
    /// <remarks>
    /// Рекомендуемый диапазон: от 2 до 15 в зависимости от масштаба сцены.
    /// Слишком высокие значения могут привести к телепортации сквозь стены.
    /// </remarks>
    public float speed = 10f;

    [Header("Waypoints")]
    /// <summary>
    /// Массив точек патрулирования, между которыми циклически перемещается враг.
    /// </summary>
    /// <value>Массив Transform объектов. Не может быть пустым.</value>
    /// <remarks>
    /// Порядок точек важен - враг перемещается от points[0] к points[1] и так далее.
    /// После достижения последней точки возвращается к первой (цикл замыкается).
    /// </remarks>
    public Transform[] points;

    /// <summary>
    /// Текущий индекс целевой точки патрулирования.
    /// </summary>
    /// <remarks>
    /// Изменяется от 0 до points.Length - 1.
    /// Автоматически сбрасывается на 0 при достижении последней точки.
    /// </remarks>
    private int i;

    /// <summary>
    /// Ссылка на компонент SpriteRenderer для управления отражением спрайта.
    /// </summary>
    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// Вызывается при первом кадре перед Start.
    /// </summary>
    /// <remarks>
    /// Инициализирует компонент SpriteRenderer.
    /// Важно: не выполняет проверку на существование точек патрулирования.
    /// Если массив points не назначен или пуст, возникнет NullReferenceException.
    /// </remarks>
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Вызывается каждый кадр.
    /// </summary>
    /// <remarks>
    /// Основной цикл патрулирования:
    /// <list type="number">
    /// <item><description>Проверяет, существует ли ещё объект (защита от уничтожения)</description></item>
    /// <item><description>Проверяет достижение текущей точки (дистанция &lt; 0.25f)</description></item>
    /// <item><description>Переключает на следующую точку или возвращается к первой</description></item>
    /// <item><description>Перемещает врага к текущей целевой точке</description></item>
    /// <item><description>Отражает спрайт горизонтально согласно направлению движения</description></item>
    /// </list>
    /// </remarks>
    void Update()
    {
        // Проверка на случай, если объект был уничтожен во время выполнения
        if (this == null || gameObject == null) return;

        // Проверка достижения текущей точки патрулирования
        if (Vector2.Distance(transform.position, points[i].position) < 0.25f)
        {
            i++;
            // Циклический переход: после последней точки возвращаемся к первой
            if (i == points.Length)
            {
                i = 0;
            }
        }

        // Плавное движение к целевой точке с постоянной скоростью
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);

        // Отражение спрайта по горизонтали при движении влево
        // Если разница координат отрицательна (движение влево) - flipX = true
        spriteRenderer.flipX = (transform.position.x - points[i].position.x) < 0f;
    }
}
