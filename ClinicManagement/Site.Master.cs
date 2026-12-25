using System;
using System.Web;
using System.Web.UI;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;

namespace ClinicManagement
{
    public enum LoaiThongBao
    {
        ThanhCong,
        CanhBao,
        Loi
    }

    public partial class SiteMaster : MasterPage
    {
        private const string KhoaNoiDung = "ThongBao.NoiDung";
        private const string KhoaLoai = "ThongBao.Loai";

        protected void Page_Init(object sender, EventArgs e)
        {
            // Không cho trình duyệt lưu trang: sau khi đăng xuất, bấm Back không xem lại được hồ sơ.
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
        }

        // Làm lại ở mọi request, kể cả postback, để menu luôn đúng với người đang đăng nhập.
        protected void Page_Load(object sender, EventArgs e)
        {
            bool laAdmin = Page.User.IsInRole(VaiTro.Admin);

            // Visible = false thì control không được đưa vào HTML, không phải chỉ ẩn bằng CSS.
            phTiepNhan.Visible = laAdmin || Page.User.IsInRole(VaiTro.TiepNhan);
            phKham.Visible = laAdmin || Page.User.IsInRole(VaiTro.BacSi);
            phBaoCao.Visible = laAdmin;
            phQuanTri.Visible = laAdmin;

            NguoiDung nguoiDung = AuthHelper.LayNguoiDungHienTai();
            if (nguoiDung != null)
            {
                litNguoiDung.Text = nguoiDung.HoTen + " (" + VaiTro.LayTenHienThi(nguoiDung.TenVaiTro) + ")";
            }

            HienThongBaoTuTrangTruoc();
        }

        /// <summary>
        /// Hiện thông báo ở đầu trang. Trang con cần khai báo
        /// &lt;%@ MasterType VirtualPath="~/Site.Master" %&gt; để gọi được Master.HienThongBao(...).
        /// </summary>
        public void HienThongBao(string noiDung, LoaiThongBao loai)
        {
            litThongBao.Text = noiDung;     // Mode="Encode" nên nội dung không thể chứa mã HTML
            pnlThongBao.CssClass = "alert alert-dismissible " + LayLopCss(loai);
            pnlThongBao.Visible = true;
        }

        /// <summary>
        /// Giữ thông báo trong Session để trang kế tiếp hiện, dùng ngay trước Response.Redirect.
        /// Không đưa thông tin bệnh nhân vào nội dung, chỉ dùng mã.
        /// </summary>
        public static void GuiThongBaoSangTrangSau(string noiDung, LoaiThongBao loai)
        {
            HttpContext.Current.Session[KhoaNoiDung] = noiDung;
            HttpContext.Current.Session[KhoaLoai] = loai;
        }

        private void HienThongBaoTuTrangTruoc()
        {
            var noiDung = Session[KhoaNoiDung] as string;
            if (noiDung == null)
            {
                return;
            }

            HienThongBao(noiDung, (LoaiThongBao)Session[KhoaLoai]);

            // Xóa ngay để thông báo chỉ hiện một lần.
            Session.Remove(KhoaNoiDung);
            Session.Remove(KhoaLoai);
        }

        private static string LayLopCss(LoaiThongBao loai)
        {
            switch (loai)
            {
                case LoaiThongBao.ThanhCong:
                    return "alert-success";
                case LoaiThongBao.CanhBao:
                    return "alert-warning";
                default:
                    return "alert-danger";
            }
        }
    }
}
