//*******************************************************************************************
//* Практическая работа №11                                                                 *
//* Выполнил: Абдуллаев Э.С., группа 2-ИСПд                                                 *
//* Задание: Определить, является ли строка палиндромом                                     *
//*******************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pr_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.Title = "Практическая работа №11";
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Здравствуйте!");
                    Console.Write("Введите строку: ");
                    string a = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(a))
                    {
                        throw new Exception("Ошибка: строка не может быть пустой!");
                    }
                    string b = "";
                    foreach (char s in a)
                    {
                        if (!char.IsWhiteSpace(s))
                        {
                            b += char.ToLower(s);
                        }
                    }
                    bool Palindrome = true;
                    int left = 0;
                    int right = b.Length - 1;

                    while (left < right)
                    {
                        if (b[left] != b[right])
                        {
                            Palindrome = false;
                            break;
                        }
                        left++;
                        right--;
                    }
                    Console.WriteLine($"Результат проверки:");
                    Console.WriteLine($"Исходная строка: {a}");
                    Console.WriteLine($"Без пробелов: {b}");
                    if (Palindrome)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Это палиндром");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Это не палиндром");
                    }
                    Console.ResetColor();
                }
                catch (FormatException fEx)
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка:{fEx.Message}");
                    continue;
                }
                catch (OverflowException oEx)
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка: {oEx.Message}");
                    continue;
                }
                catch (Exception ex)
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                    continue;
                }
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 - Проверить другую строку");
                Console.WriteLine("0 - Выйти из программы");
                string c = Console.ReadLine();
                switch (c)
                {
                    case "1":
                        Console.WriteLine("Новый расчет:");
                        Console.WriteLine("Нажмите Enter для продолжения...");
                        break;
                    case "0":
                        Console.WriteLine("Программа завершена.");
                        Console.ReadKey();
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        Console.ReadKey();
                        break;
                }
                Console.ReadKey();
            }
        }
    }
}

