namespace kursach11
{
    partial class Form5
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
            unicCode_num = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            title_textbox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            category_textbox = new TextBox();
            year_num = new NumericUpDown();
            amount_num = new NumericUpDown();
            creator_textbox = new TextBox();
            addProduct_button = new Button();
            help_button = new Button();
            textBox1 = new TextBox();
            productListBox = new ListBox();
            label7 = new Label();
            transferButton = new Button();
            optionsCheckedListBox = new CheckedListBox();
            selectFile_button = new Button();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            toForm1_Button = new Button();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            delete_button = new Button();
            ((System.ComponentModel.ISupportInitialize)unicCode_num).BeginInit();
            ((System.ComponentModel.ISupportInitialize)year_num).BeginInit();
            ((System.ComponentModel.ISupportInitialize)amount_num).BeginInit();
            SuspendLayout();
            // 
            // unicCode_num
            // 
            unicCode_num.Location = new Point(27, 93);
            unicCode_num.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            unicCode_num.Name = "unicCode_num";
            unicCode_num.Size = new Size(115, 27);
            unicCode_num.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 45);
            label1.Name = "label1";
            label1.Size = new Size(234, 20);
            label1.TabIndex = 1;
            label1.Text = "Введите уникальный код товара";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(290, 45);
            label2.Name = "label2";
            label2.Size = new Size(187, 20);
            label2.TabIndex = 2;
            label2.Text = "Введите название товара";
            // 
            // title_textbox
            // 
            title_textbox.Location = new Point(290, 93);
            title_textbox.Name = "title_textbox";
            title_textbox.Size = new Size(115, 27);
            title_textbox.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 124);
            label3.Name = "label3";
            label3.Size = new Size(143, 20);
            label3.TabIndex = 4;
            label3.Text = "Введите категорию";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(290, 123);
            label4.Name = "label4";
            label4.Size = new Size(193, 20);
            label4.TabIndex = 5;
            label4.Text = "Введите год производства";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 177);
            label5.Name = "label5";
            label5.Size = new Size(176, 20);
            label5.TabIndex = 6;
            label5.Text = "Введите производителя";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(290, 177);
            label6.Name = "label6";
            label6.Size = new Size(209, 20);
            label6.TabIndex = 7;
            label6.Text = "Введите количество товаров";
            // 
            // category_textbox
            // 
            category_textbox.Location = new Point(27, 147);
            category_textbox.Name = "category_textbox";
            category_textbox.Size = new Size(115, 27);
            category_textbox.TabIndex = 8;
            // 
            // year_num
            // 
            year_num.Location = new Point(290, 147);
            year_num.Maximum = new decimal(new int[] { 2024, 0, 0, 0 });
            year_num.Name = "year_num";
            year_num.Size = new Size(115, 27);
            year_num.TabIndex = 9;
            // 
            // amount_num
            // 
            amount_num.Location = new Point(290, 200);
            amount_num.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            amount_num.Name = "amount_num";
            amount_num.Size = new Size(115, 27);
            amount_num.TabIndex = 10;
            // 
            // creator_textbox
            // 
            creator_textbox.Location = new Point(27, 200);
            creator_textbox.Name = "creator_textbox";
            creator_textbox.Size = new Size(115, 27);
            creator_textbox.TabIndex = 11;
            // 
            // addProduct_button
            // 
            addProduct_button.Location = new Point(27, 233);
            addProduct_button.Name = "addProduct_button";
            addProduct_button.Size = new Size(162, 92);
            addProduct_button.TabIndex = 12;
            addProduct_button.Text = "Добавить товар";
            addProduct_button.UseVisualStyleBackColor = true;
            addProduct_button.Click += addProduct_button_Click;
            // 
            // help_button
            // 
            help_button.Location = new Point(179, 480);
            help_button.Name = "help_button";
            help_button.Size = new Size(82, 75);
            help_button.TabIndex = 13;
            help_button.Text = "?";
            help_button.UseVisualStyleBackColor = true;
            help_button.Click += help_button_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(27, 373);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(234, 101);
            textBox1.TabIndex = 14;
            // 
            // productListBox
            // 
            productListBox.FormattingEnabled = true;
            productListBox.HorizontalScrollbar = true;
            productListBox.ItemHeight = 20;
            productListBox.Location = new Point(638, 68);
            productListBox.Name = "productListBox";
            productListBox.ScrollAlwaysVisible = true;
            productListBox.Size = new Size(677, 404);
            productListBox.TabIndex = 15;
            productListBox.SelectedIndexChanged += productListBox_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(27, 349);
            label7.Name = "label7";
            label7.Size = new Size(231, 20);
            label7.TabIndex = 17;
            label7.Text = "Последний добавленный товар";
            // 
            // transferButton
            // 
            transferButton.Location = new Point(290, 473);
            transferButton.Name = "transferButton";
            transferButton.Size = new Size(139, 82);
            transferButton.TabIndex = 19;
            transferButton.Text = "Перенос";
            transferButton.UseVisualStyleBackColor = true;
            transferButton.Click += transferButton_Click;
            // 
            // optionsCheckedListBox
            // 
            optionsCheckedListBox.BackColor = SystemColors.ActiveCaption;
            optionsCheckedListBox.FormattingEnabled = true;
            optionsCheckedListBox.Items.AddRange(new object[] { "В начало списка", "В конец списка", "Перед выбранным товаром", "После выбранного товара" });
            optionsCheckedListBox.Location = new Point(290, 233);
            optionsCheckedListBox.Name = "optionsCheckedListBox";
            optionsCheckedListBox.Size = new Size(243, 92);
            optionsCheckedListBox.TabIndex = 20;
            // 
            // selectFile_button
            // 
            selectFile_button.Location = new Point(27, 480);
            selectFile_button.Name = "selectFile_button";
            selectFile_button.Size = new Size(146, 75);
            selectFile_button.TabIndex = 21;
            selectFile_button.Text = "Выбрать файл";
            selectFile_button.UseVisualStyleBackColor = true;
            selectFile_button.Click += selectFile_button_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(290, 349);
            label8.Name = "label8";
            label8.Size = new Size(309, 20);
            label8.TabIndex = 22;
            label8.Text = "Нажмите кнопку, чтобы перенести данные";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(290, 369);
            label9.Name = "label9";
            label9.Size = new Size(300, 20);
            label9.TabIndex = 23;
            label9.Text = "Это необходимо для дальнейшей работы";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(291, 412);
            label10.Name = "label10";
            label10.Size = new Size(0, 20);
            label10.TabIndex = 24;
            // 
            // toForm1_Button
            // 
            toForm1_Button.Location = new Point(448, 473);
            toForm1_Button.Name = "toForm1_Button";
            toForm1_Button.Size = new Size(118, 82);
            toForm1_Button.TabIndex = 25;
            toForm1_Button.Text = "Вернуться на главную страницу";
            toForm1_Button.UseVisualStyleBackColor = true;
            toForm1_Button.Click += toForm1_Button_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(290, 389);
            label11.Name = "label11";
            label11.Size = new Size(236, 20);
            label11.TabIndex = 26;
            label11.Text = "После переноса данных можете";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(290, 409);
            label12.Name = "label12";
            label12.Size = new Size(230, 20);
            label12.TabIndex = 27;
            label12.Text = "вернуться на главную страницу";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(638, 45);
            label13.Name = "label13";
            label13.Size = new Size(194, 20);
            label13.TabIndex = 28;
            label13.Text = "Предварительные данные";
            // 
            // delete_button
            // 
            delete_button.Location = new Point(638, 485);
            delete_button.Name = "delete_button";
            delete_button.Size = new Size(134, 70);
            delete_button.TabIndex = 29;
            delete_button.Text = "Удалить строку";
            delete_button.UseVisualStyleBackColor = true;
            delete_button.Click += delete_button_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1361, 606);
            Controls.Add(delete_button);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(toForm1_Button);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(selectFile_button);
            Controls.Add(optionsCheckedListBox);
            Controls.Add(transferButton);
            Controls.Add(label7);
            Controls.Add(productListBox);
            Controls.Add(textBox1);
            Controls.Add(help_button);
            Controls.Add(addProduct_button);
            Controls.Add(creator_textbox);
            Controls.Add(amount_num);
            Controls.Add(year_num);
            Controls.Add(category_textbox);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(title_textbox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(unicCode_num);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form5";
            SizeGripStyle = SizeGripStyle.Show;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form5";
            ((System.ComponentModel.ISupportInitialize)unicCode_num).EndInit();
            ((System.ComponentModel.ISupportInitialize)year_num).EndInit();
            ((System.ComponentModel.ISupportInitialize)amount_num).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown unicCode_num;
        private Label label1;
        private Label label2;
        private TextBox title_textbox;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox category_textbox;
        private NumericUpDown year_num;
        private NumericUpDown amount_num;
        private TextBox creator_textbox;
        private Button addProduct_button;
        private Button help_button;
        private TextBox textBox1;
        private ListBox productListBox;
        private Label label7;
        private Button transferButton;
        private CheckedListBox optionsCheckedListBox;
        private Button selectFile_button;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button toForm1_Button;
        private Label label11;
        private Label label12;
        private Label label13;
        private Button delete_button;
    }
}