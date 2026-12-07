using System;

internal class Program
{
    private static void Main(string[] args)
    {
        PhoneBook phoneBook = new PhoneBook();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Добавить контакт");
            Console.WriteLine("2. Удалить контакт");
            Console.WriteLine("3. Найти контакт");
            Console.WriteLine("4. Показать все контакты (List)");
            Console.WriteLine("5. Показать имена (Dictionary.Keys)");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите имя: ");
                    string name = Console.ReadLine();
                    Console.Write("Введите телефон: ");
                    string phone = Console.ReadLine();
                    phoneBook.AddContact(name, phone);
                    break;

                case "2":
                    Console.Write("Введите имя для удаления: ");
                    phoneBook.RemoveContact(Console.ReadLine());
                    break;

                case "3":
                    Console.Write("Введите имя для поиска: ");
                    phoneBook.FindContact(Console.ReadLine());
                    break;

                case "4":
                    phoneBook.ShowAllContacts();
                    break;

                case "5":
                    phoneBook.ShowAllNamesFromDictionary();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }
}