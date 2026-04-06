using UnityEngine;

public class Shotgun : Weapon
{
    public Bullet BulletPrefab; // Заготовка патрона
    public float ShootOffset = 0.5f; // Отступ от центра оружия

    public override void OnShoot()
    {
        print("Выстрел из дробовика!"); // Выводим сообщение в консоль при стрельбе
        // Рассчитываем позицию спавна патрона
        Vector2 shootPosition = (Vector2)transform.position + ShootDirection * ShootOffset;
        // Рассчитываем поворот патрона относительно направления стрельбы
        float angle = Mathf.Atan2(ShootDirection.y, ShootDirection.x) * Mathf.Rad2Deg;
        // Спавним BulletPrefab в позиции shootPosition и с поворотом angle по оси Z
        Instantiate(BulletPrefab, shootPosition, Quaternion.Euler(0, 0, angle));
        // Спавним BulletPrefab в позиции shootPosition и с поворотом angle по оси Z + 15 градусов
        Instantiate(BulletPrefab, shootPosition, Quaternion.Euler(0, 0, angle + 15));
        // Спавним BulletPrefab в позиции shootPosition и с поворотом angle по оси Z - 15 градусов
        Instantiate(BulletPrefab, shootPosition, Quaternion.Euler(0, 0, angle - 15));
    }
}


