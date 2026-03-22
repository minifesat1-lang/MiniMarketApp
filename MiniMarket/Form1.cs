using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniMarket

{
    public partial class Form1 : Form
    {
        List<Urun> urunler = new List<Urun>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void ekle_button_Click(object sender, EventArgs e)
        {
            UrunEkle();


        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void UrunEkle()
        {

            if ((textBox1.Text == "") || (textBox2.Text == "") || (textBox3.Text == ("")) || (textBox4.Text == ""))
            {
                MessageBox.Show("Lütfen Tüm Alanlarý Doldurunuz...");
                return;
            }

            double fiyat;
            int stok;

            if (!double.TryParse(textBox3.Text, out fiyat))
            {
                MessageBox.Show(fiyat_text.Text + " Kýsmýna ütfen sayý yazýnýz...");
                return;
            }
            if (!Int32.TryParse(textBox4.Text, out stok))
            {
                MessageBox.Show(stok_text.Text + " Kýsmýna ütfen sayý yazýnýz...");
                return;
            }

            Urun u = new Urun();

            u.Ad = textBox1.Text;
            u.Katergori = textBox2.Text;
            u.Fiyat = Convert.ToDouble(textBox3.Text);
            u.Stok = Convert.ToInt32(textBox4.Text);
            urunler.Add(u);
            urunler_dgv.DataSource = null;
            urunler_dgv.DataSource = urunler;

        }

        private void sil_button_Click(object sender, EventArgs e)
        {
            if (urunler_dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silinecek Ürün Yok" + " ,Veya dizinin solundaki Ok tuþuna basýp sile basýn");
                return;

            }
            int SecilenIndex = urunler_dgv.SelectedRows[0].Index;
            urunler.RemoveAt(SecilenIndex);
            urunler_dgv.DataSource = null;
            urunler_dgv.DataSource = urunler;
        }

        private void urunler_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = urunler_dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
                textBox2.Text = urunler_dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
                textBox3.Text = urunler_dgv.Rows[e.RowIndex].Cells[2].Value.ToString();
                textBox4.Text = urunler_dgv.Rows[e.RowIndex].Cells[3].Value.ToString();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (urunler_dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir ürün seçin ve sonra tekrardan deðerini girip güncelleye basýn");
                return;
            }

            int index = urunler_dgv.SelectedRows[0].Index;

            urunler[index].Ad = textBox1.Text;
            urunler[index].Katergori = textBox2.Text;
            double fiyat;
            int stok;

            if (!double.TryParse(textBox3.Text, out fiyat))
            {
                MessageBox.Show(fiyat_text.Text + " Kýsmýna ütfen sayý yazýnýz...");
                return;
            }
            if (!Int32.TryParse(textBox4.Text, out stok))
            {
                MessageBox.Show(stok_text.Text + " Kýsmýna ütfen sayý yazýnýz...");
                return;
            }
            urunler[index].Fiyat = Convert.ToDouble(textBox3.Text);
            urunler[index].Stok = Convert.ToInt32(textBox4.Text);

            urunler_dgv.DataSource = null;
            urunler_dgv.DataSource = urunler;
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string aranan = textBox5.Text.ToLower();

            var filtreli = urunler
                .Where(x => x.Ad.ToLower().Contains(aranan)
                         || x.Katergori.ToLower().Contains(aranan))
                .ToList();

            urunler_dgv.DataSource = null;
            urunler_dgv.DataSource = filtreli;
        }
    }
}
