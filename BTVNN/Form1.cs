using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVNN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        
        }

        // ====== Thêm các hàm trống để tránh lỗi ======
        private void label2_Click(object sender, EventArgs e)
        {
            // không xử lý gì
        }

        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {
            // không xử lý gì
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // không xử lý gì
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // không xử lý gì
        }
        // ============================================


        private void btnXuatThongTin_Click(object sender, EventArgs e)
        {
            // Lấy họ tên
            string hoten = txtHoTen.Text.Trim();
            if (string.IsNullOrEmpty(hoten)) hoten = "(chưa nhập)";

            // Lấy giới tính
            string gioiTinh = "";
            if (radNam.Checked)
                gioiTinh = "Nam";
            else if (radNu.Checked)
                gioiTinh = "Nữ";
            else
                gioiTinh = "(khác)";

            // Lấy ngày sinh
            string ngaySinh = dtpNgaySinh.Value.ToString();

            // Lấy sở thích
            string soThich = "";
            if (chkTheThao.Checked) soThich += "Thể thao, ";
            if (chkPhimAnh.Checked) soThich += "Phim ảnh, ";
            if (chkDuLich.Checked) soThich += "Du lịch, ";

            // Bỏ dấu phẩy cuối
            soThich = soThich.Trim().TrimEnd(',');

            // Ghép chuỗi thông tin giống hình bạn gửi
            string thongTin = $"Họ tên: {hoten}, Giới tính: {gioiTinh}, Ngày sinh: {ngaySinh}, Sở thích: {soThich}";

            // Hiện MessageBox
            MessageBox.Show(thongTin, "Thông tin người dùng",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
