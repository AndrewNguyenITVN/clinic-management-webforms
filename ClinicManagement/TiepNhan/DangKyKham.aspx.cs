using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.TiepNhan
{
    /// <summary>Đăng ký khám cho một bệnh nhân (?benhNhanId=5) và cấp số thứ tự.</summary>
    public partial class DangKyKham : Page
    {
        private readonly LuotKhamService _service = new LuotKhamService();

        // Trang .aspx dùng để hiện thông tin; null nếu không tìm thấy.
        protected BenhNhan BenhNhanDangKy { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Vào thẳng trang này, chưa chọn ai: hiện ô tìm bệnh nhân.
            if (Request.QueryString["benhNhanId"] == null)
            {
                HienOTimBenhNhan();
                return;
            }

            // Đọc lại ở mọi request, kể cả postback, vì thông tin bệnh nhân không được giữ trong ViewState.
            // Mã không phải số thì id bằng 0; mã trong database bắt đầu từ 1 nên sẽ không tìm thấy.
            int id;
            int.TryParse(Request.QueryString["benhNhanId"], out id);
            BenhNhanDangKy = new BenhNhanService().LayTheoId(id);
            if (BenhNhanDangKy == null)
            {
                BaoKhongTimThay();
                return;
            }

            // TextBox nhiều dòng không tự xuất thuộc tính maxlength từ MaxLength.
            txtLyDoKham.Attributes["maxlength"] = LuotKhamService.DoDaiLyDoToiDa.ToString();

            // Nạp lại khi postback sẽ làm mất lựa chọn; các dòng của DropDownList đã nằm trong ViewState.
            if (!IsPostBack)
            {
                NhatKyService.Ghi(NhatKyHanhDong.Xem, NhatKyBang.BenhNhan, id);
                NapKhoa();
                NapBacSi();
            }
        }

        protected void ddlKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            NapBacSi();
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            if (BenhNhanDangKy == null || !Page.IsValid)
            {
                return;
            }

            int khoaId = int.Parse(ddlKhoa.SelectedValue);
            int? bacSiId = ddlBacSi.SelectedValue.Length == 0 ? (int?)null : int.Parse(ddlBacSi.SelectedValue);

            try
            {
                KetQuaDangKy ketQua = _service.DangKy(BenhNhanDangKy.BenhNhanId, khoaId, bacSiId, txtLyDoKham.Text);
                XuLyKetQua(ketQua);
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
            }
        }

        private void XuLyKetQua(KetQuaDangKy ketQua)
        {
            string tenKhoa = ddlKhoa.SelectedItem.Text;
            switch (ketQua.TrangThai)
            {
                case TrangThaiDangKy.ThanhCong:
                    // Chuyển trang để nhấn F5 không gửi lại form.
                    SiteMaster.GuiThongBaoSangTrangSau("Đã đăng ký khám cho " + BenhNhanDangKy.MaBN
                        + ". Khoa " + tenKhoa + ", số thứ tự " + ketQua.SoThuTu + ".", LoaiThongBao.ThanhCong);
                    Response.Redirect("~/TiepNhan/BenhNhan", false);
                    Context.ApplicationInstance.CompleteRequest();
                    break;
                case TrangThaiDangKy.DangCoSoChuaKham:
                    Master.HienThongBao("Hôm nay bệnh nhân này đã có số thứ tự " + ketQua.SoThuTu
                        + " ở khoa " + tenKhoa + " và chưa khám xong.", LoaiThongBao.CanhBao);
                    break;
                case TrangThaiDangKy.KhongCoBenhNhan:
                    BaoKhongTimThay();
                    break;
                default:
                    // Ví dụ: bác sĩ vừa bị khóa tài khoản sau khi trang được mở.
                    Master.HienThongBao("Khoa hoặc bác sĩ không còn hợp lệ. Vui lòng chọn lại.", LoaiThongBao.Loi);
                    NapBacSi();
                    break;
            }
        }

        private void NapKhoa()
        {
            ddlKhoa.DataSource = _service.LayDanhSachKhoa();
            ddlKhoa.DataTextField = "TenKhoa";
            ddlKhoa.DataValueField = "KhoaId";
            ddlKhoa.DataBind();
            ddlKhoa.Items.Insert(0, new ListItem("-- Chọn khoa --", string.Empty));
        }

        private void NapBacSi()
        {
            // Xóa lựa chọn cũ trước: bác sĩ của khoa trước không có trong danh sách của khoa mới.
            ddlBacSi.Items.Clear();
            ddlBacSi.ClearSelection();

            bool daChonKhoa = ddlKhoa.SelectedValue.Length > 0;
            if (daChonKhoa)
            {
                ddlBacSi.DataSource = _service.LayBacSiTheoKhoa(int.Parse(ddlKhoa.SelectedValue));
                ddlBacSi.DataTextField = "HoTen";
                ddlBacSi.DataValueField = "NguoiDungId";
                ddlBacSi.DataBind();
            }
            ddlBacSi.Items.Insert(0, new ListItem("Chưa phân bác sĩ", string.Empty));
            ddlBacSi.Enabled = daChonKhoa;
        }

        private void HienOTimBenhNhan()
        {
            pnlForm.Visible = false;
            pnlChonBenhNhan.Visible = true;
        }

        private void BaoKhongTimThay()
        {
            HienOTimBenhNhan();
            Master.HienThongBao("Không tìm thấy bệnh nhân.", LoaiThongBao.Loi);
        }
    }
}
