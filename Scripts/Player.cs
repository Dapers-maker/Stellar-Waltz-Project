using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Главный класс игрока, управляющий здоровьем, движением и реакцией на урон.
/// </summary>
/// <remarks>
/// Этот компонент должен быть прикреплён к игровому объекту игрока.
/// Он обрабатывает:
/// <list type="bullet">
/// <item><description>Движение с клавиатуры (WASD или стрелки)</description></item>
/// <item><description>Систему здоровья и неуязвимости после получения урона</description></item>
/// <item><description>Визуальные эффекты при получении урона (красный цвет, мерцание)</description></item>
/// <item><description>Обновление UI индикатора здоровья</description></item>
/// <item><description>Смерть игрока и вызов события</description></item>
/// </list>
/// </remarks>
/// <seealso cref="PlayerDataManager"/>
public class Player : MonoBehaviour
{
    [Header("Health Settings")]
    /// <summary>
    /// Максимальное количество здоровья игрока.
    /// </summary>
    /// <value>Целое число от 1 и выше. По умолчанию: 3.</value>
    public int maxHealth = 3;

    /// <summary>
    /// Ссылка на UI Image для отображения полоски здоровья.
    /// </summary>
    /// <remarks>
    /// Изображение должно использовать тип Image.FillMethod горизонтальный или вертикальный.
    /// Свойство fillAmount будет обновляться автоматически.
    /// </remarks>
    public Image healthImage;

    /// <summary>
    /// Событие, вызываемое при смерти игрока.
    /// </summary>
    /// <remarks>
    /// Подписчики: UI менеджер, система возрождения, звуковые эффекты.
    /// Вызывается после отключения визуала и коллайдера игрока.
    /// </remarks>
    public static event System.Action OnPlayerDied;

    [Header("Movement Settings")]
    [Tooltip("Скорость перемещения игрока в единицах в секунду.")]
    [SerializeField] private float moveSpeed = 5f;

    [Tooltip("Время в секундах для разгона до максимальной скорости.")]
    [SerializeField] private float accelerationTime = 0.1f;

    [Tooltip("Время в секундах для полной остановки.")]
    [SerializeField] private float decelerationTime = 0.05f;

    [Header("Invincibility Settings")]
    [Tooltip("Длительность неуязвимости после получения урона в секундах.")]
    [SerializeField] private float invincibilityDuration = 1f;

    /// <summary>
    /// Флаг, указывающий, находится ли игрок в состоянии неуязвимости.
    /// </summary>
    private bool isInvincible = false;

    /// <summary>
    /// Ссылка на компонент Rigidbody2D для физического движения.
    /// </summary>
    private Rigidbody2D rb;

    /// <summary>
    /// Направление движения игрока (нормализованный вектор).
    /// </summary>
    private Vector2 moveDirection;

    /// <summary>
    /// Вспомогательная переменная для плавного движения (SmoothDamp).
    /// </summary>
    private Vector2 refVelocity;

    /// <summary>
    /// Ссылка на компонент SpriteRenderer для визуальных эффектов.
    /// </summary>
    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// Текущее здоровье игрока.
    /// </summary>
    private int currentHealth;

    /// <summary>
    /// Вызывается при первом кадре перед Start.
    /// </summary>
    /// <remarks>
    /// Инициализирует компоненты и загружает сохранённое здоровье из PlayerDataManager.
    /// Если данные повреждены, устанавливает здоровье по умолчанию.
    /// </remarks>
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (PlayerDataManager.Instance != null)
        {
            currentHealth = PlayerDataManager.Instance.playerHealth;
            if (currentHealth <= 0)
            {
                currentHealth = maxHealth;
                PlayerDataManager.Instance.playerHealth = currentHealth;
            }
        }
        else
        {
            currentHealth = maxHealth;
        }

        UpdateHealthUI();
    }

    /// <summary>
    /// Вызывается каждый кадр.
    /// </summary>
    /// <remarks>
    /// Обрабатывает ввод с клавиатуры и обновляет направление движения.
    /// Используется Input System для получения состояния клавиш.
    /// </remarks>
    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        moveDirection = Vector2.zero;

        // Обработка горизонтального ввода
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            moveDirection.x = -1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            moveDirection.x = 1f;

        // Обработка вертикального ввода
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            moveDirection.y = 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            moveDirection.y = -1f;

        // Нормализация для диагонального движения
        if (moveDirection.magnitude > 1f)
            moveDirection.Normalize();

        ApplyMovement();
    }

    /// <summary>
    /// Применяет плавное движение к Rigidbody2D.
    /// </summary>
    /// <remarks>
    /// Использует SmoothDamp для плавного разгона и торможения.
    /// Время разгона/торможения зависит от наличия ввода.
    /// </remarks>
    private void ApplyMovement()
    {
        Vector2 targetVelocity = moveDirection * moveSpeed;
        float smoothTime = moveDirection.magnitude > 0 ? accelerationTime : decelerationTime;
        rb.linearVelocity = Vector2.SmoothDamp(rb.linearVelocity, targetVelocity, ref refVelocity, smoothTime);
    }

    /// <summary>
    /// Обрабатывает столкновения с триггерами.
    /// </summary>
    /// <param name="other">Collider2D объекта, с которым произошло столкновение.</param>
    /// <remarks>
    /// Реагирует на:
    /// <list type="bullet">
    /// <item><description>Тег "EnemyProjectile" — урон 1, снаряд уничтожается</description></item>
    /// <item><description>Тег "Damage" — урон 1, объект уничтожается</description></item>
    /// </list>
    /// </remarks>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyProjectile") || other.CompareTag("Damage"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
    }

    /// <summary>
    /// Обрабатывает физические столкновения.
    /// </summary>
    /// <param name="collision">Данные о столкновении.</param>
    /// <remarks>
    /// Реагирует на теги "Enemy" и "Damage" — наносит 1 единицу урона.
    /// </remarks>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Damage"))
        {
            TakeDamage(1);
        }
    }

    /// <summary>
    /// Наносит урон игроку.
    /// </summary>
    /// <param name="damage">Количество урона (целое положительное число).</param>
    /// <remarks>
    /// Логика метода:
    /// <list type="number">
    /// <item><description>Проверка на неуязвимость — если true, урон игнорируется</description></item>
    /// <item><description>Уменьшение здоровья</description></item>
    /// <item><description>Сохранение здоровья в PlayerDataManager</description></item>
    /// <item><description>Обновление UI</description></item>
    /// <item><description>Запуск визуальных эффектов и неуязвимости</description></item>
    /// <item><description>Проверка на смерть</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="HandleDamage"/>
    /// <seealso cref="InvincibilityFrames"/>
    /// <seealso cref="Die"/>
    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHealth -= damage;

        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.playerHealth = currentHealth;
        }

        UpdateHealthUI();
        StartCoroutine(HandleDamage());
        StartCoroutine(InvincibilityFrames());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Корoutine для визуального эффекта получения урона.
    /// </summary>
    /// <returns>IEnumerator для использования в StartCoroutine.</returns>
    /// <remarks>
    /// Изменяет цвет спрайта на красный на 0.1 секунды, затем возвращает белый.
    /// </remarks>
    private IEnumerator HandleDamage()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.white;
        }
    }

    /// <summary>
    /// Корoutine для управления неуязвимостью.
    /// </summary>
    /// <returns>IEnumerator для использования в StartCoroutine.</returns>
    /// <remarks>
    /// Создаёт эффект мерцания спрайта каждые 0.1 секунды в течение invincibilityDuration.
    /// После окончания восстанавливает видимость и сбрасывает флаг неуязвимости.
    /// </remarks>
    private IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        float elapsed = 0f;
        while (elapsed < invincibilityDuration)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            spriteRenderer.color = Color.white;
        }

        isInvincible = false;
    }

    /// <summary>
    /// Обновляет UI индикатор здоровья.
    /// </summary>
    /// <remarks>
    /// Вычисляет fillAmount как отношение текущего здоровья к максимальному.
    /// Если healthImage не назначен, метод ничего не делает.
    /// </remarks>
    private void UpdateHealthUI()
    {
        if (healthImage != null)
        {
            healthImage.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    /// <summary>
    /// Обрабатывает смерть игрока.
    /// </summary>
    /// <remarks>
    /// Действия при смерти:
    /// <list type="bullet">
    /// <item><description>Отключает SpriteRenderer (игрок становится невидимым)</description></item>
    /// <item><description>Отключает Collider2D (игрок перестаёт взаимодействовать с физикой)</description></item>
    /// <item><description>Вызывает событие OnPlayerDied для уведомления других систем</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="OnPlayerDied"/>
    private void Die()
    {
        // Отключаем визуал игрока
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        // Отключаем коллайдер
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        OnPlayerDied?.Invoke();
    }
}