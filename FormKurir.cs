using EkspedisiApp.Data;
using EkspedisiApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EkspedisiApp
{
    public partial class FormKurir : Form
    {
        AppDbContext db;
        int selectedKurirId = 0;

        public FormKurir()
        {
            InitializeComponent();
            db = new AppDbContext();
        }

        private void FormKurir_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // FUNGSI TAMPIL DATA (Poin: Tampil daftar kurir & Data realtime)
        private void LoadData()
        {
            dvgKurir.DataSource = db.Couriers.ToList();

            //reset form
            txtNama.Text = "";
            txtNoHp.Text = "";
            txtWilayah.Text = "";
            selectedKurirId = 0;

            btnSimpan.Enabled = true;
            btnUpdate.Enabled = false;


            // ==========================================
            // LOGIKA HAK AKSES (AUTHORIZATION)
            // ==========================================
            if (UserSession.Role == "StandardAdmin")
            {
                btnDelete.Enabled = false;
            }
            else
            {
                btnDelete.Enabled = false; // SuperAdmin: Awalnya mati, baru nyala saat tabel diklik
            }

        }
        // FUNGSI VALIDASI (Poin: Validasi nama, HP angka, min 10 digit, error message)
        private bool ValidasiInput()
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Nama tidak boleh kosong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNoHp.Text))
            {
                MessageBox.Show("No Hp tidak boleh kosong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!txtNoHp.Text.All(char.IsDigit))
            {
                MessageBox.Show("Nomor Hp hanya boleh berisi angka!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (txtNoHp.Text.Length < 10)
            {
                MessageBox.Show("Nomor Hp Minimal 10 digit!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        //fungsi simpan
        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidasiInput()) return;

                var newCourier = new Courier
                {
                    Nama = txtNama.Text,
                    No_Hp = txtNoHp.Text,
                    Wilayah = txtWilayah.Text
                };

                db.Couriers.Add(newCourier);
                db.SaveChanges();//simpan ke database
                MessageBox.Show("Data Berhasil di simpan!", "Sukses");
                LoadData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat menyimpan: " + ex.Message, "Error Server");
            }
        }

        private void dvgKurir_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dvgKurir.Rows[e.RowIndex];
                selectedKurirId = Convert.ToInt32(row.Cells["ID"].Value);
                txtNama.Text = row.Cells["Nama"].Value.ToString();
                txtNoHp.Text = row.Cells["No_Hp"].Value.ToString();
                txtWilayah.Text = row.Cells["Wilayah"].Value?.ToString();

                btnSimpan.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;

                // Hanya hidupkan tombol Delete kalau dia BUKAN StandardAdmin
                if (UserSession.Role != "StandardAdmin")
                {
                    btnDelete.Enabled = true;
                }

            }
        }

        // fungsi update
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidasiInput() || selectedKurirId == 0) return;

                var courier = db.Couriers.Find(selectedKurirId);
                if (courier != null)
                {
                    courier.Nama = txtNama.Text;
                    courier.No_Hp = txtNoHp.Text;
                    courier.Wilayah = txtWilayah.Text;
                    db.SaveChanges();
                    MessageBox.Show("Update data berhasil", "Sukses");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro pada saat update: " + ex.Message, "Error Server");
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedKurirId == 0) return;

                DialogResult dialog = MessageBox.Show("Yakin ingin menghapus data ini ?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialog == DialogResult.Yes)
                {
                    var courier = db.Couriers.Find(selectedKurirId);
                    if (courier != null)
                    {
                        db.Couriers.Remove(courier);
                        db.SaveChanges();
                        MessageBox.Show("Data berhasil dihapus!", "Sukses");
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error pada saat update: " + ex.Message, "Error Server");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNama.Text = "";
            txtNoHp.Text = "";
            txtWilayah.Text = "";

            LoadData();
        }

        private void btnKeDashboard_Click(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnPaket_Click(object sender, EventArgs e)
        {
            FormPaket Paket = new FormPaket();
            Paket.Show();
            this.Hide();
        }
    }
}
