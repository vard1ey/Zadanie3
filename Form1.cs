using System;
using System.Windows.Forms;

namespace CalculatorSkidok
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double summa = Convert.ToDouble(txtSumma.Text);
            double result = CalculateDiscount(summa);
            lblResult.Text = $"Итоговая сумма: {result}";
        }

        private double CalculateDiscount(double summa)
        {
            if (summa < 1000)
                return summa;
            else if (summa <= 5000)
                return summa * 0.95;
            else
                return summa * 0.9;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}