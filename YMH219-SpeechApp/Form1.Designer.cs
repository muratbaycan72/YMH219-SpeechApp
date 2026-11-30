namespace YMH219_SpeechApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBaslik1 = new System.Windows.Forms.Label();
            lblSes = new System.Windows.Forms.Label();
            cmbSes = new System.Windows.Forms.ComboBox();
            lblHiz = new System.Windows.Forms.Label();
            numHiz = new System.Windows.Forms.NumericUpDown();
            txtOkunacak = new System.Windows.Forms.TextBox();
            btnOku = new System.Windows.Forms.Button();
            btnDuraklat = new System.Windows.Forms.Button();
            btnOkumaDurdur = new System.Windows.Forms.Button();
            btnOkumaTemizle = new System.Windows.Forms.Button();
            lblBaslik2 = new System.Windows.Forms.Label();
            btnModelSec = new System.Windows.Forms.Button();
            btnDinle = new System.Windows.Forms.Button();
            btnDinlemeDurdur = new System.Windows.Forms.Button();
            btnTanimaTemizle = new System.Windows.Forms.Button();
            btnKaydet = new System.Windows.Forms.Button();
            lblKismi = new System.Windows.Forms.Label();
            txtSonuc = new System.Windows.Forms.TextBox();
            lblDurum = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)numHiz).BeginInit();
            SuspendLayout();
            // lblBaslik1
            lblBaslik1.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblBaslik1.AutoSize = false;
            lblBaslik1.Location = new System.Drawing.Point(12, 8);
            lblBaslik1.Name = "lblBaslik1";
            lblBaslik1.Text = "Metinden Sese";
            lblBaslik1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblBaslik1.Size = new System.Drawing.Size(400, 22);
            lblBaslik1.TabIndex = 0;
            // lblSes
            lblSes.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblSes.AutoSize = false;
            lblSes.Location = new System.Drawing.Point(12, 40);
            lblSes.Name = "lblSes";
            lblSes.Text = "Ses:";
            lblSes.Size = new System.Drawing.Size(32, 20);
            lblSes.TabIndex = 1;
            // cmbSes
            cmbSes.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            cmbSes.Location = new System.Drawing.Point(50, 37);
            cmbSes.Name = "cmbSes";
            cmbSes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSes.Size = new System.Drawing.Size(290, 23);
            cmbSes.TabIndex = 2;
            // lblHiz
            lblHiz.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblHiz.AutoSize = false;
            lblHiz.Location = new System.Drawing.Point(360, 40);
            lblHiz.Name = "lblHiz";
            lblHiz.Text = "Hız:";
            lblHiz.Size = new System.Drawing.Size(32, 20);
            lblHiz.TabIndex = 3;
            // numHiz
            numHiz.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            numHiz.Location = new System.Drawing.Point(398, 38);
            numHiz.Name = "numHiz";
            numHiz.DecimalPlaces = 1;
            numHiz.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numHiz.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numHiz.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            numHiz.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numHiz.Size = new System.Drawing.Size(70, 23);
            numHiz.TabIndex = 4;
            // txtOkunacak
            txtOkunacak.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            txtOkunacak.Location = new System.Drawing.Point(12, 70);
            txtOkunacak.Name = "txtOkunacak";
            txtOkunacak.Multiline = true;
            txtOkunacak.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtOkunacak.PlaceholderText = "Okunacak metni buraya yazın";
            txtOkunacak.Size = new System.Drawing.Size(616, 110);
            txtOkunacak.TabIndex = 5;
            // btnOku
            btnOku.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnOku.Location = new System.Drawing.Point(12, 188);
            btnOku.Name = "btnOku";
            btnOku.Text = "Başlat";
            btnOku.Size = new System.Drawing.Size(100, 32);
            btnOku.TabIndex = 6;
            btnOku.UseVisualStyleBackColor = true;
            btnOku.Click += btnOku_Click;
            // btnDuraklat
            btnDuraklat.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnDuraklat.Location = new System.Drawing.Point(120, 188);
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Text = "Duraklat";
            btnDuraklat.Size = new System.Drawing.Size(100, 32);
            btnDuraklat.TabIndex = 7;
            btnDuraklat.UseVisualStyleBackColor = true;
            btnDuraklat.Click += btnDuraklat_Click;
            // btnOkumaDurdur
            btnOkumaDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnOkumaDurdur.Location = new System.Drawing.Point(228, 188);
            btnOkumaDurdur.Name = "btnOkumaDurdur";
            btnOkumaDurdur.Text = "Durdur";
            btnOkumaDurdur.Size = new System.Drawing.Size(100, 32);
            btnOkumaDurdur.TabIndex = 8;
            btnOkumaDurdur.UseVisualStyleBackColor = true;
            btnOkumaDurdur.Click += btnOkumaDurdur_Click;
            // btnOkumaTemizle
            btnOkumaTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnOkumaTemizle.Location = new System.Drawing.Point(336, 188);
            btnOkumaTemizle.Name = "btnOkumaTemizle";
            btnOkumaTemizle.Text = "Temizle";
            btnOkumaTemizle.Size = new System.Drawing.Size(100, 32);
            btnOkumaTemizle.TabIndex = 9;
            btnOkumaTemizle.UseVisualStyleBackColor = true;
            btnOkumaTemizle.Click += btnOkumaTemizle_Click;
            // lblBaslik2
            lblBaslik2.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblBaslik2.AutoSize = false;
            lblBaslik2.Location = new System.Drawing.Point(12, 240);
            lblBaslik2.Name = "lblBaslik2";
            lblBaslik2.Text = "Sesten Metne";
            lblBaslik2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblBaslik2.Size = new System.Drawing.Size(400, 22);
            lblBaslik2.TabIndex = 10;
            // btnModelSec
            btnModelSec.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnModelSec.Location = new System.Drawing.Point(12, 268);
            btnModelSec.Name = "btnModelSec";
            btnModelSec.Text = "Model Seç";
            btnModelSec.Size = new System.Drawing.Size(110, 32);
            btnModelSec.TabIndex = 11;
            btnModelSec.UseVisualStyleBackColor = true;
            btnModelSec.Click += btnModelSec_Click;
            // btnDinle
            btnDinle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnDinle.Location = new System.Drawing.Point(130, 268);
            btnDinle.Name = "btnDinle";
            btnDinle.Text = "Dinlemeyi Başlat";
            btnDinle.Size = new System.Drawing.Size(110, 32);
            btnDinle.TabIndex = 12;
            btnDinle.UseVisualStyleBackColor = true;
            btnDinle.Click += btnDinle_Click;
            // btnDinlemeDurdur
            btnDinlemeDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnDinlemeDurdur.Location = new System.Drawing.Point(248, 268);
            btnDinlemeDurdur.Name = "btnDinlemeDurdur";
            btnDinlemeDurdur.Text = "Dinlemeyi Durdur";
            btnDinlemeDurdur.Size = new System.Drawing.Size(110, 32);
            btnDinlemeDurdur.TabIndex = 13;
            btnDinlemeDurdur.UseVisualStyleBackColor = true;
            btnDinlemeDurdur.Click += btnDinlemeDurdur_Click;
            // btnTanimaTemizle
            btnTanimaTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnTanimaTemizle.Location = new System.Drawing.Point(366, 268);
            btnTanimaTemizle.Name = "btnTanimaTemizle";
            btnTanimaTemizle.Text = "Temizle";
            btnTanimaTemizle.Size = new System.Drawing.Size(90, 32);
            btnTanimaTemizle.TabIndex = 14;
            btnTanimaTemizle.UseVisualStyleBackColor = true;
            btnTanimaTemizle.Click += btnTanimaTemizle_Click;
            // btnKaydet
            btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnKaydet.Location = new System.Drawing.Point(464, 268);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Text = "Kaydet (.txt)";
            btnKaydet.Size = new System.Drawing.Size(110, 32);
            btnKaydet.TabIndex = 15;
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // lblKismi
            lblKismi.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblKismi.AutoSize = false;
            lblKismi.Location = new System.Drawing.Point(12, 308);
            lblKismi.Name = "lblKismi";
            lblKismi.ForeColor = System.Drawing.Color.DimGray;
            lblKismi.Size = new System.Drawing.Size(616, 40);
            lblKismi.TabIndex = 16;
            // txtSonuc
            txtSonuc.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            txtSonuc.Location = new System.Drawing.Point(12, 352);
            txtSonuc.Name = "txtSonuc";
            txtSonuc.Multiline = true;
            txtSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtSonuc.ReadOnly = true;
            txtSonuc.PlaceholderText = "Tanınan konuşma burada görünür";
            txtSonuc.Size = new System.Drawing.Size(616, 190);
            txtSonuc.TabIndex = 17;
            // lblDurum
            lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblDurum.AutoSize = false;
            lblDurum.Location = new System.Drawing.Point(12, 556);
            lblDurum.Name = "lblDurum";
            lblDurum.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblDurum.Size = new System.Drawing.Size(616, 24);
            lblDurum.TabIndex = 18;
            // Form1
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(640, 590);
            Controls.Add(lblBaslik1);
            Controls.Add(lblSes);
            Controls.Add(cmbSes);
            Controls.Add(lblHiz);
            Controls.Add(numHiz);
            Controls.Add(txtOkunacak);
            Controls.Add(btnOku);
            Controls.Add(btnDuraklat);
            Controls.Add(btnOkumaDurdur);
            Controls.Add(btnOkumaTemizle);
            Controls.Add(lblBaslik2);
            Controls.Add(btnModelSec);
            Controls.Add(btnDinle);
            Controls.Add(btnDinlemeDurdur);
            Controls.Add(btnTanimaTemizle);
            Controls.Add(btnKaydet);
            Controls.Add(lblKismi);
            Controls.Add(txtSonuc);
            Controls.Add(lblDurum);
            MinimumSize = new System.Drawing.Size(656, 629);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Konuşma ve Metin";
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)numHiz).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik1;
        private System.Windows.Forms.Label lblSes;
        private System.Windows.Forms.ComboBox cmbSes;
        private System.Windows.Forms.Label lblHiz;
        private System.Windows.Forms.NumericUpDown numHiz;
        private System.Windows.Forms.TextBox txtOkunacak;
        private System.Windows.Forms.Button btnOku;
        private System.Windows.Forms.Button btnDuraklat;
        private System.Windows.Forms.Button btnOkumaDurdur;
        private System.Windows.Forms.Button btnOkumaTemizle;
        private System.Windows.Forms.Label lblBaslik2;
        private System.Windows.Forms.Button btnModelSec;
        private System.Windows.Forms.Button btnDinle;
        private System.Windows.Forms.Button btnDinlemeDurdur;
        private System.Windows.Forms.Button btnTanimaTemizle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label lblKismi;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.Label lblDurum;
    }
}
