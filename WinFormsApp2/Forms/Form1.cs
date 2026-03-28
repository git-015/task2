using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using WinFormsApp2.Forms;
using WinFormsApp2.Models;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private Ispr2523MakarovAiZadanieContext context;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            context = new Ispr2523MakarovAiZadanieContext();

            context.Cateoria.Load();
            context.Tovars.Load();

            context.Database.EnsureCreated();

            bindingSource1.DataSource = context.Tovars.Local.ToBindingList();
            CategorySource.DataSource = context.Cateoria.Local.ToBindingList();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            Save();
        }

        public void Save()
        {
            try
            {
                bindingSource1.EndEdit();
            }
            catch (ValidationException error)
            {
                MessageBox.Show(error.Message, string.Empty, MessageBoxButtons.OK);
                bindingSource1.CancelEdit();
            } 

            context.SaveChanges();
            dataGridView1.Refresh();
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void editButton_Click(object sender, EventArgs e)
        {
            var form = new Form2();
            form.categoryBindingSource.DataSource = CategorySource.DataSource;
            form.tovarBindingSource.DataSource = bindingSource1.Current;

            form.OnSaveButtonClicked += Save;
            form.ShowDialog();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            var form = new Form2();
            form.categoryBindingSource.DataSource = CategorySource.DataSource;
            form.tovarBindingSource.DataSource = bindingSource1.AddNew();

            form.OnSaveButtonClicked += Save;
            form.ShowDialog();
        }

        private void removeButton_Click(object sender, EventArgs e)
        {
            bindingSource1.RemoveCurrent();
            Save();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
