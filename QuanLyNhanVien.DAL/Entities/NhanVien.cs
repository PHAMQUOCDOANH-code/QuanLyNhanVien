using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.DAL.Entities;

public class NhanVien
{
    [Key, StringLength(10)]
    public string MSNV { get; set; } = "";

    [Required, StringLength(100)]
    public string TenNV { get; set; } = "";

    [Column(TypeName = "decimal(18,0)")]
    public decimal LuongCB { get; set; }
}