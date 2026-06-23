namespace EkspedisiApp
{
    partial class FormPaket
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
            txtCari = new TextBox();
            label1 = new Label();
            label2 = new Label();
            cmdFilterStatus = new ComboBox();
            dvdPaket = new DataGridView();
            txtResi = new TextBox();
            txtNamaPenerima = new TextBox();
            cmdPilihStatus = new ComboBox();
            cmdPilihKurir = new ComboBox();
            btnSimpan = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label3 = new Label();
            btnKurir = new Button();
            btnDashboard = new Button();
            ((System.ComponentModel.ISupportInitialize)dvdPaket).BeginInit();
            SuspendLayout();
            // 
            // txtCari
            // 
            txtCari.Location = new Point(25, 114);
            txtCari.Name = "txtCari";
            txtCari.Size = new Size(120, 23);
            txtCari.TabIndex = 0;
            txtCari.TextChanged += txtCari_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label1.Location = new Point(64, 72);
            label1.Name = "label1";
            label1.Size = new Size(49, 24);
            label1.TabIndex = 2;
            label1.Text = "Cari";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label2.Location = new Point(25, 168);
            label2.Name = "label2";
            label2.Size = new Size(120, 24);
            label2.TabIndex = 3;
            label2.Text = "Filter Status";
            // 
            // cmdFilterStatus
            // 
            cmdFilterStatus.FormattingEnabled = true;
            cmdFilterStatus.Location = new Point(24, 210);
            cmdFilterStatus.Name = "cmdFilterStatus";
            cmdFilterStatus.Size = new Size(121, 23);
            cmdFilterStatus.TabIndex = 4;
            cmdFilterStatus.SelectedIndexChanged += cmdFilterStatus_SelectedIndexChanged;
            // 
            // dvdPaket
            // 
            dvdPaket.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvdPaket.Location = new Point(241, 244);
            dvdPaket.Name = "dvdPaket";
            dvdPaket.Size = new Size(648, 185);
            dvdPaket.TabIndex = 5;
            // 
            // txtResi
            // 
            txtResi.Location = new Point(313, 114);
            txtResi.Name = "txtResi";
            txtResi.Size = new Size(126, 23);
            txtResi.TabIndex = 6;
            // 
            // txtNamaPenerima
            // 
            txtNamaPenerima.Location = new Point(463, 114);
            txtNamaPenerima.Name = "txtNamaPenerima";
            txtNamaPenerima.Size = new Size(126, 23);
            txtNamaPenerima.TabIndex = 7;
            // 
            // cmdPilihStatus
            // 
            cmdPilihStatus.FormattingEnabled = true;
            cmdPilihStatus.Location = new Point(749, 114);
            cmdPilihStatus.Name = "cmdPilihStatus";
            cmdPilihStatus.Size = new Size(121, 23);
            cmdPilihStatus.TabIndex = 8;
            // 
            // cmdPilihKurir
            // 
            cmdPilihKurir.FormattingEnabled = true;
            cmdPilihKurir.Location = new Point(609, 114);
            cmdPilihKurir.Name = "cmdPilihKurir";
            cmdPilihKurir.Size = new Size(121, 23);
            cmdPilihKurir.TabIndex = 9;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(562, 184);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(75, 23);
            btnSimpan.TabIndex = 10;
            btnSimpan.Text = "Add";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.Location = new Point(355, 92);
            label4.Name = "label4";
            label4.Size = new Size(40, 19);
            label4.TabIndex = 12;
            label4.Text = "Resi";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label5.Location = new Point(470, 92);
            label5.Name = "label5";
            label5.Size = new Size(116, 19);
            label5.TabIndex = 13;
            label5.Text = "Nama Penerima";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label6.Location = new Point(464, 92);
            label6.Name = "label6";
            label6.Size = new Size(0, 19);
            label6.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label7.Location = new Point(769, 92);
            label7.Name = "label7";
            label7.Size = new Size(84, 19);
            label7.TabIndex = 15;
            label7.Text = "Pilih Status";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label3.Location = new Point(632, 92);
            label3.Name = "label3";
            label3.Size = new Size(78, 19);
            label3.TabIndex = 16;
            label3.Text = "Pilih Kurir";
            // 
            // btnKurir
            // 
            btnKurir.Location = new Point(38, 310);
            btnKurir.Name = "btnKurir";
            btnKurir.Size = new Size(119, 22);
            btnKurir.TabIndex = 18;
            btnKurir.Text = "Kelola Data Kurir";
            btnKurir.UseVisualStyleBackColor = true;
            btnKurir.Click += btnKurir_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(38, 281);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(119, 23);
            btnDashboard.TabIndex = 17;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // FormPaket
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(922, 450);
            Controls.Add(btnKurir);
            Controls.Add(btnDashboard);
            Controls.Add(label3);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnSimpan);
            Controls.Add(cmdPilihKurir);
            Controls.Add(cmdPilihStatus);
            Controls.Add(txtNamaPenerima);
            Controls.Add(txtResi);
            Controls.Add(dvdPaket);
            Controls.Add(cmdFilterStatus);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtCari);
            Name = "FormPaket";
            Text = "FormPaket";
            Load += FormPaket_Load;
            ((System.ComponentModel.ISupportInitialize)dvdPaket).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCari;
        private Label label1;
        private Label label2;
        private ComboBox cmdFilterStatus;
        private DataGridView dvdPaket;
        private TextBox txtResi;
        private TextBox txtNamaPenerima;
        private ComboBox cmdPilihStatus;
        private ComboBox cmdPilihKurir;
        private Button btnSimpan;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label3;
        private Button btnKurir;
        private Button btnDashboard;
    }
}