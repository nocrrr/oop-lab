using System;
using System.Collections;

namespace Lab10Library
{
    public interface IInit
    {
        void Init();
        void RandomInit();
    }

    public class IdNumber
    {
        private int _number;
        public int Number
        {
            get => _number;
            set
            {
                if (value < 0) throw new ArgumentException("Номер не может быть отрицательным.");
                _number = value;
            }
        }

        public IdNumber(int number) => Number = number;
        public override string ToString() => $"ID-{Number}";
        public override bool Equals(object? obj) => obj is IdNumber other && Number == other.Number;
        public override int GetHashCode() => Number.GetHashCode();
    }

    public class SortByYearComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (x is PrintedEdition p1 && y is PrintedEdition p2)
            {
                return p1.Year.CompareTo(p2.Year);
            }
            throw new ArgumentException("Объекты не являются печатными изданиями.");
        }
    }
}
