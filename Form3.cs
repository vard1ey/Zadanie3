using System;
using System.Windows.Forms;

namespace TempConverter
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnToFahrenheit_Click(object sender, EventArgs e)
        {
            double celsius = Convert.ToDouble(txtCelsius.Text);
            double fahrenheit = CelsiusToFahrenheit(celsius);
            txtFahrenheit.Text = fahrenheit.ToString();
        }

        private void btnToCelsius_Click(object sender, EventArgs e)
        {
            double fahrenheit = Convert.ToDouble(txtFahrenheit.Text);
            double celsius = FahrenheitToCelsius(fahrenheit);
            txtCelsius.Text = celsius.ToString();
        }

        private double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        private double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
    }
}