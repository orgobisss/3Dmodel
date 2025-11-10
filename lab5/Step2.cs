using SolidWorks.Interop.sldworks;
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
    public partial class Step2 : Form
    {
        SWDrawer drawer = new SWDrawer();

        double A;
        double B;
        double C;

        double D = 0.025;
        double E = 0.100;

        public Step2(SWDrawer drawer, double A, double B, double C)
        {
            InitializeComponent();
            this.drawer = drawer;
            this.A = A;
            this.B = B;
            this.C = C;
        }

        public void draw()
        {
            Body2[] bodies = drawer.getAllBodies();

            //Задняя стенка
            //drawer.viewBodyFaces(); метод показал, что нужна грань 4
            drawer.SelectFaceByIndex(bodies[0], 4);
            drawer.insertSketch(true);
            drawer.createCenterRectangle(0, B * 0.5 - D * 0.5, 0, A * 0.5, B * 0.5, 0);
            drawer.extrude(E - C);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            draw();

            Step3 step3 = new Step3(drawer, A, B, C, D, E);
            step3.Show();
            this.Close();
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

        private void textBoxD_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxD.Text, out temp);
            D = temp * 0.001;
        }

        private void textBoxE_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxE.Text, out temp);
            E = temp * 0.001;
        }
    }
}
