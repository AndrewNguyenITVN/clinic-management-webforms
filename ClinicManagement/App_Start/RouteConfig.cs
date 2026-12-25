using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Routing;
using Microsoft.AspNet.FriendlyUrls;

namespace ClinicManagement
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            var settings = new FriendlyUrlSettings();
            // Off: không tự chuyển /Trang.aspx thành /Trang. Nếu bật, JavaScript gọi WebMethod
            // (TongQuan.aspx/LaySoLieu) sẽ nhận lỗi 401. Địa chỉ không đuôi .aspx vẫn dùng bình thường.
            settings.AutoRedirectMode = RedirectMode.Off;
            routes.EnableFriendlyUrls(settings);
        }
    }
}
