
using System;
using System.IO;

namespace Lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ПОИСК ФАЙЛОВ ПО КЛЮЧЕВОМУ СЛОВУ");
            Console.WriteLine("--------------------------------");

            Console.Write("Введите путь к папке: ");
            string path = Console.ReadLine();

            Console.Write("Введите ключевое слово: ");
            string keyword = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path) ||
                string.IsNullOrWhiteSpace(keyword))
            {
                Console.WriteLine("Ошибка: введены пустые данные.");
                return;
            }

            if (!Directory.Exists(path))
            {
                Console.WriteLine("Ошибка: указанная папка не существует.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Результаты поиска:");

            int count = 0;

            try
            {
                foreach (string file in Directory.EnumerateFiles(
                    path, "*", SearchOption.AllDirectories))
                {
                    string fileName = Path.GetFileName(file);

                    if (fileName.Contains(keyword,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        FileInfo info = new FileInfo(file);

                        Console.WriteLine("--------------------------------");
                        Console.WriteLine("Имя файла: " + info.Name);
                        Console.WriteLine("Путь: " + info.FullName);
                        Console.WriteLine("Размер: " + info.Length + " байт");
                        Console.WriteLine("Дата изменения: " + info.LastWriteTime);

                        count++;
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Ошибка: нет доступа к одной из папок или файлов.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Ошибка при работе с файлами: " + ex.Message);
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Найдено файлов: " + count);
        }
    }
}
