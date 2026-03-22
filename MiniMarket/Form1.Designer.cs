namespace MiniMarket
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            urunadi_text = new Label();
            kategori_text = new Label();
            fiyat_text = new Label();
            stok_text = new Label();
            ekle_button = new Button();
            urunler_dgv = new DataGridView();
            sil_button = new Button();
            guncelle_button = new Button();
            textBox5 = new TextBox();
            urunarat_button = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)urunler_dgv).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(83, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(201, 23);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(83, 41);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(201, 23);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(83, 70);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(201, 23);
            textBox3.TabIndex = 2;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(83, 99);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(201, 23);
            textBox4.TabIndex = 3;
            // 
            // urunadi_text
            // 
            urunadi_text.AutoSize = true;
            urunadi_text.Location = new Point(26, 15);
            urunadi_text.Name = "urunadi_text";
            urunadi_text.Size = new Size(54, 15);
            urunadi_text.TabIndex = 4;
            urunadi_text.Text = "Ürün Adı";
            urunadi_text.Click += label1_Click;
            // 
            // kategori_text
            // 
            kategori_text.AutoSize = true;
            kategori_text.Location = new Point(26, 44);
            kategori_text.Name = "kategori_text";
            kategori_text.Size = new Size(51, 15);
            kategori_text.TabIndex = 5;
            kategori_text.Text = "Kategori";
            // 
            // fiyat_text
            // 
            fiyat_text.AutoSize = true;
            fiyat_text.Location = new Point(26, 73);
            fiyat_text.Name = "fiyat_text";
            fiyat_text.Size = new Size(32, 15);
            fiyat_text.TabIndex = 6;
            fiyat_text.Text = "Fiyat";
            // 
            // stok_text
            // 
            stok_text.AutoSize = true;
            stok_text.Location = new Point(26, 102);
            stok_text.Name = "stok_text";
            stok_text.Size = new Size(30, 15);
            stok_text.TabIndex = 7;
            stok_text.Text = "Stok";
            // 
            // ekle_button
            // 
            ekle_button.Location = new Point(26, 128);
            ekle_button.Name = "ekle_button";
            ekle_button.Size = new Size(75, 23);
            ekle_button.TabIndex = 8;
            ekle_button.Text = "Ekle";
            ekle_button.UseVisualStyleBackColor = true;
            ekle_button.Click += ekle_button_Click;
            // 
            // urunler_dgv
            // 
            urunler_dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            urunler_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            urunler_dgv.Location = new Point(316, 12);
            urunler_dgv.Name = "urunler_dgv";
            urunler_dgv.Size = new Size(519, 355);
            urunler_dgv.TabIndex = 9;
            urunler_dgv.CellContentClick += urunler_dgv_CellContentClick;
            // 
            // sil_button
            // 
            sil_button.Location = new Point(107, 128);
            sil_button.Name = "sil_button";
            sil_button.Size = new Size(75, 23);
            sil_button.TabIndex = 10;
            sil_button.Text = "Sil";
            sil_button.UseVisualStyleBackColor = true;
            sil_button.Click += sil_button_Click;
            // 
            // guncelle_button
            // 
            guncelle_button.Location = new Point(188, 128);
            guncelle_button.Name = "guncelle_button";
            guncelle_button.Size = new Size(96, 23);
            guncelle_button.TabIndex = 11;
            guncelle_button.Text = "Güncelle";
            guncelle_button.UseVisualStyleBackColor = true;
            guncelle_button.Click += button1_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(56, 235);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(177, 23);
            textBox5.TabIndex = 12;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // urunarat_button
            // 
            urunarat_button.Location = new Point(94, 264);
            urunarat_button.Name = "urunarat_button";
            urunarat_button.Size = new Size(102, 34);
            urunarat_button.TabIndex = 14;
            urunarat_button.Text = "Ürün Arat";
            urunarat_button.UseVisualStyleBackColor = true;
            urunarat_button.Click += button1_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(107, 217);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 15;
            label1.Text = "Ürün aratma";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(847, 384);
            Controls.Add(label1);
            Controls.Add(urunarat_button);
            Controls.Add(textBox5);
            Controls.Add(guncelle_button);
            Controls.Add(sil_button);
            Controls.Add(urunler_dgv);
            Controls.Add(ekle_button);
            Controls.Add(stok_text);
            Controls.Add(fiyat_text);
            Controls.Add(kategori_text);
            Controls.Add(urunadi_text);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Mini Market Stok Takip";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)urunler_dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label urunadi_text;
        private Label kategori_text;
        private Label fiyat_text;
        private Label stok_text;
        private Button ekle_button;
        private DataGridView urunler_dgv;
        private Button sil_button;
        private Button guncelle_button;
        private TextBox textBox5;
        private Button urunarat_button;
        private Label label1;
    }
}
