namespace TempConverter
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtCelsius;
        private TextBox txtFahrenheit;
        private Button btnToFahrenheit;
        private Button btnToCelsius;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCelsius = new TextBox();
            this.txtFahrenheit = new TextBox();
            this.btnToFahrenheit = new Button();
            this.btnToCelsius = new Button();
            this.SuspendLayout();

            // txtCelsius
            this.txtCelsius.Location = new System.Drawing.Point(30, 30);
            this.txtCelsius.Name = "txtCelsius";
            this.txtCelsius.Size = new System.Drawing.Size(100, 20);

            // txtFahrenheit
            this.txtFahrenheit.Location = new System.Drawing.Point(30, 60);
            this.txtFahrenheit.Name = "txtFahrenheit";
            this.txtFahrenheit.Size = new System.Drawing.Size(100, 20);

            // btnToFahrenheit
            this.btnToFahrenheit.Location = new System.Drawing.Point(140, 28);
            this.btnToFahrenheit.Name = "btnToFahrenheit";
            this.btnToFahrenheit.Size = new System.Drawing.Size(100, 23);
            this.btnToFahrenheit.Text = "> °F";
            this.btnToFahrenheit.Click += new EventHandler(this.btnToFahrenheit_Click);

            // btnToCelsius
            this.btnToCelsius.Location = new System.Drawing.Point(140, 58);
            this.btnToCelsius.Name = "btnToCelsius";
            this.btnToCelsius.Size = new System.Drawing.Size(100, 23);
            this.btnToCelsius.Text = "> °C";
            this.btnToCelsius.Click += new EventHandler(this.btnToCelsius_Click);

            // Form3
            this.ClientSize = new System.Drawing.Size(284, 121);
            this.Controls.Add(this.btnToCelsius);
            this.Controls.Add(this.btnToFahrenheit);
            this.Controls.Add(this.txtFahrenheit);
            this.Controls.Add(this.txtCelsius);
            this.Text = "Термометр";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}