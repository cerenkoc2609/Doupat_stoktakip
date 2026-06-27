using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // MySQL kütüphanesini ekledik

namespace WindowsFormsApp1
{
    public partial class FormDashboard : Form
    {
        // Veritabanı bağlantı adresi
        MySqlConnection connection = new MySqlConnection("Server=localhost;Port=3306;Database=doupat_db;User=root;Password=1234;");

        public FormDashboard()
        {
            InitializeComponent();
        }

        // Dashboard formu her açıldığında verileri veritabanından taze çekermiş
        private void FormDashboard_Load(object sender, EventArgs e)
        {
            DashboardVerileriniGuncelle();
        }

        // Sayıları hesaplayıp label'lara yazdıran metot
        private void DashboardVerileriniGuncelle()
        {
            try
            {
                connection.Open();

                // 1. Ürün Çeşidini Sayma (label2 için)
                string queryToplam = "SELECT COUNT(*) FROM kedi_urunleri";
                MySqlCommand cmdToplam = new MySqlCommand(queryToplam, connection);
                int toplamUrun = Convert.ToInt32(cmdToplam.ExecuteScalar());
                label2.Text = toplamUrun.ToString(); // 10 yazan kutucuğa dinamik sayı bağlandı

                // 2. Kritik Stoktaki Ürünleri Sayma (label4 için - Stoğu 5 ve altı olanlar)
                string queryKritik = "SELECT COUNT(*) FROM kedi_urunleri WHERE stok_adedi <= 5";
                MySqlCommand cmdKritik = new MySqlCommand(queryKritik, connection);
                int kritikStok = Convert.ToInt32(cmdKritik.ExecuteScalar());
                label4.Text = kritikStok.ToString(); // 9 yazan kutucuğa dinamik sayı bağlandı

                connection.Close();
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open) connection.Close();
                MessageBox.Show("Dashboard verileri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        // Stok Yönetim Paneline Git Butonu (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            FormStock stokSayfasi = new FormStock();
            stokSayfasi.Show();
            this.Hide();
        }
    }
}