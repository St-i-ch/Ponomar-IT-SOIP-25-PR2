using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        //List<int> numbers = new List<int>();
        //for (int i = 0; i < 10; i++)
        //{
        //    Console.Write($"Введите число {i + 1}: ");
        //    numbers.Add(int.Parse(Console.ReadLine()));
        //}
        //Console.Write("Исходный список: ");
        //foreach (int n in numbers)
        //    Console.Write(n + " ");
        //Console.WriteLine();
        //int max = numbers[0], min = numbers[0];
        //foreach (int n in numbers)
        //{
        //    if (n > max) max = n;
        //    if (n < min) min = n;
        //}
        //Console.WriteLine($"Максимум: {max}");
        //Console.WriteLine($"Минимум: {min}");

        //int sum = 0;
        //foreach (int n in numbers)
        //    sum += n;
        //double avg = (double)sum / numbers.Count;
        //Console.WriteLine($"Среднее значение: {avg}");

        //numbers.RemoveAll(x => x % 2 == 0);

        //numbers.Sort();


        //Console.Write("Итоговый список: ");
        //foreach (int n in numbers)
        //    Console.Write(n + " ");
        //Console.WriteLine();










        //    Dictionary<string, string> phoneBook = new Dictionary<string, string>();
        //    while (true)
        //    {
        //        Console.WriteLine("\n=== Телефонная книга ===");
        //        Console.WriteLine("1. Добавить контакт");
        //        Console.WriteLine("2. Удалить контакт");
        //        Console.WriteLine("3. Найти контакт по имени");
        //        Console.WriteLine("4. Изменить номер телефона");
        //        Console.WriteLine("5. Вывести все контакты");
        //        Console.WriteLine("0. Выйти");
        //        Console.Write("Выберите действие: ");

        //        string input = Console.ReadLine();

        //        switch (input)
        //        {
        //            case "1":
        //                AddContact(phoneBook);
        //                break;
        //            case "2":
        //                RemoveContact(phoneBook);
        //                break;
        //            case "3":
        //                FindContact(phoneBook);
        //                break;
        //            case "4":
        //                UpdateContact(phoneBook);
        //                break;
        //            case "5":
        //                ShowAllContacts(phoneBook);
        //                break;
        //            case "0":
        //                Console.WriteLine("Выход из программы...");
        //                return;
        //            default:
        //                Console.WriteLine("Неверный ввод. Попробуйте снова.");
        //                break;
        //        }
        //    }
        //}

        //static void AddContact(Dictionary<string, string> book)
        //{
        //    Console.Write("введите имя: ");
        //    string name = Console.ReadLine();

        //    if (book.ContainsKey(name))
        //    {
        //        Console.WriteLine($"Контакт '{name}' уже есть");
        //        return;
        //    }

        //    Console.Write("Введите номер: ");
        //    string phone = Console.ReadLine();

        //    book.Add(name, phone);
        //    Console.WriteLine($"Контакт '{name}' добавлен");
        //}
        //static void RemoveContact(Dictionary<string, string> book)
        //{
        //    Console.Write("Введите имя для удаления: ");
        //    string name = Console.ReadLine();
        //    if (book.Remove(name))
        //    {
        //        Console.WriteLine($"Контакт '{name}' удален");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"Контакт '{name}' не найде");
        //    }
        //}
        //static void FindContact(Dictionary<string, string> book)
        //{
        //    Console.Write("Введите имя для поиска: ");
        //    string name = Console.ReadLine();
        //    if (book.TryGetValue(name, out string phone))
        //    {
        //        Console.WriteLine($"Имя: {name}, Телеыон: {phone}");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"Контакт '{name}' не найден");
        //    }
        //}

        //static void UpdateContact(Dictionary<string, string> book)
        //{
        //    Console.Write("Введите имя для изменения номера: ");
        //    string name = Console.ReadLine();

        //    if (!book.ContainsKey(name))
        //    {
        //        Console.WriteLine($"Контакт '{name}' не найден");
        //        return;
        //    }

        //    Console.Write("Введите новый номер телефона: ");
        //    string newPhone = Console.ReadLine();

        //    book[name] = newPhone; 
        //    Console.WriteLine($"Номер для '{name}' обновлён");
        //}

        //static void ShowAllContacts(Dictionary<string, string> book)
        //{
        //    if (book.Count == 0)
        //    {
        //        Console.WriteLine("Телефонная книга пуста.");
        //        return;
        //    }

        //    Console.WriteLine("\nВсе контакты:");
        //    foreach (var kvp in book)
        //    {
        //        Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        //    }












        Queue<string> waitingQueue = new Queue<string>;
        Stack<string> serviceHistory = new Stack<string>;

    }
}