namespace WinFormsApp2.Forms
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            textBox1 = new TextBox();
            tovarBindingSource = new BindingSource(components);
            comboBox1 = new ComboBox();
            categoryBindingSource = new BindingSource(components);
            saveButton = new Button();
            textBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            label7 = new Label();
            textBox7 = new TextBox();
            label8 = new Label();
            textBox8 = new TextBox();
            label9 = new Label();
            textBox9 = new TextBox();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.DataBindings.Add(new Binding("Text", tovarBindingSource, "Articul", true, DataSourceUpdateMode.OnPropertyChanged));
            textBox1.Location = new Point(26, 68);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 0;
            // 
            // tovarBindingSource
            // 
            tovarBindingSource.DataSource = typeof(Models.Tovar);
            // 
            // comboBox1
            // 
            comboBox1.DataBindings.Add(new Binding("SelectedValue", tovarBindingSource, "Categoria", true));
            comboBox1.DataSource = categoryBindingSource;
            comboBox1.DisplayMember = "Name";
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(184, 138);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 1;
            comboBox1.ValueMember = "Id";
            // 
            // categoryBindingSource
            // 
            categoryBindingSource.DataSource = typeof(Models.Cateorium);
            // 
            // saveButton
            // 
            saveButton.Location = new Point(28, 403);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(142, 23);
            saveButton.TabIndex = 2;
            saveButton.Text = "Сохранить";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // textBox2
            // 
            textBox2.DataBindings.Add(new Binding("DataContext", tovarBindingSource, "Naiminovanie", true));
            textBox2.DataBindings.Add(new Binding("Text", tovarBindingSource, "Naiminovanie", true, DataSourceUpdateMode.OnPropertyChanged));
            textBox2.Location = new Point(26, 138);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 50);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 3;
            label1.Text = "Артикль";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 120);
            label2.Name = "label2";
            label2.Size = new Size(91, 15);
            label2.TabIndex = 3;
            label2.Text = "Наиминование";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(182, 120);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 3;
            label3.Text = "Категория";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 186);
            label4.Name = "label4";
            label4.Size = new Size(87, 15);
            label4.TabIndex = 5;
            label4.Text = "Ед. Измерения";
            // 
            // textBox3
            // 
            textBox3.DataBindings.Add(new Binding("DataContext", tovarBindingSource, "Naiminovanie", true));
            textBox3.DataBindings.Add(new Binding("Text", tovarBindingSource, "EdenitsaIszmereniya", true));
            textBox3.Location = new Point(26, 204);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 4;
            // 
            // textBox4
            // 
            textBox4.DataBindings.Add(new Binding("Text", tovarBindingSource, "Tsena", true));
            textBox4.Location = new Point(28, 264);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(28, 246);
            label5.Name = "label5";
            label5.Size = new Size(35, 15);
            label5.TabIndex = 5;
            label5.Text = "Цена";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(28, 308);
            label6.Name = "label6";
            label6.Size = new Size(71, 15);
            label6.TabIndex = 7;
            label6.Text = "Постовщик";
            // 
            // textBox5
            // 
            textBox5.DataBindings.Add(new Binding("Text", tovarBindingSource, "Postovshik", true));
            textBox5.Location = new Point(28, 326);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 6;
            // 
            // textBox6
            // 
            textBox6.DataBindings.Add(new Binding("Text", tovarBindingSource, "Proizvoditel", true));
            textBox6.Location = new Point(182, 68);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(100, 23);
            textBox6.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(182, 50);
            label7.Name = "label7";
            label7.Size = new Size(85, 15);
            label7.TabIndex = 7;
            label7.Text = "Прозводитель";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(184, 204);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(100, 23);
            textBox7.TabIndex = 6;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.DataBindings.Add(new Binding("Text", tovarBindingSource, "Skidka", true));
            label8.Location = new Point(184, 186);
            label8.Name = "label8";
            label8.Size = new Size(46, 15);
            label8.TabIndex = 7;
            label8.Text = "Скидка";
            // 
            // textBox8
            // 
            textBox8.DataBindings.Add(new Binding("Text", tovarBindingSource, "Colichestvo", true, DataSourceUpdateMode.OnPropertyChanged));
            textBox8.Location = new Point(182, 264);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(100, 23);
            textBox8.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(182, 246);
            label9.Name = "label9";
            label9.Size = new Size(72, 15);
            label9.TabIndex = 7;
            label9.Text = "Количество";
            // 
            // textBox9
            // 
            textBox9.DataBindings.Add(new Binding("Text", tovarBindingSource, "Opistanie", true, DataSourceUpdateMode.OnPropertyChanged));
            textBox9.Location = new Point(184, 326);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(447, 23);
            textBox9.TabIndex = 6;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(184, 308);
            label10.Name = "label10";
            label10.Size = new Size(62, 15);
            label10.TabIndex = 7;
            label10.Text = "Описание";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(textBox9);
            Controls.Add(label7);
            Controls.Add(textBox8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(label6);
            Controls.Add(textBox5);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(saveButton);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        public TextBox textBox1;
        public ComboBox comboBox1;
        public BindingSource tovarBindingSource;
        public BindingSource categoryBindingSource;
        private Button saveButton;
        public TextBox textBox2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        public TextBox textBox3;
        public TextBox textBox4;
        private Label label5;
        private Label label6;
        public TextBox textBox5;
        public TextBox textBox6;
        private Label label7;
        public TextBox textBox7;
        private Label label8;
        public TextBox textBox8;
        private Label label9;
        public TextBox textBox9;
        private Label label10;
    }
}