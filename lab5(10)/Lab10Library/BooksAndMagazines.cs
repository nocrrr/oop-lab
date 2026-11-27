using System;

namespace Lab10Library
{
    public class Book : PrintedEdition
    {
        private static readonly string[] Authors = { "Толстой Л.Н.", "Пушкин А.С.", "Булгаков М.А.", "Достоевский Ф.М.", "Чехов А.П." };
        private string _author = "Неизвестен";

        public string Author
        {
            get => _author;
            set => _author = string.IsNullOrWhiteSpace(value) ? "Неизвестен" : value;
        }

        public Book() : base() => Author = "Автор не указан";

        public Book(string title, int year, int pages, int id, string author)
            : base(title, year, pages, id)
        {
            Author = author;
        }

        public Book(Book other) : base(other) => Author = other.Author;

        public new void ShowNonVirtual()
        {
            Console.WriteLine($"[Невиртуальная Книга] {Id} | Автор: {Author}, «{Title}», {Year} г., {Pages} стр.");
        }

        public override void Show()
        {
            Console.WriteLine($"[Книга] {Id} | Автор: {Author}, «{Title}», {Year} г., {Pages} стр.");
        }

        public override void Init()
        {
            base.Init();
            Console.Write("Введите автора книги: ");
            Author = Console.ReadLine() ?? "Неизвестен";
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Author = Authors[Rnd.Next(Authors.Length)];
        }

        public override bool Equals(object? obj)
        {
            return base.Equals(obj) && obj is Book other && Author == other.Author;
        }

        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), Author);

        public override object Clone()
        {
            return new Book(Title, Year, Pages, Id.Number, Author);
        }
    }

    public class Textbook : Book
    {
        private static readonly string[] Subjects = { "Математика", "Физика", "Информатика", "История", "Химия" };
        private string _subject = "Общий";
        private int _grade;

        public string Subject
        {
            get => _subject;
            set => _subject = string.IsNullOrWhiteSpace(value) ? "Общий" : value;
        }

        public int Grade
        {
            get => _grade;
            set
            {
                if (value < 1 || value > 11)
                    throw new ArgumentException("Класс должен быть от 1 до 11.");
                _grade = value;
            }
        }

        public Textbook() : base()
        {
            Subject = "Математика";
            Grade = 1;
        }

        public Textbook(string title, int year, int pages, int id, string author, string subject, int grade)
            : base(title, year, pages, id, author)
        {
            Subject = subject;
            Grade = grade;
        }

        public Textbook(Textbook other) : base(other)
        {
            Subject = other.Subject;
            Grade = other.Grade;
        }

        public override void Show()
        {
            Console.WriteLine($"[Учебник] {Id} | Предмет: {Subject} ({Grade} кл.), Автор: {Author}, «{Title}», {Year} г.");
        }

        public override void Init()
        {
            base.Init();
            Console.Write("Введите учебный предмет: ");
            Subject = Console.ReadLine() ?? "Общий";
            Console.Write("Введите класс (1-11): ");
            Grade = int.TryParse(Console.ReadLine(), out int g) ? g : 1;
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Subject = Subjects[Rnd.Next(Subjects.Length)];
            Title = $"Учебник: {Subject}";
            Grade = Rnd.Next(1, 12);
        }

        public override bool Equals(object? obj)
        {
            return base.Equals(obj) && obj is Textbook other && Subject == other.Subject && Grade == other.Grade;
        }

        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), Subject, Grade);

        public override object Clone()
        {
            return new Textbook(Title, Year, Pages, Id.Number, Author, Subject, Grade);
        }
    }

    public class Magazine : PrintedEdition
    {
        private int _issueNumber;

        public int IssueNumber
        {
            get => _issueNumber;
            set
            {
                if (value <= 0) throw new ArgumentException("Номер выпуска должен быть больше 0.");
                _issueNumber = value;
            }
        }

        public Magazine() : base() => IssueNumber = 1;

        public Magazine(string title, int year, int pages, int id, int issueNumber)
            : base(title, year, pages, id)
        {
            IssueNumber = issueNumber;
        }

        public Magazine(Magazine other) : base(other) => IssueNumber = other.IssueNumber;

        public override void Show()
        {
            Console.WriteLine($"[Журнал] {Id} | «{Title}» №{IssueNumber}, {Year} г., {Pages} стр.");
        }

        public override void Init()
        {
            base.Init();
            Console.Write("Введите номер выпуска журнала: ");
            IssueNumber = int.TryParse(Console.ReadLine(), out int num) ? num : 1;
        }

        public override void RandomInit()
        {
            base.RandomInit();
            IssueNumber = Rnd.Next(1, 25);
        }

        public override bool Equals(object? obj)
        {
            return base.Equals(obj) && obj is Magazine other && IssueNumber == other.IssueNumber;
        }

        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), IssueNumber);

        public override object Clone()
        {
            return new Magazine(Title, Year, Pages, Id.Number, IssueNumber);
        }
    }
}
