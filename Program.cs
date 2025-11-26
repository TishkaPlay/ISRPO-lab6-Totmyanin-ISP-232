using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace ErrorHandlingCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Консольный калькулятор
            /*Console.WriteLine("Консольный калькулятор");
            Console.WriteLine("Введите первое число: ");
            double n1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите второе число: ");
            double n2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите операцию (+, -, *, /): ");
            string? op = Console.ReadLine();
            double res = 0;
            try
            {
                switch (op) 
                {
                    case "+": res = n1 + n2; break;
                    case "-": res = n1 - n2; break;
                    case "*": res = n1 * n2; break;
                    case "/": if (n2 == 0)
                            throw new DivideByZeroException("Нельзя делить на ноль!");
                            res = n1 / n2; break;
                    default: Console.WriteLine("Неизвестная операция!"); return;

                }
                Console.WriteLine($"Результат - {res}");
            }
            catch (DivideByZeroException ex) 
            {
                Console.WriteLine($"Ошибка - {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Ошибка ввода! Введите корректные числа.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка - {ex.Message}");
            }
            finally 
            { 
                Console.WriteLine("Работа калькулятора завершена.");
            }
            Console.WriteLine("Конец программы!");*/


            //Преобразование значений
            /*int n = 12;
            Console.WriteLine(n.ToString());
            bool boolean = true;
            Console.WriteLine(boolean.ToString());
            DateTime now = DateTime.Now;
            Console.WriteLine(now.ToString());
            object me = new();
            Console.WriteLine(me.ToString());*/

            /*int age = int.Parse("27");
            DateTime birthday = DateTime.Parse("4 July 1980");
            Console.WriteLine($"I was born {age} years ago.");
            Console.WriteLine($"My birthday is {birthday}.");
            Console.WriteLine($"My birthday is {birthday:D}.");*/


            //Метод TryParse
            /*Console.WriteLine("Какой максимальный балл по дисциплинам? ");
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int count))
            {
                Console.WriteLine($"Это {count} баллов.");
            }
            else {
                Console.WriteLine("Некорректный ввод.");
            }*/


            //Перехват с помощью фильтров 
            /*Console.WriteLine("Введите сумму: ");
            string? amount = Console.ReadLine();
            try
            {
                decimal amountValue = decimal.Parse(amount);
            }
            catch (FormatException) when (amount.Contains("$"))
            {
                Console.WriteLine("В суммах нельзя использовать знак доллара!");
            }
            catch 
            {
                Console.WriteLine("Суммы должны содержать только цифры!");
            }*/

            //Выброс исключений переполнения с помощью оператора checked 
            /*try {
                checked
                {
                    int x = int.MaxValue - 1;
                    Console.WriteLine($"Initial value: {x}");
                    x++;
                    Console.WriteLine($"After incrementing: {x}");
                    x++;
                    Console.WriteLine($"After incrementing: {x}");
                    x++;
                    Console.WriteLine($"After incrementing: {x}");
                }
            } catch (OverflowException) {
                Console.WriteLine("The code overflowed but I caught the exception.");
            }*/


            //Отладка в процессе разработки 
            /*static double Add(double a, double b) {
                return a + b;
            }

            double a = 4.5;
            double b = 2.5;
            double ans = Add(a, b);
            Console.WriteLine($"{a} + {b} = {ans}");
            Console.WriteLine("Нажмите ENTER чтобы продолжить.");
            Console.ReadLine();*/

            //Самостоятельные задания 
            //1
            /*Console.WriteLine("Консольный калькулятор");
            while (true)
            {   
                Console.WriteLine("Хочешь выйти? (да/нет): ");
                string? ans = Console.ReadLine();

                if (ans == "да".ToLower())
                {
                    break;
                }

                Console.WriteLine("Введите первое число: ");
                double n1 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Введите второе число: ");
                double n2 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Введите операцию (+, -, *, /, ^): ");
                string? op = Console.ReadLine();

                double res = 0;
                try
                {
                    switch (op)
                    {
                        case "+": res = Add(n1, n2); break;
                        case "-": res = Subtract(n1, n2); break;
                        case "*": res = Multiply(n1, n2); break;
                        case "/": res = Divide(n1, n2); break;
                        case "^": res = Power(n1, n2); break;
                        default: Console.WriteLine("Неизвестная операция!"); return;

                    }
                    Console.WriteLine($"Результат - {res}");
                }

                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Ошибка - {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка ввода! Введите корректные числа.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка - {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Работа калькулятора завершена.");
                }
                Console.WriteLine("Конец программы!");

                static double Add(double n1, double n2) { return n1 + n2; }
                static double Subtract(double n1, double n2) { return n1 - n2; }
                static double Multiply(double n1, double n2) { return n1 * n2; }
                static double Divide(double n1, double n2) {
                    if (n2 == 0)
                        throw new DivideByZeroException("Нельзя делить на ноль!");
                    return n1 / n2; 
                }
                static double Power(double n1, double n2) { return Math.Pow(n1, n2); }

            }*/


            //Задание 3

            /*try
            {
                Console.WriteLine("Введите делимое: ");
                double n1 = Convert.ToDouble(Console.ReadLine());

                double n2 = 0;
                while (true)
                {
                    Console.WriteLine("Введите делитель: ");
                    n2 = Convert.ToDouble(Console.ReadLine());

                    if (n2 == 0)
                    {
                        Console.WriteLine("На ноль делить нельзя. Повторите ввод делителя: ");
                        continue;
                    }
                    break;
                }

            Console.WriteLine($"Результат: {n1 / n2}");

            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка - {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка ввода! Введите корректные числа.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка - {ex.Message}");
            }*/

            //Задание 4

            /*Console.WriteLine("Проверка корректности ввода");

            double n = 0;
            bool isValue = false;

            while (!isValue)
            {
                Console.WriteLine("Введите число: ");
                string? n1 = Console.ReadLine();

                try
                {
                    if (string.IsNullOrWhiteSpace(n1))
                    {
                        Console.WriteLine("Ошибка, пустой ввод.");
                        continue;
                    }

                    n = Convert.ToDouble(n1);
                    isValue = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка ввода! Вы ввели текст, а нужно ввести число!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка - {ex.Message}");
                }
            }*/

            //Задание 5
            //Консольный калькулятор
            /*Console.WriteLine("Консольный калькулятор");
            Console.WriteLine("Введите первое число: ");
            double n1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите второе число: ");
            double n2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите операцию (+, -, *, /): ");
            string? op = Console.ReadLine();
            double res = 0;
            try
            {
                switch (op) 
                {
                    case "+": res = n1 + n2; break;
                    case "-": res = n1 - n2; break;
                    case "*": res = n1 * n2; break;
                    case "/": if (n2 == 0)
                            throw new DivideByZeroException("Нельзя делить на ноль!");
                            res = n1 / n2; break;
                    default: Console.WriteLine("Неизвестная операция!"); return;

                }
                Console.WriteLine($"Результат - {res}");
            }
            catch (DivideByZeroException ex) 
            {
                Console.WriteLine($"Ошибка - {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка ввода! Введите корректные числа.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка - {ex.Message}");
            }
            finally 
            { 
                Console.WriteLine("Работа калькулятора завершена.");
            }
            Console.WriteLine("Конец программы!");
            */
        }
    }
}
