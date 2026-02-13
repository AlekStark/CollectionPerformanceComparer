using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionPerformanceComparer;

public class TestList
{
    public static void TestListInsertion(List<string> input)
    {
        var stopwatch = new Stopwatch(); // Замер времени
        var list = new List<string>();

        stopwatch.Start(); // Старт замера времени
        foreach (var inp in input)
        {
            list.Add(inp); // Добавляем слово в конец списка
        }
        stopwatch.Stop(); // Завершение замера времени

        Console.WriteLine($"Время вставки в List<T>: {stopwatch.ElapsedMilliseconds} ms");
    }
}
