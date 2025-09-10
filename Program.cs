using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Git_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exitRequest = false;

            while (!exitRequest)
            {
                int type;

                while (true)
                {
                    Console.WriteLine("Задания:");
                    Console.WriteLine("1. Посчитать факториал числа n.");
                    Console.WriteLine("2. Расчет функции.");
                    Console.WriteLine("3. Составить последовательность чисел Фибоначчи от 0 до n.");
                    Console.WriteLine("4. Разложить функцию в ряд Тейлора.");
                    Console.WriteLine("0. Exit.");
                    Console.Write("Выберите задание (0-4): ");

                    string input = Console.ReadLine();

                    if (int.TryParse(input, out type) && type >= 0 && type <= 4)
                    {
                        break; // Ввод корректен, выходим из цикла
                    }

                    Console.WriteLine("Ошибка: введите целое число от 0 до 4!");
                    Console.WriteLine();
                }

                // Обработка выбора
                switch (type)
                {
                    case 0:
                        Console.WriteLine("Выход из программы");
                        exitRequest = true;
                        break;
                    case 1:
                        Console.WriteLine("Вычисление факториала...");
                        break;
                    case 2:
                        Console.WriteLine("Расчет функции...");
                        break;
                    case 3:
                        Console.WriteLine("Последовательность Фибоначчи...");
                        break;
                    case 4:
                        Console.WriteLine("Ряд Тейлора...");
                        break;
                }
            }

            Console.WriteLine("Программа завершена. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

    }
}
