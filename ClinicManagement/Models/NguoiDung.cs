using System;

namespace ClinicManagement.Models
{
    /// <summary>Một dòng của bảng NguoiDung.</summary>
    public class NguoiDung
    {
        public int NguoiDungId { get; set; }
        public string TenDangNhap { get; set; }
        public byte[] MatKhauHash { get; set; }
        public byte[] MatKhauSalt { get; set; }
        public string HoTen { get; set; }
        public int VaiTroId { get; set; }
        public string TenVaiTro { get; set; }  // lấy từ bảng VaiTro
        public int? KhoaId { get; set; }  // null với admin và tiếp nhận
        public string TenKhoa { get; set; }  // lấy từ bảng Khoa
        public bool DangHoatDong { get; set; }
        public int SoLanSai { get; set; }  // số lần nhập sai mật khẩu liên tiếp
        public DateTime? KhoaDenLuc { get; set; }  // bị khóa đến lúc này; null là không khóa
        public string MaPhien { get; set; }  // rút từ salt, ghi trong cookie; đổi khi đặt lại mật khẩu
    }
}
