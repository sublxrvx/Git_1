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
                    Console.WriteLine();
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
                        Console.Write("Введите число для вычисления факториала: ");
                        int number = int.Parse(Console.ReadLine());

                        try
                        {
                            long result = Fact(number);
                            Console.WriteLine($"Факториал числа {number} = {result}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Ошибка: {ex.Message}");
                        }
                        catch (StackOverflowException)
                        {
                            Console.WriteLine("Ошибка: Слишком глубокая рекурсия");
                        }
                        catch (OverflowException)
                        {
                            Console.WriteLine("Ошибка: Результат слишком большой для типа long");
                        }
                        break;
                    case 2:
                        try
                        {
                            Console.Write("Введите значение x для вычисления функции: ");
                            double x = Convert.ToDouble(Console.ReadLine());

                            double result = Func(x);
                            Console.WriteLine($"Результат вычисления функции: {result:F6}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Ошибка: введите корректное числовое значение");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Ошибка: {ex.Message}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Произошла ошибка: {ex.Message}");
                        }
                        break;
                    case 3:
                        int n;

                        while (true)
                        {
                            Console.Write("Введите максимальное значение числа: ");
                            if (int.TryParse(Console.ReadLine(), out n) && n >= 0)
                                break;

                            Console.WriteLine("Ошибка: введите неотрицательное целое число!");
                        }

                        Console.Write($"Числа Фибоначчи от 0 до {n}: ");

                        int a = 0, b = 1;
                        Console.Write(a);

                        while (b <= n)
                        {
                            Console.Write($", {b}");
                            int next = a + b;
                            a = b;
                            b = next;
                        }
                        Console.WriteLine();
                        break;
                    case 4:
                        try
                        {
                            // Ввод данных
                            Console.Write("Введите значение x: ");
                            double x = double.Parse(Console.ReadLine());

                            Console.Write("Введите количество знаков после запятой: ");
                            int decimalPlaces = int.Parse(Console.ReadLine())+1;

                            if (decimalPlaces < 0)
                            {
                                Console.WriteLine("Количество знаков после запятой не может быть отрицательным!");
                                return;
                            }

                            // Вычисление с заданной точностью
                            double result = Exp(x, decimalPlaces);
                            double actualExp = Math.Exp(x);

                            // Вывод результата
                            Console.WriteLine($"Результат: {result}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Ошибка: введите корректное число!");
                        }
                        catch (OverflowException)
                        {
                            Console.WriteLine("Ошибка: введено слишком большое число!");
                        }
                        break;
                }
            }

            Console.WriteLine("Программа завершена. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        public static long Fact(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал определен только для неотрицательных чисел");

            if (n == 0 || n == 1)
                return 1;

            checked
            {
                return n * Fact(n - 1);
            }
        }

        public static double Func(double x)
        {
            // Проверка допустимых значений x
            if (x <= 54)
                throw new ArgumentException("x должен быть больше 54 для вычисления квадратного корня");

            if (x <= 0)
                throw new ArgumentException("x должен быть положительным для вычисления логарифма");

            if (Math.Sin(x * x) == 0)
                throw new ArgumentException("sin(x²) не может быть равен нулю (деление на ноль)");

            // Вычисление компонентов функции
            double sqrtPart = Math.Sqrt(x - 54);
            double cosSinPart = Math.Cos(x / 2) / Math.Sin(x * x);
            double lnPart = Math.Log(x); // натуральный логарифм

            // Итоговый результат
            return sqrtPart + cosSinPart - lnPart;
        }

        static double Exp(double x, int decimalPlaces)
        {
            // Точность вычислений (10^-n)
            double epsilon = Math.Pow(10, -decimalPlaces);

            double result = 0.0;
            double term = 1.0; // Первый член ряда (n=0)
            int n = 0;

            while (Math.Abs(term) >= epsilon)
            {
                result += term;

                // Вывод информации о текущей итерации
                Console.WriteLine($"{result}");

                // Вычисление следующего члена ряда
                n++;
                term = term * x / n;

                // Защита от бесконечного цикла
                if (n > 1000)
                {
                    Console.WriteLine("Предупреждение: достигнуто максимальное количество итераций!");
                    break;
                }
            }

            return result;
        }
    }
}
