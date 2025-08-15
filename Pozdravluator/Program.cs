using Pozdravluator.Models;
using Pozdravluator.Services;

namespace Pozdravluator
{
    class Program
    {
        static void Main()
        {
            var manager = new BirthdayManager();
            manager.LoadFromFile("birthdays.json");

            while (true)
            {
                Console.WriteLine("\n Поздравлятор ");
                Console.WriteLine("1. Показать все дни рождения");
                Console.WriteLine("2. Показать сегодняшние и ближайшие дни рождения");
                Console.WriteLine("3. Добавить запись");
                Console.WriteLine("4. Удалить запись");
                Console.WriteLine("5. Редактировать запись");
                Console.WriteLine("6. Сохранить и выйти");

                var choice = ReadMenuChoice();
                switch (choice)
                {
                    case 1:
                        ShowAllBirthdays(manager);
                        break;
                    case 2:
                        ShowUpcomingBirthdays(manager);
                        break;
                    case 3:
                        AddBirthday(manager);
                        break;
                    case 4:
                        RemoveBirthday(manager);
                        break;
                    case 5:
                        EditBirthday(manager);
                        break;
                    case 6:
                        manager.SaveToFile("birthdays.json");
                        return;
                }
            }
        }

        // Методы для валидации ввода 

        // Метод для валидации выбора действий
        static int ReadMenuChoice()
        {
            while (true)
            {
                Console.Write("Выберите действие: ");
                if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= 6)
                {
                    return choice;
                }
                Console.WriteLine("Некорректный выбор. Введите число от 1 до 6.");
            }
        }
        // Метод для валидации ввода фамилии и имени
        static string ReadName(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name) && name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                {
                    return name;
                }
                Console.WriteLine("Некорректное имя. Используйте только буквы и пробелы.");
            }
        }
        // Метод для валидации Даты
        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
                Console.WriteLine("Некорректный формат даты. Используйте формат dd.MM.yyyy.");
            }
        }
        // Конец методов валидации

        // Методы для работы с днями рождения
        static void ShowAllBirthdays(BirthdayManager manager)
        {
            var birthdays = manager.GetAllBirthdays();
            Console.WriteLine("\n Все дни рождения ");
            foreach (var person in birthdays)
            {
                Console.WriteLine(person);
            }
        }

        static void ShowUpcomingBirthdays(BirthdayManager manager)
        {
            var birthdays = manager.GetUpcomingBirthdays();
            Console.WriteLine("\n Сегодняшние и ближайшие дни рождения ");
            foreach (var person in birthdays)
            {
                Console.WriteLine(person);
            }
        }

        static void AddBirthday(BirthdayManager manager)
        {
            var nameandlastname = ReadName("Введите имя и фамилию: ");
            var date = ReadDate("Введите дату рождения (dd.MM.yyyy): ");
            manager.AddPerson(new Person(nameandlastname, date));
            Console.WriteLine("Запись добавлена!");
        }

        static void RemoveBirthday(BirthdayManager manager)
        {
            var name = ReadName("Введите имя для удаления: ");
            manager.RemovePerson(name);
            Console.WriteLine("Запись удалена!");
        }

        static void EditBirthday(BirthdayManager manager)
        {
            var oldName = ReadName("Введите имя для редактирования: ");
            var newName = ReadName("Введите новое имя и фамилию: ");
            var newDate = ReadDate("Введите новую дату рождения (dd.MM.yyyy): ");
            manager.EditPerson(oldName, new Person(newName, newDate));
            Console.WriteLine("Запись отредактирована!");
        }
    }
}
