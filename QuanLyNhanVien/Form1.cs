using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class Form1 : Form
    {
        DataTable dt = new DataTable();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dt.Columns.Add("MSNV", typeof(string));
            dt.Columns.Add("TenNV", typeof(string));
            dt.Columns.Add("LuongCB", typeof(decimal));
            dt.Columns.Add("HinhAnh", typeof(string)); // đường dẫn ảnh

            dt.Rows.Add("NV001", "Nguyễn Thị Thu Hiền", 8500000, "");

            dgvNhanVien.DataSource = dt;
            dgvNhanVien.Columns["MSNV"].HeaderText = "MSNV";
            dgvNhanVien.Columns["TenNV"].HeaderText = "Tên NV";
            dgvNhanVien.Columns["LuongCB"].HeaderText = "Lương CB";
            dgvNhanVien.Columns["HinhAnh"].Visible = false;
        }

        // ============ THÊM ============
        private void btnThem_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            if (f.ShowDialog() == DialogResult.OK)
            {
                foreach (DataRow r in dt.Rows)
                {
                    if (r["MSNV"].ToString() == f.MSNV)
                    {
                        MessageBox.Show("Mã nhân viên đã tồn tại!");
                        return;
                    }
                }
                dt.Rows.Add(f.MSNV, f.TenNV, f.LuongCB, f.HinhAnh);
            }
        }

        // ============ SỬA ============
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                return;
            }

            DataRow row = ((DataRowView)dgvNhanVien.CurrentRow.DataBoundItem).Row;

            frmNhanVien f = new frmNhanVien();
            f.MSNV = row["MSNV"].ToString();
            f.TenNV = row["TenNV"].ToString();
            f.LuongCB = Convert.ToDecimal(row["LuongCB"]);
            f.HinhAnh = row["HinhAnh"].ToString();
            f.KhoaMaNV();

            if (f.ShowDialog() == DialogResult.OK)
            {
                row["TenNV"] = f.TenNV;
                row["LuongCB"] = f.LuongCB;
                row["HinhAnh"] = f.HinhAnh;
            }
        }

        // ============ XÓA ============
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                return;
            }

            DialogResult kq = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                DataRow row = ((DataRowView)dgvNhanVien.CurrentRow.DataBoundItem).Row;
                dt.Rows.Remove(row);
            }
        }

        // ============ XEM (hiện ảnh + thông tin) ============
        private void btnXem_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xem!");
                return;
            }

            DataRow row = ((DataRowView)dgvNhanVien.CurrentRow.DataBoundItem).Row;

            frmNhanVien f = new frmNhanVien();
            f.MSNV = row["MSNV"].ToString();
            f.TenNV = row["TenNV"].ToString();
            f.LuongCB = Convert.ToDecimal(row["LuongCB"]);
            f.HinhAnh = row["HinhAnh"].ToString();
            f.CheDoXem();
            f.ShowDialog();
        }

        // Bấm đúp vào dòng cũng mở xem
        private void dgvNhanVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnXem_Click(sender, e);
        }

        // ============ ĐÓNG ============
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}