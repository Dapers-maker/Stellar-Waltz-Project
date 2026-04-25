using UnityEngine;

/// <summary>
/// Управляет автоматической стрельбой игрока.
/// </summary>
/// <remarks>
/// Компонент автоматически создаёт снаряды с заданным интервалом.
/// Требует назначенный префаб снаряда и точку выстрела.
/// </remarks>
public class PlayerShooter : MonoBehaviour
{
    [Header("Shooting Settings")]

    /// <summary>
    /// Префаб снаряда, который будет создаваться при выстреле.
    /// </summary>
    /// <remarks>
    /// Префаб должен содержать компонент Projectile или будет добавлен автоматически.
    /// </remarks>
    [SerializeField] private GameObject projectilePrefab;

    /// <summary>
    /// Интервал между выстрелами в секундах.
    /// </summary>
    /// <value>Положительное число. По умолчанию: 1.</value>
    [SerializeField] private float shootInterval = 1f;

    /// <summary>
    /// Точка на сцене, из которой будет вылетать снаряд.
    /// </summary>
    /// <remarks>
    /// Обычно это дочерний объект с позицией у дула оружия.
    /// </remarks>
    [SerializeField] private Transform shootPoint;

    /// <summary>
    /// Вызывается при первом кадре перед Start.
    /// </summary>
    /// <remarks>
    /// Запускает автоматическую стрельбу с интервалом shootInterval.
    /// Использует InvokeRepeating для периодического вызова метода Shoot.
    /// </remarks>
    void Start()
    {
        // Запускаем автоматическую стрельбу
        InvokeRepeating(nameof(Shoot), 0f, shootInterval);
    }

    /// <summary>
    /// Выполняет один выстрел.
    /// </summary>
    /// <remarks>
    /// Логика метода:
    /// <list type="number">
    /// <item><description>Проверяет наличие префаба снаряда</description></item>
    /// <item><description>Создаёт экземпляр снаряда в позиции shootPoint</description></item>
    /// <item><description>Получает или добавляет компонент Projectile</description></item>
    /// <item><description>Инициализирует снаряд с направлением вправо</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="Projectile.Initialize"/>
    private void Shoot()
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("Projectile prefab is not assigned to PlayerShooter!");
            return;
        }

        // Создаем снаряд
        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);

        // Получаем или добавляем компонент Projectile
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        if (projectileScript == null)
        {
            projectileScript = projectile.AddComponent<Projectile>();
        }

        // Инициализируем только направление, скорость будет из настроек снаряда
        projectileScript.Initialize(Vector2.right);
    }

    /// <summary>
    /// Вызывается при уничтожении объекта.
    /// </summary>
    /// <remarks>
    /// Отменяет автоматическую стрельбу через CancelInvoke.
    /// Предотвращает вызовы Shoot после уничтожения компонента.
    /// </remarks>
    private void OnDestroy()
    {
        CancelInvoke();
    }
}