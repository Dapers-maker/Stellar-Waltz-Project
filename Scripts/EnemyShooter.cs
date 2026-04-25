using UnityEngine;

/// <summary>
/// Управляет стрельбой врага с поддержкой различных паттернов стрельбы.
/// </summary>
/// <remarks>
/// Компонент поддерживает:
/// <list type="bullet">
/// <item><description>Различные паттерны стрельбы (прямо, в игрока, пользовательский)</description></item>
/// <item><description>Синхронизацию между двумя пушками (левая/правая)</description></item>
/// <item><description>Настройки снаряда: урон, скорость, дуга, вращение</description></item>
/// </list>
/// </remarks>
/// <seealso cref="EnemyProjectile"/>
public class EnemyShooter : MonoBehaviour
{
    /// <summary>
    /// Паттерны стрельбы врага.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><description>StraightLeft — прямо влево</description></item>
    /// <item><description>StraightRight — прямо вправо</description></item>
    /// <item><description>StraightUp — прямо вверх</description></item>
    /// <item><description>StraightDown — прямо вниз</description></item>
    /// <item><description>AtPlayer — в направлении игрока</description></item>
    /// <item><description>Custom — пользовательское направление</description></item>
    /// </list>
    /// </remarks>
    public enum ShootPattern
    {
        StraightLeft, StraightRight, StraightUp, StraightDown, AtPlayer, Custom
    }

    [Header("Shooting Settings")]

    /// <summary>
    /// Префаб снаряда врага.
    /// </summary>
    /// <remarks>Должен содержать компонент EnemyProjectile или он будет добавлен автоматически.</remarks>
    [SerializeField] private GameObject projectilePrefab;

    /// <summary>
    /// Интервал между выстрелами в секундах.
    /// </summary>
    /// <value>Положительное число. По умолчанию: 2.</value>
    [SerializeField] private float shootInterval = 2f;

    /// <summary>
    /// Точка вылета снаряда (обычно дуло оружия).
    /// </summary>
    [SerializeField] private Transform shootPoint;

    [Header("Shoot Pattern")]

    /// <summary>
    /// Выбранный паттерн стрельбы.
    /// </summary>
    /// <value>Значение из перечисления ShootPattern. По умолчанию: StraightLeft.</value>
    [SerializeField] private ShootPattern pattern = ShootPattern.StraightLeft;

    /// <summary>
    /// Пользовательское направление для паттерна Custom.
    /// </summary>
    /// <remarks>Используется только при pattern = ShootPattern.Custom.</remarks>
    [SerializeField] private Vector2 customDirection = Vector2.left;

    [Header("Projectile Settings")]

    /// <summary>
    /// Урон снаряда.
    /// </summary>
    /// <value>Целое положительное число. По умолчанию: 1.</value>
    [SerializeField] private int damage = 1;

    /// <summary>
    /// Скорость снаряда в единицах в секунду.
    /// </summary>
    /// <value>Положительное число. По умолчанию: 8.</value>
    [SerializeField] private float speed = 8f;

    /// <summary>
    /// Включить дугообразную траекторию снаряда.
    /// </summary>
    [SerializeField] private bool useArc = false;

    /// <summary>
    /// Высота дуги для снаряда (при useArc = true).
    /// </summary>
    /// <value>Положительное число. По умолчанию: 1.5.</value>
    [SerializeField] private float arcHeight = 1.5f;

    /// <summary>
    /// Включить вращение снаряда во время полёта.
    /// </summary>
    [SerializeField] private bool rotateProjectile = false;

    /// <summary>
    /// Скорость вращения снаряда в градусах в секунду.
    /// </summary>
    /// <value>По умолчанию: 180.</value>
    [SerializeField] private float rotationSpeed = 180f;

    [Header("Sync Settings")]

    /// <summary>
    /// Определяет, является ли пушка левой.
    /// </summary>
    /// <remarks>
    /// Левая пушка стреляет сразу, правая — через половину интервала (синхронизация).
    /// </remarks>
    [SerializeField] private bool isLeftCannon = true;

    /// <summary>
    /// Ссылка на другую пушку для синхронизации (левая/правая).
    /// </summary>
    [SerializeField] private EnemyShooter otherCannon;

    /// <summary>
    /// Ссылка на трансформ игрока для стрельбы по цели.
    /// </summary>
    private Transform playerTarget;

    /// <summary>
    /// Время следующего выстрела.
    /// </summary>
    private float nextShootTime;

    /// <summary>
    /// Флаг, был ли уже произведён выстрел в текущем цикле.
    /// </summary>
    /// <remarks>Используется для предотвращения множественных выстрелов за один цикл.</remarks>
    private bool hasShot = false;

    /// <summary>
    /// Вызывается при первом кадре перед Start.
    /// </summary>
    /// <remarks>
    /// Инициализация:
    /// <list type="number">
    /// <item><description>Поиск игрока для паттерна AtPlayer</description></item>
    /// <item><description>Настройка времени первого выстрела (левая пушка — сразу, правая — через половину интервала)</description></item>
    /// </list>
    /// </remarks>
    void Start()
    {
        if (pattern == ShootPattern.AtPlayer)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTarget = player.transform;
        }

        // Левая пушка стреляет сразу, правая - через половину интервала
        if (isLeftCannon)
        {
            nextShootTime = Time.time;
        }
        else
        {
            nextShootTime = Time.time + (shootInterval / 2f);
        }
    }

    /// <summary>
    /// Вызывается каждый кадр.
    /// </summary>
    /// <remarks>
    /// Проверяет, наступило ли время выстрела и не был ли уже произведён выстрел.
    /// После выстрела устанавливает флаг и планирует сброс через 0.1 секунды.
    /// </remarks>
    /// <seealso cref="ResetShot"/>
    void Update()
    {
        if (Time.time >= nextShootTime && !hasShot)
        {
            Shoot();
            hasShot = true;
            nextShootTime = Time.time + shootInterval;

            // Сбрасываем флаг для следующего цикла
            Invoke(nameof(ResetShot), 0.1f);
        }
    }

    /// <summary>
    /// Сбрасывает флаг hasShot для следующего цикла стрельбы.
    /// </summary>
    /// <remarks>Вызывается через Invoke через 0.1 секунды после выстрела.</remarks>
    private void ResetShot()
    {
        hasShot = false;
    }

    /// <summary>
    /// Выполняет выстрел.
    /// </summary>
    /// <remarks>
    /// Логика:
    /// <list type="number">
    /// <item><description>Проверка наличия префаба снаряда</description></item>
    /// <item><description>Получение направления выстрела через GetShootDirection()</description></item>
    /// <item><description>Создание экземпляра снаряда</description></item>
    /// <item><description>Получение или добавление компонента EnemyProjectile</description></item>
    /// <item><description>Инициализация снаряда с параметрами</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="GetShootDirection"/>
    /// <seealso cref="EnemyProjectile.Initialize"/>
    private void Shoot()
    {
        if (projectilePrefab == null) return;

        Vector2 shootDirection = GetShootDirection();

        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);

        EnemyProjectile enemyProjectile = projectile.GetComponent<EnemyProjectile>();
        if (enemyProjectile == null)
        {
            enemyProjectile = projectile.AddComponent<EnemyProjectile>();
        }

        enemyProjectile.Initialize(shootDirection, damage, speed, useArc, arcHeight, rotateProjectile, rotationSpeed);
    }

    /// <summary>
    /// Определяет направление выстрела на основе выбранного паттерна.
    /// </summary>
    /// <returns>Вектор направления выстрела (нормализованный для AtPlayer).</returns>
    /// <remarks>
    /// Логика выбора:
    /// <list type="bullet">
    /// <item><description>StraightLeft → Vector2.left</description></item>
    /// <item><description>StraightRight → Vector2.right</description></item>
    /// <item><description>StraightUp → Vector2.up</description></item>
    /// <item><description>StraightDown → Vector2.down</description></item>
    /// <item><description>AtPlayer → направление от shootPoint к игроку (нормализованное)</description></item>
    /// <item><description>Custom → customDirection</description></item>
    /// </list>
    /// </remarks>
    private Vector2 GetShootDirection()
    {
        switch (pattern)
        {
            case ShootPattern.StraightLeft:
                return Vector2.left;
            case ShootPattern.StraightRight:
                return Vector2.right;
            case ShootPattern.StraightUp:
                return Vector2.up;
            case ShootPattern.StraightDown:
                return Vector2.down;
            case ShootPattern.AtPlayer:
                if (playerTarget != null)
                {
                    return (playerTarget.position - shootPoint.position).normalized;
                }
                return Vector2.left;
            case ShootPattern.Custom:
                return customDirection;
            default:
                return Vector2.left;
        }
    }
}
