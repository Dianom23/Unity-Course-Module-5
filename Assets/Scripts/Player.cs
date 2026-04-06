using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float Speed; // Скорость игрока
    private Rigidbody2D _rb; // Компонент физики
    private Vector2 _moveInput; // Направление движения
    private SpriteRenderer _sr; // Компонент для отображения спрайта
    private Animator _animator; // Компонент для управления анимацией

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        _animator.SetFloat("X", _moveInput.x); // Передаем в аниматор значение по оси X
        _animator.SetFloat("Y", _moveInput.y); // Передаем в аниматор значение по оси Y

        if(_moveInput.x > 0) // Если движемся вправо
        {
            _sr.flipX = false; // Не переворачиваем спрайт
        }
        else // Иначе если движемся влево
        {
            _sr.flipX = true; // Переворачиваем спрайт
        }
    }

    void FixedUpdate()
    {
        Move();
    }

    // Метод, который срабатываем при нажатии на WASD
    private void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    private void Move()
    {
        // Формируем новую позицию
        Vector2 newPosition = _rb.position + _moveInput * Speed * Time.fixedDeltaTime;
        // Перемещаем игрока на новую позицию
        _rb.MovePosition(newPosition);
    }
}
