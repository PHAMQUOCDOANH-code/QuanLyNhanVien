using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.DAL.Entities;

namespace QuanLyNhanVien.DAL;

public class NhanVienRepository
{
    // Tự tạo database và bảng nếu database chưa có
    public void TaoCSDL()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
    }

    public List<NhanVien> LayTatCa()
    {
        using var db = new AppDbContext();
        return db.NhanViens.AsNoTracking().OrderBy(x => x.MSNV).ToList();
    }

    public bool TonTai(string msnv)
    {
        using var db = new AppDbContext();
        return db.NhanViens.Any(x => x.MSNV == msnv);
    }

    public void Them(NhanVien nv)
    {
        using var db = new AppDbContext();
        db.NhanViens.Add(nv);
        db.SaveChanges();
    }

    public void Sua(NhanVien nv)
    {
        using var db = new AppDbContext();
        db.NhanViens.Update(nv);
        db.SaveChanges();
    }

    public void Xoa(string msnv)
    {
        using var db = new AppDbContext();
        var nv = db.NhanViens.Find(msnv);
        if (nv == null) return;
        db.NhanViens.Remove(nv);
        db.SaveChanges();
    }
}