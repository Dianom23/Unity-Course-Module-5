using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float Speed = 1; // Скорость перемещения врага
    public int MaxHp = 5; // Максимальное здоровье врага
    public int Hp; // Здоровье врага
    public int Damage = 1; // Урон врага
    public HpBar HpBar; // Ссылка на компонент HpBar
    private Vector2 _moveDirection; // Направление движения
    private Rigidbody2D _rb; // Ссылка на компонент Rigidbody2D
    private Animator _animator; // Ссылка на компонент Animator
    private SpriteRenderer _sr; // Ссылка на компонент SpriteRenderer
    private Base _base; // Ссылка на объект базы (цель врага)

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>(); // Получаем компонент Rigidbody2D с текущего объекта
        _animator = GetComponent<Animator>(); // Получаем компонент Animator с текущего объекта
        _sr = GetComponent<SpriteRenderer>(); // Получаем компонент SpriteRenderer с текущего объекта
        _base = FindFirstObjectByType<Base>(); // Получаем компонент Base с другого объекта,
                                               // на котором есть скрипт Base
        Hp = MaxHp;
    }

    // Update is called once per frame
    void Update()
    {
        _animator.SetFloat("X", _moveDirection.x); // Передаём в аниматор направление по X
        _animator.SetFloat("Y", _moveDirection.y); // Передаём в аниматор направление по Y

        _sr.flipX = _moveDirection.x > 0 ? true : false; // Отзеркаливаем спрайт, если движение вправо
    }

    // FixedUpdate вызывается через фиксированные промежутки времени (для физики)
    private void FixedUpdate()
    {
        if (_base == null) return; // Если база не найдена — ничего не делаем

        // Получим направление от врага до цели. Надо из конечной позиции, вычесть начальную
        _moveDirection = _base.transform.position - transform.position; // Считаем направление к базе
        _moveDirection.Normalize(); // Нормализуем (делаем длину вектора равной 1),
                                    // иначе чем дальше враг, тем быстрее будет двигаться
        // Вычисляем новую позицию
        Vector2 move = (Vector2)transform.position + _moveDirection * Speed * Time.fixedDeltaTime;
        _rb.MovePosition(move); // Перемещаем объект через Rigidbody
    }

    // Метод получения урона
    public void TakeDamage(int damage)
    {
        Hp -= damage; // Уменьшаем здоровье на величину урона

        HpBar.ChangeValue(Hp, MaxHp); // У HpBar вызываем метод изменения значения

        if (Hp <= 0) // Проверяем, погиб ли враг
        {
            Destroy(gameObject);   // Уничтожаем объект
        }
    }

    // Вызывается при столкновении с другим объектом
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Если столкнулись с объектом с тегом "Base"
        if (collision.collider.CompareTag("Base"))
        {
            _animator.SetTrigger("Attack"); // Запускаем анимацию атаки
            _base.TakeDamage(Damage); // Наносим урон базе
            Destroy(gameObject, 0.5f); // Удаляем врага после небольшой задержки
        }
    }

}

