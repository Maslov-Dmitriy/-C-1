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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace kursach11
{
    public partial class Form5 : Form
    {
        private Form1 mainForm;

        public Form5() // Конструктор без параметров
        {
            InitializeComponent();
        }

        public Form5(Form1 mainForm) // Конструктор с параметром Form1
        {
            InitializeComponent();
            this.mainForm = mainForm;

        }
        public delegate void DataTransferEventHandler(List<string> data);
        public event DataTransferEventHandler DataTransfered;

        protected virtual void OnDataTransfered(List<string> data)
        {
            DataTransfered?.Invoke(data);
        }
        public void TransferData()
        {
            List<string> items = productListBox.Items.Cast<string>().ToList();
            OnDataTransfered(items);
        }

        private void help_button_Click(object sender, EventArgs e)
        {


            Form4 Form4 = new Form4();
            Form4.Show();

        }

        private void UpdateListBox(string content)
        {
            if (productListBox.InvokeRequired)
            {
                productListBox.Invoke(new MethodInvoker(delegate { productListBox.Items.Add(content); }));
            }
            else
            {
                productListBox.Items.Add(content);
            }
        }
        private void addProduct_button_Click(object sender, EventArgs e)
        {

            if (title_textbox.Text != "")
            {
                textBox1.Text = "";
                string title = title_textbox.Text;
                string category = category_textbox.Text;
                int unicCode = (int)unicCode_num.Value;
                int year = (int)year_num.Value;
                string creator = creator_textbox.Text;
                int amount = (int)amount_num.Value;
                // Проверка на наличие товара по уникальному коду
                bool found = false;
                int foundIndex = -1; // Индекс найденного элемента

                for (int i = 0; i < productListBox.Items.Count; i++)
                {
                    string existingItem = productListBox.Items[i].ToString();
                    // Формируем часть строки для сравнения кода
                    string codePart = $"Код: {unicCode},";

                    // Проверяем, содержит ли строка этот уникальный код
                    if (existingItem.Contains(codePart))
                    {
                        found = true;
                        foundIndex = i;
                        break;
                    }
                }

                // Проверка, найден ли продукт и обновление его количества
                if (found)
                {
                    // Получаем существующую строку
                    string existingItem = productListBox.Items[foundIndex].ToString();

                    // Разбираем количество в существующем товаре
                    int startOfAmount = existingItem.IndexOf("Количество: ") + 12;
                    int endOfAmount = existingItem.IndexOf(",", startOfAmount);
                    int existingAmount = int.Parse(existingItem.Substring(startOfAmount, endOfAmount - startOfAmount));

                    // Обновляем количество
                    existingAmount += amount;

                    // Формируем новую строку с обновлённым количеством, сохранив остальную часть исходной строки неизменной
                    string updatedItem = existingItem.Substring(0, startOfAmount) + existingAmount + existingItem.Substring(endOfAmount);

                    // Заменяем старый элемент новым с обновленным значением количества
                    productListBox.Items.RemoveAt(foundIndex);
                    productListBox.Items.Insert(foundIndex, updatedItem);
                }
                else
                {
                    // Создание новой строки продукта, если его нет в списке
                    string productInfo = $"Название: {title}, Категория: {category}, ID: {unicCode}, Год: {year}, Производитель: {creator}, Количество: {amount}";

                    // Добавление товара в зависимости от выбранных опций в CheckedListBox
                    // Проверка, выбрана ли хотя бы одна опция
                    if (optionsCheckedListBox.CheckedItems.Count > 1)
                    {
                        MessageBox.Show("Выберите только одну опцию для добавления товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    else
                    {
                        if (optionsCheckedListBox.CheckedItems.Count == 0)
                        {
                            MessageBox.Show("Выберите хотя бы одну опцию для добавления товара.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            bool productAdded = false;  // Флаг для проверки был ли добавлен продукт

                            foreach (string checkedItem in optionsCheckedListBox.CheckedItems)
                            {
                                if (!productAdded)  // Проверяем, не было ли уже добавлено
                                {
                                    switch (checkedItem)
                                    {
                                        case "В начало списка":
                                            productListBox.Items.Insert(0, productInfo);
                                            textBox1.Text = productInfo;
                                            break;

                                        case "В конец списка":
                                            productListBox.Items.Add(productInfo);
                                            textBox1.Text = productInfo;
                                            break;

                                        case "Перед выбранным товаром":
                                            if (productListBox.SelectedItem != null)
                                            {
                                                productListBox.Items.Insert(productListBox.SelectedIndex, productInfo);
                                            }
                                            textBox1.Text = productInfo;
                                            break;

                                        case "После выбранного товара":
                                            if (productListBox.SelectedItem != null)
                                            {
                                                productListBox.Items.Insert(productListBox.SelectedIndex + 1, productInfo);
                                            }
                                            textBox1.Text = productInfo;
                                            break;
                                    }
                                    productAdded = true;  // Устанавливаем флаг в true после добавления товара

                                }
                            }
                        }

                    }
                }
            }
            else
            {
                MessageBox.Show("Введите данные о товаре");
            }

        }




        private void transferButton_Click(object sender, EventArgs e)
        {


            TransferData();  // Вызов метода, который инициирует событие
            productListBox.Items.Clear();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void selectFile_button_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы|*.txt"; // Фильтр для выбора только текстовых файлов

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                try
                {
                    string[] lines = File.ReadAllLines(filePath);

                    foreach (string line in lines)
                    {
                        string[] parts = line.Split(',');

                        if (parts.Length == 6)
                        {
                            string title = parts[0].Trim();
                            string category = parts[1].Trim();

                            int unicCode;
                            if (!int.TryParse(parts[2].Trim(), out unicCode))
                            {
                                MessageBox.Show("Некорректный формат числа в строке: " + line);
                                continue;
                            }

                            int year;
                            if (!int.TryParse(parts[3].Trim(), out year))
                            {
                                MessageBox.Show("Некорректный формат числа в строке: " + line);
                                continue;
                            }

                            string creator = parts[4].Trim();

                            int amount;
                            if (!int.TryParse(parts[5].Trim(), out amount))
                            {
                                MessageBox.Show("Некорректный формат числа в строке: " + line);
                                continue;
                            }

                            productListBox.Items.Add($"Название: {title}, Категория: {category}, ID: {unicCode}, Год: {year}, Производитель: {creator}, Количество: {amount}");
                        }
                        else
                        {
                            MessageBox.Show("Некорректный формат данных в строке: " + line);
                        }
                    }

                    MessageBox.Show("Данные из файла успешно загружены и обработаны.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Произошла ошибка при чтении файла: " + ex.Message);
                }
            }
        }




        private void productListBox_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void toForm1_Button_Click(object sender, EventArgs e)
        {
            if (productListBox.Items.Count > 0) // Проверяем, есть ли информация в productListBox
            {
                DialogResult result = MessageBox.Show("Внимание: вы не перенесли данные на главную страницу. Вы уверены, что хотите покинуть эту страницу?", "Предупреждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    return; // Отменяем закрытие формы
                }
            }

            // Закрываем текущую форму (Form5)
            this.Hide();

            // Проверяем, есть ли открытая Form1 (можно изменить на имя переменной, которая хранит Form1)
            Form1 form1 = Application.OpenForms.OfType<Form1>().FirstOrDefault();

            if (form1 != null)
            {
                // Показываем Form1, если она была открыта
                form1.Show();
            }
            else
            {
                // Если Form1 не была открыта, создаем новый экземпляр и показываем его
                Form1 newForm1 = new Form1();
                newForm1.Show();
            }
        }

        private void delete_button_Click(object sender, EventArgs e)
        {
            if (productListBox.SelectedIndex != -1) // Проверяем, выбран ли какой-либо элемент в ListBox
            {
                productListBox.Items.RemoveAt(productListBox.SelectedIndex); // Удаляем выбранный элемент из ListBox
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите элемент для удаления."); // Выводим сообщение, если ни один элемент не выбран
            }
        }
    }
}



