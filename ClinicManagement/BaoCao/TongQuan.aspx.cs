using System;
using System.Collections.Generic;
using System.Web.Services;
using System.Web.UI;
using ClinicManagement.Infrastructure;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.BaoCao
{
    /// <summary>Biểu đồ lượt khám và top thuốc. Chỉ admin vào được (thẻ location BaoCao trong Web.config).</summary>
    public partial class TongQuan : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtTuNgay.Text = DinhDang.GhiOChonNgay(DateTime.Today.AddDays(-29));
                txtDenNgay.Text = DinhDang.GhiOChonNgay(DateTime.Today);
            }
        }

        protected void btnXuatExcel_Click(object sender, EventArgs e)
        {
            DateTime tu, den;
            if (!DinhDang.DocOChonNgay(txtTuNgay.Text, out tu) || !DinhDang.DocOChonNgay(txtDenNgay.Text, out den))
            {
                return;     // không cần báo lỗi ở đây: trang tải lại, bao-cao.js gọi LaySoLieu và hiện đúng lỗi này
            }

            List<LuotKhamChiTiet> danhSach;
            try
            {
                danhSach = new ThongKeService().LayDanhSachLuotKham(tu, den);
            }
            catch (DuLieuKhongHopLeException)
            {
                return;     // khoảng ngày sai, bao-cao.js cũng hiện lỗi như trên
            }

            if (danhSach.Count == 0)
            {
                Master.HienThongBao("Không có lượt khám nào trong khoảng ngày này nên không tạo file.", LoaiThongBao.CanhBao);
                return;
            }

            byte[] noiDung = new XuatExcelService().TaoFileLuotKham(danhSach);
            NhatKyService.Ghi(NhatKyHanhDong.XuatExcel, NhatKyBang.LuotKham, null);     // ghi trước khi gửi file
            GuiFile(noiDung, "LuotKham_" + tu.ToString("yyyyMMdd") + "_" + den.ToString("yyyyMMdd") + ".xlsx");
        }

        /// <summary>Trả về file thay cho HTML của trang.</summary>
        private void GuiFile(byte[] noiDung, string tenFile)
        {
            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + tenFile);   // attachment: tải về, không mở trong trang
            Response.BinaryWrite(noiDung);
            Response.Flush();

            // Bỏ phần HTML mà trang còn vẽ tiếp. Không có dòng này thì HTML nối vào cuối file và Excel báo file hỏng.
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        /// <summary>
        /// JavaScript gọi bằng POST tới TongQuan.aspx/LaySoLieu, ngày dạng yyyy-MM-dd.
        /// Phải là static: ASP.NET không tạo trang, không có ViewState hay control nào ở đây.
        /// ASP.NET tự đổi kết quả thành JSON và bọc trong thuộc tính d.
        /// </summary>
        [WebMethod]
        public static object LaySoLieu(string tuNgay, string denNgay)
        {
            DateTime tu, den;
            if (!DinhDang.DocOChonNgay(tuNgay, out tu) || !DinhDang.DocOChonNgay(denNgay, out den))
            {
                return new { Loi = "Vui lòng chọn đủ từ ngày và đến ngày." };
            }

            try
            {
                return new { SoLieu = new ThongKeService().LaySoLieuBaoCao(tu, den) };
            }
            catch (DuLieuKhongHopLeException loi)
            {
                // Trả lỗi như dữ liệu bình thường. Nếu để exception thoát ra,
                // máy khách ở xa chỉ nhận được một câu lỗi chung bằng tiếng Anh.
                return new { Loi = loi.Message };
            }
            catch (Exception loi)
            {
                // Lỗi trong WebMethod không đi qua Application_Error, nên phải tự ghi log ở đây.
                return new { Loi = "Không lấy được số liệu. Mã lỗi: " + Logger.GhiLoi(loi) + "." };
            }
        }
    }
}
