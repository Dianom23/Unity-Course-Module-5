using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    public Weapon CurrentWeapon; // Ссылка на текущее оружие
    private bool _isShooting; // Флаг, указывающий, нажата ли кнопка стрельбы в данный момент
    // Направление движения игрока (нужно для поворота оружия или стрельбы в сторону движения)
    private Vector2 _moveDirection;

    void Start()
    {
        
    }
    void Update()
    {
        // Проверка: если оружие не назначено, прекращаем выполнение метода, чтобы избежать ошибок
        if (CurrentWeapon == null)
        {
            return;
        }

        // Передаем текущее направление движения в объект оружия.
        // Это нужно, чтобы оружие знало, куда смотреть или в какую сторону стрелять.
        CurrentWeapon.ShootDirection = _moveDirection;
        CurrentWeapon.SwapSprite(); // Вызываем метод смены спрайта

        if (_isShooting == true) // Если флаг стрельбы активен (кнопка атаки нажата)
        {
            CurrentWeapon.Shoot(); // Вызываем метод стрельбы у объекта оружия
        }
    }

    // Метод, который срабатываем при нажатии на ЛКМ
    private void OnAttack(InputValue value)
    {
        // Получаем числовое значение ввода (0 или 1)
        float valueFloat = value.Get<float>();

        if (valueFloat > 0) // Если значение больше 0 (кнопка нажата)
        {
            _isShooting = true;
        }
        else // Если значение 0 (кнопка отпущена)
        {
            _isShooting = false;
        }
    }

    // Метод, который срабатываем при нажатии на WASD
    private void OnMove(InputValue value)
    {
        // Получаем вектор направления и сохраняем его в переменную _moveDirection
        _moveDirection = value.Get<Vector2>();
    }
}


