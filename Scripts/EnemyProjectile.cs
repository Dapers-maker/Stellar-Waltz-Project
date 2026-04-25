using UnityEngine;

/// <summary>
/// Управляет поведением снаряда врага.
/// </summary>
/// <remarks>
/// Компонент поддерживает:
/// <list type="bullet">
/// <item><description>Прямолинейное движение с настраиваемой скоростью</description></item>
/// <item><description>Дугообразное движение с настраиваемой высотой дуги</description></item>
/// <item><description>Вращение снаряда во время полёта</description></item>
/// <item><description>Автоматическое уничтожение через заданное время жизни</description></item>
/// </list>
/// Создаётся через EnemyShooter и инициализируется методом Initialize.
/// </remarks>
/// <seealso cref="EnemyShooter"/>
public class EnemyProjectile : MonoBehaviour
{
    /// <summary>
    /// Урон, наносимый снарядом при попадании в игрока.
    /// </summary>
    private int damage = 1;

    /// <summary>
    /// Скорость полёта снаряда в единицах в секунду.
    /// </summary>
    private float speed = 8f;

    /// <summary>
    /// Время жизни снаряда в секундах до автоматического уничтожения.
    /// </summary>
    private float lifetime = 5f;

    /// <summary>
    /// Включить дугообразную траекторию движения.
    /// </summary>
    private bool useArc = false;

    /// <summary>
    /// Высота дуги в единицах world space.
    /// </summary>
    private float arcHeight = 1.5f;

    /// <summary>
    /// Включить вращение снаряда во время полёта.
    /// </summary>
    private bool rotateProjectile = false;

    /// <summary>
    /// Скорость вращения снаряда в градусах в секунду.
    /// </summary>
    private float rotationSpeed = 180f;

    /// <summary>
    /// Начальная позиция снаряда (для расчёта дуги).
    /// </summary>
    private Vector2 startPosition;

    /// <summary>
    /// Нормализованное направление полёта снаряда.
    /// </summary>
    private Vector2 direction;

    /// <summary>
    /// Время создания снаряда (Time.time).
    /// </summary>
    private float startTime;

    /// <summary>
    /// Текущий угол поворота снаряда в градусах.
    /// </summary>
    private float currentAngle;

    /// <summary>
    /// Инициализирует снаряд с заданными параметрами.
    /// </summary>
    /// <param name="shootDirection">Направление полёта (нормализуется автоматически).</param>
    /// <param name="projectileDamage">Урон снаряда.</param>
    /// <param name="projectileSpeed">Скорость снаряда в единицах в секунду.</param>
    /// <param name="useArcMovement">Включить дугообразное движение.</param>
    /// <param name="arcHeightValue">Высота дуги (при useArcMovement = true).</param>
    /// <param name="rotate">Включить вращение снаряда.</param>
    /// <param name="rotateSpeed">Скорость вращения в градусах в секунду.</param>
    /// <remarks>
    /// Выполняет следующие действия:
    /// <list type="number">
    /// <item><description>Нормализует направление движения</description></item>
    /// <item><description>Сохраняет все параметры снаряда</description></item>
    /// <item><description>Запоминает стартовую позицию и время</description></item>
    /// <item><description>Устанавливает тег "EnemyProjectile"</description></item>
    /// <item><description>При необходимости поворачивает снаряд в сторону движения</description></item>
    /// <item><description>Планирует уничтожение через lifetime секунд</description></item>
    /// </list>
    /// </remarks>
    public void Initialize(Vector2 shootDirection, int projectileDamage, float projectileSpeed,
                          bool useArcMovement, float arcHeightValue,
                          bool rotate, float rotateSpeed)
    {
        direction = shootDirection.normalized;
        damage = projectileDamage;
        speed = projectileSpeed;
        useArc = useArcMovement;
        arcHeight = arcHeightValue;
        rotateProjectile = rotate;
        rotationSpeed = rotateSpeed;

        startPosition = transform.position;
        startTime = Time.time;

        // Устанавливаем тег для снаряда
        gameObject.tag = "EnemyProjectile";

        if (rotateProjectile)
        {
            currentAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, currentAngle);
        }

        Destroy(gameObject, lifetime);
    }

    /// <summary>
    /// Вызывается каждый кадр. Обновляет позицию и поворот снаряда.
    /// </summary>
    /// <remarks>
    /// В зависимости от настроек:
    /// <list type="bullet">
    /// <item><description>useArc = true → дугообразное движение через MoveWithArc()</description></item>
    /// <item><description>useArc = false → прямолинейное движение через Transform.Translate</description></item>
    /// <item><description>rotateProjectile = true и useArc = false → вращение снаряда</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="MoveWithArc"/>
    void Update()
    {
        if (useArc)
        {
            MoveWithArc();
        }
        else
        {
            transform.Translate(direction * speed * Time.deltaTime, Space.World);
        }

        if (rotateProjectile && !useArc)
        {
            currentAngle += rotationSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Euler(0, 0, currentAngle);
        }
    }

    /// <summary>
    /// Реализует движение по дуге.
    /// </summary>
    /// <remarks>
    /// Алгоритм движения:
    /// <list type="number">
    /// <item><description>Вычисляет прогресс t = время_жизни / lifetime</description></item>
    /// <item><description>Базовое движение: стартовая позиция + направление * скорость * время</description></item>
    /// <item><description>Вычисляет смещение по перпендикуляру: sin(t * PI) * arcHeight</description></item>
    /// <item><description>Применяет смещение к позиции</description></item>
    /// </list>
    /// </remarks>
    private void MoveWithArc()
    {
        float timeElapsed = Time.time - startTime;
        float t = timeElapsed / lifetime;

        if (t >= 1f) return;

        Vector2 currentPos = startPosition + direction * speed * timeElapsed;
        float yOffset = Mathf.Sin(t * Mathf.PI) * arcHeight;
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);
        currentPos += perpendicular * yOffset;

        transform.position = currentPos;
    }

    /// <summary>
    /// Обрабатывает столкновение снаряда с триггерами.
    /// </summary>
    /// <param name="other">Collider2D объекта, с которым произошло столкновение.</param>
    /// <remarks>
    /// Реагирует только на объекты с тегом "Player".
    /// Урон обрабатывается в компоненте Player.cs.
    /// После попадания снаряд уничтожается.
    /// </remarks>
    /// <seealso cref="Player.TakeDamage"/>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Урон обрабатывается в Player.cs
            Destroy(gameObject);
        }
    }
}
