using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Speed = 10; // Скорость полета патрона
    public int Damage = 1; // Урон, который нанесет патрон при попадании
    private Rigidbody2D _rb; // Ссылка на компонент физики тела (Rigidbody2D), необходимый для движения объекта

    void Start()
    {
        print(LayerMask.LayerToName(gameObject.layer));
        // Получаем компонент Rigidbody2D, прикрепленный к этому же игровому объекту
        _rb = GetComponent<Rigidbody2D>();
        // Автоматически уничтожает этот игровой объект через 10 секунд
        Destroy(gameObject, 10);
        // Задаем линейную скорость объекту сразу после создания.
        // transform.right — это вектор направления "вправо" относительно поворота самого объекта.
        // Умножая направление на Speed, мы получаем вектор скорости нужной длины.
        _rb.linearVelocity = transform.right * Speed;
    }

    // Вызывается, когда триггер (пуля) сталкивается с другим коллайдером
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем: если пуля столкнулась с игроком или с пулей, завершаем выполнение метода OnTriggerEnter2D
        if (collision.CompareTag("Player") == true || collision.CompareTag("Bullet") == true)
        {
            return;
        }
            
        // Пытаемся получить компонент Enemy у объекта, с которым столкнулись
        if (collision.TryGetComponent(out Enemy enemy))
        {
            enemy.TakeDamage(Damage); // Если у объекта есть Enemy — наносим ему урон
        }
         
        Destroy(gameObject); // Уничтожаем пулю после любого столкновения
    }

}



