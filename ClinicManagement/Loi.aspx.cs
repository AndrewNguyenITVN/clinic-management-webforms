using System;
using System.Web;
using System.Web.UI;

namespace ClinicManagement
{
    /// <summary>
    /// Trang báo lỗi. Có hai đường tới đây: Application_Error trong Global.asax,
    /// và IIS khi không tìm thấy trang (thẻ httpErrors trong Web.config).
    /// </summary>
    public partial class Loi : Page
    {
        /// <summary>Khóa trong Context.Items mà Application_Error dùng để gửi dữ liệu sang trang này.</summary>
        public const string KhoaMaHttp = "Loi.MaHttp";
        public const string KhoaMaLoi = "Loi.MaLoi";

        protected string TieuDe { get; private set; }
        protected string NoiDung { get; private set; }
        protected string MaLoi { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Không có gì trong Items: IIS gọi trang này vì không tìm thấy trang.
            int maHttp = Context.Items[KhoaMaHttp] as int? ?? 404;
            switch (maHttp)
            {
                case 404:
                    TieuDe = "Không tìm thấy trang";
                    NoiDung = "Địa chỉ này không tồn tại hoặc đã được đổi.";
                    break;
                case 400:
                    TieuDe = "Nội dung không hợp lệ";
                    NoiDung = "Nội dung có thẻ HTML như <b> nên bị chặn và chưa được lưu. Vui lòng quay lại và nhập lại.";
                    break;
                default:
                    TieuDe = "Có lỗi xảy ra";
                    NoiDung = "Vui lòng thử lại sau. Nếu vẫn lỗi, hãy đọc mã dưới đây cho quản trị viên.";
                    MaLoi = Context.Items[KhoaMaLoi] as string;
                    break;
            }

            Response.StatusCode = maHttp;
            Response.TrySkipIisCustomErrors = true;     // không có dòng này thì IIS thay trang bằng trang lỗi của nó
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
        }
    }
}
