// Базовый класс для микроорганизмов, содержит только координаты
public class Microorganism
{
    private int x;
    private int y;

    // Конструктор Microorganism. Инициализирует микроорганизм с заданными координатами.
    // Принимает: x - координата по горизонтали, y - координата по вертикали.
    // Возвращает: новый экземпляр Microorganism.
    public Microorganism(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    // Метод GetPosition. Возвращает текущие координаты микроорганизма.
    // Принимает: ничего.
    // Возвращает: кортеж (x, y) с координатами микроорганизма.
    public (int x, int y) GetPosition()
    {
        return (x, y);
    }
}