namespace EkspedisiApp
{
    partial class FormDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTotalDelivered = new Label();
            lblAvgPaket = new Label();
            label2 = new Label();
            label3 = new Label();
            panelChart = new Panel();
            btnKeKurir = new Button();
            btnPaket = new Button();
            lblTotalPaket = new Label();
            label1 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panel1 = new Panel();
            btnLogout = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTotalDelivered
            // 
            lblTotalDelivered.AutoSize = true;
            lblTotalDelivered.Font = new Font("Segoe UI", 12F);
            lblTotalDelivered.Location = new Point(69, 40);
            lblTotalDelivered.Name = "lblTotalDelivered";
            lblTotalDelivered.Size = new Size(19, 21);
            lblTotalDelivered.TabIndex = 1;
            lblTotalDelivered.Text = "0";
            // 
            // lblAvgPaket
            // 
            lblAvgPaket.AutoSize = true;
            lblAvgPaket.Font = new Font("Segoe UI", 12F);
            lblAvgPaket.Location = new Point(69, 45);
            lblAvgPaket.Name = "lblAvgPaket";
            lblAvgPaket.Size = new Size(19, 21);
            lblAvgPaket.TabIndex = 2;
            lblAvgPaket.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(29, 19);
            label2.Name = "label2";
            label2.Size = new Size(108, 21);
            label2.TabIndex = 4;
            label2.Text = "Average Paket";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(24, 14);
            label3.Name = "label3";
            label3.Size = new Size(112, 21);
            label3.TabIndex = 5;
            label3.Text = "Total Delivered";
            // 
            // panelChart
            // 
            panelChart.BackColor = SystemColors.ControlLightLight;
            panelChart.Location = new Point(70, 195);
            panelChart.Name = "panelChart";
            panelChart.Size = new Size(557, 201);
            panelChart.TabIndex = 7;
            // 
            // btnKeKurir
            // 
            btnKeKurir.Location = new Point(86, 9);
            btnKeKurir.Name = "btnKeKurir";
            btnKeKurir.Size = new Size(119, 23);
            btnKeKurir.TabIndex = 8;
            btnKeKurir.Text = "Kelola Data Kurir";
            btnKeKurir.UseVisualStyleBackColor = true;
            btnKeKurir.Click += btnKeKurir_Click;
            // 
            // btnPaket
            // 
            btnPaket.Location = new Point(291, 9);
            btnPaket.Name = "btnPaket";
            btnPaket.Size = new Size(119, 22);
            btnPaket.TabIndex = 9;
            btnPaket.Text = "Kelola Data Paket";
            btnPaket.UseVisualStyleBackColor = true;
            btnPaket.Click += btnPaket_Click;
            // 
            // lblTotalPaket
            // 
            lblTotalPaket.AutoSize = true;
            lblTotalPaket.Font = new Font("Segoe UI", 12F);
            lblTotalPaket.ForeColor = SystemColors.ActiveCaptionText;
            lblTotalPaket.Location = new Point(70, 40);
            lblTotalPaket.Name = "lblTotalPaket";
            lblTotalPaket.Size = new Size(19, 21);
            lblTotalPaket.TabIndex = 0;
            lblTotalPaket.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(36, 14);
            label1.Name = "label1";
            label1.Size = new Size(83, 21);
            label1.TabIndex = 3;
            label1.Text = "Total Paket";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientActiveCaption;
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(lblTotalPaket);
            groupBox1.ForeColor = SystemColors.ButtonFace;
            groupBox1.Location = new Point(70, 63);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(159, 75);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.GradientActiveCaption;
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(lblTotalDelivered);
            groupBox2.Location = new Point(270, 63);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(159, 75);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.GradientActiveCaption;
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(lblAvgPaket);
            groupBox3.Location = new Point(468, 63);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(159, 75);
            groupBox3.TabIndex = 11;
            groupBox3.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnKeKurir);
            panel1.Controls.Add(btnPaket);
            panel1.Location = new Point(-4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(715, 41);
            panel1.TabIndex = 12;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(490, 9);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(119, 22);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // FormDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(706, 418);
            Controls.Add(panel1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panelChart);
            Name = "FormDashboard";
            Text = "FormDashboard";
            Load += FormDashboard_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Label lblTotalDelivered;
        private Label lblAvgPaket;
        private Label label2;
        private Label label3;
        private Panel panelChart;
        private Button btnKeKurir;
        private Button btnPaket;
        private Label lblTotalPaket;
        private Label label1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel panel1;
        private Button btnLogout;
    }
}