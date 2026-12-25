using System;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using ClinicManagement.Infrastructure;

namespace ClinicManagement
{
    public class Global : HttpApplication
    {
        // Chạy một lần khi ứng dụng khởi động.
        void Application_Start(object sender, EventArgs e)
        {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

#if DEBUG
            TaiKhoanMau.TaoNeuChuaCo();
#endif
        }

        // Chạy ở mỗi request, ngay sau khi Forms Authentication giải mã cookie
        // và trước khi ASP.NET kiểm tra quyền vào trang.
        void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            AuthHelper.GanNguoiDung(Context);
        }

        // Chạy khi có lỗi mà không nơi nào catch. Lỗi trong WebMethod không tới đây.
        void Application_Error(object sender, EventArgs e)
        {
            Exception loi = Server.GetLastError();
            if (loi is HttpUnhandledException && loi.InnerException != null)
            {
                loi = loi.InnerException;   // lỗi trong trang luôn bị bọc thêm một lớp này
            }

            Server.ClearError();
            Response.Clear();

            int maHttp = LayMaHttp(loi);
            if (maHttp == 404)
            {
                // Chỉ đặt mã, IIS sẽ gọi Loi.aspx theo thẻ httpErrors. Không Transfer ở đây được:
                // địa chỉ có ký tự bị cấm như dấu < sẽ gây lỗi lần nữa khi vẽ Loi.aspx.
                Response.StatusCode = 404;
                return;
            }

            if (maHttp == 400)
            {
                // Không ghi loi.Message, vì trong đó có nội dung người dùng vừa gõ.
                Logger.Ghi("Bị chặn vì nội dung nhập có thẻ HTML.");
            }
            else
            {
                Context.Items[Loi.KhoaMaLoi] = Logger.GhiLoi(loi);
            }
            Context.Items[Loi.KhoaMaHttp] = maHttp;

            // Transfer thay vì Redirect: địa chỉ trên trình duyệt giữ nguyên và mã HTTP vẫn là mã lỗi.
            Server.Transfer("~/Loi.aspx", false);   // false: bỏ form cũ, nếu không nội dung bị chặn sẽ gây lỗi lần nữa
        }

        // Gom về ba loại: 400 là nhập thẻ HTML, 404 là địa chỉ sai, 500 là lỗi của chương trình.
        private static int LayMaHttp(Exception loi)
        {
            if (loi is HttpRequestValidationException)
            {
                return 400;
            }
            var loiHttp = loi as HttpException;
            bool diaChiSai = loiHttp != null && loiHttp.GetHttpCode() >= 400 && loiHttp.GetHttpCode() < 500;
            return diaChiSai ? 404 : 500;
        }
    }
}
