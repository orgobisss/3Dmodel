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
    public partial class Step3 : Form
    {
        SWDrawer drawer = new SWDrawer();

        double A;
        double B;
        double C;
        double D;
        double E;

        double F = 0.060;

        public Step3(SWDrawer drawer, double A, double B, double C, double D, double E)
        {
            InitializeComponent();
            this.drawer = drawer;
            this.A = A;
            this.B = B;
            this.C = C;
            this.D = D;
            this.E = E;
        }

        public void draw()
        {
            Body2[] bodies = drawer.getAllBodies();

            //Вырез задний
            //drawer.viewBodyFaces(); метод показал, что нужна грань 2
            drawer.SelectFaceByIndex(bodies[0], 2);
            drawer.insertSketch(true);
            drawer.createCircleByRadius(0, E, 0, F * 0.5);
            drawer.cutHole(HoleType.CUT_THROUGH);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            draw();

            Step4 step4 = new Step4(drawer, A, B, C, D, E, F);
            step4.Show();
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

        private void textBoxF_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxF.Text, out temp);
            F = temp * 0.001;
        }
    }
}
