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
    public partial class FormDienTT : Form
    {
        public string MaSoSinhVien {get; private set;}
        public string TenSinhVien { get; private set; }
        public string Khoa { get; private set; }
        public double DiemTrungBinh { get; private set; }
        public FormDienTT()
        {
            InitializeComponent();
        }

        private void buttonThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonThemMoi_Click(object sender, EventArgs e)
        {
            double diemTrungBinh;
            if (textBoxMSSV.Text == "" || textBoxTenSV.Text == "" || comboBoxKhoa.Text == "" || textBoxDiemTB.Text == "")
            {
                MessageBox.Show("Xin hãy nhập đầy đủ thông tin!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(textBoxDiemTB.Text, out diemTrungBinh))
            {
                MessageBox.Show("Số không hợp lệ! Xin hãy nhập lại.", "Số không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (diemTrungBinh < 0 || diemTrungBinh > 10)
            {
                MessageBox.Show("Điểm trung bình phải nằm trong khoảng từ 0 - 10!", "Số không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MaSoSinhVien = textBoxMSSV.Text;
            TenSinhVien = textBoxTenSV.Text;
            Khoa = comboBoxKhoa.Text;
            DiemTrungBinh = diemTrungBinh;
            this.Close();
        }
    }
}
