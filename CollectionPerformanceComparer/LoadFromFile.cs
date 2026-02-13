using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionPerformanceComparer;

public class LoadFromFile
{
    public static List<string> LoadInputFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string content = File.ReadAllText(filePath); // Читаем содержимое файла целиком
        var input = content.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries); // Разделитель пробел, табуляция, перенос строки
        return input.ToList();
    }
}
