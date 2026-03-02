namespace PassChecker
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPassword;
        private Button btnCheck;
        private Label lblResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPassword = new TextBox();
            this.btnCheck = new Button();
            this.lblResult = new Label();
            this.SuspendLayout();

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(30, 30);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(200, 20);

            // btnCheck
            this.btnCheck.Location = new System.Drawing.Point(30, 60);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(200, 30);
            this.btnCheck.Text = "Проверить";
            this.btnCheck.Click += new EventHandler(this.btnCheck_Click);

            // lblResult
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(30, 100);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 13);

            // Form2
            this.ClientSize = new System.Drawing.Size(284, 161);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.txtPassword);
            this.Text = "Проверка пароля";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}