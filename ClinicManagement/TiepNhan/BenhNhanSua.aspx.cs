using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.TiepNhan
{
    /// <summary>Thêm bệnh nhân (không có ?id=) hoặc sửa bệnh nhân (?id=5).</summary>
    public partial class BenhNhanSua : Page
    {
        private readonly BenhNhanService _service = new BenhNhanService();

        private bool LaThemMoi
        {
            get { return Request.QueryString["id"] == null; }
        }

        // id không phải số thì coi là 0. Mã trong database bắt đầu từ 1 nên 0 luôn là "không tìm thấy".
        private int BenhNhanId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
            }
        }

        // Mã những người trùng số đã hiện cho người dùng xem ở lần cảnh báo gần nhất.
        // Chỉ lưu mã, vì ViewState nằm trong HTML và giải mã đọc được.
        private string MaDaCanhBao
        {
            get { return (string)ViewState["MaDaCanhBao"] ?? string.Empty; }
            set { ViewState["MaDaCanhBao"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Title = LaThemMoi ? "Thêm bệnh nhân" : "Sửa bệnh nhân";

            // Page_Load chạy trước khi Validator kiểm tra, nên gán quy tắc ở đây là kịp.
            // Lấy quy tắc từ Service để trang và Service không bao giờ lệch nhau.
            rgvNgaySinh.MinimumValue = DinhDangNgay(BenhNhanService.NgaySinhSomNhat);
            rgvNgaySinh.MaximumValue = DinhDangNgay(DateTime.Today);
            revSoDienThoai.ValidationExpression = BenhNhanService.MauSoDienThoai;
            revSoTheBHYT.ValidationExpression = BenhNhanService.MauSoTheBHYT;

            // Chỉ nạp ở lần mở đầu tiên. Nạp lại khi postback sẽ đè mất dữ liệu người dùng vừa gõ.
            if (!IsPostBack && !LaThemMoi)
            {
                NapBenhNhan();
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            Luu(string.Empty);
        }

        protected void btnVanLuu_Click(object sender, EventArgs e)
        {
            Luu(MaDaCanhBao);
        }

        private void NapBenhNhan()
        {
            BenhNhan benhNhan = _service.LayTheoId(BenhNhanId);
            if (benhNhan == null)
            {
                BaoKhongTimThay();
                return;
            }

            NhatKyService.Ghi(NhatKyHanhDong.Xem, NhatKyBang.BenhNhan, benhNhan.BenhNhanId);
            pnlMaBN.Visible = true;
            litMaBN.Text = benhNhan.MaBN;
            txtHoTen.Text = benhNhan.HoTen;
            txtNgaySinh.Text = DinhDangNgay(benhNhan.NgaySinh);
            ddlGioiTinh.SelectedValue = benhNhan.GioiTinh;
            txtSoDienThoai.Text = benhNhan.SoDienThoai;
            txtDiaChi.Text = benhNhan.DiaChi;
            txtSoTheBHYT.Text = benhNhan.SoTheBHYT;
        }

        // maChapNhan: mã những người trùng số mà người dùng đã xem và đồng ý.
        private void Luu(string maChapNhan)
        {
            pnlTrungSo.Visible = false;

            // Validator chạy lại ở server, nên tắt JavaScript vẫn không lọt dữ liệu sai.
            if (!Page.IsValid)
            {
                return;
            }

            // RangeValidator chấp nhận cả năm hai chữ số (05/03/90); ở đây bắt buộc đủ bốn chữ số.
            DateTime ngaySinh;
            if (!DateTime.TryParseExact(txtNgaySinh.Text.Trim(), "d/M/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngaySinh))
            {
                rgvNgaySinh.IsValid = false;    // hiện lỗi ngay cạnh ô ngày sinh
                return;
            }

            // So với danh sách đã đồng ý: nếu người dùng đổi sang một số trùng khác
            // rồi bấm "Vẫn lưu", thì phải cảnh báo lại.
            List<BenhNhan> trungSo = _service.LayNguoiTrungSoDienThoai(txtSoDienThoai.Text, BenhNhanId);
            string maTrungSo = string.Join(",", trungSo.Select(x => x.MaBN));
            if (trungSo.Count > 0 && maTrungSo != maChapNhan)
            {
                MaDaCanhBao = maTrungSo;
                litTrungSo.Text = string.Join(", ", trungSo.Select(x => x.MaBN + " - " + x.HoTen));
                pnlTrungSo.Visible = true;
                return;
            }

            var benhNhan = new BenhNhan
            {
                BenhNhanId = BenhNhanId,
                HoTen = txtHoTen.Text,
                NgaySinh = ngaySinh,
                GioiTinh = ddlGioiTinh.SelectedValue,
                SoDienThoai = txtSoDienThoai.Text,
                DiaChi = txtDiaChi.Text,
                SoTheBHYT = txtSoTheBHYT.Text
            };

            try
            {
                if (LaThemMoi)
                {
                    _service.Them(benhNhan);
                    NhatKyService.Ghi(NhatKyHanhDong.Them, NhatKyBang.BenhNhan, benhNhan.BenhNhanId);
                    VeDanhSach("Đã thêm bệnh nhân " + benhNhan.MaBN + ".");
                }
                else if (_service.Sua(benhNhan))
                {
                    NhatKyService.Ghi(NhatKyHanhDong.Sua, NhatKyBang.BenhNhan, benhNhan.BenhNhanId);
                    VeDanhSach("Đã lưu bệnh nhân " + litMaBN.Text + ".");
                }
                else
                {
                    BaoKhongTimThay();
                }
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
            }
        }

        // Chuyển trang sau khi lưu: trình duyệt kết thúc bằng một lệnh GET,
        // nên nhấn F5 chỉ tải lại danh sách, không thêm bệnh nhân lần nữa.
        private void VeDanhSach(string thongBao)
        {
            SiteMaster.GuiThongBaoSangTrangSau(thongBao, LoaiThongBao.ThanhCong);
            Response.Redirect("~/TiepNhan/BenhNhan", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void BaoKhongTimThay()
        {
            pnlForm.Visible = false;
            Master.HienThongBao("Không tìm thấy bệnh nhân.", LoaiThongBao.Loi);
        }

        private static string DinhDangNgay(DateTime ngay)
        {
            return ngay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
    }
}
