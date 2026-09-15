using System;

public class Plate
{
    private readonly int size;
    private bool[,] currentState;
    private bool[,] nextState;

    // Создаёт квадратную пластину заданного размера
    public Plate(int size)
    {
        this.size = size;
        currentState = new bool[size, size];
        nextState = new bool[size, size];
    }

    // Устанавливает начальное состояние клеток
    public void SetInitialState((int x, int y)[] initialCells)
    {
        foreach (var cell in initialCells)
        {
            if (IsWithinBounds(cell.x, cell.y))
            {
                currentState[cell.x, cell.y] = true;
            }
        }
    }

    // Проверяет, находится ли точка в пределах границ
    private bool IsWithinBounds(int x, int y)
    {
        return x >= 0 && x < size && y >= 0 && y < size;
    }

    // Подсчитывает количество занятых соседей клетки
    private int CountNeighbors(int x, int y)
    {
        int count = 0;

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0) continue;

                int nx = x + i;
                int ny = y + j;

                if (IsWithinBounds(nx, ny) && currentState[nx, ny])
                {
                    count++;
                }
            }
        }

        return count;
    }

    // Выполняет шаг моделирования
    public void Update()
    {
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                int neighbors = CountNeighbors(x, y);
                bool currentCell = currentState[x, y];

                nextState[x, y] = (!currentCell && neighbors == 2) ||
                                  (currentCell && neighbors >= 4 && neighbors <= 8);
            }
        }

        // Обновляем состояния
        (currentState, nextState) = (nextState, currentState);
    }

    // Печатает текущее состояние
    public void Print()
    {
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Console.Write(currentState[x, y] ? "■" : "·");
                Console.Write(" ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}