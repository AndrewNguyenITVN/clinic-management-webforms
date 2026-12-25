using System;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Security;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.Infrastructure
{
    /// <summary>Ghi và đọc cookie đăng nhập của Forms Authentication.</summary>
    public static class AuthHelper
    {
        private const string KhoaNguoiDung = "NguoiDungHienTai";

        /// <summary>
        /// Tạo cookie đăng nhập. Cookie chỉ cho biết là ai (Id) và phiên nào (MaPhien).
        /// Vai trò và khoa không nằm trong cookie mà đọc từ database ở mỗi request.
        /// </summary>
        public static void TaoCookieDangNhap(HttpContext context, NguoiDung nguoiDung)
        {
            string userData = nguoiDung.NguoiDungId + "|" + nguoiDung.MaPhien;

            DateTime bayGio = DateTime.Now;
            var ticket = new FormsAuthenticationTicket(2, nguoiDung.TenDangNhap, bayGio,
                bayGio.Add(FormsAuthentication.Timeout), false, userData, FormsAuthentication.FormsCookiePath);

            // Encrypt vừa mã hóa vừa ký, nên người dùng không sửa được Id trong cookie để giả làm người khác.
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket))
            {
                Path = FormsAuthentication.FormsCookiePath,
                HttpOnly = true,                                // JavaScript không đọc được cookie
                Secure = context.Request.IsSecureConnection,    // đăng nhập qua HTTPS thì chỉ gửi qua HTTPS
                SameSite = SameSiteMode.Lax                     // trang khác gửi form tới thì không kèm cookie
            };
            context.Response.Cookies.Add(cookie);
        }

        /// <summary>
        /// Gọi ở mỗi request: đọc vai trò hiện tại từ database và gán vào Context.User,
        /// để User.IsInRole và thẻ authorization trong Web.config dùng được.
        /// Tài khoản vừa bị khóa hoặc vừa đặt lại mật khẩu thì bị đăng xuất ngay.
        /// </summary>
        public static void GanNguoiDung(HttpContext context)
        {
            var identity = context.User?.Identity as FormsIdentity;
            if (identity == null)
            {
                return;     // chưa đăng nhập
            }

            NguoiDung nguoiDung = LayTuCookie(identity);
            if (nguoiDung == null)
            {
                FormsAuthentication.SignOut();      // xóa cookie không còn dùng được
                context.User = new GenericPrincipal(new GenericIdentity(string.Empty), new string[0]);
                return;
            }

            context.User = new GenericPrincipal(identity, new[] { nguoiDung.TenVaiTro });
            context.Items[KhoaNguoiDung] = nguoiDung;   // Items chỉ sống trong một request
        }

        /// <summary>
        /// Người đang đăng nhập, hoặc null. Có Id, tên đăng nhập, họ tên, vai trò và khoa,
        /// vừa đọc từ database ở đầu request. Không có hash và salt.
        /// </summary>
        public static NguoiDung LayNguoiDungHienTai()
        {
            return HttpContext.Current.Items[KhoaNguoiDung] as NguoiDung;
        }

        /// <summary>
        /// Chỉ nhận đường dẫn trong cùng website. Nếu không kiểm tra, kẻ xấu có thể gửi link
        /// đăng nhập thật nhưng sau đó đưa người dùng sang trang giả mạo.
        /// </summary>
        public static bool LaDuongDanNoiBo(string url)
        {
            return !string.IsNullOrEmpty(url)
                && url[0] == '/'
                // "//trang-khac.com" và "/\trang-khac.com" được trình duyệt hiểu là website khác
                && (url.Length == 1 || (url[1] != '/' && url[1] != '\\'))
                && !url.Any(char.IsControl);
        }

        // UserData có dạng "Id|MaPhien". Cookie sai định dạng, hoặc của phiên bản cũ, thì trả về null.
        private static NguoiDung LayTuCookie(FormsIdentity identity)
        {
            string[] phan = identity.Ticket.UserData.Split('|');
            int nguoiDungId;
            if (phan.Length != 2 || !int.TryParse(phan[0], out nguoiDungId))
            {
                return null;
            }
            return new AuthService().LayNguoiDungCuaPhien(nguoiDungId, phan[1]);
        }
    }
}
