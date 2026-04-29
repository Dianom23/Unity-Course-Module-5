using UnityEngine;

public class HpBar : MonoBehaviour
{
    public Transform Fill; // Ссылка на объект "заливки" полоски (визуальная часть)
    private float _maxWidth; // Максимальная ширина полоски
    private float _currentWidth; // Текущая ширина полоски

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _maxWidth = Fill.localScale.x; // Сохраняем начальную ширину как максимальную
    }

    // Метод для изменения значения HP
    public void ChangeValue(float value, float maxValue)
    {
        float valuePercent = value / maxValue; // Вычисляем процент здоровья (0–1)
        _currentWidth = _maxWidth * valuePercent; // Вычисляем новую ширину

        // Ограничиваем значение от 0 до максимума
        _currentWidth = Mathf.Clamp(_currentWidth, 0f, _maxWidth); 

        // Применяем новую ширину, а по осям y и z оставляем без изменения
        Fill.localScale = new Vector3(_currentWidth, Fill.localScale.y, Fill.localScale.z); 
                    
    }
}
