using System;

namespace Lab10Library
{
    public class PrintedEdition : IInit, IComparable, ICloneable
    {
        protected static readonly Random Rnd = new Random();
        private static readonly string[] SampleTitles = { "Наука и жизнь", "Война и мир", "Алгебра", "Техника молодежи", "Мастер и Маргарита", "Физика", "Вокруг света" };

        private string _title = "Без названия";
        private int _year;
        private int _pages;
        public IdNumber Id { get; set; }

        public string Title
        {
            get => _title;
            set => _title = string.IsNullOrWhiteSpace(value) ? "Без названия" : value;
        }

        public int Year
        {
            get => _year;
            set
            {
                if (value < 1500 || value > 2026)
                    throw new ArgumentException("Год издания должен быть от 1500 до 2026.");
                _year = value;
            }
        }

        public int Pages
        {
            get => _pages;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество страниц должно быть больше 0.");
                _pages = value;
            }
        }

        public PrintedEdition()
        {
            Title = "Неизвестное издание";
            Year = 2000;
            Pages = 100;
            Id = new IdNumber(1);
        }

        public PrintedEdition(string title, int year, int pages, int id)
        {
            Title = title;
            Year = year;
            Pages = pages;
            Id = new IdNumber(id);
        }

        public PrintedEdition(PrintedEdition other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Title = other.Title;
            Year = other.Year;
            Pages = other.Pages;
            Id = new IdNumber(other.Id.Number);
        }

        public void ShowNonVirtual()
        {
            Console.WriteLine($"[Невиртуальный Печатное издание] {Id} | «{Title}», {Year} г., {Pages} стр.");
        }

        public virtual void Show()
        {
            Console.WriteLine($"[Печатное издание] {Id} | «{Title}», {Year} г., {Pages} стр.");
        }

        public virtual void Init()
        {
            Console.Write("Введите название издания: ");
            Title = Console.ReadLine() ?? "Без названия";

            Console.Write("Введите год издания (1500-2026): ");
            Year = int.TryParse(Console.ReadLine(), out int y) ? y : 2000;

            Console.Write("Введите количество страниц: ");
            Pages = int.TryParse(Console.ReadLine(), out int p) ? p : 100;

            Console.Write("Введите номер ID: ");
            int id = int.TryParse(Console.ReadLine(), out int i) ? i : 1;
            Id = new IdNumber(id);
        }

        public virtual void RandomInit()
        {
            Title = SampleTitles[Rnd.Next(SampleTitles.Length)];
            Year = Rnd.Next(1980, 2027);
            Pages = Rnd.Next(20, 800);
            Id = new IdNumber(Rnd.Next(100, 999));
        }

        public override bool Equals(object? obj)
        {
            if (obj is PrintedEdition other)
            {
                return Title == other.Title && Year == other.Year && Pages == other.Pages;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Title, Year, Pages);

        public int CompareTo(object? obj)
        {
            if (obj == null) return 1;
            if (obj is PrintedEdition other)
                return string.Compare(this.Title, other.Title, StringComparison.Ordinal);
            throw new ArgumentException("Объект не является PrintedEdition");
        }

        public PrintedEdition ShallowCopy()
        {
            return (PrintedEdition)this.MemberwiseClone();
        }

        public virtual object Clone()
        {
            return new PrintedEdition(this.Title, this.Year, this.Pages, this.Id.Number);
        }
    }
}
