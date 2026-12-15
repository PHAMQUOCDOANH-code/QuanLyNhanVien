using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class frmNhanVien : Form
    {
        string duongDanAnh = "";

        public frmNhanVien()
        {
            InitializeComponent();
        }

        public string MSNV
        {
            get { return txtMSNV.Text.Trim(); }
            set { txtMSNV.Text = value; }
        }

        public string TenNV
        {
            get { return txtTenNV.Text.Trim(); }
            set { txtTenNV.Text = value; }
        }

        public decimal LuongCB
        {
            get { return decimal.Parse(txtLuongCB.Text.Trim()); }
            set { txtLuongCB.Text = value.ToString("0"); }
        }

        // Gán đường dẫn ảnh thì ảnh tự hiện lên PictureBox
        public string HinhAnh
        {
            get { return duongDanAnh; }
            set
            {
                duongDanAnh = value ?? "";
                HienAnh();
            }
        }

        private void HienAnh()
        {
            if (picHinhAnh.Image != null)
            {
                picHinhAnh.Image.Dispose();
                picHinhAnh.Image = null;
            }

            if (duongDanAnh != "" && File.Exists(duongDanAnh))
            {
                using (Image img = Image.FromFile(duongDanAnh))
                {
                    picHinhAnh.Image = new Bitmap(img); // copy để không khóa file
                }
            }
        }

        // Khi sửa: không cho đổi mã
        public void KhoaMaNV()
        {
            txtMSNV.ReadOnly = true;
        }

        // Chế độ chỉ xem
        public void CheDoXem()
        {
            this.Text = "Thông tin nhân viên";
            txtMSNV.ReadOnly = true;
            txtTenNV.ReadOnly = true;
            txtLuongCB.ReadOnly = true;
            btnChonAnh.Visible = false;
            btnDongY.Visible = false;
            btnBoQua.Text = "Đóng";
            btnBoQua.Left = 110;
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh nhân viên";
                ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    HinhAnh = ofd.FileName;
                }
            }
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSNV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!");
                txtMSNV.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên!");
                txtTenNV.Focus();
                return;
            }
            decimal luong;
            if (!decimal.TryParse(txtLuongCB.Text, out luong) || luong < 0)
            {
                MessageBox.Show("Lương căn bản phải là số hợp lệ!");
                txtLuongCB.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
        }
    }
}