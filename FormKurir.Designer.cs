namespace EkspedisiApp
{
    partial class FormKurir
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNama = new TextBox();
            txtNoHp = new TextBox();
            txtWilayah = new TextBox();
            label4 = new Label();
            btnSimpan = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dvgKurir = new DataGridView();
            btnClear = new Button();
            btnPaket = new Button();
            btnKeDashboard = new Button();
            ((System.ComponentModel.ISupportInitialize)dvgKurir).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label1.Location = new Point(355, 74);
            label1.Name = "label1";
            label1.Size = new Size(64, 24);
            label1.TabIndex = 0;
            label1.Text = "Nama";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label2.Location = new Point(568, 74);
            label2.Name = "label2";
            label2.Size = new Size(68, 24);
            label2.TabIndex = 1;
            label2.Text = "No Hp";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label3.Location = new Point(766, 74);
            label3.Name = "label3";
            label3.Size = new Size(83, 24);
            label3.TabIndex = 2;
            label3.Text = "Wilayah";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(312, 111);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(143, 23);
            txtNama.TabIndex = 3;
            // 
            // txtNoHp
            // 
            txtNoHp.Location = new Point(530, 111);
            txtNoHp.Name = "txtNoHp";
            txtNoHp.Size = new Size(143, 23);
            txtNoHp.TabIndex = 4;
            // 
            // txtWilayah
            // 
            txtWilayah.Location = new Point(741, 111);
            txtWilayah.Name = "txtWilayah";
            txtWilayah.Size = new Size(143, 23);
            txtWilayah.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(544, 19);
            label4.Name = "label4";
            label4.Size = new Size(138, 32);
            label4.TabIndex = 6;
            label4.Text = "Form Kurir";
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(329, 174);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(100, 30);
            btnSimpan.TabIndex = 7;
            btnSimpan.Text = "Add";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(483, 174);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 30);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(631, 174);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 30);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dvgKurir
            // 
            dvgKurir.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgKurir.Location = new Point(292, 234);
            dvgKurir.Name = "dvgKurir";
            dvgKurir.Size = new Size(614, 204);
            dvgKurir.TabIndex = 10;
            dvgKurir.CellClick += dvgKurir_CellClick;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(775, 174);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnPaket
            // 
            btnPaket.Location = new Point(42, 154);
            btnPaket.Name = "btnPaket";
            btnPaket.Size = new Size(119, 22);
            btnPaket.TabIndex = 13;
            btnPaket.Text = "Kelola Data Paket";
            btnPaket.UseVisualStyleBackColor = true;
            btnPaket.Click += btnPaket_Click;
            // 
            // btnKeDashboard
            // 
            btnKeDashboard.Location = new Point(42, 125);
            btnKeDashboard.Name = "btnKeDashboard";
            btnKeDashboard.Size = new Size(119, 23);
            btnKeDashboard.TabIndex = 12;
            btnKeDashboard.Text = "Dashboard";
            btnKeDashboard.UseVisualStyleBackColor = true;
            btnKeDashboard.Click += btnKeDashboard_Click;
            // 
            // FormKurir
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 450);
            Controls.Add(btnPaket);
            Controls.Add(btnKeDashboard);
            Controls.Add(btnClear);
            Controls.Add(dvgKurir);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnSimpan);
            Controls.Add(label4);
            Controls.Add(txtWilayah);
            Controls.Add(txtNoHp);
            Controls.Add(txtNama);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormKurir";
            Text = "FormKurir";
            Load += FormKurir_Load;
            ((System.ComponentModel.ISupportInitialize)dvgKurir).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNama;
        private TextBox txtNoHp;
        private TextBox txtWilayah;
        private Label label4;
        private Button btnSimpan;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dvgKurir;
        private Button btnClear;
        private Button btnPaket;
        private Button btnKeDashboard;
    }
}