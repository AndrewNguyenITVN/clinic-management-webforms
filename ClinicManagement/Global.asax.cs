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
    }
}
