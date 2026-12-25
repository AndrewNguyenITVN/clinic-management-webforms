namespace ClinicManagement.Models
{
    /// <summary>Các số phải khớp với tham số @KetQua của usp_LuotKham_DangKy.</summary>
    public enum TrangThaiDangKy : byte
    {
        ThanhCong = 0,
        DangCoSoChuaKham = 1,
        KhongCoBenhNhan = 2,
        KhoaHoacBacSiKhongHopLe = 3
    }

    /// <summary>Kết quả của một lần đăng ký khám.</summary>
    public class KetQuaDangKy
    {
        public TrangThaiDangKy TrangThai { get; set; }

        // Số vừa cấp, hoặc số đang có nếu đăng ký trùng; null trong các trường hợp còn lại.
        public int? SoThuTu { get; set; }
    }
}
