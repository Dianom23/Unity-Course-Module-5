using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour 
{
    public Enemy EnemyPrefab; // Префаб врага, который будем создавать
    public float Radius = 5f; // Радиус, на котором появляются враги
    public int StartEnemies = 5; // Количество врагов в первой волне
    public float SpawnDelay = 0.5f;   // Задержка между спавном отдельных врагов
    public float WaveDelay = 3f;      // Пауза между волнами
    private int _currentWave = 0; // Текущий номер волны
    private int _enemiesInWave; // Количество врагов в текущей волне

    private void Start()
    {
        StartCoroutine(SpawnWaves()); // Запускаем корутину, которая управляет волнами
    }

    private IEnumerator SpawnWaves() // Корутина для спавна волн
    {
        _enemiesInWave = StartEnemies; // Устанавливаем начальное количество врагов

        while (true) // Бесконечный цикл волн
        {
            _currentWave++; // Увеличиваем номер волны

            // Спавн текущей волны
            for (int i = 0; i < _enemiesInWave; i++) // Цикл по количеству врагов
            {
                SpawnEnemy(); // Создаём одного врага
                yield return new WaitForSeconds(SpawnDelay); // Ждём перед следующим врагом
            }

            // Пауза между волнами
            yield return new WaitForSeconds(WaveDelay); // Ждём перед началом новой волны

            // Увеличиваем количество врагов на 20% (сложность растёт)
            _enemiesInWave = Mathf.CeilToInt(_enemiesInWave * 1.2f); // Округляем вверх
        }
    }

    private void SpawnEnemy() // Метод создания врага
    {
        // Генерируем случайную точку на окружности
        Vector2 randomPoint = Random.insideUnitCircle.normalized * Radius; // Случайное направление * радиус

        // Вычисляем позицию спавна относительно позиции спавнера
        Vector2 spawnPosition = (Vector2)transform.position + randomPoint;

        // Создаём врага в нужной позиции без поворота
        Instantiate(EnemyPrefab, spawnPosition, Quaternion.identity);
    }
}