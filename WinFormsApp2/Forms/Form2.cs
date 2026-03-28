using Microsoft.EntityFrameworkCore;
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
    public partial class Form2 : Form
    {
        private Ispr2523MakarovAiZadanieContext context;

        public event Action OnSaveButtonClicked;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            Hide();
            OnSaveButtonClicked.Invoke();
        }
    }
}
