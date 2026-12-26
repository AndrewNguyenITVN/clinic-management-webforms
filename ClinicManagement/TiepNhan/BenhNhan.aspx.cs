using System;
using System.Collections.Generic;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.TiepNhan
{
    /// <summary>
    /// Danh sách bệnh nhân. Không đặt tên lớp là BenhNhan vì sẽ trùng với Models.BenhNhan.
    /// </summary>
    public partial class DanhSachBenhNhan : Page
    {
        // Từ khóa của lần bấm Tìm gần nhất. Lưu riêng thay vì đọc lại ô nhập, để khi người dùng
        // gõ dở chữ khác rồi sang trang, danh sách vẫn theo đúng kết quả đang xem.
        private string TuKhoaDangLoc
        {
            get { return (string)ViewState["TuKhoaDangLoc"] ?? string.Empty; }
            set { ViewState["TuKhoaDangLoc"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Khi postback, các hàm sự kiện bên dưới tự nạp dữ liệu; nạp ở đây nữa là truy vấn thừa.
            if (!IsPostBack)
            {
                NapDanhSach(0);
            }
        }

        protected void btnTim_Click(object sender, EventArgs e)
        {
            TuKhoaDangLoc = txtTuKhoa.Text.Trim();
            NapDanhSach(0);     // kết quả mới thì luôn về trang đầu
        }

        protected void btnXoaLoc_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Text = string.Empty;
            TuKhoaDangLoc = string.Empty;
            NapDanhSach(0);
        }

        protected void grvBenhNhan_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            txtTuKhoa.Text = TuKhoaDangLoc;
            NapDanhSach(e.NewPageIndex);
        }

        /// <summary>
        /// goi-y-benh-nhan.js gọi trong lúc người dùng gõ, từ trang này và trang Đăng ký khám.
        /// Thẻ location TiepNhan trong Web.config chặn cả WebMethod, nên bác sĩ không gọi được.
        /// </summary>
        [WebMethod]
        public static object GoiY(string tuKhoa)
        {
            try
            {
                return new { DanhSach = new BenhNhanService().GoiY(tuKhoa) };
            }
            catch (Exception loi)
            {
                // Lỗi trong WebMethod không đi qua Application_Error, nên phải tự ghi log ở đây.
                return new { Loi = "Không lấy được gợi ý. Mã lỗi: " + Logger.GhiLoi(loi) + "." };
            }
        }

        // GridView đánh số trang từ 0, còn Service đánh số từ 1.
        private void NapDanhSach(int chiSoTrang)
        {
            int tongSoDong;
            List<BenhNhan> danhSach = new BenhNhanService()
                .TimKiem(TuKhoaDangLoc, chiSoTrang + 1, grvBenhNhan.PageSize, out tongSoDong);

            grvBenhNhan.VirtualItemCount = tongSoDong;
            grvBenhNhan.PageIndex = chiSoTrang;
            grvBenhNhan.DataSource = danhSach;
            grvBenhNhan.DataBind();

            if (grvBenhNhan.HeaderRow != null)
            {
                // Đưa dòng tiêu đề vào thẻ thead, đúng cấu trúc bảng HTML.
                grvBenhNhan.HeaderRow.TableSection = TableRowSection.TableHeader;
            }

            litKetQua.Text = TuKhoaDangLoc.Length == 0
                ? "Tổng số " + tongSoDong.ToString("N0") + " bệnh nhân."
                : "Tìm thấy " + tongSoDong.ToString("N0") + " bệnh nhân với từ khóa \"" + TuKhoaDangLoc + "\".";
        }
    }
}
