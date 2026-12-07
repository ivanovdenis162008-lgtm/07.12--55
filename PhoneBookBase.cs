public class PhoneBookBase
{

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

    public void AddContact(string name, string phone)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Имя не может быть пустым.");
            return;
        }
        if (string.IsNullOrWhiteSpace(phone))
        {
            Console.WriteLine("Телефон не может быть пустым.");
            return;
        }

        name = name.Trim();
        phone = phone.Trim();

        if (_contactsByName.ContainsKey(name))
        {
            Console.WriteLine($"Контакт с именем '{name}' уже существует.");
            return;
        }

        Contact contact = new Contact(name, phone);
        _contacts.Add(contact);
        _contactsByName.Add(name, contact);
        Console.WriteLine($"Контакт '{name}' добавлен.");
    }
}