using System;
using System.Web;
using System.Web.UI;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.Kham
{
    /// <summary>Bản in khổ A5 của đơn thuốc. ?id= là mã lượt khám, giống trang KhamBenh.</summary>
    public partial class InDonThuoc : Page
    {
        protected LuotKhamChiTiet LuotKham { get; private set; }
        protected DonThuoc DonThuoc { get; private set; }
        protected string DiaChi { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Trang này không dùng Site.Master nên phải tự cấm trình duyệt lưu lại.
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // id không phải số thì bằng 0; mã trong database bắt đầu từ 1 nên sẽ không tìm thấy.
            int id;
            int.TryParse(Request.QueryString["id"], out id);

            // Cả hai hàm đều lọc theo khoa của người xem, nên đổi id sang khoa khác thì nhận null.
            NguoiDung nguoiDung = AuthHelper.LayNguoiDungHienTai();
            LuotKham = new LuotKhamService().LayTheoId(id, nguoiDung);
            DonThuoc = new DonThuocService().LayTheoLuotKham(id, nguoiDung);
            if (LuotKham == null || DonThuoc == null)
            {
                pnlDon.Visible = false;
                pnlKhongTimThay.Visible = true;
                return;
            }

            NhatKyService.Ghi(NhatKyHanhDong.In, NhatKyBang.DonThuoc, DonThuoc.DonThuocId);

            // Hàm này không kiểm tra quyền, nên chỉ gọi sau khi đã chắc người xem được phép.
            DiaChi = new BenhNhanService().LayTheoId(LuotKham.BenhNhanId).DiaChi;

            // Tiêu đề trang thường được trình duyệt in ở mép giấy, nên chỉ dùng mã, không dùng tên.
            Title = "Đơn thuốc " + LuotKham.MaBN;
            rptThuoc.DataSource = DonThuoc.CacDong;
            rptThuoc.DataBind();
        }
    }
}
