using System;

namespace ClinicManagement.Services
{
    /// <summary>Kho không đủ thuốc để lưu đơn. Message hiện được cho người dùng.</summary>
    public class KhongDuTonKhoException : Exception
    {
        public KhongDuTonKhoException(string tenThuoc, int soLuongCan, int tonKho)
            : base("Không đủ tồn kho: " + tenThuoc + " cần " + soLuongCan + ", trong kho còn " + tonKho
                + ". Đơn chưa được lưu và kho không thay đổi.")
        {
            TenThuoc = tenThuoc;
            SoLuongCan = soLuongCan;
            TonKho = tonKho;
        }

        public string TenThuoc { get; }
        public int SoLuongCan { get; }
        public int TonKho { get; }
    }
}
