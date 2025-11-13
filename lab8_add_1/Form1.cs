using System;
using System.Windows.Forms;

namespace lab8
{
    public partial class Form1 : Form
    {
        // Конструктор форми
        // Викликається при створенні об'єкта форми
        // Ініціалізує всі компоненти (кнопки, мітки тощо)
        public Form1()
        {
            InitializeComponent();
        }

        // ІНТЕРФЕЙС IBloom
        // Інтерфейс описує поведінку квітки при цвітінні.
        // Будь-який клас, який реалізує цей інтерфейс, має метод Bloom().
        public interface IBloom
        {
            void Bloom(); // Метод цвітіння
        }

        // Клас Daisy (Ромашка)
        // Реалізує інтерфейс IBloom
        // Кожна ромашка має колір та кількість пелюсток
        public class Daisy : IBloom
        {
            public string Color { get; set; } // Колір ромашки
            public int Petals { get; set; }   // Кількість пелюсток

            // Конструктор класу Daisy
            // Використовується для ініціалізації кольору та кількості пелюсток
            public Daisy(string color, int petals)
            {
                Color = color;
                Petals = petals;
            }

            // Реалізація методу Bloom() з інтерфейсу IBloom
            // Показує повідомлення про цвітіння ромашки
            public void Bloom()
            {
                MessageBox.Show($"Ромашка з {Petals} пелюстками розпускається білими пелюстками");
            }

            // Переопреділення методу ToString()
            // Повертає рядок з інформацією про ромашку
            public override string ToString()
            {
                return $"Ромашка: колір {Color}, пелюсток {Petals}";
            }
        }

        // Клас Rose (Троянда)
        // Реалізує інтерфейс IBloom
        // Троянда має колір та висоту
        public class Rose : IBloom
        {
            public string Color { get; set; }   // Колір троянди
            public double Height { get; set; }  // Висота троянди у см

            // Конструктор класу Rose
            // Ініціалізує колір та висоту троянди
            public Rose(string color, double height)
            {
                Color = color;
                Height = height;
            }

            // Реалізація методу Bloom()
            // Показує повідомлення про цвітіння троянди
            public void Bloom()
            {
                MessageBox.Show($"Троянда висотою {Height} см розпускає свої червоні пелюстки");
            }

            // Переопреділення ToString()
            // Повертає рядок з інформацією про троянду
            public override string ToString()
            {
                return $"Троянда: колір {Color}, висота {Height} см";
            }
        }

        // Клас Sunflower (Соняшник)
        // Реалізує інтерфейс IBloom
        // Соняшник має діаметр
        public class Sunflower : IBloom
        {
            public int Diameter { get; set; } // Діаметр соняшника у см

            // Конструктор класу Sunflower
            public Sunflower(int diameter)
            {
                Diameter = diameter;
            }

            // Реалізація методу Bloom()
            // Показує повідомлення про цвітіння соняшника
            public void Bloom()
            {
                MessageBox.Show($"Соняшник діаметром {Diameter} см розпускає жовті пелюстки");
            }

            // Переопреділення ToString()
            // Повертає рядок з інформацією про соняшник
            public override string ToString()
            {
                return $"Соняшник: діаметр {Diameter} см";
            }
        }

        // Обробник події натискання кнопки
        private void button1_Click(object sender, EventArgs e)
        {
            // Рядок для виводу списку квіток у Label
            string ss = "Список квіток:\n\n";

            // Створюємо масив квіток через інтерфейс IBloom
            // Поліморфізм: усі об'єкти різних класів зберігаються в одному масиві
            IBloom[] flowers = new IBloom[]
            {
                new Daisy("Біла", 34),   // Ромашка
                new Rose("Червона", 50), // Троянда
                new Sunflower(40)        // Соняшник
            };

            // Вивід інформації про квітки у Label
            // Викликається ToString() кожного об'єкта
            foreach (var flower in flowers)
                ss += flower + "\n";

            label1.Text = ss; // Встановлюємо текст Label на сформований рядок

            // Демонстрація цвітіння кожної квітки
            // Викликається метод Bloom() кожного об'єкта
            foreach (var flower in flowers)
                flower.Bloom();
        }
    }
}
