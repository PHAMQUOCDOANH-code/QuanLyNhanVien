using QuanLyNhanVien.DAL;
using QuanLyNhanVien.DAL.Entities;

namespace QuanLyNhanVien.BLL;

public class NhanVienService
{
    private readonly NhanVienRepository _repo = new();

    public void KhoiTao() => _repo.TaoCSDL();

    public List<NhanVien> LayDanhSach() => _repo.LayTatCa();

    public void Them(NhanVien nv)
    {
        KiemTra(nv);
        if (_repo.TonTai(nv.MSNV))
            throw new InvalidOperationException("Mã số nhân viên đã tồn tại.");
        _repo.Them(nv);
    }

    public void Sua(NhanVien nv)
    {
        KiemTra(nv);
        if (!_repo.TonTai(nv.MSNV))
            throw new InvalidOperationException("Không tìm thấy nhân viên.");
        _repo.Sua(nv);
    }

    public void Xoa(string msnv) => _repo.Xoa(msnv);

    private static void KiemTra(NhanVien nv)
    {
        nv.MSNV = nv.MSNV.Trim();
        nv.TenNV = nv.TenNV.Trim();

        if (nv.MSNV.Length == 0 || nv.MSNV.Length > 10)
            throw new ArgumentException("MSNV phải có từ 1 đến 10 ký tự.");
        if (nv.TenNV.Length == 0 || nv.TenNV.Length > 100)
            throw new ArgumentException("Tên nhân viên phải có từ 1 đến 100 ký tự.");
        if (nv.LuongCB <= 0)
            throw new ArgumentException("Lương căn bản phải lớn hơn 0.");
    }
}