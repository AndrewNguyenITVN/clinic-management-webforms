using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.Kham
{
    /// <summary>Xem một lượt khám (?id=5) và ghi chẩn đoán nếu là bác sĩ đang khám lượt đó.</summary>
    public partial class KhamBenh : Page
    {
        private readonly LuotKhamService _service = new LuotKhamService();
        private readonly NguoiDung _nguoiDung = AuthHelper.LayNguoiDungHienTai();

        // Trang .aspx dùng để hiện thông tin; null nếu không tìm thấy hoặc không có quyền xem.
        protected LuotKhamChiTiet LuotKhamDangXem { get; private set; }

        private bool DuocSua
        {
            get
            {
                return LuotKhamDangXem != null
                    && LuotKhamDangXem.TrangThai == TrangThaiLuotKham.DangKham
                    && LuotKhamDangXem.BacSiId == _nguoiDung.NguoiDungId;
            }
        }

        // Đọc lại ở mọi request, kể cả postback, để quyền xem và trạng thái luôn là mới nhất.
        protected void Page_Load(object sender, EventArgs e)
        {
            // id không phải số thì bằng 0; mã trong database bắt đầu từ 1 nên sẽ không tìm thấy.
            int id;
            int.TryParse(Request.QueryString["id"], out id);
            LuotKhamDangXem = _service.LayTheoId(id, _nguoiDung);
            if (LuotKhamDangXem == null)
            {
                // Cùng một câu cho hai trường hợp, để người dò id không biết lượt khám có tồn tại hay không.
                pnlNoiDung.Visible = false;
                Master.HienThongBao("Không tìm thấy lượt khám hoặc bạn không có quyền xem.", LoaiThongBao.Loi);
                return;
            }

            pnlNhap.Visible = DuocSua;
            pnlXem.Visible = !DuocSua;
            txtChanDoan.Attributes["maxlength"] = LuotKhamService.DoDaiChanDoanToiDa.ToString();
            revMaICD.ValidationExpression = LuotKhamService.MauMaICD;
            NapLichSu();

            if (!IsPostBack)
            {
                txtChanDoan.Text = LuotKhamDangXem.ChanDoan;
                txtMaICD.Text = LuotKhamDangXem.MaICD;
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            Luu(false);
        }

        protected void btnHoanThanh_Click(object sender, EventArgs e)
        {
            Luu(true);
        }

        private void Luu(bool hoanThanh)
        {
            // Validator nằm trong Panel bị ẩn thì không chạy và Page.IsValid vẫn là true,
            // nên phải kiểm tra quyền sửa trước.
            if (!DuocSua)
            {
                if (LuotKhamDangXem != null)
                {
                    BaoKhongLuuDuoc();
                }
                return;
            }
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                if (!_service.LuuKham(LuotKhamDangXem.LuotKhamId, _nguoiDung, txtChanDoan.Text, txtMaICD.Text, hoanThanh))
                {
                    BaoKhongLuuDuoc();
                    return;
                }
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
                return;
            }

            // Chuyển trang để nhấn F5 không gửi lại form.
            SiteMaster.GuiThongBaoSangTrangSau(hoanThanh
                ? "Đã hoàn thành khám số " + LuotKhamDangXem.SoThuTu + " (" + LuotKhamDangXem.MaBN + ")."
                : "Đã lưu chẩn đoán.", LoaiThongBao.ThanhCong);
            Response.Redirect(hoanThanh ? "~/Kham/DanhSachCho" : "~/Kham/KhamBenh?id=" + LuotKhamDangXem.LuotKhamId, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void BaoKhongLuuDuoc()
        {
            Master.HienThongBao("Không lưu được: lượt khám đã hoàn thành hoặc không do bạn khám.", LoaiThongBao.Loi);
        }

        private void NapLichSu()
        {
            grvLichSu.DataSource = _service.LayLichSu(LuotKhamDangXem, _nguoiDung);
            grvLichSu.DataBind();
            if (grvLichSu.HeaderRow != null)
            {
                grvLichSu.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }
    }
}
