namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            bindingSource1 = new BindingSource(components);
            dataGridView1 = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            articulDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            naiminovanieDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            edenitsaIszmereniyaDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tsenaDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            postovshikDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            proizvoditelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoriaDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            CategorySource = new BindingSource(components);
            skidkaDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            colichestvoDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            opistanieDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            photoDataGridViewImageColumn = new DataGridViewImageColumn();
            saveButton = new Button();
            editButton = new Button();
            addButton = new Button();
            removeButton = new Button();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CategorySource).BeginInit();
            SuspendLayout();
            // 
            // bindingSource1
            // 
            bindingSource1.DataSource = typeof(Models.Tovar);
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, articulDataGridViewTextBoxColumn, naiminovanieDataGridViewTextBoxColumn, edenitsaIszmereniyaDataGridViewTextBoxColumn, tsenaDataGridViewTextBoxColumn, postovshikDataGridViewTextBoxColumn, proizvoditelDataGridViewTextBoxColumn, categoriaDataGridViewTextBoxColumn, skidkaDataGridViewTextBoxColumn, colichestvoDataGridViewTextBoxColumn, opistanieDataGridViewTextBoxColumn, photoDataGridViewImageColumn });
            dataGridView1.DataSource = bindingSource1;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(776, 397);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.Visible = false;
            // 
            // articulDataGridViewTextBoxColumn
            // 
            articulDataGridViewTextBoxColumn.DataPropertyName = "Articul";
            articulDataGridViewTextBoxColumn.HeaderText = "Articul";
            articulDataGridViewTextBoxColumn.Name = "articulDataGridViewTextBoxColumn";
            // 
            // naiminovanieDataGridViewTextBoxColumn
            // 
            naiminovanieDataGridViewTextBoxColumn.DataPropertyName = "Naiminovanie";
            naiminovanieDataGridViewTextBoxColumn.HeaderText = "Naiminovanie";
            naiminovanieDataGridViewTextBoxColumn.Name = "naiminovanieDataGridViewTextBoxColumn";
            // 
            // edenitsaIszmereniyaDataGridViewTextBoxColumn
            // 
            edenitsaIszmereniyaDataGridViewTextBoxColumn.DataPropertyName = "EdenitsaIszmereniya";
            edenitsaIszmereniyaDataGridViewTextBoxColumn.HeaderText = "EdenitsaIszmereniya";
            edenitsaIszmereniyaDataGridViewTextBoxColumn.Name = "edenitsaIszmereniyaDataGridViewTextBoxColumn";
            // 
            // tsenaDataGridViewTextBoxColumn
            // 
            tsenaDataGridViewTextBoxColumn.DataPropertyName = "Tsena";
            tsenaDataGridViewTextBoxColumn.HeaderText = "Tsena";
            tsenaDataGridViewTextBoxColumn.Name = "tsenaDataGridViewTextBoxColumn";
            // 
            // postovshikDataGridViewTextBoxColumn
            // 
            postovshikDataGridViewTextBoxColumn.DataPropertyName = "Postovshik";
            postovshikDataGridViewTextBoxColumn.HeaderText = "Postovshik";
            postovshikDataGridViewTextBoxColumn.Name = "postovshikDataGridViewTextBoxColumn";
            // 
            // proizvoditelDataGridViewTextBoxColumn
            // 
            proizvoditelDataGridViewTextBoxColumn.DataPropertyName = "Proizvoditel";
            proizvoditelDataGridViewTextBoxColumn.HeaderText = "Proizvoditel";
            proizvoditelDataGridViewTextBoxColumn.Name = "proizvoditelDataGridViewTextBoxColumn";
            // 
            // categoriaDataGridViewTextBoxColumn
            // 
            categoriaDataGridViewTextBoxColumn.DataPropertyName = "Categoria";
            categoriaDataGridViewTextBoxColumn.DataSource = CategorySource;
            categoriaDataGridViewTextBoxColumn.DisplayMember = "Name";
            categoriaDataGridViewTextBoxColumn.HeaderText = "Categoria";
            categoriaDataGridViewTextBoxColumn.Name = "categoriaDataGridViewTextBoxColumn";
            categoriaDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            categoriaDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            categoriaDataGridViewTextBoxColumn.ValueMember = "Id";
            // 
            // CategorySource
            // 
            CategorySource.DataSource = typeof(Models.Cateorium);
            // 
            // skidkaDataGridViewTextBoxColumn
            // 
            skidkaDataGridViewTextBoxColumn.DataPropertyName = "Skidka";
            skidkaDataGridViewTextBoxColumn.HeaderText = "Skidka";
            skidkaDataGridViewTextBoxColumn.Name = "skidkaDataGridViewTextBoxColumn";
            // 
            // colichestvoDataGridViewTextBoxColumn
            // 
            colichestvoDataGridViewTextBoxColumn.DataPropertyName = "Colichestvo";
            colichestvoDataGridViewTextBoxColumn.HeaderText = "Colichestvo";
            colichestvoDataGridViewTextBoxColumn.Name = "colichestvoDataGridViewTextBoxColumn";
            // 
            // opistanieDataGridViewTextBoxColumn
            // 
            opistanieDataGridViewTextBoxColumn.DataPropertyName = "Opistanie";
            opistanieDataGridViewTextBoxColumn.HeaderText = "Opistanie";
            opistanieDataGridViewTextBoxColumn.Name = "opistanieDataGridViewTextBoxColumn";
            // 
            // photoDataGridViewImageColumn
            // 
            photoDataGridViewImageColumn.DataPropertyName = "Photo";
            photoDataGridViewImageColumn.HeaderText = "Photo";
            photoDataGridViewImageColumn.Name = "photoDataGridViewImageColumn";
            // 
            // saveButton
            // 
            saveButton.Location = new Point(12, 415);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(75, 23);
            saveButton.TabIndex = 1;
            saveButton.Text = "Сохранить";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // editButton
            // 
            editButton.Location = new Point(93, 415);
            editButton.Name = "editButton";
            editButton.Size = new Size(75, 23);
            editButton.TabIndex = 2;
            editButton.Text = "Изменить";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += editButton_Click;
            // 
            // addButton
            // 
            addButton.Location = new Point(174, 415);
            addButton.Name = "addButton";
            addButton.Size = new Size(75, 23);
            addButton.TabIndex = 3;
            addButton.Text = "Добавить";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // removeButton
            // 
            removeButton.Location = new Point(255, 415);
            removeButton.Name = "removeButton";
            removeButton.Size = new Size(75, 23);
            removeButton.TabIndex = 3;
            removeButton.Text = "Удалить";
            removeButton.UseVisualStyleBackColor = true;
            removeButton.Click += removeButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(removeButton);
            Controls.Add(addButton);
            Controls.Add(editButton);
            Controls.Add(saveButton);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)CategorySource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private BindingSource bindingSource1;
        private DataGridView dataGridView1;
        private Button saveButton;
        private DataGridViewTextBoxColumn staffIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn staffVacancyIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn staffWagesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn staffCategoryDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn staffFirstNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn staffLastNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn staffMiddleNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn appointmentsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn staffVacancyDataGridViewTextBoxColumn;
        private BindingSource CategorySource;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn articulDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn naiminovanieDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn edenitsaIszmereniyaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tsenaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn postovshikDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn proizvoditelDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn categoriaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn skidkaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn colichestvoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn opistanieDataGridViewTextBoxColumn;
        private DataGridViewImageColumn photoDataGridViewImageColumn;
        private Button editButton;
        private Button addButton;
        private Button removeButton;
    }
}
