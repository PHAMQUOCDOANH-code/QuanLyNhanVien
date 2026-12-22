using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.DAL.Entities;

namespace QuanLyNhanVien.DAL;

public class AppDbContext : DbContext
{
    public DbSet<NhanVien> NhanViens => Set<NhanVien>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        // Nếu dùng SQL Express: Server=.\\SQLEXPRESS
        options.UseSqlServer(
    @"Server=.\SQLEXPRESS;Database=QuanLyNhanVienDB;" +
    "Trusted_Connection=True;TrustServerCertificate=True");
    }
}