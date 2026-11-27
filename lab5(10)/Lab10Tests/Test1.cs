using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Lab10Library;
using Lab10App;

namespace Lab10Tests
{
    [TestClass]
    public class Lab10UnitTests
    {
        [TestMethod]
        public void PrintedEdition_InvalidYear_ThrowsArgumentException()
        {
            try
            {
                PrintedEdition pe = new PrintedEdition("Тест", 1200, 100, 1);
                Assert.Fail("Ожидалось исключение ArgumentException при некорректном годе.");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void Textbook_InvalidGrade_ThrowsArgumentException()
        {
            try
            {
                Textbook tb = new Textbook("Алгебра", 2020, 200, 2, "Иванов", "Математика", 15);
                Assert.Fail("Ожидалось исключение ArgumentException при классе > 11.");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void Equals_IdenticalBooks_ReturnsTrue()
        {
            Book b1 = new Book("Война и мир", 1869, 1200, 10, "Толстой Л.Н.");
            Book b2 = new Book(b1);
            Assert.IsTrue(b1.Equals(b2));
        }

        [TestMethod]
        public void Cloning_ShallowVsDeep_BehavesDifferentlyOnReferenceField()
        {
            Book original = new Book("Мастер и Маргарита", 1967, 480, 50, "Булгаков М.А.");
            Book shallow = (Book)original.ShallowCopy();
            Book deep = (Book)original.Clone();

            original.Id.Number = 777;

            Assert.AreEqual(777, shallow.Id.Number);
            Assert.AreEqual(50, deep.Id.Number);
        }

        [TestMethod]
        public void Sorting_IComparableAndIComparer_SortsCorrectly()
        {
            PrintedEdition[] arr =
            {
                new Book("Ярмарка тщеславия", 1848, 500, 1, "Теккерей"),
                new Magazine("Алгоритмы", 2024, 60, 2, 5)
            };

            Array.Sort(arr);
            Assert.AreEqual("Алгоритмы", arr[0].Title);

            Array.Sort(arr, new SortByYearComparer());
            Assert.AreEqual(1848, arr[0].Year);
        }

        [TestMethod]
        public void BinarySearch_ExistingElement_ReturnsValidIndex()
        {
            PrintedEdition[] arr =
            {
                new Book("Азбука", 2000, 50, 1, "Автор 1"),
                new Book("Букварь", 2005, 60, 2, "Автор 2"),
                new Magazine("Вестник", 2010, 40, 3, 1)
            };
            Array.Sort(arr);

            int index = Array.BinarySearch(arr, arr[1]);
            Assert.AreEqual(1, index);
        }

        [TestMethod]
        public void RTTI_TypeChecks_DistinguishBookAndTextbook()
        {
            PrintedEdition tb = new Textbook("Физика", 2022, 300, 5, "Перышкин", "Физика", 8);

            Assert.IsTrue(tb is Book);
            Assert.IsFalse(tb.GetType() == typeof(Book));
            Assert.IsTrue(tb.GetType() == typeof(Textbook));
        }
    }
}
