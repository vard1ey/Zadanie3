using System;
using System.Windows.Forms;

namespace PassChecker
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            bool lengthOk = CheckPassLength(password);
            bool digitsOk = CheckPassDigits(password);
            string strength = ShowPassStrength(password);

            lblResult.Text = $"Длина: {lengthOk}\nЦифры: {digitsOk}\nНадежность: {strength}";
        }

        private bool CheckPassLength(string password)
        {
            return password.Length >= 8;
        }

        private bool CheckPassDigits(string password)
        {
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                    return true;
            }
            return false;
        }

        private string ShowPassStrength(string password)
        {
            bool lengthOk = CheckPassLength(password);
            bool digitsOk = CheckPassDigits(password);

            if (lengthOk && digitsOk)
                return "Надёжный";
            else if (lengthOk || digitsOk)
                return "Средний";
            else
                return "Слабый";
        }
    }
}