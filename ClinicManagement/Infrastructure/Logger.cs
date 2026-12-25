using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Hosting;

namespace ClinicManagement.Infrastructure
{
    /// <summary>
    /// Ghi lỗi của chương trình vào App_Data/Logs, mỗi ngày một file.
    /// IIS không cho tải file trong App_Data qua trình duyệt.
    /// </summary>
    public static class Logger
    {
        // Nhiều request có thể lỗi cùng lúc; khóa để chúng không giành nhau một file.
        private static readonly object Khoa = new object();

        /// <summary>Ghi đầy đủ một lỗi. Trả về mã lỗi để hiện cho người dùng đọc lại cho quản trị viên.</summary>
        public static string GhiLoi(Exception loi)
        {
            // ToString gồm loại lỗi, thông báo, lỗi bên trong và vị trí trong code.
            return Ghi(loi.ToString());
        }

        /// <summary>Ghi một dòng ngắn. Không đưa dữ liệu người dùng nhập vào nội dung.</summary>
        public static string Ghi(string noiDung)
        {
            string maLoi = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant();
            try
            {
                DateTime bayGio = DateTime.Now;
                string thuMuc = HostingEnvironment.MapPath("~/App_Data/Logs");
                string file = Path.Combine(thuMuc, "loi-" + bayGio.ToString("yyyy-MM-dd") + ".log");
                string dong = bayGio.ToString("yyyy-MM-dd HH:mm:ss") + " [" + maLoi + "] " + MoTaRequest()
                    + Environment.NewLine + noiDung + Environment.NewLine + Environment.NewLine;

                lock (Khoa)
                {
                    Directory.CreateDirectory(thuMuc);      // đã có thì không làm gì
                    File.AppendAllText(file, dong, Encoding.UTF8);
                }
            }
            catch (Exception)
            {
                // Cố ý bỏ qua, ví dụ khi đầy ổ đĩa. Ghi log hỏng không được làm hỏng thêm trang của người dùng.
            }
            return maLoi;
        }

        // Không ghi nội dung form và phần sau dấu ? vì có thể chứa thông tin bệnh nhân.
        private static string MoTaRequest()
        {
            HttpContext context = HttpContext.Current;
            if (context == null)
            {
                return string.Empty;
            }

            string ten = context.User == null ? string.Empty : context.User.Identity.Name;

            // AbsolutePath vẫn giữ dạng %0A, nên địa chỉ có ký tự xuống dòng không tạo được dòng log giả.
            return context.Request.HttpMethod + " " + context.Request.Url.AbsolutePath
                + " | " + (string.IsNullOrEmpty(ten) ? "chưa đăng nhập" : ten);
        }
    }
}
