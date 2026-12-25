namespace ClinicManagement.Models
{
    /// <summary>Dòng thuốc trong đơn kèm tên, đơn vị và tồn kho của thuốc, dùng để hiển thị.</summary>
    public class DongDonThuoc : ChiTietDonThuoc
    {
        public string TenThuoc { get; set; }
        public string DonViTinh { get; set; }
        public int TonKho { get; set; }  // chỉ có khi đang kê, chưa lưu

        public decimal ThanhTien
        {
            get { return SoLuong * DonGia; }
        }
    }
}
