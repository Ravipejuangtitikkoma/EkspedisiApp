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
    public partial class FormLogin : Form
    {
        AppDbContext db;

        public FormLogin()
        {
            InitializeComponent();
            db = new AppDbContext();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            try
            {
                if (!db.Users.Any())
                {
                    db.Users.Add(new User { Username = "admin", Password = "123", Role = "Super Admin" });
                    db.Users.Add(new User { Username = "user", Password = "123", Role = "StandardAdmin" });
                    db.SaveChanges();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cek database: " + ex.Message);
            }

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string User = txtUsername.Text.Trim();
                string Pass = txtPassword.Text.Trim();

                //Poin: Invalid
                if (string.IsNullOrEmpty(User) || string.IsNullOrEmpty(Pass))
                {
                    MessageBox.Show("Username dan password yang anda masukkan tidak boleh kosong !", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var akun = db.Users.FirstOrDefault(u => u.Username == User && u.Password == Pass);

                if (akun != null)
                {
                    // Simpan Role ke Session
                    UserSession.Role = akun.Role;
                    MessageBox.Show($"Login Berhasil!\nSelamat datang, {akun.Username} ({akun.Role})", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Pindah ke Form Dashboard (atau form utamamu)
                    FormDashboard fd = new FormDashboard();
                    fd.Show();
                    this.Hide(); // Sembunyikan form login


                }
                else
                {
                    MessageBox.Show("Username atau Password salah!", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }



            }
            catch (Exception ex)
            {
                // Poin: Error koneksi database tertangani
                MessageBox.Show("Gagal terhubung ke server: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
        }
    }
}
