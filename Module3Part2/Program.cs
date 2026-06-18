using System;
using System.Collections.Generic;

namespace Module3Part2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Модуль 3. Частина 2 – Класи: Веб-сайт, Журнал, Магазин");
                Console.WriteLine("Оберіть завдання (1-3) або 0 для виходу:");
                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": Task1(); break;
                    case "2": Task2(); break;
                    case "3": Task3(); break;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
            }
        }

        // ------------------------------------------------------------
        // Завдання 1 – Веб-сайт
        // ------------------------------------------------------------
        static void Task1()
        {
            Website site = new Website();
            site.Input();
            Console.WriteLine("\nІнформація про веб-сайт (ToString):");
            Console.WriteLine(site);
        }

        // ------------------------------------------------------------
        // Завдання 2 – Журнал
        // ------------------------------------------------------------
        static void Task2()
        {
            Magazine magazine = new Magazine();
            magazine.Input();
            Console.WriteLine("\nІнформація про журнал (ToString):");
            Console.WriteLine(magazine);
        }

        // ------------------------------------------------------------
        // Завдання 3 – Магазин
        // ------------------------------------------------------------
        static void Task3()
        {
            Shop shop = new Shop();
            shop.Input();
            Console.WriteLine("\nІнформація про магазин (ToString):");
            Console.WriteLine(shop);
        }
    }

    // ----------------------------------------------------------------
    // Завдання 1 – Клас Website
    // ----------------------------------------------------------------
    class Website
    {
        // Властивості (автоматичні) – доступ через get/set
        public string Name { get; set; }
        public string Path { get; set; }          // шлях до сайту (наприклад, /home)
        public string Description { get; set; }
        public string Url { get; set; }           // адреса сайту (наприклад, https://example.com)

        // Конструктор за замовчуванням
        public Website()
        {
            Name = "Невідомо";
            Path = "/";
            Description = "Немає опису";
            Url = "https://example.com";
        }

        // Метод введення даних
        public void Input()
        {
            Console.Write("Введіть назву сайту: ");
            Name = Console.ReadLine();

            Console.Write("Введіть шлях до сайту (наприклад, /home): ");
            Path = Console.ReadLine();

            Console.Write("Введіть опис сайту: ");
            Description = Console.ReadLine();

            Console.Write("Введіть адресу сайту (URL): ");
            Url = Console.ReadLine();
        }

        // Перевизначений метод ToString()
        public override string ToString()
        {
            return $"Назва: {Name}\nШлях: {Path}\nОпис: {Description}\nURL: {Url}";
        }
    }

    // ----------------------------------------------------------------
    // Завдання 2 – Клас Magazine
    // ----------------------------------------------------------------
    class Magazine
    {
        public string Title { get; set; }
        public int YearFounded { get; set; }
        public string Description { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public Magazine()
        {
            Title = "Невідомо";
            YearFounded = 2000;
            Description = "Немає опису";
            Phone = "Невідомо";
            Email = "Невідомо";
        }

        public void Input()
        {
            Console.Write("Введіть назву журналу: ");
            Title = Console.ReadLine();

            Console.Write("Введіть рік заснування: ");
            while (!int.TryParse(Console.ReadLine(), out YearFounded) || YearFounded < 1000)
                Console.Write("Невірний рік, спробуйте ще: ");

            Console.Write("Введіть опис журналу: ");
            Description = Console.ReadLine();

            Console.Write("Введіть контактний телефон: ");
            Phone = Console.ReadLine();

            Console.Write("Введіть контактний e-mail: ");
            Email = Console.ReadLine();
        }

        public override string ToString()
        {
            return $"Назва: {Title}\nРік заснування: {YearFounded}\nОпис: {Description}\nТелефон: {Phone}\nEmail: {Email}";
        }
    }

    // ----------------------------------------------------------------
    // Завдання 3 – Клас Shop
    // ----------------------------------------------------------------
    class Shop
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Profile { get; set; }          // опис профілю магазину
        public string Phone { get; set; }
        public string Email { get; set; }

        public Shop()
        {
            Name = "Невідомо";
            Address = "Невідомо";
            Profile = "Немає опису";
            Phone = "Невідомо";
            Email = "Невідомо";
        }

        public void Input()
        {
            Console.Write("Введіть назву магазину: ");
            Name = Console.ReadLine();

            Console.Write("Введіть адресу магазину: ");
            Address = Console.ReadLine();

            Console.Write("Введіть опис профілю магазину: ");
            Profile = Console.ReadLine();

            Console.Write("Введіть контактний телефон: ");
            Phone = Console.ReadLine();

            Console.Write("Введіть контактний e-mail: ");
            Email = Console.ReadLine();
        }

        public override string ToString()
        {
            return $"Назва: {Name}\nАдреса: {Address}\nПрофіль: {Profile}\nТелефон: {Phone}\nEmail: {Email}";
        }
    }
}
