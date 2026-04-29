using UnityEngine;
using UnityEngine.Events;

public class Base : MonoBehaviour
{
    public int MaxHp = 10; // Максимальное здоровье базы
    public int Hp; // Здоровье базы
    public UnityEvent OnLose = new(); // Событие, которое вызывается при проигрыше
    public HpBar HpBar; // Ссылка на компонент HpBar
    private bool _isLose = false; // Флаг, чтобы проигрыш сработал только один раз

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Hp = MaxHp;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Метод получения урона
    public void TakeDamage(int damage)
    {
        if (_isLose == true) return; // Если уже проиграли — игнорируем урон

        Hp -= damage; // Уменьшаем здоровье базы

        HpBar.ChangeValue(Hp, MaxHp); // У HpBar вызываем метод изменения значения

        if (Hp <= 0) // Проверяем, закончилась ли жизнь
        {
            OnLose.Invoke(); // Вызываем событие проигрыша (например, UI, перезапуск и т.д.)
            _isLose = true; // Устанавливаем флаг проигрыша, чтобы не вызывать повторно
        }
    }
}
