using System;
using System.Globalization;
using System.Web.Services;
using System.Web.UI;
using ClinicManagement.Services;

namespace ClinicManagement.BaoCao
{
    /// <summary>Biểu đồ lượt khám và top thuốc. Chỉ admin vào được (thẻ location BaoCao trong Web.config).</summary>
    public partial class TongQuan : Page
    {
        /// <summary>
        /// JavaScript gọi bằng POST tới TongQuan.aspx/LaySoLieu, ngày dạng yyyy-MM-dd.
        /// Phải là static: ASP.NET không tạo trang, không có ViewState hay control nào ở đây.
        /// ASP.NET tự đổi kết quả thành JSON và bọc trong thuộc tính d.
        /// </summary>
        [WebMethod]
        public static object LaySoLieu(string tuNgay, string denNgay)
        {
            DateTime tu, den;
            if (!DocNgay(tuNgay, out tu) || !DocNgay(denNgay, out den))
            {
                return new { Loi = "Vui lòng chọn đủ từ ngày và đến ngày." };
            }

            try
            {
                return new { SoLieu = new ThongKeService().LaySoLieuBaoCao(tu, den) };
            }
            catch (DuLieuKhongHopLeException loi)
            {
                // Trả lỗi như dữ liệu bình thường. Nếu để exception thoát ra,
                // máy khách ở xa chỉ nhận được một câu lỗi chung bằng tiếng Anh.
                return new { Loi = loi.Message };
            }
        }

        private static bool DocNgay(string giaTri, out DateTime ngay)
        {
            return DateTime.TryParseExact(giaTri, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngay);
        }
    }
}
