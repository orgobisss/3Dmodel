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
    public partial class Form1 : Form
    {
        SWDrawer drawer = new SWDrawer();

        double A = 0.110;
        double B = 0.085;
        double C = 0.020;
        double D = 0.025;
        double E = 0.100;
        double F = 0.060;
        double G = 0.080;
        double H = 0.030;
        double I = 0.020;
        double J = 0.015;

        public Form1()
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

            Body2[] bodies = drawer.getAllBodies();

            //Задняя стенка
            //drawer.viewBodyFaces(); метод показал, что нужна грань 4
            drawer.SelectFaceByIndex(bodies[0], 4);
            drawer.insertSketch(true);
            drawer.createCenterRectangle(0, B * 0.5 - D * 0.5, 0, A * 0.5, B * 0.5, 0);
            drawer.extrude(E - C);

            //Вырез задний
            //drawer.viewBodyFaces(); метод показал, что нужна грань 2
            drawer.SelectFaceByIndex(bodies[0], 2);
            drawer.insertSketch(true);
            drawer.createCircleByRadius(0, E, 0, F * 0.5);
            drawer.cutHole(HoleType.CUT_THROUGH);

            //Боковые стенки
            //drawer.viewBodyFaces(); //метод показал, что нужна грань 1
            drawer.SelectFaceByIndex(bodies[0], 1);
            drawer.insertSketch(true);
            drawer.createRectangle(A * 0.5, -(B * 0.5), 0, G * 0.5, B * 0.5 - D, 0);
            drawer.createRectangle(-(A * 0.5), -(B * 0.5), 0, -(G * 0.5), B * 0.5 - D, 0);
            drawer.extrude(E - C);

            //Вырез боковых стенок
            //drawer.viewBodyFaces(); метод показал, что нужна грань 5
            drawer.SelectFaceByIndex(bodies[0], 5);
            drawer.insertSketch(true);
            drawer.createRectangle(B * 0.5, E, 0, B * 0.5 - I, H, 0);
            drawer.cutHole(HoleType.CUT_THROUGH);

            //Фаски на боковых стенках
            //drawer.viewBodyFaces(); //метод показал, что нужна грань 12 и 15
            //drawer.viewFaceEdges(12); //метод показал, что нужно ребро 0
            drawer.createChamfers(12, B - I - D, E - H - J, 0);

            //drawer.viewFaceEdges(15); //метод показал, что нужно ребро 2
            drawer.createChamfers(15, B - I - D, E - H - J, 2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            drawer.init();
            drawer.newProject(DocumentType.PART);

            draw();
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

        private void textBoxF_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxF.Text, out temp);
            F = temp * 0.001;
        }

        private void textBoxG_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxG.Text, out temp);
            G = temp * 0.001;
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

        private void textBoxJ_TextChanged(object sender, EventArgs e)
        {
            double temp;
            double.TryParse(textBoxJ.Text, out temp);
            J = temp * 0.001;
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
    }
}
