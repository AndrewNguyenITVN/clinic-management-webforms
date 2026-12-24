namespace ClinicManagement.Models
{
    /// <summary>
    /// Trạng thái lượt khám. Các số phải khớp với ràng buộc CK_LuotKham_TrangThai trong database.
    /// Kiểu byte tương ứng với TINYINT.
    /// </summary>
    public enum TrangThaiLuotKham : byte
    {
        ChoKham = 0,
        DangKham = 1,
        DaKham = 2,
        Huy = 3
    }
}
