using System;
using Lab10Library;

namespace Lab10App
{
    public class LibraryReader : IInit
    {
        private static readonly Random Rnd = new Random();
        private static readonly string[] Names = { "Иванов И.И.", "Петров П.П.", "Сидорова А.В.", "Смирнов Д.К." };

        public string FullName { get; set; } = "Читатель";
        public int TicketNumber { get; set; }

        public void Init()
        {
            Console.Write("Введите ФИО читателя: ");
            FullName = Console.ReadLine() ?? "Читатель";
            Console.Write("Введите номер читательского билета: ");
            TicketNumber = int.TryParse(Console.ReadLine(), out int t) ? t : 1000;
        }

        public void RandomInit()
        {
            FullName = Names[Rnd.Next(Names.Length)];
            TicketNumber = Rnd.Next(1000, 9999);
        }

        public void Show()
        {
            Console.WriteLine($"[Читатель библиотеки] Билет №{TicketNumber} | ФИО: {FullName}");
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // =========================================================================
            // ЧАСТЬ 1: Иерархия классов, виртуальные и невиртуальные методы
            // =========================================================================
            Console.WriteLine("=== ЧАСТЬ 1: ВИРТУАЛЬНЫЕ И НЕВИРТУАЛЬНЫЕ ФУНКЦИИ ===");
            PrintedEdition[] library =
            {
                new PrintedEdition(),
                new Book(),
                new Magazine(),
                new Textbook(),
                new Book(),
                new Textbook()
            };

            foreach (var item in library)
                item.RandomInit();

            Console.WriteLine("\n--- Просмотр через НЕВИРТУАЛЬНЫЙ метод ShowNonVirtual() ---");
            Console.WriteLine("(Вызывается только версия базового класса PrintedEdition из-за раннего связывания):");
            foreach (var item in library)
                item.ShowNonVirtual();

            Console.WriteLine("\n--- Просмотр через ВИРТУАЛЬНЫЙ метод Show() ---");
            Console.WriteLine("(Вызывается реальная переопределенная версия каждого объекта):");
            foreach (var item in library)
                item.Show();

            // =========================================================================
            // ЧАСТЬ 2: Динамическая идентификация типов (is, as, typeof) и 3 запроса
            // =========================================================================
            Console.WriteLine("\n=== ЧАСТЬ 2: ЗАПРОСЫ ПО МАССИВУ (RTTI: is, as, typeof) ===");
            Console.Write("Введите минимальный год издания для поиска книг (например, 2000): ");
            int minYear = int.TryParse(Console.ReadLine(), out int y) ? y : 2000;

            ExecuteQueries(library, minYear);

            // =========================================================================
            // ЧАСТЬ 3: Интерфейсы, сортировка, бинарный поиск, клонирование
            // =========================================================================
            Console.WriteLine("\n=== ЧАСТЬ 3: СОРТИРОВКА И БИНАРНЫЙ ПОИСК ===");
            
            // 1. Сортировка по умолчанию (IComparable -> по названию)
            Array.Sort(library);
            Console.WriteLine("\n--- Отсортировано по названию (IComparable) ---");
            foreach (var item in library) item.Show();

            // Бинарный поиск по названию
            PrintedEdition target = (PrintedEdition)library[0].Clone();
            int foundIndex = Array.BinarySearch(library, target);
            Console.WriteLine($"\nБинарный поиск элемента «{target.Title}»: найден на позиции {foundIndex}");

            // 2. Сортировка через IComparer (по году издания)
            Array.Sort(library, new SortByYearComparer());
            Console.WriteLine("\n--- Отсортировано по году издания (IComparer) ---");
            foreach (var item in library) item.Show();

            // 3. Массив интерфейсного типа IInit (объекты иерархии + сторонний класс)
            Console.WriteLine("\n=== МАССИВ ИНТЕРФЕЙСА IInit ===");
            IInit[] initItems =
            {
                new Book(),
                new Magazine(),
                new LibraryReader()
            };

            foreach (var obj in initItems)
            {
                obj.RandomInit();
                if (obj is PrintedEdition pe) pe.Show();
                else if (obj is LibraryReader lr) lr.Show();
            }

            // 4. Разница между глубоким клонированием (Clone) и поверхностным (ShallowCopy)
            Console.WriteLine("\n=== КЛОНИРОВАНИЕ (Clone vs ShallowCopy) ===");
            Book originalBook = new Book("Преступление и наказание", 1866, 672, 101, "Достоевский Ф.М.");
            Book shallowCopy = (Book)originalBook.ShallowCopy();
            Book deepClone = (Book)originalBook.Clone();

            Console.WriteLine("До изменения ID у оригинала:");
            originalBook.Show();

            originalBook.Id.Number = 999;

            Console.WriteLine("\nПосле изменения ID оригинала на 999:");
            Console.Write("Оригинал:         "); originalBook.Show();
            Console.Write("ShallowCopy:      "); shallowCopy.Show();
            Console.Write("Clone (глубокий): "); deepClone.Show();
        }

        public static void ExecuteQueries(PrintedEdition[] array, int minYear)
        {
            Console.WriteLine($"\n1. Наименования всех книг, вышедших не ранее {minYear} года (оператор is):");
            bool anyBook = false;
            foreach (var item in array)
            {
                if (item is Book b && b.Year >= minYear)
                {
                    Console.WriteLine($" - «{b.Title}» ({b.Year} г., автор: {b.Author})");
                    anyBook = true;
                }
            }
            if (!anyBook) Console.WriteLine("   Таких книг не найдено.");

            int textbookCount = 0;
            foreach (var item in array)
            {
                if (item.GetType() == typeof(Textbook))
                    textbookCount++;
            }
            Console.WriteLine($"\n2. Суммарное количество учебников в библиотеке (typeof): {textbookCount} шт.");

            Console.WriteLine("\n3. Наименования всех журналов в библиотеке (оператор as):");
            bool anyMag = false;
            foreach (var item in array)
            {
                Magazine? mag = item as Magazine;
                if (mag != null)
                {
                    Console.WriteLine($" - «{mag.Title}» (Выпуск №{mag.IssueNumber})");
                    anyMag = true;
                }
            }
            if (!anyMag) Console.WriteLine("   Журналов не найдено.");
        }
    }
}
