using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionPerformanceComparer;

public class TestLinkedList
{
    public static void TestLinkedListInsertion(List<string> input)
    {
        var stopwatch = new Stopwatch(); // Замер времени
        var linkedList = new LinkedList<string>();

        stopwatch.Start(); // Старт замера времени
        foreach (var inp in input)
        {
            linkedList.AddLast(inp); // Добавляем слово в конец списка
        }
        stopwatch.Stop(); // Завершение замера времени

        Console.WriteLine($"Время вставки в LinkedList<T>: {stopwatch.ElapsedMilliseconds} ms");
    }
}
