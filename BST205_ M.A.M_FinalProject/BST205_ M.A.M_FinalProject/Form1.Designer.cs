namespace BST205__M.A.M_FinalProject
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
            groupBox1 = new GroupBox();
            cmbBirim = new ComboBox();
            txtGirisTarihi = new TextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            btnKaydet = new Button();
            chkDurum = new CheckBox();
            lblDurum = new Label();
            lblGirisTarihi = new Label();
            lblBirim = new Label();
            lblSoyad = new Label();
            lblAd = new Label();
            dataGridView1 = new DataGridView();
            btnGecis = new Button();
            lblToplamPersonel = new Label();
            lblOrtalamaSaat = new Label();
            dataGridView2 = new DataGridView();
            label1 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.Menu;
            groupBox1.Controls.Add(cmbBirim);
            groupBox1.Controls.Add(txtGirisTarihi);
            groupBox1.Controls.Add(txtSoyad);
            groupBox1.Controls.Add(txtAd);
            groupBox1.Controls.Add(btnKaydet);
            groupBox1.Controls.Add(chkDurum);
            groupBox1.Controls.Add(lblDurum);
            groupBox1.Controls.Add(lblGirisTarihi);
            groupBox1.Controls.Add(lblBirim);
            groupBox1.Controls.Add(lblSoyad);
            groupBox1.Controls.Add(lblAd);
            groupBox1.Location = new Point(83, 40);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(321, 445);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kullanıcı Giriş";
            // 
            // cmbBirim
            // 
            cmbBirim.FormattingEnabled = true;
            cmbBirim.Location = new Point(125, 146);
            cmbBirim.Name = "cmbBirim";
            cmbBirim.Size = new Size(141, 28);
            cmbBirim.TabIndex = 10;
            cmbBirim.SelectedIndexChanged += cmbBirim_SelectedIndexChanged;
            // 
            // txtGirisTarihi
            // 
            txtGirisTarihi.Location = new Point(125, 198);
            txtGirisTarihi.Name = "txtGirisTarihi";
            txtGirisTarihi.Size = new Size(141, 27);
            txtGirisTarihi.TabIndex = 9;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(125, 101);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(141, 27);
            txtSoyad.TabIndex = 8;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(125, 55);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(141, 27);
            txtAd.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKaydet.Location = new Point(125, 316);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(119, 58);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // chkDurum
            // 
            chkDurum.AutoSize = true;
            chkDurum.Location = new Point(125, 258);
            chkDurum.Name = "chkDurum";
            chkDurum.Size = new Size(72, 24);
            chkDurum.TabIndex = 5;
            chkDurum.Text = "İçerde";
            chkDurum.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(45, 258);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(57, 20);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Durum:";
            // 
            // lblGirisTarihi
            // 
            lblGirisTarihi.AutoSize = true;
            lblGirisTarihi.Location = new Point(29, 201);
            lblGirisTarihi.Name = "lblGirisTarihi";
            lblGirisTarihi.Size = new Size(80, 20);
            lblGirisTarihi.TabIndex = 3;
            lblGirisTarihi.Text = "Giriş Tarihi:";
            // 
            // lblBirim
            // 
            lblBirim.AutoSize = true;
            lblBirim.Location = new Point(26, 149);
            lblBirim.Name = "lblBirim";
            lblBirim.Size = new Size(70, 20);
            lblBirim.TabIndex = 2;
            lblBirim.Text = "Biriminiz:";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(26, 101);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(76, 20);
            lblSoyad.TabIndex = 1;
            lblSoyad.Text = "Soyadınız:";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(26, 55);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(54, 20);
            lblAd.TabIndex = 0;
            lblAd.Text = "Adınız:";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(752, 40);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(301, 225);
            dataGridView1.TabIndex = 1;
            // 
            // btnGecis
            // 
            btnGecis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGecis.Location = new Point(1081, 580);
            btnGecis.Name = "btnGecis";
            btnGecis.Size = new Size(179, 82);
            btnGecis.TabIndex = 2;
            btnGecis.Text = "2. Sayfaya Geçiniz";
            btnGecis.UseVisualStyleBackColor = true;
            btnGecis.Click += btnGecis_Click;
            // 
            // lblToplamPersonel
            // 
            lblToplamPersonel.AutoSize = true;
            lblToplamPersonel.Location = new Point(489, 59);
            lblToplamPersonel.Name = "lblToplamPersonel";
            lblToplamPersonel.Size = new Size(162, 20);
            lblToplamPersonel.TabIndex = 3;
            lblToplamPersonel.Text = "Toplam Personel Sayısı:";
            // 
            // lblOrtalamaSaat
            // 
            lblOrtalamaSaat.AutoSize = true;
            lblOrtalamaSaat.Location = new Point(489, 115);
            lblOrtalamaSaat.Name = "lblOrtalamaSaat";
            lblOrtalamaSaat.Size = new Size(173, 20);
            lblOrtalamaSaat.TabIndex = 4;
            lblOrtalamaSaat.Text = "Ortalama Çalışma Süresi:";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(443, 288);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(817, 239);
            dataGridView2.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(799, 9);
            label1.Name = "label1";
            label1.Size = new Size(202, 20);
            label1.TabIndex = 6;
            label1.Text = "Bölüm Başına Personel Sayısı:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1317, 700);
            Controls.Add(label1);
            Controls.Add(dataGridView2);
            Controls.Add(lblOrtalamaSaat);
            Controls.Add(lblToplamPersonel);
            Controls.Add(btnGecis);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Personel Kayıt Sistemi";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private CheckBox chkDurum;
        private Label lblDurum;
        private Label lblGirisTarihi;
        private Label lblBirim;
        private Label lblSoyad;
        private Label lblAd;
        private ComboBox cmbBirim;
        private TextBox txtGirisTarihi;
        private TextBox txtSoyad;
        private TextBox txtAd;
        private Button btnKaydet;
        private DataGridView dataGridView1;
        private Button btnGecis;
        private Label lblToplamPersonel;
        private Label lblOrtalamaSaat;
        private DataGridView dataGridView2;
        private Label label1;
    }
}
