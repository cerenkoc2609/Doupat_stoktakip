using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Digests;

namespace WindowsFormsApp1
{
    public partial class FormStock : Form
    {
        MySqlConnection connection = new MySqlConnection("Server=localhost;Port=3306;Database=doupat_db;User=root;Password=1234;");
        MySqlDataAdapter adapter;
        DataTable dt;

        void data() // Veritabanından verileri çekme
        {
            dt = new DataTable();
            connection.Open();
            adapter = new MySqlDataAdapter("SELECT * FROM kedi_urunleri", connection);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
            connection.Close();
        }

        public FormStock()
        {
            InitializeComponent();
        }

        private void FormStock_Load(object sender, EventArgs e)
        {
            data(); // Form açıldığında verileri getirir
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand("INSERT INTO kedi_urunleri (urun_adi, kategori, fiyat, stok_adedi) VALUES (@urun_adi, @kategori, @fiyat, @stok_adedi)", connection);
                cmd.Parameters.AddWithValue("@urun_adi", textBox1.Text);
                cmd.Parameters.AddWithValue("@kategori", comboBox1.Text);
                cmd.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(textBox2.Text));
                cmd.Parameters.AddWithValue("@stok_adedi", Convert.ToInt32(textBox3.Text));

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Ürün başarıyla eklendi.");
                data(); // Tabloyu yenile
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open) connection.Close();
                MessageBox.Show("Ekleme Hatası: " + ex.Message);
            }
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells[0].Value != null)
                {
                    int secilenId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM kedi_urunleri WHERE id = @id", connection);
                    cmd.Parameters.AddWithValue("@id", secilenId);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Ürün başarıyla silindi.");
                    data(); // Tabloyu yenile
                }
                else
                {
                    MessageBox.Show("Lütfen tablodan silmek istediğiniz ürünü seçin.");
                }
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open) connection.Close();
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
        }

        
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells[0].Value != null)
                {
                    int secilenId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

                    MySqlCommand cmd = new MySqlCommand("UPDATE kedi_urunleri SET urun_adi=@urun_adi, kategori=@kategori, fiyat=@fiyat, stok_adedi=@stok_adedi WHERE id=@id", connection);
                    cmd.Parameters.AddWithValue("@id", secilenId);
                    cmd.Parameters.AddWithValue("@urun_adi", textBox1.Text);
                    cmd.Parameters.AddWithValue("@kategori", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(textBox2.Text));
                    cmd.Parameters.AddWithValue("@stok_adedi", Convert.ToInt32(textBox3.Text));

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Ürün başarıyla güncellendi.");
                    data(); // Tabloyu yenile
                }
                else
                {
                    MessageBox.Show("Lütfen güncellenecek ürünü tablodan seçin.");
                }
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open) connection.Close();
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

       
        private void button5_Click(object sender, EventArgs e)
        {
            data(); // Tabloyu anlık olarak veritabanından tazeleyip listeler
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        // Satıra tıklanınca kutuları dolduran yer
        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells[0].Value != DBNull.Value)
                {
                    textBox1.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                    comboBox1.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                    textBox2.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                    textBox3.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                }
            }
            catch
            {
                // Boş satır korumasıymış
            }
        }

        // Boşa çıkan button4, hata vermemesi için boş kalıyor
        private void button4_Click(object sender, EventArgs e)
        {
        }
    }
}