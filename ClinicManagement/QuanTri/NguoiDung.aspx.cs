using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.QuanTri
{
    /// <summary>Quản lý tài khoản: thêm, khóa/mở khóa, đặt lại mật khẩu. Chỉ admin vào được.</summary>
    public partial class QuanLyNguoiDung : Page   // không đặt tên NguoiDung để khỏi trùng với Models.NguoiDung
    {
        private readonly NguoiDungService _service = new NguoiDungService();
        private readonly NguoiDung _nguoiDangNhap = AuthHelper.LayNguoiDungHienTai();

        protected void Page_Load(object sender, EventArgs e)
        {
            revTenDangNhap.ValidationExpression = NguoiDungService.MauTenDangNhap;

            if (!IsPostBack)
            {
                NapVaiTroVaKhoa();
                NapBang();
            }
        }

        protected void ddlVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Panel ẩn thì RequiredFieldValidator bên trong cũng không chạy.
            pnlKhoa.Visible = ddlVaiTro.SelectedValue == VaiTro.BacSi;
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            var nguoiDung = new NguoiDung
            {
                TenDangNhap = txtTenDangNhap.Text,
                HoTen = txtHoTen.Text,
                TenVaiTro = ddlVaiTro.SelectedValue,
                KhoaId = pnlKhoa.Visible ? int.Parse(ddlKhoa.SelectedValue) : (int?)null
            };

            try
            {
                string matKhau = _service.Them(nguoiDung);

                // Không chuyển trang như các form khác, vì muốn vậy phải cất mật khẩu vào Session.
                // Nhấn F5 gửi lại form thì bị báo trùng tên đăng nhập, không tạo thêm tài khoản.
                HienMatKhau(nguoiDung.TenDangNhap, matKhau);
                XoaForm();
                NapBang();
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
            }
        }

        protected void grvNguoiDung_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var khoa = grvNguoiDung.DataKeys[int.Parse((string)e.CommandArgument)].Values;
            var nguoiDungId = (int)khoa["NguoiDungId"];
            var tenDangNhap = (string)khoa["TenDangNhap"];

            try
            {
                switch (e.CommandName)
                {
                    case "Khoa":
                        BaoKetQua(_service.DatTrangThai(nguoiDungId, false, _nguoiDangNhap), "Đã khóa tài khoản " + tenDangNhap + ".");
                        break;
                    case "MoKhoa":
                        BaoKetQua(_service.DatTrangThai(nguoiDungId, true, _nguoiDangNhap), "Đã mở khóa tài khoản " + tenDangNhap + ".");
                        break;
                    case "DatLaiMatKhau":
                        string matKhau = _service.DatLaiMatKhau(nguoiDungId, _nguoiDangNhap);
                        if (matKhau == null)
                        {
                            BaoKetQua(false, null);
                        }
                        else
                        {
                            HienMatKhau(tenDangNhap, matKhau);
                        }
                        break;
                }
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
            }
            NapBang();
        }

        // Ba hàm protected dưới đây được gọi trong NguoiDung.aspx.
        protected bool LaChinhMinh(NguoiDung nguoiDung)
        {
            return nguoiDung.NguoiDungId == _nguoiDangNhap.NguoiDungId;
        }

        protected static string LayTenTrangThai(NguoiDung nguoiDung)
        {
            if (!nguoiDung.DangHoatDong)
            {
                return "Đã khóa";
            }
            return DangKhoaTam(nguoiDung)
                ? "Tạm khóa đến " + nguoiDung.KhoaDenLuc.Value.ToString("HH:mm")
                : "Đang hoạt động";
        }

        protected static string LayLopTrangThai(NguoiDung nguoiDung)
        {
            if (!nguoiDung.DangHoatDong)
            {
                return "text-bg-secondary";
            }
            return DangKhoaTam(nguoiDung) ? "text-bg-warning" : "text-bg-success";
        }

        // Khóa tạm 15 phút do nhập sai mật khẩu 5 lần.
        private static bool DangKhoaTam(NguoiDung nguoiDung)
        {
            return nguoiDung.KhoaDenLuc > DateTime.Now;
        }

        private void HienMatKhau(string tenDangNhap, string matKhau)
        {
            litTenDangNhap.Text = tenDangNhap;
            litMatKhau.Text = matKhau;
            pnlMatKhau.Visible = true;
        }

        private void BaoKetQua(bool thanhCong, string noiDung)
        {
            Master.HienThongBao(thanhCong ? noiDung : "Không tìm thấy tài khoản này.",
                thanhCong ? LoaiThongBao.ThanhCong : LoaiThongBao.Loi);
        }

        private void XoaForm()
        {
            txtTenDangNhap.Text = string.Empty;
            txtHoTen.Text = string.Empty;
            ddlVaiTro.ClearSelection();
            ddlKhoa.ClearSelection();
            pnlKhoa.Visible = false;
        }

        private void NapVaiTroVaKhoa()
        {
            ddlVaiTro.Items.Add(new ListItem("-- Chọn vai trò --", string.Empty));
            foreach (string tenVaiTro in new[] { VaiTro.TiepNhan, VaiTro.BacSi, VaiTro.Admin })
            {
                ddlVaiTro.Items.Add(new ListItem(VaiTro.LayTenHienThi(tenVaiTro), tenVaiTro));
            }

            ddlKhoa.DataSource = _service.LayDanhSachKhoa();
            ddlKhoa.DataTextField = "TenKhoa";
            ddlKhoa.DataValueField = "KhoaId";
            ddlKhoa.DataBind();
            ddlKhoa.Items.Insert(0, new ListItem("-- Chọn khoa --", string.Empty));
        }

        private void NapBang()
        {
            grvNguoiDung.DataSource = _service.LayTatCa();
            grvNguoiDung.DataBind();
        }
    }
}
