using QuanLyNhanVien.BLL;
using QuanLyNhanVien.DAL.Entities;

namespace QuanLyNhanVien.UI;

public class FrmDanhSach : Form
{
    private readonly NhanVienService _service = new();
    private readonly DataGridView dgv = new();

    public FrmDanhSach()
    {
        TaoGiaoDien();
        Load += (s, e) => ThucHien(() =>
        {
            _service.KhoiTao();
            TaiDuLieu();
        });
    }

    private void TaoGiaoDien()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Danh sách nhân viên";
        ClientSize = new Size(640, 380);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5F);

        dgv.SetBounds(12, 12, 500, 356);
        dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                     AnchorStyles.Left | AnchorStyles.Right;
        dgv.AutoGenerateColumns = false;
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.RowHeadersVisible = false;
        dgv.BackgroundColor = Color.White;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        ThemCot("MSNV", "MSNV", 25);
        ThemCot("TenNV", "Tên NV", 50);
        ThemCot("LuongCB", "Lương CB", 25);
        dgv.Columns["LuongCB"]!.DefaultCellStyle.Format = "0";
        Controls.Add(dgv);

        TaoNut("Thêm", 12, (s, e) => MoFormNhanVien(null));
        TaoNut("Sửa", 52, (s, e) =>
        {
            var nv = DangChon();
            if (nv != null) MoFormNhanVien(nv);
        });
        TaoNut("Xóa", 92, (s, e) => XoaNhanVien());
        TaoNut("Đóng", 132, (s, e) => Close());

        ResumeLayout(false);
        PerformLayout();
    }

    private void ThemCot(string ten, string tieuDe, float tiLe)
    {
        dgv.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = ten,
            DataPropertyName = ten,
            HeaderText = tieuDe,
            FillWeight = tiLe
        });
    }

    private void TaoNut(string chu, int y, EventHandler xuLy)
    {
        var btn = new Button
        {
            Text = chu,
            Location = new Point(524, y),
            Size = new Size(104, 32),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        btn.Click += xuLy;
        Controls.Add(btn);
    }

    private NhanVien? DangChon()
    {
        var nv = dgv.CurrentRow?.DataBoundItem as NhanVien;
        if (nv == null) MessageBox.Show("Vui lòng chọn một nhân viên.");
        return nv;
    }

    private void TaiDuLieu() => dgv.DataSource = _service.LayDanhSach();

    private void MoFormNhanVien(NhanVien? nv)
    {
        using var frm = new FrmNhanVien(_service, nv);
        if (frm.ShowDialog(this) == DialogResult.OK)
            ThucHien(TaiDuLieu);
    }

    private void XoaNhanVien()
    {
        var nv = DangChon();
        if (nv == null) return;

        var traLoi = MessageBox.Show($"Xóa nhân viên {nv.TenNV}?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (traLoi != DialogResult.Yes) return;

        ThucHien(() =>
        {
            _service.Xoa(nv.MSNV);
            TaiDuLieu();
        });
    }

    private static void ThucHien(Action viec)
    {
        try { viec(); }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message);
        }
    }
}