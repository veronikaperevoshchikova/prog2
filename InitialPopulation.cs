// Класс, представляющий начальную популяцию микроорганизмов
// Наследуется от Microorganism, но не добавляет новых данных
public class InitialPopulation : Microorganism
{
    // Конструктор InitialPopulation. Создает микроорганизм начальной популяции.
    // Принимает: x - координата по горизонтали, y - координата по вертикали.
    // Возвращает: новый экземпляр InitialPopulation.
    public InitialPopulation(int x, int y) : base(x, y) { }
}