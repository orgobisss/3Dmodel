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
    public partial class Step4 : Form
    {
        SWDrawer drawer = new SWDrawer();

        double A;
        double B;
        double C;
        double D;
        double E;
        double F;

        double G = 0.080;

        public Step4(SWDrawer drawer, double A, double B, double C, double D, double E, double F)
        {
            InitializeComponent();
            this.drawer = drawer;
            this.A = A;
            this.B = B;
            this.C = C;
            this.D = D;
            this.E = E;
            this.F = F;
        }

        public void draw()
        {
            Body2[] bodies = drawer.getAllBodies();

            //Боковые стенки
            //drawer.viewBodyFaces(); //метод показал, что нужна грань 1
            drawer.SelectFaceByIndex(bodies[0], 1);
            drawer.insertSketch(true);
            drawer.createRectangle(A * 0.5, -(B * 0.5), 0, G * 0.5, B * 0.5 - D, 0);
            drawer.createRectangle(-(A * 0.5), -(B * 0.5), 0, -(G * 0.5), B * 0.5 - D, 0);
            drawer.extrude(E - C);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            draw();

            Step5 step5 = new Step5(drawer, A, B, C, D, E, F, G);
            step5.Show();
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

        private void textBoxG_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxG.Text, out temp);
            G = temp * 0.001;
        }
    }
}
