using EkspedisiApp.Data;
using EkspedisiApp.Models;
using Microsoft.EntityFrameworkCore;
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
    public partial class FormPaket : Form
    {
        AppDbContext db;
        public FormPaket()
        {
            InitializeComponent();
            db = new AppDbContext();
            

        }

        private void FormPaket_Load(object sender, EventArgs e)
        {
            cmdFilterStatus.Items.AddRange(new string[] { "Semua Status", "Pending", "In Progress", "Delivered" });
            cmdFilterStatus.SelectedIndex = 0;// Set default ke Semua Status

            cmdPilihStatus.Items.AddRange(new string[] { "Pending", "In Progress", "Delivered" });
            cmdPilihStatus.SelectedIndex = 0;

            cmdPilihKurir.DataSource = db.Couriers.ToList();
            cmdPilihKurir.DisplayMember = "Nama";
            cmdPilihKurir.ValueMember = "ID";

            LoadDataPaket();

        }

        private void LoadDataPaket()
        {
            var query = db.Shipments.Include(s => s.Courier).AsQueryable();

            //pencarian berdasarkan Nama penerima
            string keyword = txtCari.Text.Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(s => s.Nama_Penerima.Contains(keyword));
            }

            //Filter berdasarkan status
            string statusFilter = cmdFilterStatus.Text;
            if (statusFilter != "Semua Status" && !string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(s => s.Status == statusFilter);
            }

            // PROYEKSI (Pilih kolom yang tampil di DataGrid, buktikan JOIN berhasil!)
            var result = query.Select(s => new
            {
                s.ID,
                s.Resi,
                s.Nama_Penerima,
                Nama_Kurir = s.Courier.Nama, // INI BUKTI JOIN-NYA MUNCUL DI TABEL
                s.Status

            }).ToList();

            //memasukkan hasil ke datagried view
            dvdPaket.DataSource = result;

        }
        // ========================================================
        // EVENT UNTUK MEMBUATNYA "REALTIME"
        // ========================================================

        // Poin: Searching realtime & tidak error saat pencarian

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            LoadDataPaket();
        }

        private void cmdFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataPaket();
        }

        // ========================================================
        // FUNGSI SIMPAN (Untuk ngetes datanya masuk)
        // ========================================================


        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                var newShipment = new Shipment
                {
                    Resi = txtResi.Text,
                    Nama_Penerima = txtNamaPenerima.Text,
                    Status = cmdPilihStatus.Text,
                    Courier_ID = Convert.ToInt32(cmdPilihKurir.SelectedValue)
                };

                db.Shipments.Add(newShipment);
                db.SaveChanges();
                MessageBox.Show("Paket berhasil di tambah", "Sukses");

                txtResi.Text = "";
                txtNamaPenerima.Text = "";
                LoadDataPaket();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro : " + ex.Message);
            }

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FormDashboard dash = new FormDashboard();
            dash.Show();
            this.Hide();
        }

        private void btnKurir_Click(object sender, EventArgs e)
        {
            FormKurir kurir = new FormKurir();
            kurir.Show();
            this.Hide();
        }
    }
}
