using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Speed = 10; // Скорость полета патрона
    public int Damage = 1; // Урон, который нанесет патрон при попадании
    private Rigidbody2D _rb; // Ссылка на компонент физики тела (Rigidbody2D), необходимый для движения объекта

    void Start()
    {
        // Получаем компонент Rigidbody2D, прикрепленный к этому же игровому объекту
        _rb = GetComponent<Rigidbody2D>();
        // Автоматически уничтожает этот игровой объект через 10 секунд
        Destroy(gameObject, 10);
        // Задаем линейную скорость объекту сразу после создания.
        // transform.right — это вектор направления "вправо" относительно поворота самого объекта.
        // Умножая направление на Speed, мы получаем вектор скорости нужной длины.
        _rb.linearVelocity = transform.right * Speed;
    }
}



