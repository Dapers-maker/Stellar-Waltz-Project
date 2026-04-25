using UnityEngine;

/// <summary>
/// Управляет поведением снаряда: движение, урон, визуальные эффекты.
/// </summary>
/// <remarks>
/// Поддерживает несколько режимов движения:
/// <list type="bullet">
/// <item><description>Прямолинейное движение с возможностью вращения</description></item>
/// <item><description>Дугообразное движение с настраиваемой кривой и высотой</description></item>
/// </list>
/// Автоматически уничтожается через заданное время жизни.
/// </remarks>
/// <seealso cref="EnemyHealth"/>
public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]

    /// <summary>
    /// Урон, наносимый снарядом при попадании во врага.
    /// </summary>
    /// <value>Целое положительное число. По умолчанию: 1.</value>
    [SerializeField] private int damage = 1;

    /// <summary>
    /// Скорость полёта снаряда в единицах в секунду.
    /// </summary>
    /// <value>Положительное число. По умолчанию: 10.</value>
    [SerializeField] private float speed = 10f;

    /// <summary>
    /// Время жизни снаряда в секундах до автоматического уничтожения.
    /// </summary>
    /// <value>Положительное число. По умолчанию: 5.</value>
    [SerializeField] private float lifetime = 5f;

    [Header("Arc Movement")]

    /// <summary>
    /// Включить дугообразную траекторию движения.
    /// </summary>
    /// <value>true — снаряд летит по дуге, false — по прямой.</value>
    [SerializeField] private bool useArc = false;

    /// <summary>
    /// Высота дуги в единицах world space.
    /// </summary>
    /// <value>Положительное число. По умолчанию: 2.</value>
    /// <remarks>Используется только при useArc = true.</remarks>
    [SerializeField] private float arcHeight = 2f;

    /// <summary>
    /// Кривая формы дуги движения.
    /// </summary>
    /// <value>AnimationCurve от 0 до 1 по времени и от 0 до 1 по высоте.</value>
    /// <remarks>
    /// По умолчанию EaseInOut — плавное ускорение и замедление.
    /// Значение кривой умножается на arcHeight для получения реальной высоты.
    /// </remarks>
    [SerializeField] private AnimationCurve arcCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Rotation Settings")]

    /// <summary>
    /// Включить вращение снаряда во время полёта.
    /// </summary>
    /// <value>true — снаряд вращается, false — нет.</value>
    [SerializeField] private bool rotateProjectile = false;

    /// <summary>
    /// Скорость вращения снаряда в градусах в секунду.
    /// </summary>
    /// <value>Положительное число. По умолчанию: 360 (полный оборот в секунду).</value>
    /// <remarks>Используется только при rotateProjectile = true и useArc = false.</remarks>
    [SerializeField] private float rotationSpeed = 360f;

    /// <summary>
    /// Начальная позиция снаряда (для расчёта дуги).
    /// </summary>
    private Vector2 startPosition;

    /// <summary>
    /// Нормализованное направление полёта снаряда.
    /// </summary>
    private Vector2 targetDirection;

    /// <summary>
    /// Время создания снаряда (Time.time).
    /// </summary>
    private float startTime;

    /// <summary>
    /// Текущий угол поворота снаряда в градусах.
    /// </summary>
    private float currentAngle;

    /// <summary>
    /// Инициализирует снаряд с заданным направлением и опциональной стартовой позицией.
    /// </summary>
    /// <param name="direction">Направление полёта (нормализуется автоматически).</param>
    /// <param name="startPos">
    /// Стартовая позиция снаряда. Если не указана, используется текущая трансформа.
    /// </param>
    /// <remarks>
    /// Выполняет следующие действия:
    /// <list type="number">
    /// <item><description>Устанавливает стартовую позицию</description></item>
    /// <item><description>Нормализует направление движения</description></item>
    /// <item><description>Запоминает время создания</description></item>
    /// <item><description>Устанавливает тег "PlayerProjectile"</description></item>
    /// <item><description>При необходимости поворачивает снаряд в сторону движения</description></item>
    /// <item><description>Планирует уничтожение через lifetime секунд</description></item>
    /// </list>
    /// </remarks>
    public void Initialize(Vector2 direction, Vector2? startPos = null)
    {
        startPosition = startPos ?? (Vector2)transform.position;
        targetDirection = direction.normalized;
        startTime = Time.time;

        // Устанавливаем тег для снаряда игрока
        gameObject.tag = "PlayerProjectile";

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
            transform.Translate(targetDirection * speed * Time.deltaTime, Space.World);
        }

        if (rotateProjectile && !useArc)
        {
            currentAngle += rotationSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Euler(0, 0, currentAngle);
        }
    }

    /// <summary>
    /// Реализует движение по дуге с использованием AnimationCurve.
    /// </summary>
    /// <remarks>
    /// Алгоритм движения:
    /// <list type="number">
    /// <item><description>Вычисляет прогресс t = время_жизни / lifetime</description></item>
    /// <item><description>Базовое движение: стартовая позиция + направление * скорость * время</description></item>
    /// <item><description>Вычисляет смещение по перпендикуляру: arcCurve.Evaluate(t) * Mathf.Sin * arcHeight</description></item>
    /// <item><description>Применяет смещение к позиции</description></item>
    /// <item><description>При rotateProjectile = true поворачивает снаряд по касательной к дуге</description></item>
    /// </list>
    /// </remarks>
    private void MoveWithArc()
    {
        float timeElapsed = Time.time - startTime;
        float t = timeElapsed / lifetime;

        if (t >= 1f) return;

        Vector2 currentPos = startPosition + targetDirection * speed * timeElapsed;
        float arcT = arcCurve.Evaluate(t);
        float yOffset = Mathf.Sin(arcT * Mathf.PI) * arcHeight;
        Vector2 perpendicular = new Vector2(-targetDirection.y, targetDirection.x);
        currentPos += perpendicular * yOffset;

        transform.position = currentPos;

        if (rotateProjectile)
        {
            float angle = Mathf.Atan2(perpendicular.y * yOffset + targetDirection.y,
                                      perpendicular.x * yOffset + targetDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    /// <summary>
    /// Обрабатывает столкновение снаряда с триггерами.
    /// </summary>
    /// <param name="other">Collider2D объекта, с которым произошло столкновение.</param>
    /// <remarks>
    /// Реагирует только на объекты с тегом "Enemy".
    /// При попадании:
    /// <list type="bullet">
    /// <item><description>Наносит урон через EnemyHealth.TakeDamage()</description></item>
    /// <item><description>Уничтожает снаряд</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="EnemyHealth.TakeDamage"/>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
