using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    public float FireRate = 0.2f; // Скорострельность оружия (в секундах между выстрелами)
    public Vector2 ShootDirection; // Направление стрельбы
    // Спрайты для разных направлений оружия
    public Sprite Up; // Вверх
    public Sprite Down; // Вниз
    public Sprite Right; // Вправо
    public Sprite UpRight; // Вверх-вправо
    public Sprite DownRight; // Вниз-вправо
    public int FrontOrder; // Порядок отрисовки для спрайта оружия, когда он находится перед персонажем
    public int BackOrder; // Порядок отрисовки для спрайта оружия, когда он находится за персонажем

    private float _lastShootTime; // Время последнего выстрела
    private SpriteRenderer _sr; // Компонент SpriteRenderer для изменения спрайта оружия

    void Start()
    {
        _sr = GetComponent<SpriteRenderer>(); // Получаем компонент SpriteRenderer
    }

    // Абстрактный метод для реализации логики стрельбы в наследуемых классах
    public abstract void OnShoot();

    // Метод для вызова стрельбы, который проверяет время между выстрелами
    public void Shoot()
    {
        // Проверяем, прошло ли достаточно времени с последнего выстрела
        if (Time.time - _lastShootTime < FireRate)
        {
            // Если нет, то не позволяем стрелять и просто возвращаемся
            return;
        }

        _lastShootTime = Time.time; // Обновляем время последнего выстрела
        OnShoot(); // Вызываем абстрактный метод для выполнения логики стрельбы
    }

    // Метод для изменения спрайта оружия в зависимости от направления стрельбы
    public void SwapSprite()
    {
        // Если направление стрельбы не задано, по умолчанию устанавливаем его вниз
        if (ShootDirection == Vector2.zero)
        {
            ShootDirection = Vector2.down;
        }
        // Если направление стрельбы задано, то округляем его компоненты
        // до целово числа для определения точного направления
        else
        {
            ShootDirection.x = Mathf.RoundToInt(ShootDirection.x);
            ShootDirection.y = Mathf.RoundToInt(ShootDirection.y);
        }

        if (ShootDirection.x > 0) // Если направление стрельбы вправо, не переворачиваем спрайт
        {
            _sr.flipX = false;
        }
        else if (ShootDirection.x < 0) // Если направление стрельбы влево, переворачиваем спрайт по горизонтали
        {
            _sr.flipX = true;
        }

        if (ShootDirection.x != 0 && ShootDirection.y == 0) // Если направление стрельбы строго влево или вправо
        {
            _sr.sprite = Right;
            _sr.sortingOrder = FrontOrder;
        }
        else if (ShootDirection.x == 0 && ShootDirection.y == 1) // Если направление стрельбы строго вверх
        {
            _sr.sprite = Up;
            _sr.sortingOrder = BackOrder;
        }
        else if (ShootDirection.x == 0 && ShootDirection.y == -1) // Если направление стрельбы строго вниз
        {
            _sr.sprite = Down;
            _sr.sortingOrder = FrontOrder;
        }
        else if (ShootDirection.x != 0 && ShootDirection.y == 1) // Если направление стрельбы вверх-вправо или вверх-влево
        {
            _sr.sprite = UpRight;
            _sr.sortingOrder = BackOrder;
        }
        else if (ShootDirection.x != 0 && ShootDirection.y == -1) // Если направление стрельбы вниз-вправо или вниз-влево
        {
            _sr.sprite = DownRight;
            _sr.sortingOrder = FrontOrder;
        }
    }
}
