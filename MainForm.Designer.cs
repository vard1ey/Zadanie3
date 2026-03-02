namespace TasksApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnTask1;
        private Button btnTask2;
        private Button btnTask3;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnTask1 = new Button();
            this.btnTask2 = new Button();
            this.btnTask3 = new Button();
            this.lblTitle = new Label();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(50, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 20);
            this.lblTitle.Text = "Выберите задачу:";

            // btnTask1
            this.btnTask1.Location = new System.Drawing.Point(50, 60);
            this.btnTask1.Name = "btnTask1";
            this.btnTask1.Size = new System.Drawing.Size(180, 40);
            this.btnTask1.Text = "Задача 1";
            this.btnTask1.Click += new EventHandler(this.btnTask1_Click);

            // btnTask2
            this.btnTask2.Location = new System.Drawing.Point(50, 110);
            this.btnTask2.Name = "btnTask2";
            this.btnTask2.Size = new System.Drawing.Size(180, 40);
            this.btnTask2.Text = "Задача 2";
            this.btnTask2.Click += new EventHandler(this.btnTask2_Click);

            // btnTask3
            this.btnTask3.Location = new System.Drawing.Point(50, 160);
            this.btnTask3.Name = "btnTask3";
            this.btnTask3.Size = new System.Drawing.Size(180, 40);
            this.btnTask3.Text = "Задача 3";
            this.btnTask3.Click += new EventHandler(this.btnTask3_Click);

            // MainForm
            this.ClientSize = new System.Drawing.Size(284, 231);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnTask1);
            this.Controls.Add(this.btnTask2);
            this.Controls.Add(this.btnTask3);
            this.Text = "Меню задач";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}