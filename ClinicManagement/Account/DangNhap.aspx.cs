using System;
using System.Web.UI;
using ClinicManagement.Infrastructure;
using ClinicManagement.Services;

namespace ClinicManagement.Account
{
    public partial class DangNhap : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Đã đăng nhập mà vẫn bị chuyển tới đây kèm ReturnUrl nghĩa là không đủ quyền.
            pnlKhongCoQuyen.Visible = !IsPostBack
                && Request.IsAuthenticated
                && !string.IsNullOrEmpty(Request.QueryString["ReturnUrl"]);
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            // Validator cũng chạy ở server, phòng khi trình duyệt tắt JavaScript.
            if (!Page.IsValid)
            {
                return;
            }

            KetQuaDangNhap ketQua = new AuthService().DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
            switch (ketQua.TrangThai)
            {
                case TrangThaiDangNhap.ThanhCong:
                    AuthHelper.TaoCookieDangNhap(Context, ketQua.NguoiDung);
                    ChuyenVeTrangTruoc();
                    break;
                case TrangThaiDangNhap.BiKhoa:
                    HienLoi("Tài khoản tạm khóa do nhập sai nhiều lần. Vui lòng thử lại sau "
                        + ketQua.KhoaDenLuc.Value.ToString("HH:mm") + ".");
                    break;
                case TrangThaiDangNhap.NgungHoatDong:
                    HienLoi("Tài khoản đã ngừng hoạt động. Vui lòng liên hệ quản trị viên.");
                    break;
                default:
                    // Không nói rõ sai tên hay sai mật khẩu, để người lạ không dò được tên đăng nhập.
                    HienLoi("Tên đăng nhập hoặc mật khẩu không đúng.");
                    break;
            }
        }

        // ReturnUrl do Forms Authentication tự thêm khi chuyển người chưa đăng nhập tới đây.
        private void ChuyenVeTrangTruoc()
        {
            string returnUrl = Request.QueryString["ReturnUrl"];
            Response.Redirect(AuthHelper.LaDuongDanNoiBo(returnUrl) ? returnUrl : "~/", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void HienLoi(string noiDung)
        {
            litLoi.Text = noiDung;
            pnlLoi.Visible = true;
        }
    }
}
