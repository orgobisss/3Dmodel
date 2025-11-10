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
    public partial class Step6 : Form
    {
        SWDrawer drawer = new SWDrawer();

        double A;
        double B;
        double C;
        double D;
        double E;
        double F;
        double G;
        double H;
        double I;

        double J = 0.015;

        public Step6(SWDrawer drawer, double A, double B, double C, double D, double E, double F, double G, double H, double I)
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
            this.H = H;
            this.I = I;
        }

        public void draw()
        {
            Body2[] bodies = drawer.getAllBodies();

            //Фаски на боковых стенках
            //drawer.viewBodyFaces(); //метод показал, что нужна грань 12 и 15
            //drawer.viewFaceEdges(12); //метод показал, что нужно ребро 0
            drawer.createChamfers(12, B - I - D, E - H - J, 0);

            //drawer.viewFaceEdges(15); //метод показал, что нужно ребро 2
            drawer.createChamfers(15, B - I - D, E - H - J, 2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            draw();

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

        private void textBoxJ_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxJ.Text, out temp);
            J = temp * 0.001;
        }
    }
}
