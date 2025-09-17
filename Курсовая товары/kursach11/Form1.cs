using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace kursach11
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

        }

        private SortedDictionary<string, int> storeInventory = new SortedDictionary<string, int>();

        // Метод, который получает данные через событие и добавляет их в ListBox на Form1
        private void OnDataReceived(List<string> data)
        {
            foreach (string item in data)
            {
                productMainListBox.Items.Add(item);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5(this); // Вызываем конструктор с параметром
            form5.DataTransfered += OnDataReceived;
            form5.Show();
        }


        public void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }




        private void remove_Button_Click(object sender, EventArgs e)
        {

            string inputCode = remove_Textbox.Text.Trim(); // Получаем введенный уникальный код

            bool itemFound = false;

            for (int i = 0; i < productMainListBox.Items.Count; i++)
            {
                string item = productMainListBox.Items[i].ToString();
                string[] parts = item.Split(',');

                if (parts.Length >= 6)
                {
                    string listBoxId = parts[2].Split(':')[1].Trim();

                    if (inputCode == listBoxId)
                    {
                        int currentAmount = int.Parse(parts[5].Split(':')[1].Trim());

                        if (currentAmount > 0)
                        {
                            currentAmount--; // Уменьшаем количество на 1
                            parts[5] = $" Количество: {currentAmount}";

                            if (currentAmount == 0)
                            {
                                productMainListBox.Items.RemoveAt(i); // Удаляем элемент из списка, если количество стало равным 0
                            }
                            else
                            {
                                string updatedLine = string.Join(",", parts);
                                productMainListBox.Items[i] = updatedLine;
                            }

                            itemFound = true;
                            break;
                        }
                        else
                        {
                            MessageBox.Show("Товара нет на складе.");
                            return;
                        }
                    }
                }
            }

            if (!itemFound)
            {
                MessageBox.Show("Товар с указанным уникальным кодом не найден.");
            }


            if (!itemFound)
            {
                MessageBox.Show("Товар с указанным уникальным кодом не найден.");
            }
        }

        private void show_Button_Click(object sender, EventArgs e)
        {
            StringBuilder productInfo = new StringBuilder();

            foreach (var product in productMainListBox.Items)
            {
                string[] parts = product.ToString().Split(new string[] { ", " }, StringSplitOptions.None);

                if (parts.Length >= 6)
                {
                    string productName = parts[0];
                    string uniqueCode = parts[2];
                    string amountInStock = parts[5];

                    productInfo.AppendLine(productName);
                    productInfo.AppendLine(uniqueCode);
                    productInfo.AppendLine(amountInStock);
                    productInfo.AppendLine("--------------------");
                }
            }

            if (productInfo.Length > 0)
            {
                MessageBox.Show(productInfo.ToString(), "Информация по товарам");
            }
            else
            {
                MessageBox.Show("Нет доступной информации по товарам.");
            }
        }

        private void AddProduct(string creator)
        {
            if (storeInventory.ContainsKey(creator))
            {
                storeInventory[creator]++;
            }
            else
            {
                storeInventory.Add(creator, 1);
            }
        }

        // Пример вызова функции добавления товара на склад
        private void AddNewProductToStore(int productNumber, string creator)
        {
            // Добавляем товар на склад
            AddProduct(creator);

            // Выводим информацию о товарах после добавления
            DisplayInventory();
        }

        private void DisplayInventory()
        {
            StringBuilder inventoryInfo = new StringBuilder();

            foreach (var item in storeInventory)
            {
                inventoryInfo.Append($"Производитель: {item.Key}, Количество: {item.Value} шт.\n");
            }

            if (inventoryInfo.Length > 0)
            {
                MessageBox.Show(inventoryInfo.ToString(), "Информация о товарах на складе");
            }
            else
            {
                MessageBox.Show("На складе пока нет товаров.", "Информация");
            }
        }

        public class Product
        {
            public int ProductCode { get; set; }
            public string ProductName { get; set; }
            public string Category { get; set; }
            public int YearOfProduction { get; set; }
            public string Manufacturer { get; set; }
            public int QuantityInStock { get; set; }
        }




        private void button2_Click_1(object sender, EventArgs e)
        {
            string inputCode = remove_Textbox.Text.Trim(); // Получаем введенный уникальный код

            bool itemFound = false;

            for (int i = 0; i < productMainListBox.Items.Count; i++)
            {
                string item = productMainListBox.Items[i].ToString();
                string[] parts = item.Split(',');

                if (parts.Length >= 6)
                {
                    string listBoxId = parts[2].Split(':')[1].Trim();

                    if (inputCode == listBoxId)
                    {
                        int currentAmount = int.Parse(parts[5].Split(':')[1].Trim());

                        if (currentAmount > 0)
                        {
                            currentAmount++; // Уменьшаем количество на 1
                            parts[5] = $" Количество: {currentAmount}";

                            if (currentAmount == 0)
                            {
                                productMainListBox.Items.RemoveAt(i); // Удаляем элемент из списка, если количество стало равным 0
                            }
                            else
                            {
                                string updatedLine = string.Join(",", parts);
                                productMainListBox.Items[i] = updatedLine;
                            }

                            itemFound = true;
                            break;
                        }
                        else
                        {
                            MessageBox.Show("Товара нет на складе.");
                            return;
                        }
                    }
                }
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string title = titleTextBox.Text.Trim(); // Получение названия для поиска из текстового поля

            if (!string.IsNullOrEmpty(title))
            {
                searchListBox.Items.Clear(); // Очистка списка результатов поиска

                for (int i = 0; i < productMainListBox.Items.Count; i++)
                {
                    // Предполагаем, что информация о производителе хранится в строке элемента списка в определенном формате
                    // Например, "Название товара - Производитель"
                    if (productMainListBox.Items[i].ToString().Contains(title))
                    {
                        searchListBox.Items.Add(productMainListBox.Items[i]); // Добавление найденного товара в список результатов поиска
                    }
                }

                if (searchListBox.Items.Count == 0)
                {
                    searchListBox.Items.Add("Товары данного производителя не найдены.");
                }
            }
            else
            {
                searchListBox.Items.Clear(); // Очистка списка результатов поиска
                searchListBox.Items.Add("Введите производителя для поиска.");
            }
        }

        private void SearchByreatorButton_Click(object sender, EventArgs e)
        {
            string creator = creatorTextBox.Text.Trim(); // Получение производителя для поиска из текстового поля

            if (!string.IsNullOrEmpty(creator))
            {
                searchListBox.Items.Clear(); // Очистка списка результатов поиска

                for (int i = 0; i < productMainListBox.Items.Count; i++)
                {
                    // Предполагаем, что информация о производителе хранится в строке элемента списка в определенном формате
                    // Например, "Название товара - Производитель"
                    if (productMainListBox.Items[i].ToString().Contains(creator))
                    {
                        searchListBox.Items.Add(productMainListBox.Items[i]); // Добавление найденного товара в список результатов поиска
                    }
                }

                if (searchListBox.Items.Count == 0)
                {
                    searchListBox.Items.Add("Товары от данного производителя не найдены.");
                }
            }
            else
            {
                searchListBox.Items.Clear(); // Очистка списка результатов поиска
                searchListBox.Items.Add("Введите производителя для поиска.");
            }
        }

        private void productMainListBox_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void availability_Button_Click(object sender, EventArgs e)
        {
            string inputCode = remove_Textbox.Text.Trim(); // Получаем введенный уникальный код
            bool itemFound = false;

            for (int i = 0; i < productMainListBox.Items.Count; i++)
            {
                string item = productMainListBox.Items[i].ToString();
                string[] parts = item.Split(',');

                if (parts.Length >= 6)
                {
                    string listBoxId = parts[2].Split(':')[1].Trim();

                    if (inputCode == listBoxId)
                    {
                        int currentAmount = int.Parse(parts[5].Split(':')[1].Trim());

                        if (currentAmount > 0)
                        {
                            // Найден товар, исключаем уменьшение количества товаров
                            MessageBox.Show($"Найден товар: {parts[0].Split(':')[1].Trim()}, с уникальным кодом: {listBoxId}. Товар присутствует на складе, количество: {currentAmount} шт."); ;
                            itemFound = true;
                            break;
                        }
                        else
                        {
                            MessageBox.Show("Товара нет на складе.");
                            return;
                        }
                    }
                }
            }

            if (!itemFound)
            {
                MessageBox.Show("Товар с указанным уникальным кодом не найден.");
            }
        }

        private void export_Button_Click(object sender, EventArgs e)
        {
            // Создаем новый диалоговый окно сохранения файла
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();

            // Задаем фильтр для текстовых файлов
            saveFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;

            if (saveFileDialog1.ShowDialog() == DialogResult.OK) // Если пользователь выбрал место сохранения файла
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog1.OpenFile()))
                    {
                        // Перебираем все элементы в productMainListBox и записываем их в файл
                        foreach (var item in productMainListBox.Items)
                        {
                            sw.WriteLine(item.ToString());
                        }
                        MessageBox.Show("Данные успешно сохранены в файл.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла: " + ex.Message);
                }
            }
        }
    }
}
