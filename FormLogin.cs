using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormLogin : Form
    {     
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBox2, "Şifre Giriniz");
            toolTip2.SetToolTip(textBox1, "Adınızı Giriniz");

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (textBox1.Text == "ceren" && textBox2.Text == "1234")
            {
               
                MessageBox.Show("Giriş Başarılı Doupat Sistemine Hoş Geldiniz <3", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Formlar arası geçiş 
                FormDashboard anaSayfa = new FormDashboard();
                anaSayfa.Show(); 
                // Bu giriş formunu gizler zaten hide saklamak demekmis^-^
                this.Hide();
            }
            else
            {
                // Hatalı işlem uyarısı
                MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Hatalı girilen yerleri temizler
                textBox1.Clear();
                textBox2.Clear();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}
