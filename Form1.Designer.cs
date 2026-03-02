namespace CalculatorSkidok
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtSumma;
        private Button btnCalculate;
        private Label lblResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtSumma = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // txtSumma
            // 
            txtSumma.Location = new Point(30, 30);
            txtSumma.Name = "txtSumma";
            txtSumma.Size = new Size(200, 23);
            txtSumma.TabIndex = 2;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(30, 60);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(200, 30);
            btnCalculate.TabIndex = 1;
            btnCalculate.Text = "Рассчитать";
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(30, 100);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(0, 15);
            lblResult.TabIndex = 0;
            // 
            // Form1
            // 
            ClientSize = new Size(284, 161);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(txtSumma);
            Name = "Form1";
            Text = "Калькулятор скидок";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}