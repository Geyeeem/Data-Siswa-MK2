using System;
using System.Data;
using System.Windows.Forms;

namespace data_siswa
{
    public partial class Form1 : Form
    {
        DataTable dt;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dt = new DataTable();
            dt.Columns.Add("NIS");
            dt.Columns.Add("Nama");
            dt.Columns.Add("Kelas");

            dgvSiswa.DataSource = dt;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (txtNIS.Text == "" || txtNama.Text == "" || txtKelas.Text == "")
            {
                MessageBox.Show("Lengkapi data siswa!", "Peringatan");
                return;
            }

            dt.Rows.Add(txtNIS.Text, txtNama.Text, txtKelas.Text);
            ClearForm();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvSiswa.CurrentRow != null && dgvSiswa.CurrentRow.Index >= 0)
            {
                DialogResult result = MessageBox.Show(
                    "Apakah kamu yakin ingin menghapus data siswa ini?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    dgvSiswa.Rows.RemoveAt(dgvSiswa.CurrentRow.Index);
                    ClearForm();
                }
            }
            else
            {
                MessageBox.Show("Pilih dulu data siswa yang ingin dihapus!", "Info");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Apakah kamu yakin ingin menghapus semua data siswa?",
                "Konfirmasi Hapus Semua",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
    );

            if (result == DialogResult.Yes)
            {
                dt.Rows.Clear();
                ClearForm();
            }
        }

        private void dgvSiswa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNIS.Text = dgvSiswa.Rows[e.RowIndex].Cells["NIS"].Value.ToString();
                txtNama.Text = dgvSiswa.Rows[e.RowIndex].Cells["Nama"].Value.ToString();
                txtKelas.Text = dgvSiswa.Rows[e.RowIndex].Cells["Kelas"].Value.ToString();
            }
        }

        private void ClearForm()
        {
            txtNIS.Clear();
            txtNama.Clear();
            txtKelas.Clear();
            txtNIS.Focus();
        }

        private void dgvSiswa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvSiswa.CurrentRow != null)
            {
                e.Handled = true;

                DialogResult result = MessageBox.Show(
                    "Apakah kamu yakin ingin menghapus baris ini?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    dgvSiswa.Rows.RemoveAt(dgvSiswa.CurrentRow.Index);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            {
                if (dgvSiswa.CurrentRow != null && dgvSiswa.CurrentRow.Index >= 0)
                {
                    int rowIndex = dgvSiswa.CurrentRow.Index;

                    dt.Rows[rowIndex]["NIS"] = txtNIS.Text;
                    dt.Rows[rowIndex]["Nama"] = txtNama.Text;
                    dt.Rows[rowIndex]["Kelas"] = txtKelas.Text;

                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Pilih data siswa yang ingin diedit!", "Info");
                }
            }
        }
    }
}
