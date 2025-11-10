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
    public partial class Step5 : Form
    {
        SWDrawer drawer = new SWDrawer();

        double A;
        double B;
        double C;
        double D;
        double E;
        double F;
        double G;

        double H = 0.030;
        double I = 0.020;

        public Step5(SWDrawer drawer, double A, double B, double C, double D, double E, double F, double G)
        {
            InitializeComponent();
            this.drawer = drawer;
            this.A = A;
            this.B = B;
            this.C = C;
            this.D = D;
            this.E = E;
            this.F = F;
            this.G = G;
        }

        public void draw()
        {
            Body2[] bodies = drawer.getAllBodies();

            //Вырез боковых стенок
            //drawer.viewBodyFaces(); метод показал, что нужна грань 5
            drawer.SelectFaceByIndex(bodies[0], 5);
            drawer.insertSketch(true);
            drawer.createRectangle(B * 0.5, E, 0, B * 0.5 - I, H, 0);
            drawer.cutHole(HoleType.CUT_THROUGH);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            draw();

            Step6 step6 = new Step6(drawer, A, B, C, D, E, F, G, H, I);
            step6.Show();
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

        private void textBoxH_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxH.Text, out temp);
            H = temp * 0.001;
        }

        private void textBoxI_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxI.Text, out temp);
            I = temp * 0.001;
        }
    }
}
