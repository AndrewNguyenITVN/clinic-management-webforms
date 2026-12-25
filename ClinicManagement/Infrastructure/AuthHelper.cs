using System;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Security;
using ClinicManagement.Models;

namespace ClinicManagement.Infrastructure
{
    /// <summary>Ghi và đọc cookie đăng nhập của Forms Authentication.</summary>
    public static class AuthHelper
    {
        /// <summary>
        /// Tạo cookie đăng nhập. UserData có dạng "Id|KhoaId|VaiTro|HoTen", nhờ đó các trang sau
        /// biết ai đang đăng nhập mà không phải truy vấn database mỗi lần.
        /// </summary>
        public static void TaoCookieDangNhap(HttpContext context, NguoiDung nguoiDung)
        {
            // HoTen để cuối cùng: nếu có ký tự | thì cũng không làm lệch các phần trước.
            string userData = string.Join("|",
                nguoiDung.NguoiDungId, nguoiDung.KhoaId, nguoiDung.TenVaiTro, nguoiDung.HoTen);

            DateTime bayGio = DateTime.Now;
            var ticket = new FormsAuthenticationTicket(2, nguoiDung.TenDangNhap, bayGio,
                bayGio.Add(FormsAuthentication.Timeout), false, userData, FormsAuthentication.FormsCookiePath);

            // Encrypt vừa mã hóa vừa ký, nên người dùng không đọc hay sửa được vai trò trong cookie.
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
        /// Gọi ở mỗi request: đọc vai trò từ ticket và gán vào Context.User,
        /// để User.IsInRole và thẻ authorization trong Web.config dùng được.
        /// </summary>
        public static void GanNguoiDung(HttpContext context)
        {
            if (context.User == null || !(context.User.Identity is FormsIdentity))
            {
                return;     // chưa đăng nhập
            }

            NguoiDung nguoiDung = DocTicket(context);
            context.User = nguoiDung == null
                // Ticket sai định dạng thì coi như chưa đăng nhập.
                ? new GenericPrincipal(new GenericIdentity(string.Empty), new string[0])
                : new GenericPrincipal(context.User.Identity, new[] { nguoiDung.TenVaiTro });
        }

        /// <summary>
        /// Người đang đăng nhập, hoặc null. Chỉ có Id, tên đăng nhập, khoa, vai trò và họ tên
        /// tại thời điểm đăng nhập.
        /// </summary>
        public static NguoiDung LayNguoiDungHienTai()
        {
            return DocTicket(HttpContext.Current);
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

        private static NguoiDung DocTicket(HttpContext context)
        {
            var identity = context?.User?.Identity as FormsIdentity;
            if (identity == null)
            {
                return null;
            }

            string[] phan = identity.Ticket.UserData.Split(new[] { '|' }, 4);
            int nguoiDungId;
            if (phan.Length != 4 || !int.TryParse(phan[0], out nguoiDungId))
            {
                return null;
            }

            int khoaId;
            return new NguoiDung
            {
                NguoiDungId = nguoiDungId,
                TenDangNhap = identity.Name,
                KhoaId = int.TryParse(phan[1], out khoaId) ? khoaId : (int?)null,
                TenVaiTro = phan[2],
                HoTen = phan[3]
            };
        }
    }
}
