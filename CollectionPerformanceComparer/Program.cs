using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Diagnostics;

namespace CollectionPerformanceComparer;
public class Program
{
    public static void Main(string[] args)
    {
        string pathToTextFile = @"C:\Users\aleks\Downloads\input.txt"; // Путь текстовому файлу

        // Загрузка слов из файла
        var input = LoadFromFile.LoadInputFromFile(pathToTextFile);

        Console.WriteLine($"Количество загруженных слов: {input.Count}");

        // Проверка вставки в List<T>
        TestList.TestListInsertion(input);

        // Проверка вставки в LinkedList<T>
        TestLinkedList.TestLinkedListInsertion(input);
    }


}