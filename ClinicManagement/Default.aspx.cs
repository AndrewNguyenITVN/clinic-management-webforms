using System;
using System.Web.UI;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Chỉ nạp ở lần mở trang đầu; khi postback, ViewState đã giữ lại nội dung các Literal.
            if (!IsPostBack)
            {
                HienSoLieu();
            }
        }

        private void HienSoLieu()
        {
            SoLieuTrangChu soLieu = new ThongKeService().LaySoLieuTrangChu();

            // "N0": số nguyên có dấu phân cách hàng nghìn, theo culture vi-VN trong Web.config.
            litNgay.Text = DateTime.Today.ToString("dddd, dd/MM/yyyy");
            litLuotKhamHomNay.Text = soLieu.LuotKhamHomNay.ToString("N0");
            litDangCho.Text = soLieu.DangCho.ToString("N0");
            litBenhNhanMoi.Text = soLieu.BenhNhanMoiTrongThang.ToString("N0");
        }
    }
}
