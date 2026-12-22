using System.Globalization;
using QuanLyNhanVien.BLL;
using QuanLyNhanVien.DAL.Entities;

namespace QuanLyNhanVien.UI;

public class FrmNhanVien : Form
{
    private readonly NhanVienService _service;
    private readonly bool _laSua;
    private readonly TextBox txtMa = new() { MaxLength = 10 };
    private readonly TextBox txtTen = new() { MaxLength = 100 };
    private readonly TextBox txtLuong = new();

    public FrmNhanVien(NhanVienService service, NhanVien? nv)
    {
        _service = service;
        _laSua = nv != null;
        TaoGiaoDien();

        if (nv != null)
        {
            txtMa.Text = nv.MSNV;
            txtMa.ReadOnly = true;
            txtTen.Text = nv.TenNV;
            txtLuong.Text = nv.LuongCB.ToString("0");
        }
    }

    private void TaoGiaoDien()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Nhân viên";
        ClientSize = new Size(420, 180);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 9.5F);

        ThemDong("MSNV:", txtMa, 18, 150);
        ThemDong("Tên nhân viên:", txtTen, 54, 270);
        ThemDong("Lương căn bản:", txtLuong, 90, 150);

        var btnDongY = new Button { Text = "Đồng ý" };
        btnDongY.SetBounds(80, 132, 110, 32);
        btnDongY.Click += (s, e) => Luu();

        var btnBoQua = new Button
        {
            Text = "Bỏ qua",
            DialogResult = DialogResult.Cancel
        };
        btnBoQua.SetBounds(240, 132, 110, 32);

        Controls.Add(btnDongY);
        Controls.Add(btnBoQua);
        AcceptButton = btnDongY;   // phím Enter
        CancelButton = btnBoQua;   // phím Esc

        ResumeLayout(false);
        PerformLayout();
    }

    private void ThemDong(string nhan, TextBox txt, int y, int rong)
    {
        Controls.Add(new Label
        {
            Text = nhan,
            Location = new Point(16, y + 3),
            AutoSize = true
        });
        txt.SetBounds(130, y, rong, 25);
        Controls.Add(txt);
    }

    private void Luu()
    {
        if (!decimal.TryParse(txtLuong.Text.Trim(), NumberStyles.None,
                CultureInfo.InvariantCulture, out var luong))
        {
            MessageBox.Show("Lương chỉ được nhập chữ số, ví dụ 6500000.");
            txtLuong.Focus();
            return;
        }

        var nv = new NhanVien
        {
            MSNV = txtMa.Text,
            TenNV = txtTen.Text,
            LuongCB = luong
        };

        try
        {
            if (_laSua) _service.Sua(nv);
            else _service.Them(nv);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) when (ex is ArgumentException
                                   or InvalidOperationException)
        {
            MessageBox.Show(ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message);
        }
    }
}