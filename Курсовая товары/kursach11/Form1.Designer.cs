namespace kursach11
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        public System.ComponentModel.IContainer components = null;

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
            button1 = new Button();
            productMainListBox = new ListBox();
            remove_Button = new Button();
            remove_Textbox = new TextBox();
            show_Button = new Button();
            button2 = new Button();
            label3 = new Label();
            titleTextBox = new TextBox();
            SearchButton = new Button();
            SearchByCreatorButton = new Button();
            creatorTextBox = new TextBox();
            searchListBox = new ListBox();
            availability_Button = new Button();
            export_Button = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(62, 30);
            button1.Name = "button1";
            button1.Size = new Size(220, 141);
            button1.TabIndex = 0;
            button1.Text = "Добавить товары";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // productMainListBox
            // 
            productMainListBox.FormattingEnabled = true;
            productMainListBox.HorizontalScrollbar = true;
            productMainListBox.ItemHeight = 20;
            productMainListBox.Location = new Point(387, 30);
            productMainListBox.Name = "productMainListBox";
            productMainListBox.ScrollAlwaysVisible = true;
            productMainListBox.Size = new Size(645, 444);
            productMainListBox.TabIndex = 1;
            productMainListBox.SelectedIndexChanged += productMainListBox_SelectedIndexChanged;
            // 
            // remove_Button
            // 
            remove_Button.Location = new Point(387, 519);
            remove_Button.Name = "remove_Button";
            remove_Button.Size = new Size(130, 65);
            remove_Button.TabIndex = 2;
            remove_Button.Text = "Удалить товар";
            remove_Button.UseVisualStyleBackColor = true;
            remove_Button.Click += remove_Button_Click;
            // 
            // remove_Textbox
            // 
            remove_Textbox.Location = new Point(757, 483);
            remove_Textbox.Name = "remove_Textbox";
            remove_Textbox.Size = new Size(157, 27);
            remove_Textbox.TabIndex = 3;
            // 
            // show_Button
            // 
            show_Button.Location = new Point(62, 186);
            show_Button.Name = "show_Button";
            show_Button.Size = new Size(220, 141);
            show_Button.TabIndex = 4;
            show_Button.Text = "Показать все товары";
            show_Button.UseVisualStyleBackColor = true;
            show_Button.Click += show_Button_Click;
            // 
            // button2
            // 
            button2.Location = new Point(583, 519);
            button2.Name = "button2";
            button2.Size = new Size(130, 65);
            button2.TabIndex = 5;
            button2.Text = "Добавить товар";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(387, 486);
            label3.Name = "label3";
            label3.Size = new Size(364, 20);
            label3.TabIndex = 11;
            label3.Text = "Введите код товара для дальнейшей работы с ним";
            // 
            // titleTextBox
            // 
            titleTextBox.Location = new Point(1072, 71);
            titleTextBox.Name = "titleTextBox";
            titleTextBox.Size = new Size(173, 27);
            titleTextBox.TabIndex = 12;
            // 
            // SearchButton
            // 
            SearchButton.FlatStyle = FlatStyle.System;
            SearchButton.Location = new Point(1072, 104);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(173, 68);
            SearchButton.TabIndex = 13;
            SearchButton.Text = "Найти товар по названию";
            SearchButton.UseVisualStyleBackColor = true;
            SearchButton.Click += SearchButton_Click;
            // 
            // SearchByCreatorButton
            // 
            SearchByCreatorButton.Location = new Point(1300, 103);
            SearchByCreatorButton.Name = "SearchByCreatorButton";
            SearchByCreatorButton.Size = new Size(173, 68);
            SearchByCreatorButton.TabIndex = 14;
            SearchByCreatorButton.Text = "Найти товар по производителю";
            SearchByCreatorButton.UseVisualStyleBackColor = true;
            SearchByCreatorButton.Click += SearchByreatorButton_Click;
            // 
            // creatorTextBox
            // 
            creatorTextBox.Location = new Point(1300, 71);
            creatorTextBox.Name = "creatorTextBox";
            creatorTextBox.Size = new Size(173, 27);
            creatorTextBox.TabIndex = 15;
            // 
            // searchListBox
            // 
            searchListBox.FormattingEnabled = true;
            searchListBox.HorizontalScrollbar = true;
            searchListBox.ItemHeight = 20;
            searchListBox.Location = new Point(1072, 178);
            searchListBox.Name = "searchListBox";
            searchListBox.ScrollAlwaysVisible = true;
            searchListBox.Size = new Size(398, 384);
            searchListBox.TabIndex = 16;
            // 
            // availability_Button
            // 
            availability_Button.Location = new Point(784, 519);
            availability_Button.Name = "availability_Button";
            availability_Button.Size = new Size(130, 65);
            availability_Button.TabIndex = 17;
            availability_Button.Text = "Информация о наличии товара";
            availability_Button.UseVisualStyleBackColor = true;
            availability_Button.Click += availability_Button_Click;
            // 
            // export_Button
            // 
            export_Button.Location = new Point(62, 333);
            export_Button.Name = "export_Button";
            export_Button.Size = new Size(220, 141);
            export_Button.TabIndex = 18;
            export_Button.Text = "Экспортировать в текстовый документ";
            export_Button.UseVisualStyleBackColor = true;
            export_Button.Click += export_Button_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1072, 48);
            label1.Name = "label1";
            label1.Size = new Size(129, 20);
            label1.TabIndex = 19;
            label1.Text = "Название товара";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1300, 48);
            label2.Name = "label2";
            label2.Size = new Size(170, 20);
            label2.TabIndex = 20;
            label2.Text = "Производитель товара";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1506, 617);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(export_Button);
            Controls.Add(availability_Button);
            Controls.Add(searchListBox);
            Controls.Add(creatorTextBox);
            Controls.Add(SearchByCreatorButton);
            Controls.Add(SearchButton);
            Controls.Add(titleTextBox);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(show_Button);
            Controls.Add(remove_Textbox);
            Controls.Add(remove_Button);
            Controls.Add(productMainListBox);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            StartPosition = FormStartPosition.Manual;
            Text = "Основное окно";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        public ListBox productMainListBox;
        private Button remove_Button;
        private TextBox remove_Textbox;
        private Button show_Button;
        private Button button2;
        private Label label3;
        private TextBox titleTextBox;
        private Button SearchButton;
        private Button SearchByCreatorButton;
        private TextBox creatorTextBox;
        private ListBox searchListBox;
        private Button availability_Button;
        private Button export_Button;
        private Label label1;
        private Label label2;
    }
}