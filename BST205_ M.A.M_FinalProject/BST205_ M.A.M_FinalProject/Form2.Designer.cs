namespace BST205__M.A.M_FinalProject
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            txtID = new TextBox();
            lblID = new Label();
            txtCikisTarihi = new TextBox();
            lblCikisTarihi = new Label();
            btnSil = new Button();
            btnGuncelle = new Button();
            cmbBirim = new ComboBox();
            txtGirisTarihi = new TextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            chkDurum = new CheckBox();
            lblDurum = new Label();
            lblGirisTarihi = new Label();
            lblBirim = new Label();
            lblSoyad = new Label();
            lblAd = new Label();
            dataGridView1 = new DataGridView();
            btnAnaSayfa = new Button();
            dataGridView2 = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.Menu;
            groupBox1.Controls.Add(txtID);
            groupBox1.Controls.Add(lblID);
            groupBox1.Controls.Add(txtCikisTarihi);
            groupBox1.Controls.Add(lblCikisTarihi);
            groupBox1.Controls.Add(btnSil);
            groupBox1.Controls.Add(btnGuncelle);
            groupBox1.Controls.Add(cmbBirim);
            groupBox1.Controls.Add(txtGirisTarihi);
            groupBox1.Controls.Add(txtSoyad);
            groupBox1.Controls.Add(txtAd);
            groupBox1.Controls.Add(chkDurum);
            groupBox1.Controls.Add(lblDurum);
            groupBox1.Controls.Add(lblGirisTarihi);
            groupBox1.Controls.Add(lblBirim);
            groupBox1.Controls.Add(lblSoyad);
            groupBox1.Controls.Add(lblAd);
            groupBox1.Location = new Point(60, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(321, 507);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kullanıcı Güncelle:";
            // 
            // txtID
            // 
            txtID.Location = new Point(129, 50);
            txtID.Name = "txtID";
            txtID.Size = new Size(163, 27);
            txtID.TabIndex = 27;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(24, 53);
            lblID.Name = "lblID";
            lblID.Size = new Size(82, 20);
            lblID.TabIndex = 26;
            lblID.Text = "PersonelID:";
            // 
            // txtCikisTarihi
            // 
            txtCikisTarihi.Location = new Point(129, 292);
            txtCikisTarihi.Name = "txtCikisTarihi";
            txtCikisTarihi.Size = new Size(163, 27);
            txtCikisTarihi.TabIndex = 25;
            // 
            // lblCikisTarihi
            // 
            lblCikisTarihi.AutoSize = true;
            lblCikisTarihi.Location = new Point(33, 295);
            lblCikisTarihi.Name = "lblCikisTarihi";
            lblCikisTarihi.Size = new Size(81, 20);
            lblCikisTarihi.TabIndex = 24;
            lblCikisTarihi.Text = "Çıkış Tarihi:";
            // 
            // btnSil
            // 
            btnSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSil.Location = new Point(182, 408);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(110, 52);
            btnSil.TabIndex = 23;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuncelle.Location = new Point(31, 408);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(114, 52);
            btnGuncelle.TabIndex = 11;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // cmbBirim
            // 
            cmbBirim.FormattingEnabled = true;
            cmbBirim.Location = new Point(129, 189);
            cmbBirim.Name = "cmbBirim";
            cmbBirim.Size = new Size(163, 28);
            cmbBirim.TabIndex = 10;
            // 
            // txtGirisTarihi
            // 
            txtGirisTarihi.Location = new Point(129, 241);
            txtGirisTarihi.Name = "txtGirisTarihi";
            txtGirisTarihi.Size = new Size(163, 27);
            txtGirisTarihi.TabIndex = 9;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(129, 144);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(163, 27);
            txtSoyad.TabIndex = 8;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(129, 98);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(163, 27);
            txtAd.TabIndex = 7;
            // 
            // chkDurum
            // 
            chkDurum.AutoSize = true;
            chkDurum.Location = new Point(163, 356);
            chkDurum.Name = "chkDurum";
            chkDurum.Size = new Size(72, 24);
            chkDurum.TabIndex = 5;
            chkDurum.Text = "İçerde";
            chkDurum.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(83, 356);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(57, 20);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Durum:";
            // 
            // lblGirisTarihi
            // 
            lblGirisTarihi.AutoSize = true;
            lblGirisTarihi.Location = new Point(33, 244);
            lblGirisTarihi.Name = "lblGirisTarihi";
            lblGirisTarihi.Size = new Size(80, 20);
            lblGirisTarihi.TabIndex = 3;
            lblGirisTarihi.Text = "Giriş Tarihi:";
            // 
            // lblBirim
            // 
            lblBirim.AutoSize = true;
            lblBirim.Location = new Point(30, 192);
            lblBirim.Name = "lblBirim";
            lblBirim.Size = new Size(70, 20);
            lblBirim.TabIndex = 2;
            lblBirim.Text = "Biriminiz:";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(30, 144);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(76, 20);
            lblSoyad.TabIndex = 1;
            lblSoyad.Text = "Soyadınız:";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(30, 98);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(54, 20);
            lblAd.TabIndex = 0;
            lblAd.Text = "Adınız:";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(450, 24);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(930, 380);
            dataGridView1.TabIndex = 2;
            // 
            // btnAnaSayfa
            // 
            btnAnaSayfa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAnaSayfa.Location = new Point(1184, 584);
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Size = new Size(196, 98);
            btnAnaSayfa.TabIndex = 5;
            btnAnaSayfa.Text = "Ana Sayfaya Dönün";
            btnAnaSayfa.UseVisualStyleBackColor = true;
            btnAnaSayfa.Click += btnAnaSayfa_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(450, 457);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(304, 225);
            dataGridView2.TabIndex = 6;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1446, 727);
            Controls.Add(dataGridView2);
            Controls.Add(btnAnaSayfa);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Name = "Form2";
            Text = "Personel Güncelleme ve Silme Paneli";
            Load += Form2_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnGuncelle;
        private ComboBox cmbBirim;
        private TextBox txtGirisTarihi;
        private TextBox txtSoyad;
        private TextBox txtAd;
        private CheckBox chkDurum;
        private Label lblDurum;
        private Label lblGirisTarihi;
        private Label lblBirim;
        private Label lblSoyad;
        private Label lblAd;
        private Button btnSil;
        private TextBox txtID;
        private Label lblID;
        private TextBox txtCikisTarihi;
        private Label lblCikisTarihi;
        private DataGridView dataGridView1;
        private Button btnAnaSayfa;
        private DataGridView dataGridView2;
    }
}