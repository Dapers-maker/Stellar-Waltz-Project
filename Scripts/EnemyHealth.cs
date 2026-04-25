using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Управляет здоровьем врага, получением урона и смертью.
/// </summary>
/// <remarks>
/// Компонент обрабатывает:
/// <list type="bullet">
/// <item><description>Получение урона с визуальным эффектом (мигание красным)</description></item>
/// <item><description>Смерть врага с отключением поведения и запуском анимации</description></item>
/// <item><description>Вызов события OnDeath для внешних подписчиков</description></item>
/// </list>
/// </remarks>
/// <seealso cref="EnemyPatrol"/>
/// <seealso cref="EnemyShooter"/>
public class EnemyHealth : MonoBehaviour
{
    /// <summary>
    /// Текущее здоровье врага.
    /// </summary>
    /// <value>Целое положительное число. По умолчанию: 2.</value>
    [SerializeField] private int health = 2;

    /// <summary>
    /// Задержка в секундах перед уничтожением объекта после смерти.
    /// </summary>
    /// <value>Положительное число. По умолчанию: 0.5 секунды.</value>
    /// <remarks>
    /// Используется для того, чтобы анимация смерти успела проиграться.
    /// </remarks>
    [SerializeField] private float destroyDelay = 0.5f;

    /// <summary>
    /// Событие, которое вызывается при смерти врага.
    /// </summary>
    /// <remarks>
    /// Подписчики: системы звуков, эффектов частиц, подсчёта очков.
    /// Вызывается до отключения компонентов и коллайдера.
    /// </remarks>
    public event Action OnDeath;

    /// <summary>
    /// Ссылка на компонент SpriteRenderer для визуальных эффектов.
    /// </summary>
    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// Ссылка на компонент Animator для анимации смерти.
    /// </summary>
    private Animator animator;

    /// <summary>
    /// Вызывается при первом кадре перед Start.
    /// </summary>
    /// <remarks>
    /// Инициализирует ссылки на компоненты SpriteRenderer и Animator.
    /// </remarks>
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Наносит урон врагу.
    /// </summary>
    /// <param name="damage">Количество урона (целое положительное число).</param>
    /// <remarks>
    /// Логика метода:
    /// <list type="number">
    /// <item><description>Уменьшает здоровье на величину урона</description></item>
    /// <item><description>Запускает корутину BlinkRed для визуального эффекта</description></item>
    /// <item><description>Если здоровье стало меньше или равно 0, вызывает Die()</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="BlinkRed"/>
    /// <seealso cref="Die"/>
    public void TakeDamage(int damage)
    {
        health -= damage;
        StartCoroutine(BlinkRed());

        if (health <= 0)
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
    /// Если компонент SpriteRenderer отсутствует, корутина ничего не делает.
    /// </remarks>
    private IEnumerator BlinkRed()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.white;
        }
    }

    /// <summary>
    /// Обрабатывает смерть врага.
    /// </summary>
    /// <remarks>
    /// Последовательность действий при смерти:
    /// <list type="number">
    /// <item><description>Вызывает событие OnDeath (для звуков, эффектов, счета)</description></item>
    /// <item><description>Отключает компонент EnemyPatrol (если есть)</description></item>
    /// <item><description>Отключает компонент EnemyShooter (если есть)</description></item>
    /// <item><description>Запускает анимацию смерти через Animator.SetTrigger("Die")</description></item>
    /// <item><description>Отключает SpriteRenderer (если нет Animator)</description></item>
    /// <item><description>Отключает Collider2D (если есть)</description></item>
    /// <item><description>Уничтожает объект через destroyDelay секунд</description></item>
    /// </list>
    /// </remarks>
    /// <seealso cref="EnemyPatrol"/>
    /// <seealso cref="EnemyShooter"/>
    private void Die()
    {
        // Вызываем событие смерти (для анимаций, звуков и т.д.)
        OnDeath?.Invoke();

        // Отключаем скрипты врага
        EnemyPatrol patrol = GetComponent<EnemyPatrol>();
        if (patrol != null) patrol.enabled = false;

        EnemyShooter shooter = GetComponent<EnemyShooter>();
        if (shooter != null) shooter.enabled = false;

        // Запускаем анимацию смерти если есть Animator
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        // Отключаем визуал (если нет анимации)
        if (spriteRenderer != null && animator == null)
        {
            spriteRenderer.enabled = false;
        }

        // Отключаем коллайдер
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        // Удаляем объект через задержку (для анимации)
        Destroy(gameObject, destroyDelay);
    }
}
