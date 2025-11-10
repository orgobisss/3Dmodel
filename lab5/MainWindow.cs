using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab5
{
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide(); // Скрываем главную форму
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Step1 step1 = new Step1();
            step1.Show();
            this.Hide(); // Скрываем главную форму
        }
    }
}
