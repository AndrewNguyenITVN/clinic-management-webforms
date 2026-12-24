using System.Web.UI;

namespace ClinicManagement
{
    public enum LoaiThongBao
    {
        ThanhCong,
        CanhBao,
        Loi
    }

    public partial class SiteMaster : MasterPage
    {
        /// <summary>
        /// Hiện thông báo ở đầu trang. Trang con cần khai báo
        /// &lt;%@ MasterType VirtualPath="~/Site.Master" %&gt; để gọi được Master.HienThongBao(...).
        /// </summary>
        public void HienThongBao(string noiDung, LoaiThongBao loai)
        {
            litThongBao.Text = noiDung;     // Mode="Encode" nên nội dung không thể chứa mã HTML
            pnlThongBao.CssClass = "alert alert-dismissible " + LayLopCss(loai);
            pnlThongBao.Visible = true;
        }

        private static string LayLopCss(LoaiThongBao loai)
        {
            switch (loai)
            {
                case LoaiThongBao.ThanhCong:
                    return "alert-success";
                case LoaiThongBao.CanhBao:
                    return "alert-warning";
                default:
                    return "alert-danger";
            }
        }
    }
}
