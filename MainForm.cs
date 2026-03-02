using System;
using System.Windows.Forms;

namespace TasksApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnTask1_Click(object sender, EventArgs e)
        {
            CalculatorSkidok.Form1 form1 = new CalculatorSkidok.Form1();
            form1.Show();
        }

        private void btnTask2_Click(object sender, EventArgs e)
        {
            PassChecker.Form2 form2 = new PassChecker.Form2();
            form2.Show();
        }

        private void btnTask3_Click(object sender, EventArgs e)
        {
            TempConverter.Form3 form3 = new TempConverter.Form3();
            form3.Show();
        }
    }
}