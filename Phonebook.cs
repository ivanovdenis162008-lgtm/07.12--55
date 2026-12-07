using System;
using System.Collections.Generic;

public class PhoneBook
{
    // List — хранит все контакты в порядке добавления
    private List<Contact> _contacts = new List<Contact>();

    // Dictionary — ключ: имя, значение: контакт. Нужен для быстрого поиска.
    private Dictionary<string, Contact> _contactsByName =
        new Dictionary<string, Contact>();

    // Добавление контакта
    public void AddContact(string name, string phone)
    {
        // Проверяем, нет ли уже такого имени в словаре
        if (_contactsByName.ContainsKey(name))
        {
            Console.WriteLine($"Контакт с именем '{name}' уже существует.");
            return;
        }

        Contact contact = new Contact(name, phone);

        // Добавляем в List
        _contacts.Add(contact);

        // Добавляем в Dictionary
        _contactsByName.Add(name, contact);

        Console.WriteLine($"Контакт '{name}' добавлен.");
    }

    // Удаление контакта по имени
    public void RemoveContact(string name)
    {
        // Пытаемся получить контакт из словаря
        if (_contactsByName.TryGetValue(name, out Contact contact))
        {
            // Удаляем из List
            _contacts.Remove(contact);

            // Удаляем из Dictionary по ключу
            _contactsByName.Remove(name);

            Console.WriteLine($"Контакт '{name}' удалён.");
        }
        else
        {
            Console.WriteLine($"Контакт с именем '{name}' не найден.");
        }
    }

    // Поиск контакта по имени (используем Dictionary — это быстро)
    public void FindContact(string name)
    {
        // TryGetValue безопаснее, чем обращение по индексатору
        if (_contactsByName.TryGetValue(name, out Contact contact))
        {
            Console.WriteLine($"Найден: {contact}");
        }
        else
        {
            Console.WriteLine($"Контакт с именем '{name}' не найден.");
        }
    }

    // Вывод всех контактов (перебираем List)
    public void ShowAllContacts()
    {
        if (_contacts.Count == 0)
        {
            Console.WriteLine("Справочник пуст.");
            return;
        }

        Console.WriteLine("--- Все контакты ---");
        foreach (Contact contact in _contacts)
        {
            Console.WriteLine(contact);
        }
        Console.WriteLine($"Всего: {_contacts.Count}");
    }

    // Дополнительно: вывод всех имён из словаря (демонстрация Keys)
    public void ShowAllNamesFromDictionary()
    {
        Console.WriteLine("--- Имена из Dictionary ---");
        foreach (string key in _contactsByName.Keys)
        {
            Console.WriteLine(key);
        }
    }

    public void ShowCounts()
    {
        Console.WriteLine($"Контактов в List: {_contacts.Count}");
        Console.WriteLine($"Контактов в Dictionary: {_contactsByName.Count}");
    }

    public void FindByNamePart(string part)
    {
        if (string.IsNullOrWhiteSpace(part))
        {
            Console.WriteLine("Пустая подстрока для поиска.");
            return;
        }

        string lowerPart = part.ToLower();
        bool found = false;

        foreach (Contact contact in _contacts)
        {
            if (contact.Name.ToLower().Contains(lowerPart))
            {
                Console.WriteLine(contact);
                found = true;
            }
        }

        if (!found)
            Console.WriteLine($"Контакты, содержащие '{part}', не найдены.");
    }

    public void UpdatePhone(string name, string newPhone)
    {
        if (_contactsByName.TryGetValue(name, out Contact contact))
        {
            contact.Phone = newPhone;
            Console.WriteLine($"Телефон контакта '{name}' обновлён на {newPhone}.");
        }
        else
        {
            Console.WriteLine($"Контакт с именем '{name}' не найден.");
        }
    }

}
