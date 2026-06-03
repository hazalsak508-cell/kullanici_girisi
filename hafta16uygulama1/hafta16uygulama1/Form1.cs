using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafta16uygulama1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciadi;
            long parola;
            
            try
            {
                kullaniciadi = textBox1.Text.ToString();
                parola = long.Parse(textBox2.Text.ToString());
                if ( kullaniciadi=="hazal sak")
                {
                  
                    if (parola == 12345)
                    {
                        MessageBox.Show("giriş başarılı");
                    }
                    else
                    {
                        MessageBox.Show("şifre yanlış");
                    }
                }
                else
                {
                    MessageBox.Show("kulllanıcı adı yanlış girdiniz!");
                }
                
               

            }
            catch (Exception)
            {
                MessageBox.Show("şifreniz sadece sayılardan oluşmalıdır.tekrar deneyiniz.");
                textBox2.Text = "";
            }
        }
    }
}
