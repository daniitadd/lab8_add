using System;
using System.Collections;
using System.Windows.Forms;

namespace lab8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Клас книги
        public class MyBook : IComparable
        {
            public int BookNumber { get; set; }
            public string Author { get; set; }
            public string Title { get; set; }
            public string Publisher { get; set; }
            public short Year { get; set; }

            public MyBook(int bookNumber, string author, string title, string publisher, short year)
            {
                BookNumber = bookNumber;
                Author = author;
                Title = title;
                Publisher = publisher;
                Year = year;
            }

            public override string ToString()
            {
                return $"Книга №{BookNumber} Автор: {Author} Назва: {Title} Видавництво: {Publisher} Рік: {Year}";
            }

            public int CompareTo(object obj)
            {
                if (obj is MyBook otherBook)
                    return BookNumber.CompareTo(otherBook.BookNumber);
                else
                    throw new ArgumentException("Параметр повинен бути типу MyBook");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ss = "Виведення несортованого масиву:\n\n";

            // Створюємо масив книжок
            MyBook[] books = new MyBook[5];
            books[0] = new MyBook(7, "Еріх Марія Ремарк", "Три товариші", "Ранок", 1981);
            books[1] = new MyBook(9, "Всеволод Нестайко", "У країні сонячних зайчиків", "Ранок", 1961);
            books[2] = new MyBook(2, "С.И.Баскаков", "Радиотехнические цепи и сигналы", "М.: Высшая школа", 2000);
            books[3] = new MyBook(5, "Джеймс Кервуд", "Грізлі Казан", "Київ, Молодь", 1962);

            // Вивід несортованого масиву
            foreach (var book in books)
                ss += book + "\n";

            // Сортування масиву за номером книги
            Array.Sort(books);

            ss += "\nВиведення посортованого масиву:\n\n";
            foreach (var book in books)
                ss += book + "\n";

            label1.Text = ss;
        }
    }
}
