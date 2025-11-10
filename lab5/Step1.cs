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
    public partial class Step1 : Form
    {
        SWDrawer drawer = new SWDrawer();

        double A = 0.110;
        double B = 0.085;
        double C = 0.020;

        public Step1()
        {
            InitializeComponent();
        }

        public void draw()
        {
            //Основание
            drawer.selectDefaultPlane(DefaultPlaneName.TOP);
            drawer.insertSketch(true);
            drawer.createCenterRectangle(0, 0, 0, A * 0.5, B * 0.5, 0);
            drawer.extrude(C);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            drawer.init();
            drawer.newProject(DocumentType.PART);

            draw();

            Step2 step2 = new Step2(drawer, A, B, C);
            step2.Show();
            this.Close(); // Скрываем главную форму
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Находим главную форму и показываем её
            foreach (Form form in Application.OpenForms)
            {
                if (form is MainWindow)
                {
                    form.Show();
                    break;
                }
            }
            this.Close();
        }

        private void textBoxA_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxA.Text, out temp);
            A = temp * 0.001;
        }

        private void textBoxB_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxB.Text, out temp);
            B = temp * 0.001;
        }

        private void textBoxC_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxC.Text, out temp);
            C = temp * 0.001;
        }
    }
}
