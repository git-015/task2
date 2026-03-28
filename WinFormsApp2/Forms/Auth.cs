using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp2.Models;

namespace WinFormsApp2.Forms
{
    public partial class Auth : Form
    {
        User user = new();

        public Auth()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            userBindingSource.DataSource = user;
        }

        private void Auth_KeyDown(object sender, KeyEventArgs e) => Autorize();

        private void Autorize() => Autorize(loginTextBox.Text, passwordTextBox.Text);

        private void Autorize(string login, string password)
        {
            var context = new Ispr2523MakarovAiZadanieContext();

            var u = context.Users.Where(x => x.Login == login && x.Parol == password).FirstOrDefault();
            if (u != null)
            {
                Hide();
                new Form1().Show();
            }
            else
            {
                MessageBox.Show("Пользователь не найден");
            }
        }

        private void Auth_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e) => Autorize();
    }
}
