using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.Kham
{
    /// <summary>Xem một lượt khám (?id=5). Bác sĩ đang khám lượt đó được ghi chẩn đoán và kê đơn.</summary>
    public partial class KhamBenh : Page
    {
        private readonly LuotKhamService _service = new LuotKhamService();
        private readonly DonThuocService _donThuocService = new DonThuocService();
        private readonly NguoiDung _nguoiDung = AuthHelper.LayNguoiDungHienTai();
        private DonThuoc _donThuoc;     // đơn đã lưu; null nếu chưa có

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

        private bool DuocKeDon
        {
            get { return DuocSua && LuotKhamDangXem.ChanDoan != null && _donThuoc == null; }
        }

        // Các dòng thuốc đang kê, chưa lưu. ViewState giữ chúng qua các lần postback của đúng trang này.
        // Chỉ dùng mã thuốc, số lượng và cách dùng; tên và giá luôn đọc lại từ database.
        private List<ChiTietDonThuoc> DonTam
        {
            get { return (List<ChiTietDonThuoc>)ViewState["DonTam"] ?? new List<ChiTietDonThuoc>(); }
            set { ViewState["DonTam"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            NapLuotKham();
            if (LuotKhamDangXem == null)
            {
                return;
            }

            txtChanDoan.Attributes["maxlength"] = LuotKhamService.DoDaiChanDoanToiDa.ToString();
            txtCachDung.MaxLength = DonThuocService.DoDaiCachDungToiDa;
            txtLoiDan.Attributes["maxlength"] = DonThuocService.DoDaiLoiDanToiDa.ToString();
            revMaICD.ValidationExpression = LuotKhamService.MauMaICD;
            rgvSoLuong.MinimumValue = "1";
            rgvSoLuong.MaximumValue = DonThuocService.SoLuongToiDa.ToString();
            rgvSoLuong.ErrorMessage = "Từ 1 đến " + DonThuocService.SoLuongToiDa + ".";

            if (!IsPostBack)
            {
                GhiNhatKyXem();
                txtChanDoan.Text = LuotKhamDangXem.ChanDoan;
                txtMaICD.Text = LuotKhamDangXem.MaICD;
                if (DuocSua)
                {
                    NapThuoc();
                }
            }
        }

        // PreRender chạy sau mọi sự kiện bấm nút, nên bảng luôn đúng với DonTam mới nhất.
        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (DuocKeDon)
            {
                List<DongDonThuoc> cacDong = _donThuocService.GhepThongTinThuoc(DonTam);
                NapBang(grvDonTam, cacDong);
                litTongTam.Text = DinhDangTien(DonThuocService.TinhTongTien(cacDong));
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            // Không chuyển trang, để không mất các dòng thuốc đang kê dở.
            // Nhấn F5 chỉ ghi lại đúng nội dung cũ nên không gây hại.
            if (LuuChanDoan(false))
            {
                NapLuotKham();
                Master.HienThongBao("Đã lưu chẩn đoán.", LoaiThongBao.ThanhCong);
            }
        }

        protected void btnHoanThanh_Click(object sender, EventArgs e)
        {
            if (DuocKeDon && DonTam.Count > 0)
            {
                Master.HienThongBao("Đơn thuốc chưa được lưu. Hãy lưu đơn hoặc xóa hết các dòng thuốc trước khi hoàn thành.",
                    LoaiThongBao.CanhBao);
                return;
            }

            if (LuuChanDoan(true))
            {
                SiteMaster.GuiThongBaoSangTrangSau("Đã hoàn thành khám số " + LuotKhamDangXem.SoThuTu
                    + " (" + LuotKhamDangXem.MaBN + ").", LoaiThongBao.ThanhCong);
                Response.Redirect("~/Kham/DanhSachCho", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnThemDong_Click(object sender, EventArgs e)
        {
            // Validator nằm trong Panel bị ẩn thì không chạy và Page.IsValid vẫn là true,
            // nên phải kiểm tra quyền trước.
            if (!DuocKeDon || !Page.IsValid)
            {
                return;
            }

            List<ChiTietDonThuoc> donTam = DonTam;
            int thuocId = int.Parse(ddlThuoc.SelectedValue);
            if (donTam.Any(x => x.ThuocId == thuocId))
            {
                Master.HienThongBao("Thuốc này đã có trong đơn. Muốn đổi số lượng thì xóa dòng cũ rồi thêm lại.",
                    LoaiThongBao.CanhBao);
                return;
            }

            donTam.Add(new ChiTietDonThuoc
            {
                ThuocId = thuocId,
                SoLuong = int.Parse(txtSoLuong.Text),
                CachDung = txtCachDung.Text
            });
            DonTam = donTam;

            NapThuoc();
            txtSoLuong.Text = string.Empty;
            txtCachDung.Text = string.Empty;
            ddlThuoc.Focus();   // để nhập tiếp thuốc sau, trang không nhảy lên đầu
        }

        // Tên và giá thuốc không cần giữ trong ViewState vì bảng được nạp lại ở mọi request.
        // Riêng nút Xóa vẫn bật ViewState để nhớ mã thuốc của dòng.
        protected void grvDonTam_RowCreated(object sender, GridViewRowEventArgs e)
        {
            e.Row.ViewStateMode = ViewStateMode.Disabled;
        }

        protected void grvDonTam_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            var dong = e.Row.DataItem as DongDonThuoc;
            if (dong != null && dong.SoLuong > dong.TonKho)
            {
                // Chỉ để báo sớm. Việc chặn thật nằm ở lúc lưu, vì tồn kho có thể đổi sau khi trang hiện ra.
                e.Row.CssClass = "table-danger";
            }
        }

        protected void grvDonTam_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "XoaDong")
            {
                int thuocId = int.Parse((string)e.CommandArgument);
                DonTam = DonTam.Where(x => x.ThuocId != thuocId).ToList();
                ddlThuoc.Focus();
            }
        }

        protected void btnLuuDon_Click(object sender, EventArgs e)
        {
            if (LuotKhamDangXem == null)
            {
                return;
            }
            if (_donThuoc != null)
            {
                // Ví dụ: nhấn F5 ngay sau khi lưu đơn.
                Master.HienThongBao("Lượt khám này đã có đơn thuốc.", LoaiThongBao.CanhBao);
                return;
            }

            try
            {
                int donThuocId = _donThuocService.KeDon(LuotKhamDangXem.LuotKhamId, _nguoiDung, DonTam, txtLoiDan.Text);
                NhatKyService.Ghi(NhatKyHanhDong.Them, NhatKyBang.DonThuoc, donThuocId);
                Master.HienThongBao("Đã lưu đơn thuốc và trừ kho.", LoaiThongBao.ThanhCong);
            }
            catch (KhongDuTonKhoException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
                NapThuoc();     // cập nhật số còn lại trong danh sách chọn thuốc
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
            }

            // Không chuyển trang, để không mất chẩn đoán đang sửa dở.
            // Nhấn F5 cũng không tạo đơn thứ hai, vì mỗi lượt khám chỉ có một đơn.
            NapLuotKham();
        }

        // Chỉ ghi lúc mở trang. Mỗi lần bấm nút cũng tải lại hồ sơ, nhưng vẫn là một lần xem.
        private void GhiNhatKyXem()
        {
            NhatKyService.Ghi(NhatKyHanhDong.Xem, NhatKyBang.BenhNhan, LuotKhamDangXem.BenhNhanId);
            if (_donThuoc != null)
            {
                NhatKyService.Ghi(NhatKyHanhDong.Xem, NhatKyBang.DonThuoc, _donThuoc.DonThuocId);
            }
        }

        // Gọi ở mọi request và sau khi lưu, để quyền xem và trạng thái luôn là mới nhất.
        private void NapLuotKham()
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
            NapBang(grvLichSu, _service.LayLichSu(LuotKhamDangXem, _nguoiDung));
            NapDonThuoc();
        }

        private void NapDonThuoc()
        {
            _donThuoc = _donThuocService.LayTheoLuotKham(LuotKhamDangXem.LuotKhamId, _nguoiDung);
            pnlKeDon.Visible = DuocKeDon;
            pnlDon.Visible = _donThuoc != null;
            litGhiChuDon.Text = string.Empty;

            if (_donThuoc != null)
            {
                DonTam = null;
                NapBang(grvDon, _donThuoc.CacDong);
                litTongTien.Text = DinhDangTien(DonThuocService.TinhTongTien(_donThuoc.CacDong));
                litLoiDan.Text = _donThuoc.LoiDan ?? "Không có";
            }
            else if (!DuocKeDon)
            {
                litGhiChuDon.Text = DuocSua ? "Lưu chẩn đoán trước khi kê đơn." : "Chưa có đơn thuốc.";
            }
        }

        private void NapThuoc()
        {
            ddlThuoc.Items.Clear();
            ddlThuoc.ClearSelection();
            ddlThuoc.Items.Add(new ListItem("-- Chọn thuốc --", string.Empty));
            foreach (Thuoc thuoc in _donThuocService.LayDanhSachThuoc())
            {
                ddlThuoc.Items.Add(new ListItem(
                    thuoc.TenThuoc + " (" + thuoc.DonViTinh + ") - còn " + thuoc.TonKho, thuoc.ThuocId.ToString()));
            }
        }

        // Trả về true nếu đã lưu. Khi không lưu được thì tự hiện lý do.
        private bool LuuChanDoan(bool hoanThanh)
        {
            // Kiểm tra quyền sửa trước Page.IsValid, lý do như ở btnThemDong_Click.
            if (!DuocSua)
            {
                if (LuotKhamDangXem != null)
                {
                    BaoKhongLuuDuoc();
                }
                return false;
            }
            if (!Page.IsValid)
            {
                return false;
            }

            try
            {
                if (_service.LuuKham(LuotKhamDangXem.LuotKhamId, _nguoiDung, txtChanDoan.Text, txtMaICD.Text, hoanThanh))
                {
                    NhatKyService.Ghi(NhatKyHanhDong.Sua, NhatKyBang.LuotKham, LuotKhamDangXem.LuotKhamId);
                    return true;
                }
                BaoKhongLuuDuoc();
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
            }
            return false;
        }

        private void BaoKhongLuuDuoc()
        {
            Master.HienThongBao("Không lưu được: lượt khám đã hoàn thành hoặc không do bạn khám.", LoaiThongBao.Loi);
        }

        private static void NapBang(GridView bang, object duLieu)
        {
            bang.DataSource = duLieu;
            bang.DataBind();
            if (bang.HeaderRow != null)
            {
                bang.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        private static string DinhDangTien(decimal soTien)
        {
            return soTien.ToString("#,##0.##") + " đ";
        }
    }
}
