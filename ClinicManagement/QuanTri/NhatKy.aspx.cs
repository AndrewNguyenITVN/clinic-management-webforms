using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.QuanTri
{
    /// <summary>Xem nhật ký truy cập hồ sơ, lọc theo người dùng và ngày. Chỉ xem, chỉ admin vào được.</summary>
    public partial class NhatKy : Page
    {
        // Điều kiện của lần bấm Xem gần nhất. Lưu riêng thay vì đọc lại ô nhập, để khi người dùng
        // đổi dở ngày rồi sang trang, danh sách vẫn theo đúng kết quả đang xem.
        private string NguoiDungDangLoc
        {
            get { return (string)ViewState["NguoiDungDangLoc"]; }
            set { ViewState["NguoiDungDangLoc"] = value; }
        }

        private DateTime TuNgayDangLoc
        {
            get { return (DateTime)ViewState["TuNgayDangLoc"]; }
            set { ViewState["TuNgayDangLoc"] = value; }
        }

        private DateTime DenNgayDangLoc
        {
            get { return (DateTime)ViewState["DenNgayDangLoc"]; }
            set { ViewState["DenNgayDangLoc"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                NapNguoiDung();
                NapDanhSach(string.Empty, DateTime.Today.AddDays(-6), DateTime.Today, 0);     // 7 ngày, tính cả hôm nay
            }
        }

        protected void btnXem_Click(object sender, EventArgs e)
        {
            DateTime tu, den;
            if (!DinhDang.DocOChonNgay(txtTuNgay.Text, out tu) || !DinhDang.DocOChonNgay(txtDenNgay.Text, out den))
            {
                Master.HienThongBao("Vui lòng chọn đủ từ ngày và đến ngày.", LoaiThongBao.Loi);
                return;
            }

            try
            {
                NapDanhSach(ddlNguoiDung.SelectedValue, tu, den, 0);     // kết quả mới thì luôn về trang đầu
            }
            catch (DuLieuKhongHopLeException loi)
            {
                Master.HienThongBao(loi.Message, LoaiThongBao.Loi);
            }
        }

        protected void grvNhatKy_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            NapDanhSach(NguoiDungDangLoc, TuNgayDangLoc, DenNgayDangLoc, e.NewPageIndex);
        }

        // GridView đánh số trang từ 0, còn NhatKyService đánh số từ 1.
        private void NapDanhSach(string nguoiDung, DateTime tu, DateTime den, int chiSoTrang)
        {
            int? nguoiDungId = nguoiDung.Length == 0 ? (int?)null : int.Parse(nguoiDung);
            int tongSoDong;
            List<NhatKyTruyCap> danhSach = NhatKyService.TimKiem(nguoiDungId, tu, den,
                chiSoTrang + 1, grvNhatKy.PageSize, out tongSoDong);

            // Chỉ nhớ điều kiện sau khi tìm được. Nếu nhớ trước mà khoảng ngày sai, lần sang trang kế tiếp sẽ lỗi.
            NguoiDungDangLoc = nguoiDung;
            TuNgayDangLoc = tu;
            DenNgayDangLoc = den;

            // Đưa các ô lọc về đúng điều kiện của danh sách đang hiện.
            ddlNguoiDung.SelectedValue = nguoiDung;
            txtTuNgay.Text = DinhDang.GhiOChonNgay(tu);
            txtDenNgay.Text = DinhDang.GhiOChonNgay(den);

            grvNhatKy.VirtualItemCount = tongSoDong;
            grvNhatKy.PageIndex = chiSoTrang;
            grvNhatKy.DataSource = danhSach;
            grvNhatKy.DataBind();
            if (grvNhatKy.HeaderRow != null)
            {
                grvNhatKy.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            litKetQua.Text = "Tổng số " + tongSoDong.ToString("N0") + " dòng.";
        }

        // Gồm cả tài khoản đã khóa, vì vẫn cần xem lại việc họ đã làm.
        private void NapNguoiDung()
        {
            ddlNguoiDung.Items.Add(new ListItem("Tất cả", string.Empty));
            foreach (NguoiDung nguoiDung in new NguoiDungService().LayTatCa())
            {
                ddlNguoiDung.Items.Add(new ListItem(
                    nguoiDung.TenDangNhap + " - " + nguoiDung.HoTen, nguoiDung.NguoiDungId.ToString()));
            }
        }
    }
}
