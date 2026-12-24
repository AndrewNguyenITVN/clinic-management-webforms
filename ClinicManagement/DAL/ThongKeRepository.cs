using System.Data;
using ClinicManagement.Models;

namespace ClinicManagement.DAL
{
    /// <summary>Các truy vấn số liệu tổng hợp.</summary>
    public class ThongKeRepository
    {
        public SoLieuTrangChu LaySoLieuTrangChu()
        {
            // Procedure luôn trả về đúng một dòng, kể cả khi chưa có dữ liệu.
            DataRow dong = DbHelper.ExecuteDataTable("dbo.usp_TrangChu_LaySoLieu").Rows[0];

            return new SoLieuTrangChu
            {
                LuotKhamHomNay = (int)dong["LuotKhamHomNay"],
                DangCho = (int)dong["DangCho"],
                BenhNhanMoiTrongThang = (int)dong["BenhNhanMoiTrongThang"]
            };
        }
    }
}
