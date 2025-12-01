using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai05
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void AddNewData()
        {
            FormDienTT formDienTT = new FormDienTT();
            formDienTT.ShowDialog();

            if (formDienTT.MaSoSinhVien == null || formDienTT.TenSinhVien == null || formDienTT.Khoa == null) return;

            dataGridViewDanhSachSV.Rows.Add(dataGridViewDanhSachSV.RowCount, formDienTT.MaSoSinhVien, formDienTT.TenSinhVien, formDienTT.Khoa, formDienTT.DiemTrungBinh);
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            AddNewData();
        }

        private void toolStripTextBoxNameBox_TextChanged(object sender, EventArgs e)
        {
            if (toolStripTextBoxNameBox.Text == "")
            {
                foreach (DataGridViewRow row in dataGridViewDanhSachSV.Rows)
                {
                    row.Visible = true;
                }
            }
            else
            {
                foreach (DataGridViewRow row in dataGridViewDanhSachSV.Rows)
                {
                    if (!row.IsNewRow) row.Visible = row.Cells[2].Value.ToString().ToLower().Contains(toolStripTextBoxNameBox.Text.ToLower());
                }
            }
        }

        private void thêmMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewData();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
