using System.Collections.Generic;

namespace ClinicManagement.Models
{
    /// <summary>Số liệu của trang báo cáo trong một khoảng ngày.</summary>
    public class SoLieuBaoCao
    {
        public List<SoLuotKham> TheoNgay { get; set; }
        public List<SoLuotKham> TheoKhoa { get; set; }
        public List<ThuocDuocKe> TopThuoc { get; set; }
    }

    /// <summary>Một điểm trên biểu đồ.</summary>
    public class SoLuotKham
    {
        public string Nhan { get; set; }  // ngày dạng dd/MM/yyyy, hoặc tên khoa
        public int SoLuot { get; set; }
    }

    public class ThuocDuocKe
    {
        public string TenThuoc { get; set; }
        public string DonViTinh { get; set; }
        public int SoDon { get; set; }
        public int TongSoLuong { get; set; }
    }
}
