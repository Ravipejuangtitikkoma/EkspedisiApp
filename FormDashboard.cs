using EkspedisiApp.Data;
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
using System.Windows.Forms.DataVisualization.Charting;

namespace EkspedisiApp
{
    public partial class FormDashboard : Form
    {
        AppDbContext db;
        public FormDashboard()
        {
            InitializeComponent();
            db = new AppDbContext();
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            LoadDashboard();
        }
        private void LoadDashboard()
        {
            try
            {
                //hitung total paket
                int totalPaket = db.Shipments.Count();
                lblTotalPaket.Text = totalPaket.ToString();


                int totalDelivered = db.Shipments.Count(s => s.Status == "Delivered");
                lblTotalDelivered.Text = totalDelivered.ToString();

                int totalKurir = db.Couriers.Count();
                double avgPaket = 0;
                if (totalKurir > 0)
                {
                    avgPaket = (double)totalPaket / totalKurir;

                }
                lblAvgPaket.Text = Math.Round(avgPaket, 2).ToString();


                var chartData = db.Shipments
                    .Include(s => s.Courier)
                    .Where(s => s.Status == "Delivered")
                    .ToList()
                    .GroupBy(s => s.Courier != null ? s.Courier.Nama : "Tanpa kurir")
                    .Select(g => new
                    {
                        NamaKurir = g.Key,
                        Jumlah = g.Count()
                    }).ToList();

                // ==========================================
                // 3. TRIK MEMBUAT CHART TANPA TOOLBOX
                // ==========================================
                Chart chartKurir = new Chart();
                chartKurir.Dock = DockStyle.Fill; // Agar chart memenuhi ukuran Panel

                // Buat area gambar (wajib ada)
                ChartArea chartArea = new ChartArea();
                chartKurir.ChartAreas.Add(chartArea);

                // Buat data series-nya
                Series series = new Series("Total Delivered");
                series.ChartType = SeriesChartType.Column; // Diagram Batang
                series.IsValueShownAsLabel = true; // Tampilkan angka di pucuk grafik
                chartKurir.Series.Add(series);

                // Masukkan data kurir ke batang chart
                foreach (var item in chartData)
                {
                    series.Points.AddXY(item.NamaKurir, item.Jumlah);
                }

                // Masukkan chart yang sudah jadi ke dalam Panel di layar
                panelChart.Controls.Clear();
                panelChart.Controls.Add(chartKurir);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat memuat Dashboard: " + ex.Message, "Error");
            }



        }

        private void btnKeKurir_Click(object sender, EventArgs e)
        {
            FormKurir kurir = new FormKurir();
            kurir.Show();
            this.Hide();

        }

        private void btnPaket_Click(object sender, EventArgs e)
        {
            FormPaket paket = new FormPaket();
            paket.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormLogin login = new FormLogin();
            login.Show();
            this.Hide();

        }
    }
}

