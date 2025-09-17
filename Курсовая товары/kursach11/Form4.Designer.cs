namespace kursach11
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label2 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 39);
            label1.Name = "label1";
            label1.Size = new Size(151, 20);
            label1.TabIndex = 1;
            label1.Text = "Требования к файлу";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(44, 59);
            label3.Name = "label3";
            label3.Size = new Size(421, 20);
            label3.TabIndex = 3;
            label3.Text = "При создании файла, где хранится информация о товарах,";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(44, 79);
            label4.Name = "label4";
            label4.Size = new Size(560, 20);
            label4.TabIndex = 4;
            label4.Text = "каждая строка должна содержать следующие данные, разделенные запятыми:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(44, 99);
            label5.Name = "label5";
            label5.Size = new Size(622, 20);
            label5.TabIndex = 5;
            label5.Text = "1. Название товара: здесь записано название конкретного товара, например, \"лопата\".";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(44, 119);
            label6.Name = "label6";
            label6.Size = new Size(691, 20);
            label6.TabIndex = 6;
            label6.Text = "2. Категория товара: это описание, к какой категории товар принадлежит, например, \"продукты\".";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 139);
            label2.Name = "label2";
            label2.Size = new Size(560, 20);
            label2.TabIndex = 7;
            label2.Text = "3. Уникальный код товара: каждому товару присваивается уникальный номер,";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(44, 159);
            label7.Name = "label7";
            label7.Size = new Size(366, 20);
            label7.TabIndex = 8;
            label7.Text = "который помогает его отличить от других товаров.";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(44, 179);
            label8.Name = "label8";
            label8.Size = new Size(452, 20);
            label8.TabIndex = 9;
            label8.Text = "4. Год выпуска: указывается год, когда этот товар был выпущен.";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(44, 199);
            label9.Name = "label9";
            label9.Size = new Size(722, 20);
            label9.TabIndex = 10;
            label9.Text = "5. Название организации: это наименование компании или фирмы, которая связана с этим товаром.";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(44, 219);
            label10.Name = "label10";
            label10.Size = new Size(648, 20);
            label10.TabIndex = 11;
            label10.Text = "6. Количество товара: это число, показывающее, сколько единиц данного товара доступно.";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(44, 265);
            label11.Name = "label11";
            label11.Size = new Size(210, 20);
            label11.TabIndex = 12;
            label11.Text = "Примеры заполнения строк:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(44, 295);
            label12.Name = "label12";
            label12.Size = new Size(378, 20);
            label12.TabIndex = 13;
            label12.Text = "лопата,товары для сада,12,2020,ООО Все Для Сада,10";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(44, 315);
            label13.Name = "label13";
            label13.Size = new Size(311, 20);
            label13.TabIndex = 14;
            label13.Text = "молоко,продукты,123,2024,ООО мОлОкО,30";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(44, 335);
            label14.Name = "label14";
            label14.Size = new Size(407, 20);
            label14.TabIndex = 15;
            label14.Text = "подушка,товары для дома,1234,2024,ООО сПимВместе,50";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(44, 355);
            label15.Name = "label15";
            label15.Size = new Size(354, 20);
            label15.TabIndex = 16;
            label15.Text = "ручка,канцелярия,12345,2022,ОАО ПишиИТочка,4";
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(776, 399);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form4";
            Text = "Требования к текстовому файлу";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label2;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
    }
}