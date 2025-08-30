
namespace data_siswa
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNama = new TextBox();
            txtKelas = new TextBox();
            txtNIS = new TextBox();
            btnTambah = new Button();
            btnEdit = new Button();
            btnHapus = new Button();
            btnClear = new Button();
            dgvSiswa = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSiswa).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(32, 85);
            label1.Name = "label1";
            label1.Size = new Size(64, 28);
            label1.TabIndex = 0;
            label1.Text = "Nama";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(32, 140);
            label2.Name = "label2";
            label2.Size = new Size(57, 28);
            label2.TabIndex = 1;
            label2.Text = "Kelas";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(32, 34);
            label3.Name = "label3";
            label3.Size = new Size(43, 28);
            label3.TabIndex = 2;
            label3.Text = "NIS";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(161, 90);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(202, 23);
            txtNama.TabIndex = 3;
            txtNama.TextChanged += txtNama_TextChanged;
            // 
            // txtKelas
            // 
            txtKelas.Location = new Point(161, 145);
            txtKelas.Name = "txtKelas";
            txtKelas.Size = new Size(202, 23);
            txtKelas.TabIndex = 4;
            // 
            // txtNIS
            // 
            txtNIS.Location = new Point(161, 39);
            txtNIS.Name = "txtNIS";
            txtNIS.Size = new Size(202, 23);
            txtNIS.TabIndex = 5;
            // 
            // btnTambah
            // 
            btnTambah.Font = new Font("Segoe UI", 13F);
            btnTambah.Location = new Point(65, 222);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(98, 31);
            btnTambah.TabIndex = 6;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Segoe UI", 13F);
            btnEdit.Location = new Point(229, 222);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(98, 31);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.Font = new Font("Segoe UI", 13F);
            btnHapus.Location = new Point(404, 222);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(98, 31);
            btnHapus.TabIndex = 8;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 13F);
            btnClear.Location = new Point(599, 222);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(98, 31);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvSiswa
            // 
            dgvSiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSiswa.Location = new Point(25, 272);
            dgvSiswa.Name = "dgvSiswa";
            dgvSiswa.Size = new Size(532, 150);
            dgvSiswa.TabIndex = 10;
            dgvSiswa.KeyDown += dgvSiswa_KeyDown;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvSiswa);
            Controls.Add(btnClear);
            Controls.Add(btnHapus);
            Controls.Add(btnEdit);
            Controls.Add(btnTambah);
            Controls.Add(txtNIS);
            Controls.Add(txtKelas);
            Controls.Add(txtNama);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvSiswa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void txtNama_TextChanged(object sender, EventArgs e)
        {

        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNama;
        private TextBox txtKelas;
        private TextBox txtNIS;
        private Button btnTambah;
        private Button btnEdit;
        private Button btnHapus;
        private Button btnClear;
        private DataGridView dgvSiswa;
    }
}
