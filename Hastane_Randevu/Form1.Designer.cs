namespace Hastane_Randevu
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
            dataGridView1 = new DataGridView();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            randevuAl = new Button();
            cmbPoliklinik = new ComboBox();
            cmbDoktor = new ComboBox();
            cmbSaat = new ComboBox();
            lblSiraNo = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Top;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(800, 188);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(226, 194);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(158, 27);
            txtAd.TabIndex = 1;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(226, 231);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(158, 27);
            txtSoyad.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(166, 197);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 7;
            label1.Text = "Adınız:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(144, 234);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 8;
            label2.Text = "Soyadınız:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(100, 277);
            label3.Name = "label3";
            label3.Size = new Size(120, 20);
            label3.TabIndex = 9;
            label3.Text = "Poliklinik Seçiniz:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(112, 313);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 10;
            label4.Text = "Doktor Seçiniz:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(64, 356);
            label5.Name = "label5";
            label5.Size = new Size(156, 20);
            label5.TabIndex = 11;
            label5.Text = "Randevu Saati Seçiniz:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(107, 394);
            label6.Name = "label6";
            label6.Size = new Size(113, 20);
            label6.TabIndex = 12;
            label6.Text = "Sıra Numaranız:";
            // 
            // randevuAl
            // 
            randevuAl.Location = new Point(253, 435);
            randevuAl.Name = "randevuAl";
            randevuAl.Size = new Size(94, 29);
            randevuAl.TabIndex = 13;
            randevuAl.Text = "Randevu Al";
            randevuAl.UseVisualStyleBackColor = true;
            // 
            // cmbPoliklinik
            // 
            cmbPoliklinik.FormattingEnabled = true;
            cmbPoliklinik.Location = new Point(226, 269);
            cmbPoliklinik.Name = "cmbPoliklinik";
            cmbPoliklinik.Size = new Size(158, 28);
            cmbPoliklinik.TabIndex = 14;
            // 
            // cmbDoktor
            // 
            cmbDoktor.FormattingEnabled = true;
            cmbDoktor.Location = new Point(226, 310);
            cmbDoktor.Name = "cmbDoktor";
            cmbDoktor.Size = new Size(158, 28);
            cmbDoktor.TabIndex = 15;
            cmbDoktor.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cmbSaat
            // 
            cmbSaat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSaat.FormattingEnabled = true;
            cmbSaat.Location = new Point(226, 351);
            cmbSaat.Name = "cmbSaat";
            cmbSaat.Size = new Size(158, 28);
            cmbSaat.TabIndex = 16;
            // 
            // lblSiraNo
            // 
            lblSiraNo.AutoSize = true;
            lblSiraNo.Location = new Point(226, 394);
            lblSiraNo.Name = "lblSiraNo";
            lblSiraNo.Size = new Size(21, 20);
            lblSiraNo.TabIndex = 19;
            lblSiraNo.Text = "--";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 504);
            Controls.Add(lblSiraNo);
            Controls.Add(cmbSaat);
            Controls.Add(cmbDoktor);
            Controls.Add(cmbPoliklinik);
            Controls.Add(randevuAl);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox textBox6;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button randevuAl;
        private ComboBox cmbPoliklinik;
        private ComboBox cmbDoktor;
        private ComboBox cmbSaat;
        private Label lblSiraNo;
    }
}
